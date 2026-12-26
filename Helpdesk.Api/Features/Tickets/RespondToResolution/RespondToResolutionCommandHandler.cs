using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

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
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPublishEndpoint _publishEndpoint;

        public RespondToResolutionCommandHandler(
            HelpdeskDbContext context,
            UserManager<ApplicationUser> userManager,
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _userManager = userManager;
            _publishEndpoint = publishEndpoint;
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

            ApplicationUser? user = await _userManager.FindByIdAsync(command.UserId.ToString());

            if (user == null)
                return Error.NotFound("User.NotFound", "User not found.");

            var resolutionResponseResult = ticket.RespondToResolution(
                command.IsResolved,
                command.UserId);

            if (!resolutionResponseResult.IsSuccess)
                return resolutionResponseResult.Error!;

            TicketActivity activity = resolutionResponseResult.Value;

            await _publishEndpoint.Publish(
                new TicketStatusChanged(
                    Guid.NewGuid(),
                    ticket.Id,
                    ticket.Status,
                    command.UserId,
                    user.DisplayName,
                    activity.Id,
                    activity.ActivityType,
                    activity.Details!,
                    activity.CreatedAt
                ),
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
