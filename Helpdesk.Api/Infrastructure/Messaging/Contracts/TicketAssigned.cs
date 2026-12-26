using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Infrastructure.Messaging.Contracts
{
    public record TicketAssigned(
        Guid EventId,
        Guid TicketId,

        // Assignment information
        Guid AssignedToId,
        string AssignedToDisplayName,
        string? AssignedToImageUrl,

        // Activity information
        Guid ActorUserId,
        string ActorDisplayName,
        Guid ActivityId,
        TicketActivityType ActivityType,
        string? ActivityDetails,
        DateTime CreatedAt
    );
}
