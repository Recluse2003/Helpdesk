using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Api.Features.Tickets.ClaimTicket
{
    /// <summary>
    /// Processes incoming requests to claim a ticket. 
    /// </summary>
    /// <remarks>
    /// Verifies the requester exists and is a support agent, abd also that the ticket they are attempting to claim also 
    /// exists, and isn't already claimed. 
    /// </remarks>
    public class ClaimTicketCommandHandler : IRequestHandler<ClaimTicketCommand, Result>
    {
        private readonly HelpdeskDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPublishEndpoint _publishEndpoint;

        public ClaimTicketCommandHandler(
            HelpdeskDbContext context, 
            UserManager<ApplicationUser> userManager,
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _userManager = userManager;
            _publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Processes a ticket claim request.
        /// </summary>
        /// <param name="command">
        /// Contains the ID of the support agent and the ticket to claim.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> 
        /// explaining why the request failed.  
        /// </returns>
        public async Task<Result> Handle(ClaimTicketCommand command, CancellationToken cancellationToken)
        {
            // Verifies the requester exists and are a support agent. 
            ApplicationUser? user = await _userManager.FindByIdAsync(command.UserId.ToString());

            if (user == null)
                return Error.NotFound("User.NotFound", "User not found.");

            bool isSupportAgent = await _userManager.IsInRoleAsync(user, RoleNames.SupportAgent);

            if (!isSupportAgent)
                return Error.Forbidden("Ticket.TicketClaimForbidden", "You must be a support agent to claim tickets.");

            // Verifies the ticket exists.
            Ticket? ticket = await _context.Tickets.FindAsync([command.TicketId], cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            // Claims the ticket, and persists the changes. 
            var claimResult = ticket.Claim(command.UserId);

            if (!claimResult.IsSuccess)
                return claimResult.Error!;

            TicketActivity activity = claimResult.Value;

            await _publishEndpoint.Publish(
                new TicketAssigned(
                    Guid.NewGuid(), 
                    ticket.Id, 
                    user.Id,
                    user.DisplayName,
                    null,
                    user.Id,
                    user.DisplayName,
                    activity.Id,
                    activity.ActivityType,
                    activity.Details,
                    activity.CreatedAt

                ), 
                cancellationToken
            );

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
