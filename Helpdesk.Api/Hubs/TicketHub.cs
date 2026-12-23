using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Helpdesk.Api.Hubs
{
    /// <summary>
    /// Provides real-time communication for ticket conversations using SignalR. 
    /// Allows authorised users to join and leave ticket-specific groups.
    /// </summary>
    /// <remarks>
    /// Customers can access their own tickets, while support agents and adminstrators can access any ticket.
    /// Support agents and administrators are also added to the internal ticket group to receive internal ticket updates.
    /// </remarks>
    [Authorize]
    public class TicketHub : Hub
    {
        private readonly HelpdeskDbContext _context;

        public TicketHub(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds the current connection to the specified ticket's SignalR groups.
        /// </summary>
        /// <param name="ticketId">The unique identifier of the ticket to join.</param>
        /// <exception cref="HubException">
        /// Thrown when the user's identity is invalid, the ticket does not exist, or the user is not authorised to view 
        /// the ticket.
        /// </exception>
        public async Task JoinTicketRoom(Guid ticketId)
        {
            string? userIdClaim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out Guid userId))
                throw new HubException("Invalid user identity.");

            Ticket? ticket = await _context.Tickets.FindAsync(ticketId);

            if (ticket == null)
                throw new HubException("Ticket not found.");

            if (ticket.CreatedById != userId && !Context.User!.IsInRole(RoleNames.SupportAgent) && !Context.User!.IsInRole(RoleNames.Administrator))
                throw new HubException("Cannot view ticket");

            await Groups.AddToGroupAsync(Context.ConnectionId, GetTicketGroup(ticketId));

            if (Context.User!.IsInRole(RoleNames.SupportAgent) || Context.User!.IsInRole(RoleNames.Administrator))
                await Groups.AddToGroupAsync(Context.ConnectionId, GetInternalTicketGroup(ticketId));
        }

        /// <summary>
        /// Removes the current connection from the specified ticket's SignalR groups.
        /// </summary>
        /// <param name="ticketId">The unique identifier of the ticket to leave.</param>
        public async Task LeaveTicketRoom(Guid ticketId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetTicketGroup(ticketId));

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetInternalTicketGroup(ticketId));
        }

        private static string GetTicketGroup(Guid ticketId)
            => $"ticket-{ticketId}";

        private static string GetInternalTicketGroup(Guid ticketId)
            => $"ticket-{ticketId}-internal";
    }
}
