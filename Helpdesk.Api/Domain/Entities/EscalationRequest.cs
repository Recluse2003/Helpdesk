using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Api.Domain.Entities
{
    /// <summary>
    /// Represents a request to escalate a support ticket to another support agent.
    /// </summary>
    /// <remarks>
    /// Tracks the reason for escalation, the requesting user, any proposed recipient and the administrator's response. 
    /// An escalation request can be accepted or rejected only once.
    /// </remarks>
    public class EscalationRequest
    {
        /// <summary>
        /// Gets the unique identifier of the escalation request.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Gets the reason provided for requesting the escalation.
        /// </summary>
        public string Reason { get; private set; } = string.Empty;

        /// <summary>
        /// Gets the optional explanation provided when responding to the escalation request.
        /// </summary>
        public string? ResponseReason { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the ticket associated with the escalation request.
        /// </summary>
        public Guid TicketId { get; private set; }

        /// <summary>
        /// Gets the ticket associated with the escalation request.
        /// </summary>
        public Ticket? Ticket { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the user who requested the escalation.
        /// </summary>
        public Guid RequestedByUserId { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the proposed recipient, if one was specified.
        /// </summary>
        public Guid? ProposedRecipientUserId { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the user who responded to the escalation request,
        /// or null if it has not yet been answered.
        /// </summary>
        public Guid? RespondedByUserId { get; private set; }

        /// <summary>
        /// Gets the unique identifier of the support agent assigned to the ticket
        /// when the escalation was accepted, or null if it has not been accepted.
        /// </summary>
        public Guid? NewSupportAgentId { get; private set; }

        /// <summary>
        /// Gets the current status of the escalation request.
        /// </summary>
        public EscalationRequestStatus Status { get; private set; }

        /// <summary>
        /// Gets the date and time the escalation request was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets the date and time the escalation request was answered or withdrawn at,
        /// or null if it is still awaiting a response.
        /// </summary>
        public DateTime? CompletedAt { get; private set; }

        /// <summary>
        /// Private parameterless constructor for EF Core
        /// </summary>
        private EscalationRequest() { }

        private EscalationRequest(
            string reason,
            Guid ticketId,
            Guid requestedByUserId,
            Guid? proposedRecipientUserId)
        {
            Id = Guid.NewGuid();
            Reason = reason;
            TicketId = ticketId;
            RequestedByUserId = requestedByUserId;
            ProposedRecipientUserId = proposedRecipientUserId;
            Status = EscalationRequestStatus.Waiting;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Creates a new escalation request.
        /// </summary>
        /// <param name="reason">
        /// The reason for requesting the escalation.
        /// </param>
        /// <param name="ticketId">
        /// The unique identifier of the ticket being escalated.
        /// </param>
        /// <param name="requestedByUserId">
        /// The unique identifier of the user requesting the escalation.
        /// </param>
        /// <param name="proposedRecipientUserId">
        /// The optional unique identifier of the proposed recipient.
        /// </param>
        /// <exception cref="ArgumentException">
        /// Thrown when the ticket or requesting user identifier is empty.
        /// </exception>
        internal static Result<EscalationRequest> Create(
            string reason,
            Guid ticketId,
            Guid requestedByUserId,
            Guid? proposedRecipientUserId)
        {
            if (ticketId == Guid.Empty)
                throw new ArgumentException("A ticket must be specified.", nameof(ticketId));

            if (requestedByUserId == Guid.Empty)
                throw new ArgumentException("A requesting user must be specified.", nameof(requestedByUserId));

            if (string.IsNullOrWhiteSpace(reason))
                return Error.Validation("Escalation.ReasonRequired", "Escalation reason is required.");

            if (reason.Length > 5000)
                return Error.Validation("Escalation.ReasonTooLong", "Escalation reason cannot exceed 5000 characters.");

            if (requestedByUserId == proposedRecipientUserId)
                return Error.Validation("Escalation.SelfAssignmentNotAllowed", "A requesting user cannot propose to escalate a ticket to themselves.");

            return new EscalationRequest(reason, ticketId, requestedByUserId, proposedRecipientUserId);
        }

        /// <summary>
        /// Accepts the escalation request and records the administrator's response.
        /// </summary>
        /// <param name="respondedByUserId">The unique identifier of the responding user.</param>
        /// <param name="newSupportAgentId">The unique identifier of the new support agent.</param>
        /// <param name="responseReason">An optional response reason on why the escalation request was accepted.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when the responding user or new support agent identifier is empty.
        /// </exception>
        internal Result Accept(Guid respondedByUserId, Guid newSupportAgentId, string? responseReason = null)
        {
            if (respondedByUserId == Guid.Empty)
                throw new ArgumentException("The responding user must be specified.", nameof(respondedByUserId));

            if (newSupportAgentId == Guid.Empty)
                throw new ArgumentException("The new support agent must be specified.", nameof(newSupportAgentId));

            if (Status != EscalationRequestStatus.Waiting)
                return Error.Conflict("Escalation.AlreadyResponded", "This escalation request has already been responded to.");

            if (responseReason is not null && responseReason.Length > 5000)
                return Error.Validation("Escalation.ResponseReasonTooLong", "Escalation response reason cannot exceed 5000 characters.");

            RespondedByUserId = respondedByUserId;
            NewSupportAgentId = newSupportAgentId;
            ResponseReason = responseReason;
            Status = EscalationRequestStatus.Accepted;
            CompletedAt = DateTime.UtcNow;

            return Result.Success();
        }

        /// <summary>
        /// Rejects the escalation request and records the administrator's response.
        /// </summary>
        /// <param name="respondedByUserId">
        /// The unique identifier of the user rejecting the request.
        /// </param>
        /// <param name="responseReason">
        /// An optional response reason on why the escalation request was rejected.
        /// </param>
        /// <exception cref="ArgumentException">
        /// Thrown when the responding user identifier is empty.
        /// </exception>
        internal Result Reject(Guid respondedByUserId, string? responseReason = null)
        {
            if (respondedByUserId == Guid.Empty)
                throw new ArgumentException("The responding user must be specified.", nameof(respondedByUserId));

            if (Status != EscalationRequestStatus.Waiting)
                return Error.Conflict("Escalation.AlreadyResponded", "This escalation request has already been responded to.");

            if (responseReason is not null && responseReason.Length > 5000)
                return Error.Validation("Escalation.ResponseReasonTooLong", "Escalation response reason cannot exceed 5000 characters.");

            RespondedByUserId = respondedByUserId;
            ResponseReason = responseReason;
            Status = EscalationRequestStatus.Rejected;
            CompletedAt = DateTime.UtcNow;

            return Result.Success();
        }

        /// <summary>
        /// Withdraws the escalation request if its currently in a waiting state.
        /// </summary>
        /// <param name="requestedByUserId">The unique identifier of the user attempting to withdraw the request.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when the requesting user identifier is empty.
        /// </exception>
        internal Result Withdraw(Guid requestedByUserId)
        {
            if (requestedByUserId == Guid.Empty)
                throw new ArgumentException("The requesting user must be specified.", nameof(requestedByUserId));

            if (RequestedByUserId != requestedByUserId)
                return Error.Forbidden("Escalation.NotEscalationRequester", "Only the requester of the escalation may withdraw the request.");

            if (Status != EscalationRequestStatus.Waiting)
                return Error.Conflict("Escalation.AlreadyResponded", "This escalation request has already been responded to.");

            Status = EscalationRequestStatus.Withdrawn;
            CompletedAt = DateTime.UtcNow;

            return Result.Success();
        }
    }
}
