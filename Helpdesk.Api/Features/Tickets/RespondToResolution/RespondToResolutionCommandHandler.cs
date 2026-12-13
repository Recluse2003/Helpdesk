using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Persistence;
using MediatR;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    /// <summary>
    /// Handles the incoming commands to respond to a ticket's resolution. 
    /// </summary>
    /// <remarks>
    /// Verifes the specified <see cref="Ticket"/> exists, that the user responding is the author of the ticket, and that the ticket
    /// is current status is set to <see cref="TicketStatus.Resolved"/>.
    /// </remarks>
    public class RespondToResolutionCommandHandler : IRequestHandler<RespondToResolutionCommand, Result>
    {
        private readonly HelpdeskDbContext _context;

        public RespondToResolutionCommandHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Processes a ticket resolution response request.
        /// </summary>
        /// <param name="command">Contains the ID of the requester, the ID of the ticket, and the response.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> stating
        /// why it failed.
        /// </returns>
        public async Task<Result> Handle(RespondToResolutionCommand command, CancellationToken cancellationToken)
        {
            // Verifies the ticket exists. 
            Ticket? ticket = await _context.Tickets.FindAsync([command.TicketId], cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            var resolutionResponseResult = ticket.RespondToResolution(
                command.IsResolved,
                command.UserId);

            if (!resolutionResponseResult.IsSuccess)
                return resolutionResponseResult.Error!;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
