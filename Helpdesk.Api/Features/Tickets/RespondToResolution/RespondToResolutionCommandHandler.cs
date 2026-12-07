using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using MediatR;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    public class RespondToResolutionCommandHandler : IRequestHandler<RespondToResolutionCommand, Result>
    {
        private readonly HelpdeskDbContext _context;

        public RespondToResolutionCommandHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        public async Task<Result> Handle(RespondToResolutionCommand request, CancellationToken cancellationToken)
        {
            Ticket? ticket = await _context.Tickets.FindAsync(request.TicketId, cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            throw new NotImplementedException();
        }
    }
}
