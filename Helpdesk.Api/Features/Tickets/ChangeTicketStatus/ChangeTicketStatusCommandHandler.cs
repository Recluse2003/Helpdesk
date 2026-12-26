using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Api.Features.Tickets.ChangeTicketStatus
{
    /// <summary>
    /// Handles the incoming commands to change a ticket's status. 
    /// </summary>
    /// <remarks>
    /// Verifies the requesting user is either the ticket's author or assigned support agent, or an admin. Also 
    /// validates that the ticket exists, and that the status change the user is attempting
    /// is allowed.
    /// </remarks>
    public class ChangeTicketStatusCommandHandler : IRequestHandler<ChangeTicketStatusCommand, Result>
    {
        private readonly HelpdeskDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPublishEndpoint _publishEndpoint;

        public ChangeTicketStatusCommandHandler(
            HelpdeskDbContext context, 
            UserManager<ApplicationUser> userManager, 
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _userManager = userManager;
            _publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Processes a change ticket status request. 
        /// </summary>
        /// <param name="command">Contains the ID of the requester, the ID of the ticket, and the new status.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Result"/> if successful, else returns a <see cref="Result"/> containing an <see cref="Error"/> stating
        /// why it failed.
        /// </returns>
        public async Task<Result> Handle(ChangeTicketStatusCommand command, CancellationToken cancellationToken)
        {
            // Retrieves the requester, and verifies they exist.
            ApplicationUser? user = await _userManager.FindByIdAsync(command.UserId.ToString());

            if (user == null)
                return Error.NotFound("User.NotFound", "User not found.");

            // Retrieves the ticket, and verifies it exists and the new status is not same as the current one. 
            Ticket? ticket = await _context.Tickets.FindAsync([command.TicketId], cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            // Determines if the user is ticket's author, assigned agent, or an admin, and forbids requests from 
            // users that do not meet these requirements. 
            bool isAuthor = ticket.CreatedById == command.UserId;

            bool isAssignedAgent = ticket.AssignedToId == command.UserId;

            bool isAdministrator = await _userManager.IsInRoleAsync(user, RoleNames.Administrator);

            if (!isAuthor && !isAssignedAgent && !isAdministrator)
                return Error.Forbidden("Ticket.StatusChangeForbidden", "You are not authorised to perform this status change.");

            // Ensures the requested status transition is permitted for the current ticket state and user's role.
            if (!IsUserAllowedToChangeStatus(ticket, command.NewStatus, isAuthor, isAssignedAgent, isAdministrator))
            {
                return Error.Validation(
                    "Ticket.InvalidStatusTransition",
                    $"Cannot change the ticket status from '{ticket.Status}' to '{command.NewStatus}'.");
            }

            var statusChangeResult = ticket.ChangeStatus(command.NewStatus, command.UserId);

            if (!statusChangeResult.IsSuccess)
                return statusChangeResult.Error!;

            TicketActivity activity = statusChangeResult.Value;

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

        /// <summary>
        /// Determines whether the user is permitted to change the ticket from its current status to the
        /// requested status.
        /// </summary>
        /// <param name="ticket">The ticket whose status is being changed.</param>
        /// <param name="newStatus">The requested new status.</param>
        /// <param name="isAuthor">Indicates whether the user is the author of the ticket.</param>
        /// <param name="isAssignedAgent">Indicates whether the user is the agent assigned to the ticket.</param>
        /// <param name="isAdministrator">Indicates whether the user has the administrator role.</param>
        /// <returns>
        /// <see langword="true"/> if the requested status transition is permitted;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        private static bool IsUserAllowedToChangeStatus(
            Ticket ticket,
            TicketStatus newStatus,
            bool isAuthor,
            bool isAssignedAgent,
            bool isAdministrator)
        {
            // Ticket authors can only close their own tickets.
            if (isAuthor)
                return newStatus == TicketStatus.Closed;

            // Only administrators can reopen closed tickets.
            if (ticket.Status == TicketStatus.Closed)
                return isAdministrator && newStatus == TicketStatus.Active;

            // Administrators can close tickets or set them to Active.
            if (isAdministrator)
                return newStatus == TicketStatus.Active
                    || newStatus == TicketStatus.Closed;

            // Assigned agents cannot change Open or Closed tickets.
            if (isAssignedAgent)
            {
                return ticket.Status != TicketStatus.Open
                    && (newStatus == TicketStatus.Active
                        || newStatus == TicketStatus.AwaitingCustomerResponse
                        || newStatus == TicketStatus.Resolved);
            }

            return false;
        }
    }
}
