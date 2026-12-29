using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Infrastructure.Messaging.Contracts
{
    public record EscalationRequested
    (
        Guid TicketId, 
        Guid EscalationRequestId
    );
}
