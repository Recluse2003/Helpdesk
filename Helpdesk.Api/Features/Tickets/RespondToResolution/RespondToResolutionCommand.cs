using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using MediatR;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    /// <summary>
    /// Represents a request to confirm if a customer agrees with an agent on if they believe their <see cref="Ticket"/>'s 
    /// described issue has been resolved or not. If they agree, the ticket is closed, else set back to active.
    /// </summary>
    /// <param name="UserId">The unique identifier of the user.</param>
    /// <param name="TicketId">The unique identifier of the <see cref="Ticket"/>.</param>
    /// <param name="IsResolved">The response to if the issue has been resolved or not.</param>
    public record RespondToResolutionCommand(Guid UserId, Guid TicketId, bool IsResolved) : IRequest<Result>;
}
