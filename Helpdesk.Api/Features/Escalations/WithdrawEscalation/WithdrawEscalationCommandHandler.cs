using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Escalations.WithdrawEscalation
{
    /// <summary>
    /// Handles incoming requests for withdrawing waiting escalation requests.
    /// </summary>
    public class WithdrawEscalationCommandHandler : IRequestHandler<WithdrawEscalationCommand, Result>
    {
        private readonly HelpdeskDbContext _context;

        public WithdrawEscalationCommandHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Processes a waiting escalation request withdrawal request.
        /// </summary>
        /// <param name="command">Contains the ID of the user requesting the withdrawal, as well as the ID of the escalation
        /// request being withdrawn.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> stating
        /// why it failed.
        /// </returns>
        public async Task<Result> Handle(WithdrawEscalationCommand command, CancellationToken cancellationToken)
        {
            // Verifies escalation request exists. 
            EscalationRequest? escalationRequest = await _context.EscalationRequests
                .FindAsync([command.EscalationRequestId], cancellationToken);

            if (escalationRequest == null)
                return Error.NotFound("Escalation.NotFound", "Escalation request not found.");

            // Verifies the ticket associated with the escalation exists. Otherwise throws an exception. 
            Ticket? ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == escalationRequest.TicketId, cancellationToken);

            if (ticket == null)
                throw new InvalidOperationException($"Ticket '{escalationRequest.TicketId}' associated with escalation request '{escalationRequest.Id}' could not be found.");

            Result withdrawResult = ticket.WithdrawEscalation(escalationRequest, command.UserId);

            if (!withdrawResult.IsSuccess)
                return withdrawResult.Error!;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
