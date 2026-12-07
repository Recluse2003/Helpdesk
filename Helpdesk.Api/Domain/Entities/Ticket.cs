using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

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
        /// <exception cref="DomainException">
        /// Thrown when the title or description is invalid, the creator identifier is empty, or the supplied values exceed
        /// their permitted lengths. 
        /// </exception>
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

            var activity = new TicketActivity(ticket.Id, TicketActivityType.Created, createdById);
            ticket.AddActivity(activity);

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
        /// <param name="agentDisplayName">The display name of the support agent claiming the ticket.</param>
        /// <exception cref="DomainException">
        /// Thrown when the agent details are invalid or the ticket is already assigned.
        /// </exception>
        /// <remarks>
        /// Used by a support agent to assign this ticket to themself. 
        /// </remarks>
        public void Claim(Guid agentId, string agentDisplayName)
        {
            if (agentId == Guid.Empty)
                throw new DomainException("A valid user ID must be specified to assign the ticket.");

            if (string.IsNullOrWhiteSpace(agentDisplayName))
                throw new DomainException("A valid display name must be specified.");

            if (AssignedToId != null)
                throw new DomainException("This ticket has already been assigned.");

            AssignedToId = agentId;
            UpdatedAt = DateTime.UtcNow;
            Status = TicketStatus.Active;

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.Assigned,
                agentId)
            );
        }

        /// <summary>
        /// Assigns the ticket to a support agent or reassigns it from its current agent. 
        /// </summary>
        /// <param name="assignerId">The unique identifier of the user performing the assignment.</param>
        /// <param name="assignerDisplayName">The display name of the user performing the assignment.</param>
        /// <param name="assigneeId">The unique identifier of the support agent being assigned the ticket.</param>
        /// <param name="assigneeDisplayName">The display name of the support agent being assigned the ticket.</param>
        /// <param name="oldAssigneeDisplayName">The display name of the previously assigned agent, if applicable.</param>
        /// <exception cref="DomainException">
        /// Thrown when the supplied user identifiers or display names are invalid.
        /// </exception>
        /// <remarks>
        /// Used by an administrator to assign the ticket to a support agent. 
        /// </remarks>
        public void AssignTo(
            Guid assignerId, 
            string assignerDisplayName,
            Guid assigneeId, 
            string assigneeDisplayName, 
            string? oldAssigneeDisplayName)
        {
            if (AssignedToId == assigneeId)
                return;

            if (assignerId == Guid.Empty)
                throw new DomainException("A valid user ID must be specified to assign the ticket.");

            if (string.IsNullOrWhiteSpace(assignerDisplayName))
                throw new DomainException("A valid assigner display name must be specified.");

            if (assigneeId == Guid.Empty)
                throw new DomainException("A valid user ID must be specified to assign the ticket to.");

            if (string.IsNullOrWhiteSpace(assigneeDisplayName))
                throw new DomainException("A valid assignee display name must be specified.");

            AssignedToId = assigneeId;
            UpdatedAt = DateTime.UtcNow;
            Status = TicketStatus.Active;

            AddActivity(new TicketActivity(
                    Id,
                    TicketActivityType.Assigned,
                    assignerId,
                    assigneeId));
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
        public void ChangePriority(TicketPriority newPriority, Guid userId)
        {
            if (Priority == newPriority)
                return;

            var previousPriority = Priority;

            Priority = newPriority;
            UpdatedAt = DateTime.UtcNow;

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.PriorityChanged,
                userId,
                details: $"{previousPriority} to {newPriority}."));
        }

        /// <summary>
        /// Changes the status of the ticket.
        /// </summary>
        /// <param name="newStatus">The new status.</param>
        /// <param name="userId">The unique identifier of the user making the change.</param>
        public void ChangeStatus(TicketStatus newStatus, Guid userId)
        {
            if (Status == newStatus)
                return;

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
                throw new DomainException($"Cannot change ticket status from '{previousStatus}' to '{newStatus}'.");

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            bool isReopen = previousStatus == TicketStatus.Closed && newStatus == TicketStatus.Active;

            AddActivity(new TicketActivity(
                Id,
                isReopen ? TicketActivityType.Reopened : TicketActivityType.StatusChanged,
                userId,
                details: isReopen ? null : $"{previousStatus} to {newStatus}"));
        }

        /// <summary>
        /// Moves an open ticket into the Active state.
        /// </summary>
        /// <exception cref="DomainException">
        /// Thrown when the ticket is not currently open.
        /// </exception>
        public void StartTicket()
        {
            if (Status != TicketStatus.Open)
                throw new DomainException("Only open tickets can be moved into active.");

            Status = TicketStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a public message to the ticket.
        /// </summary>
        /// <param name="content">The content of the message.</param>
        /// <param name="authorId">The unique identifier of the user authoring the message.</param>
        /// <exception cref="DomainException">
        /// Thrown when the author identifier is invalid or the author is neither the ticket creator nor its currently
        /// assigned support agent.
        /// </exception>
        public Result AddPublicMessage(string content, Guid authorId)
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

            return Result.Success();
        }

        /// <summary>
        /// Adds an internal note to the ticket.
        /// </summary>
        /// <param name="content">The content of the internal note.</param>
        /// <param name="authorId">The unique identifier of the user authoring the note.</param>
        /// <param name="isAdministrator">Whether the author is an administrator.</param>
        /// <exception cref="DomainException">
        /// Thrown when the author identifier is invalid or the author is not the currently assigned support 
        /// agent or an administrator.
        /// </exception>
        /// <remarks>
        /// Used by support agents and administrators to add internal notes to ticket, not visible to the customer. 
        /// </remarks>
        public Result AddInternalNote(string content, Guid authorId, bool isAdministrator = false)
        {
            if (authorId == Guid.Empty)
                throw new ArgumentException("A valid user ID must be specified to add an internal message", nameof(authorId));

            if (!isAdministrator && authorId != AssignedToId)
                return Error.Forbidden("Ticket.InternalNoteForbidden", "Only the assigned support agent or an administrator can add an internal note.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot add a message to a closed ticket.");

            var messageResult = TicketMessage.Create(Id, content, authorId, isPublic: false);

            if (!messageResult.IsSuccess)
                return messageResult.Error!;

            AddMessage(messageResult.Value);
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        /// <summary>
        /// Marks the ticket as resolved.
        /// </summary>
        /// <exception cref="DomainException">
        /// Thrown when the ticket is not active or waiting.
        /// </exception>
        public void Resolve()
        {
            if (Status is not TicketStatus.Active and not TicketStatus.AwaitingCustomerResponse)
                throw new DomainException("Only active or waiting tickets can be resolved.");

            Status = TicketStatus.Resolved;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Closes a resolved ticket.
        /// </summary>
        /// <exception cref="DomainException">
        /// Thrown when the ticket has not been resolved.
        /// </exception>
        public void Close()
        {
            if (Status != TicketStatus.Resolved)
                throw new DomainException("Only resolved tickets can be closed.");

            Status = TicketStatus.Closed;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Reopens a resolved or closed ticket, returning it to the Open status.
        /// </summary>
        /// <exception cref="DomainException">
        /// Thrown when the ticket is neither resolved nor closed.
        /// </exception>
        public void Reopen()
        {
            if (Status is not TicketStatus.Resolved and not TicketStatus.Closed)
                throw new DomainException("Only resolved or closed tickets can be reopened.");

            Status = TicketStatus.Open;
            UpdatedAt = DateTime.UtcNow;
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

            _escalationRequests.Add(createResult.Value);
            UpdatedAt = DateTime.UtcNow;

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.EscalationRequested,
                requestedByUserId,
                isPublic: false));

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

            if (escalationRequest.Status != EscalationRequestStatus.Waiting)
                return Error.Conflict("Escalation.AlreadyResponded", "Escalation request has already been responded to.");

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
            UpdatedAt = DateTime.UtcNow;

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.EscalationAccepted,
                administratorId,
                isPublic: false));

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.Reassigned,
                administratorId,
                newSupportAgentId));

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

            if (escalationRequest.Status != EscalationRequestStatus.Waiting)
                return Error.Conflict("Escalation.AlreadyResponded", "This escalation request has already been responded to.");

            if (Status == TicketStatus.Closed)
                return Error.Conflict("Ticket.Closed", "Cannot reject an escalation for a closed ticket.");

            if (AssignedToId != escalationRequest.RequestedByUserId)
                return Error.Conflict("Ticket.Reassigned", "The ticket is no longer assigned to the agent who requested escalation.");

            Result rejectResult = escalationRequest.Reject(administratorId, responseReason);

            if (!rejectResult.IsSuccess)
                return rejectResult.Error!;

            UpdatedAt = DateTime.UtcNow;

            AddActivity(new TicketActivity(
                Id,
                TicketActivityType.EscalationRejected,
                administratorId,
                isPublic: false));

            return Result.Success();
        }
    }
}
