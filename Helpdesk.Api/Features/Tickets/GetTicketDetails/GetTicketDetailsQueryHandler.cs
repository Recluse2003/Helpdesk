using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Tickets.GetTicketDetails
{
    /// <summary>
    /// Handles incoming queries for retrieving the details and timeline of a ticket.
    /// </summary>
    /// <remarks>
    /// Verifies that the requesting user exists and has an authorised role. Customers can only view tickets they created 
    /// and their public messages and activities. Support agents and administrators can view ticket details, including 
    /// internal messages and activities. Combines messages and activities into a chronological timeline before returning 
    /// the ticket details.
    /// </remarks>
    public class GetTicketDetailsQueryHandler : IRequestHandler<GetTicketDetailsQuery, Result<TicketDetailsDto>>
    {
        private readonly HelpdeskDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GetTicketDetailsQueryHandler(HelpdeskDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Retrieves ticket details and its chronological timeline for an authorised user.
        /// </summary>
        /// <param name="request">The query containing the ticket and requesting user identifiers.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous database operations.</param>
        /// <returns>
        /// A <see cref="Result"/> containg the ticket details, which contains a collectiong containg a timeline if successful,
        /// otherwise, returns a <see cref="Result"/> containing an <see cref="Error"/> explaining why the request failed. 
        /// </returns>
        public async Task<Result<TicketDetailsDto>> Handle(GetTicketDetailsQuery request, CancellationToken cancellationToken)
        {
            // Retrieves the requesting user, and verifies their permissions. 
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());

            if (user == null)
                return Error.NotFound("User.NotFound", "User not found.");

            // Determines the user's permissions.
            bool isCustomer = await _userManager.IsInRoleAsync(user, RoleNames.Customer);

            bool isSupportAgent = await _userManager.IsInRoleAsync(user, RoleNames.SupportAgent);

            bool isAdministrator = await _userManager.IsInRoleAsync(user, RoleNames.Administrator);

            if (!isCustomer && !isSupportAgent && !isAdministrator)
                return Error.Unauthorized("User.Unauthorised", "You are not authorised to view tickets.");

            bool canViewInternalContent = isSupportAgent || isAdministrator;

            // Retrieve the ticket, applying ownership restrictions.
            var ticketQuery = _context.Tickets
                .AsNoTracking()
                .Where(t => t.Id == request.TicketId);

            if (!canViewInternalContent)
            {
                ticketQuery = ticketQuery.Where(t => t.CreatedById == request.UserId);
            }

            var ticket = await ticketQuery
                .Join(
                    _context.Users,
                    ticket => ticket.CreatedById,
                    user => user.Id,
                    (ticket, customer) => new { ticket, customer }
                )
                .GroupJoin(
                    _context.Users,
                    x => x.ticket.AssignedToId,
                    user => (Guid?)user.Id,
                    (x, users) => new { x.ticket, x.customer, users }
                )
                .SelectMany(
                    x => x.users.DefaultIfEmpty(),
                    (x, assignee) => new 
                    {
                        x.ticket.Id,
                        x.ticket.Title,
                        x.ticket.Description,
                        x.ticket.Status,
                        x.ticket.Priority,
                        x.ticket.CreatedAt,
                        x.ticket.UpdatedAt,

                        CreatedById = x.ticket.CreatedById,
                        CreatedByDisplayName = x.customer.DisplayName,
                        CreatedByImageUrl = (string?)null,

                        AssignedAgentId = x.ticket.AssignedToId,
                        AssignedAgentDisplayName = assignee != null
                            ? assignee.DisplayName
                            : null,
                        AssignedAgentImageUrl = (string?)null,

                        ActiveEscalationId = x.ticket.EscalationRequests
                            .Where(e => e.Status == EscalationRequestStatus.Waiting)
                            .Select(e => (Guid?)e.Id)
                            .FirstOrDefault()
                    }
                )
                .FirstOrDefaultAsync(cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            // Retrieve the ticket's messages.
            var messagesQuery = _context.TicketMessages
                .AsNoTracking()
                .Where(m => m.TicketId == request.TicketId);

            if (!canViewInternalContent)
                messagesQuery = messagesQuery.Where(m => m.IsPublic);

            var messages = await messagesQuery
                .Join(
                    _context.Users,
                    message => message.AuthorUserId,
                    author => author.Id,
                    (message, author) => new TicketTimelineItemDto(
                        message.Id,
                        TicketTimelineItemType.Message,
                        message.IsPublic,
                        author.Id,
                        author.DisplayName,
                        null,
                        null,
                        message.CreatedAt,
                        message.Content,
                        null, 
                        null
                    ))
                .ToListAsync(cancellationToken);

            // Retrieve the ticket's activities.
            var activitiesQuery = _context.TicketActivities
                .AsNoTracking()
                .Where(a => a.TicketId == request.TicketId);

            if (!canViewInternalContent)
                activitiesQuery = activitiesQuery.Where(a => a.IsPublic);

            var activities = await activitiesQuery
                .ToListAsync(cancellationToken);

            // Retrieve the names of activity actors and targets.
            var activityUserIds = activities
                .SelectMany(a => new[] { a.ActorUserId, a.TargetUserId })
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            var activityUsers = await _context.Users
                .AsNoTracking()
                .Where(u => activityUserIds.Contains(u.Id))
                .ToDictionaryAsync(
                    u => u.Id,
                    u => u.DisplayName,
                    cancellationToken);


            // Convert activities into timeline items.
            var activityItems = activities.Select(a =>
            {
                string actorName = "System";
                string? targetName = null;

                if (a.ActorUserId.HasValue &&
                    activityUsers.TryGetValue(a.ActorUserId.Value, out var actor))
                {
                    actorName = actor;
                }

                if (a.TargetUserId.HasValue &&
                    activityUsers.TryGetValue(a.TargetUserId.Value, out var target))
                {
                    targetName = target;
                }

                return new TicketTimelineItemDto(
                    a.Id,
                    TicketTimelineItemType.Activity,
                    a.IsPublic,
                    a.ActorUserId,
                    actorName,
                    null,
                    targetName,
                    a.CreatedAt,
                    null,
                    a.ActivityType,
                    a.Details
                );
            }).ToList();

            // Convert messages into timeline items, and add it to the existing timeline, then sort. 
            var timeline = messages
                .Concat(activityItems)
                .OrderByDescending(item => item.CreatedAt)
                .ThenBy(item => item.Id)
                .ToList();

            // Return the ticket details.
            var ticketDetails = new TicketDetailsDto(
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.Priority,
                ticket.CreatedAt,
                ticket.UpdatedAt,

                ticket.CreatedById,
                ticket.CreatedByDisplayName,
                ticket.CreatedByImageUrl,

                ticket.AssignedAgentId,
                ticket.AssignedAgentDisplayName,
                ticket.AssignedAgentImageUrl,

                ticket.ActiveEscalationId,

                timeline
            );

            return ticketDetails;
        }
    }
}
