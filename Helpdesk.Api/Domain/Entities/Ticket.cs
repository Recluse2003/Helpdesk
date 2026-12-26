using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;
using Org.BouncyCastle.Cms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Helpdesk.Api.Domain.Entities
{
    /// <summary>
    /// Represents a support ticket. This class managaes its lifecycle, assignment messages, activities and escalation requests.
    /// </summary>
    public class Ticket
    {
        /// <summary>
        /// Gets the unique identifier of the ticket.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the title of the ticket.
        /// </summary>
        public string Title { get; private set; } = string.Empty;

        /// <summary>
        /// Gets the description of the issue reported in the ticket.
        /// </summary>
        public string Description { get; private set; } = string.Empty;

        /// <summary>
        /// Gets the current status of the ticket.
        /// </summary>
        public TicketStatus Status { get; private set; }

        /// <summary>
        /// Gets the priority level of the ticket.
        /// </summary>
        public TicketPriority Priority { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the user who created the ticket.
        /// </summary>
        public Guid CreatedById { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the support agent assigned to the ticket,
        /// or null if the ticket is unassigned.
        /// </summary>
        public Guid? AssignedToId { get; private set; }

        /// <summary>
        /// Gets the date and time the ticket was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the date and time the ticket was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Gets the date and time the ticket was resolved at.
        /// </summary>
        public DateTime? ResolvedAt { get; private set; }

        private readonly List<TicketMessage> _messages = [];
        private readonly List<TicketActivity> _activities = [];
        private readonly List<EscalationRequest> _escalationRequests = [];

        /// <summary>
        /// Gets the messages associated with the ticket.
        /// </summary>
        public IReadOnlyCollection<TicketMessage> Messages => _messages.AsReadOnly();

        /// <summary>
        /// Gets the activities recorded against the ticket.
        /// </summary>
        public IReadOnlyCollection<TicketActivity> Activities => _activities.AsReadOnly();

        /// <summary>
        /// Gets the escalation requests associated with the ticket.
        /// </summary>
        public IReadOnlyCollection<EscalationRequest> EscalationRequests => _escalationRequests.AsReadOnly();

        private Ticket() { }

        private Ticket(string title, string description, Guid createdById, TicketPriority priority = TicketPriority.Medium) 
        {
            Id = Guid.NewGuid();
            Title = title.Trim();
            Description = description.Trim();
            CreatedById = createdById;
            Priority = priority;
            Status = TicketStatus.Open;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = CreatedAt;
        }

        /// <summary>
        /// Creates a new support ticket.
        /// </summary>
        /// <param name="title">The title of the ticket.</param>
        /// <param name="description">The description of the ticket.</param>
        /// <param name="createdById">The unique identifier of the user creating the ticket.</param>
        /// <param name="priority">The initial priority of the ticket, defined by the user. Defaults to Medium.</param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> if a 
        /// business rule was violated. 
        /// </returns>
        public static Result<Ticket> Create(string title, string description, Guid createdById, TicketPriority priority = TicketPriority.Medium)
        {
            if (createdById == Guid.Empty)
                throw new ArgumentException("A ticket must specify a creator.", nameof(createdById));

            if (string.IsNullOrWhiteSpace(title))
                return Error.Validation("Ticket.TitleRequired", "Ticket title is required.");

            if (title.Length > 200)
                return Error.Validation("Ticket.TitleTooLong", "Ticket title cannot exceed 200 characters.");

            if (string.IsNullOrWhiteSpace(description))
                return Error.Validation("Ticket.DescriptionRequired", "Ticket description is required.");

            if (description.Length > 5000)
                return Error.Validation("Ticket.DescriptionTooLong", "Ticket description cannot exceed 5000 characters.");

            Ticket ticket = new (title, description, createdById, priority);

            var activityResult = TicketActivity.Create(ticket.Id, TicketActivityType.Created, createdById);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            ticket.AddActivity(activityResult.Value);

            var messageResult = TicketMessage.Create(ticket.Id, ticket.Description, createdById);

            if (!messageResult.IsSuccess)
                return messageResult.Error!;

            ticket.AddMessage(messageResult.Value);

            return ticket;
        }

        public void AddMessage(TicketMessage message)
        {
            _messages.Add(message);
        }

        public void AddActivity(TicketActivity activity)
        {
            _activities.Add(activity);
        }

        /// <summary>
        /// Claims the ticket for the specified support agent. 
        /// </summary>
        /// <param name="agentId">The unique identifier of the support agent claiming the ticket.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket activity if successful, else returns a <see cref="Result"/> containing
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        /// <remarks>
        /// Used by a support agent to assign a ticket to themself. 
        /// </remarks>
        public Result<TicketActivity> Claim(Guid agentId)
        {
            if (agentId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to assign the ticket.", nameof(agentId));

            if (Status == TicketStatus.Closed)
                return Error.Validation("Ticket.Closed", "A closed ticket cannot be assigned.");

            if (AssignedToId != null)
                return Error.Conflict("Ticket.AlreadyAssigned", "This ticket has already been assigned.");

            var activityResult = TicketActivity.Create(
                Id, 
                TicketActivityType.Assigned,
                agentId);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            TicketActivity activity = activityResult.Value;

            AssignedToId = agentId;
            UpdatedAt = DateTime.UtcNow;
            Status = TicketStatus.Active;

            AddActivity(activity);

            return activity;
        }

        /// <summary>
        /// Assigns the ticket to a support agent or reassigns it from its current agent. 
        /// </summary>
        /// <param name="assignerId">The unique identifier of the user performing the assignment.</param>
        /// <param name="assigneeId">The unique identifier of the support agent being assigned the ticket.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket activity if successful, else returns a <see cref="Result"/> containing 
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        /// <remarks>
        /// Used by an administrator to assign/reassign the ticket to a support agent. 
        /// </remarks>
        public Result<TicketActivity> AssignTo(Guid assignerId, Guid assigneeId)
        {
            if (assignerId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to assign the ticket.", nameof(assignerId));

            if (assigneeId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to assign the ticket to.", nameof(assigneeId));

            if (AssignedToId == assigneeId)
                return Error.Validation("Ticket.SameAgentReassignment", "Cannot reassign the ticket back to the current assigned agent.");

            if (Status == TicketStatus.Closed)
                return Error.Validation("Ticket.Closed", "A closed ticket cannot be assigned.");

            bool isReassigned = AssignedToId.HasValue;

            var activityResult = TicketActivity.Create(
                Id,
                isReassigned
                    ? TicketActivityType.Reassigned
                    : TicketActivityType.Assigned,
                assignerId,
                assigneeId);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            TicketActivity activity = activityResult.Value;

            AssignedToId = assigneeId;
            Status = TicketStatus.Active;
            UpdatedAt = DateTime.UtcNow;

            AddActivity(activity);

            return activity;
        }

        /// <summary>
        /// Removes the current support agent assignment from the ticket.
        /// </summary>
        public void Unassign()
        {
            AssignedToId = null;
            UpdatedAt = DateTime.UtcNow;
            Status = TicketStatus.Open;
        }

        /// <summary>
        /// Changes the priority of the ticket.
        /// </summary>
        /// <param name="newPriority">The new priority level.</param>
        /// <param name="userId">The unique identifier of the user making the change.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket activity if successful, else returns a <see cref="Result"/> containing
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        public Result<TicketActivity> ChangePriority(TicketPriority newPriority, Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to change ticket priority.", nameof(userId));

            if (Priority == newPriority)
                return Error.Validation("Ticket.SamePriority", "The ticket already has the requested priority.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot change the priority of a closed ticket.");

            var previousPriority = Priority;

            var activityResult = TicketActivity.Create(
                Id,
                TicketActivityType.PriorityChanged,
                userId,
                details: $"{previousPriority} to {newPriority}.");

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            TicketActivity activity = activityResult.Value;

            Priority = newPriority;
            UpdatedAt = DateTime.UtcNow;

            AddActivity(activity);

            return activity;
        }

        /// <summary>
        /// Changes the status of the ticket.
        /// </summary>
        /// <param name="newStatus">The new status.</param>
        /// <param name="userId">The unique identifier of the user making the change.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket activity if successful, else returns a <see cref="Result"/> containing 
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        public Result<TicketActivity> ChangeStatus(TicketStatus newStatus, Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to change ticket status.", nameof(userId));

            if (Status == newStatus)
                return Error.Validation("Ticket.SameStatus", "The ticket already has the requested status.");

            var previousStatus = Status;

            // Validate the transition.
            bool isValidTransition = (Status, newStatus) switch
            {
                (TicketStatus.Active, TicketStatus.AwaitingCustomerResponse) => true,
                (TicketStatus.Active, TicketStatus.Resolved) => true,

                (TicketStatus.AwaitingCustomerResponse, TicketStatus.Active) => true,
                (TicketStatus.AwaitingCustomerResponse, TicketStatus.Resolved) => true,

                (TicketStatus.Resolved, TicketStatus.Active) => true,

                // Admin and customers may close a ticket at any status
                (TicketStatus.Open, TicketStatus.Closed) => true,
                (TicketStatus.Active, TicketStatus.Closed) => true,
                (TicketStatus.Resolved, TicketStatus.Closed) => true,
                (TicketStatus.AwaitingCustomerResponse, TicketStatus.Closed) => true,

                // Admin may reopen a closed ticket if required
                (TicketStatus.Closed, TicketStatus.Active) => true,

                _ => false
            };

            if (!isValidTransition)
                return Error.Validation(
                    "Ticket.InvalidStatusTransition", 
                    $"Cannot change ticket status from '{previousStatus}' to '{newStatus}'.");

            bool isReopen = previousStatus == TicketStatus.Closed && newStatus == TicketStatus.Active;

            var activityResult = TicketActivity.Create(
                Id,
                isReopen ? TicketActivityType.Reopened : TicketActivityType.StatusChanged,
                userId,
                details: isReopen ? null : $"{previousStatus} to {newStatus}");

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            TicketActivity activity = activityResult.Value;

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            AddActivity(activity);

            return activity;
        }

        /// <summary>
        /// Processes the customer's response to a ticket resolution confirmation.
        /// </summary>
        /// <param name="isResolved"><see langword="true" /> if customer agrees the ticket issue has been resolved, else
        /// <see langword="false" />.</param>
        /// <param name="userId">The unique identifier of the user responding to the resolution.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket activity if successful, else returns a <see cref="Result"/> containing 
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        public Result<TicketActivity> RespondToResolution(bool isResolved, Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to respond to a resolution confirmation.", nameof(userId));

            if (CreatedById != userId)
                return Error.Forbidden("Ticket.NotAuthor", "Only the author of the ticket may respond to a resolution confirmation.");

            if (Status != TicketStatus.Resolved)
                return Error.Validation("Ticket.NotResolved", "The ticket is not awaiting a resolution confirmation.");

            TicketStatus newStatus = isResolved 
                ? TicketStatus.Closed 
                : TicketStatus.Active;

            var activityResult = TicketActivity.Create(
                Id,
                isResolved
                    ? TicketActivityType.ResolutionAccepted
                    : TicketActivityType.ResolutionRejected,
                userId);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            TicketActivity activity = activityResult.Value;

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            AddActivity(activity);

            return activity;
        }

        /// <summary>
        /// Adds a public message to the ticket.
        /// </summary>
        /// <param name="content">The content of the message.</param>
        /// <param name="authorId">The unique identifier of the user authoring the message.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket message if successful, else returns a <see cref="Result"/> containing 
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        public Result<TicketMessage> AddPublicMessage(string content, Guid authorId)
        {
            if (authorId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to add a public message", nameof(authorId));

            if (authorId != CreatedById && authorId != AssignedToId)
                return Error.Forbidden("Ticket.PublicMessageForbidden", "A public message can not be added, unless the user is the author of the ticket, or the assigned support agent.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot add a message to a closed ticket.");

            var messageResult = TicketMessage.Create(Id, content, authorId);

            if (!messageResult.IsSuccess)
                return messageResult.Error!;

            AddMessage(messageResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return messageResult;
        }

        /// <summary>
        /// Adds an internal note to the ticket.
        /// </summary>
        /// <param name="content">The content of the internal note.</param>
        /// <param name="authorId">The unique identifier of the user authoring the note.</param>
        /// <param name="isAdministrator">Whether the author is an administrator.</param>
        /// <returns>
        /// A <see cref="Result"/> with the new ticket message if successful, else returns a <see cref="Result"/> containing 
        /// an <see cref="Error"/> if a business rule was violated. 
        /// </returns>
        /// <remarks>
        /// Used by support agents and administrators to add internal notes to ticket, not visible to the customer. 
        /// </remarks>
        public Result<TicketMessage> AddInternalNote(string content, Guid authorId, bool isAdministrator = false)
        {
            if (authorId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to add an internal message", nameof(authorId));

            if (!isAdministrator && authorId != AssignedToId)
                return Error.Forbidden("Ticket.InternalNoteForbidden", "Only the assigned support agent or an administrator can add an internal note.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot add an internal note to a closed ticket.");

            var messageResult = TicketMessage.Create(Id, content, authorId, isPublic: false);

            if (!messageResult.IsSuccess)
                return messageResult.Error!;

            AddMessage(messageResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return messageResult;
        }

        /// <summary>
        /// Creates a new escalation request for the ticket.
        /// </summary>
        /// <remarks>
        /// Only the currently assigned support agent can request an escalation. A ticket cannot have more than one pending 
        /// escalation request. 
        /// </remarks>
        /// <param name="reason">
        /// The reason for why the ticket is being escalated.
        /// </param>
        /// <param name="requestedByUserId">
        /// The unique identifier of the user escalating the ticket. Must be the ticket's currently assigned support agent.
        /// </param>
        /// <param name="proposedRecipientUserId">
        /// An optional unqiue identifier for a user the requester of the ticket's escalation recommend to take over the ticket.  
        /// </param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> if a 
        /// business rule was violated. 
        /// </returns>
        public Result<EscalationRequest> RequestEscalation(
            string reason,
            Guid requestedByUserId,
            Guid? proposedRecipientUserId)
        {
            if (AssignedToId != requestedByUserId)
                return Error.Forbidden("Ticket.NotAssignedToUser", "Only the currently assigned support agent can request an escalation.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot request an escalation for a closed ticket.");

            if (_escalationRequests.Any(e => e.Status == EscalationRequestStatus.Waiting))
                return Error.Conflict("Ticket.AlreadyEscalated", "This ticket already has a pending escalation request.");

            Result<EscalationRequest> createResult = EscalationRequest.Create(
                reason,
                Id,
                requestedByUserId,
                proposedRecipientUserId);

            if (!createResult.IsSuccess)
                return createResult.Error!;

            var activityResult = TicketActivity.Create(
                Id,
                TicketActivityType.EscalationRequested,
                requestedByUserId,
                isPublic: false);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            _escalationRequests.Add(createResult.Value);
            AddActivity(activityResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return createResult.Value;
        }

        /// <summary>
        /// Accepts an escalation request and reassigns the ticket to another support agent.
        /// </summary>
        /// <remarks>
        /// The escalation request must belong to this ticket and still be pending. The ticket must remain assigned to the 
        /// agent who requested the escalation. 
        /// </remarks>
        /// <param name="escalationRequest">
        /// The escalation request being accepted.
        /// </param>
        /// <param name="administratorId">
        /// The unique identifier of the administrator accepting the request.
        /// </param>
        /// <param name="newSupportAgentId">
        /// The unique identifier of the support agent receiving the ticket.
        /// </param>
        /// <param name="responseReason">
        /// An optional explanation explaining the administrator's decision.
        /// </param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> if a 
        /// business rule was violated. 
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="escalationRequest"/> is <see langword="null"/>
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="administratorId"/> or <paramref name="newSupportAgentId"/> is <see cref="Guid.Empty"/>.
        /// </exception>
        public Result AcceptEscalation(
            EscalationRequest escalationRequest, 
            Guid administratorId, 
            Guid newSupportAgentId, 
            string? responseReason)
        {
            ArgumentNullException.ThrowIfNull(escalationRequest);

            if (administratorId == Guid.Empty)
                throw new ArgumentException("The administrator must be specified.", nameof(administratorId));

            if (newSupportAgentId == Guid.Empty)
                throw new ArgumentException("The new support agent must be specified.", nameof(newSupportAgentId));

            if (escalationRequest.TicketId != Id)
                return Error.Validation("Escalation.WrongTicket", "The escalation request does not belong to this ticket.");

            if (newSupportAgentId == escalationRequest.RequestedByUserId)
                return Error.Validation("Escalation.SameAgentReassignment", "Cannot reassign the ticket back to the agent who requested escalation.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot accept an escalation for a closed ticket.");

            if (AssignedToId != escalationRequest.RequestedByUserId)
                return Error.Conflict("Ticket.Reassigned", "The ticket is no longer assigned to the agent who requested escalation.");

            Result acceptResult = escalationRequest.Accept(
                administratorId,
                newSupportAgentId,
                responseReason);

            if (!acceptResult.IsSuccess)
                return acceptResult.Error!;

            AssignedToId = newSupportAgentId;

            var escalationActivityResult = TicketActivity.Create(
                Id,
                TicketActivityType.EscalationAccepted,
                administratorId,
                isPublic: false);

            if (!escalationActivityResult.IsSuccess)
                return escalationActivityResult.Error!;

            AddActivity(escalationActivityResult.Value);

            var reassignActivityResult = TicketActivity.Create(
                Id,
                TicketActivityType.Reassigned,
                administratorId,
                newSupportAgentId);

            if (!reassignActivityResult.IsSuccess)
                return reassignActivityResult.Error!;

            AddActivity(reassignActivityResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        /// <summary>
        /// Rejects an escalation request without changing the ticket's assignment.
        /// </summary>
        /// <param name="escalationRequest">
        /// The escalation request being rejected.
        /// </param>
        /// <param name="administratorId">
        /// The unique identifier of the administrator rejecting the request.
        /// </param>
        /// <param name="responseReason">
        /// An optional explanation accompanying the administrator's decision.
        /// </param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> if a 
        /// business rule was violated. 
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="escalationRequest"/> is <see langword="null"/>
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="administratorId"/> is <see cref="Guid.Empty"/>.
        /// </exception>
        public Result RejectEscalation(
            EscalationRequest escalationRequest,
            Guid administratorId,
            string? responseReason)
        {
            ArgumentNullException.ThrowIfNull(escalationRequest);

            if (administratorId == Guid.Empty)
                throw new ArgumentException("The administrator must be specified.", nameof(administratorId));

            if (escalationRequest.TicketId != Id)
                return Error.Validation("Escalation.WrongTicket", "The escalation request does not belong to this ticket.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot reject an escalation for a closed ticket.");

            if (AssignedToId != escalationRequest.RequestedByUserId)
                return Error.Conflict("Ticket.Reassigned", "The ticket is no longer assigned to the agent who requested escalation.");

            Result rejectResult = escalationRequest.Reject(administratorId, responseReason);

            if (!rejectResult.IsSuccess)
                return rejectResult.Error!;

            var activityResult = TicketActivity.Create(
                Id,
                TicketActivityType.EscalationRejected,
                administratorId,
                isPublic: false);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            AddActivity(activityResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        /// <summary>
        /// Withdraws a waiting escalation request from the ticket.
        /// </summary>
        /// <param name="escalationRequest">The escalation request being withdrawn.</param>
        /// <param name="requestedByUserId">The unique identifier of the user withdrawing the request.</param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> if a 
        /// business rule was violated. 
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="escalationRequest"/> is <see langword="null"/>
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="requestedByUserId"/> is <see cref="Guid.Empty"/>.
        /// </exception>
        public Result WithdrawEscalation(
            EscalationRequest escalationRequest, 
            Guid requestedByUserId)
        {
            ArgumentNullException.ThrowIfNull(escalationRequest);

            if (requestedByUserId == Guid.Empty)
                throw new ArgumentException("The requester must be specified.", nameof(requestedByUserId));

            if (escalationRequest.TicketId != Id)
                return Error.Validation("Escalation.WrongTicket", "The escalation request does not belong to this ticket.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot withdraw an escalation for a closed ticket.");

            Result withdrawResult = escalationRequest.Withdraw(requestedByUserId);

            if (!withdrawResult.IsSuccess)
                return withdrawResult.Error!;

            var activityResult = TicketActivity.Create(
                Id,
                TicketActivityType.EscalationWithdrawn,
                requestedByUserId,
                isPublic: false);

            if (!activityResult.IsSuccess)
                return activityResult.Error!;

            AddActivity(activityResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }
    }
}
