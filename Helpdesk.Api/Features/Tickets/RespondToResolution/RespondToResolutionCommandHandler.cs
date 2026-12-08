using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    public class RespondToResolutionCommandHandler : IRequestHandler<RespondToResolutionCommand, Result>
    {
        private readonly HelpdeskDbContext _context;

        public RespondToResolutionCommandHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        public async Task<Result> Handle(RespondToResolutionCommand command, CancellationToken cancellationToken)
        {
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
