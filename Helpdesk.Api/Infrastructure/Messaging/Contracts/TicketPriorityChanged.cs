using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Infrastructure.Messaging.Contracts
{
    public record TicketPriorityChanged(
        Guid EventId,
        Guid TicketId,
        TicketPriority NewPriority,
        Guid ActorUserId,
        string ActorDisplayName,
        Guid ActivityId,
        string Details,
        DateTime CreatedAt
    );
}
