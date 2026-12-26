using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Infrastructure.Messaging.Contracts
{
    public record TicketStatusChanged
    (
        Guid EventId,
        Guid TicketId,
        TicketStatus NewStatus,
        Guid ActorUserId,
        string ActorDisplayName,
        Guid ActivityId,
        TicketActivityType ActivityType,
        string? Details,
        DateTime CreatedAt
    );
}
