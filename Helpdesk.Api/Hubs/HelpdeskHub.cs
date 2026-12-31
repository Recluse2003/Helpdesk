using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Helpdesk.Api.Hubs
{
    /// <summary>
    /// Provides real-time communication for the website using SignalR. 
    /// </summary>
    [Authorize]
    public class HelpdeskHub : Hub
    {
        private readonly HelpdeskDbContext _context;

        public HelpdeskHub(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds the current connection to a specified ticket's SignalR groups.
        /// </summary>
        /// <param name="ticketId">The unique identifier of the ticket to join.</param>
        /// <exception cref="HubException">
        /// Thrown when the user's identity is invalid, the ticket does not exist, or the user is not authorised to view 
        /// the ticket.
        /// </exception>
        public async Task JoinTicketGroup(Guid ticketId)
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
        /// Removes the current connection from a specified ticket's SignalR groups.
        /// </summary>
        /// <param name="ticketId">The unique identifier of the ticket to leave.</param>
        public async Task LeaveTicketGroup(Guid ticketId)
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
