using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using MediatR;

namespace Helpdesk.Api.Features.Escalations.WithdrawEscalation
{
    /// <summary>
    /// Represents a request by a support agent to withdraw their waiting <see cref="EscalationRequest"/>. 
    /// </summary>
    /// <param name="UserId">The unique identifier of the support agent attempting to close the escalation request. 
    /// They must be the original requester.</param>
    /// <param name="EscalationRequestId">The unique identifier of the waiting <see cref="EscalationRequest"/>.</param>
    public record WithdrawEscalationCommand(Guid UserId, Guid EscalationRequestId) : IRequest<Result>;
}
