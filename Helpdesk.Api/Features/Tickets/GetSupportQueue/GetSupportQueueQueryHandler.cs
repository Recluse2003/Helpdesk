using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Tickets.GetSupportQueue
{
    /// <summary>
    /// Handles incoming queries for retrieving a paginated list of tickets in the support queue.
    /// </summary>
    /// <remarks>
    /// Applies the requested status, priority, customer and assignee filters. 
    /// </remarks>
    public class GetSupportQueueQueryHandler : IRequestHandler<GetSupportQueueQuery, Result<PagedList<QueueTicketDto>>>
    {
        private readonly HelpdeskDbContext _context;

        public GetSupportQueueQueryHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a filtered and paginated list of ticket summaries for the support queue.
        /// </summary>
        /// <param name="query">The filtering and pagination criteria.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous database operations.</param>
        /// <returns>
        /// A <see cref="Result"/> containing a <see cref="PagedList{QueueTicketDto}"/> containing a collection of
        /// <see cref="QueueTicketDto"/>.
        /// </returns>
        public async Task<Result<PagedList<QueueTicketDto>>> Handle(GetSupportQueueQuery query, CancellationToken cancellationToken)
        {
            // Guard to prevent page number from being lower than 1.
            int pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;

            // Guard to prevent requests for less than 1 or more than 100 summaries. 
            int pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

            var baseQuery = _context.Tickets
                .AsNoTracking()
                .AsQueryable();

            // If a search term is provided, searches for tickets which has a title
            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var searchTerm = query.SearchTerm.Trim();
                var isGuid = Guid.TryParse(searchTerm, out var searchId);

                baseQuery = baseQuery.Where(t =>
                    t.Title.Contains(searchTerm) ||

                    (isGuid &&
                        (t.Id == searchId ||
                         t.CreatedById == searchId ||
                         t.AssignedToId == searchId)) ||

                    _context.Users.Any(u =>
                        u.Id == t.CreatedById &&
                        u.DisplayName.Contains(searchTerm)) ||

                    _context.Users.Any(u =>
                        u.Id == t.AssignedToId &&
                        u.DisplayName.Contains(searchTerm))
                );
            }

            // Searches for tickets with specified status. 
            if (query.Status.HasValue)
                baseQuery = baseQuery.Where(t => t.Status == query.Status.Value);

            // Searches for tickets with specified priority. 
            if (query.Priority.HasValue)
                baseQuery = baseQuery.Where(t => t.Priority == query.Priority.Value);

            // Searches for tickets with an assigned agent with the specified ID. 
            if (query.AssigneeId.HasValue)
                baseQuery = baseQuery.Where(t => t.AssignedToId == query.AssigneeId.Value);

            // Searches for tickets that are unassigned. 
            if (query.UnassignedOnly)
                baseQuery = baseQuery.Where(t => t.AssignedToId == null);

            int total = await baseQuery.CountAsync(cancellationToken);

            var orderedQuery = query.SortBy switch
            {
                TicketSortBy.CreatedAt => query.SortDescending
                    ? baseQuery.OrderByDescending(t => t.CreatedAt)
                    : baseQuery.OrderBy(t => t.CreatedAt),

                TicketSortBy.UpdatedAt => query.SortDescending
                    ? baseQuery.OrderByDescending(t => t.UpdatedAt)
                    : baseQuery.OrderBy(t => t.UpdatedAt),

                TicketSortBy.Priority => query.SortDescending
                    ? baseQuery.OrderByDescending(t => t.Priority)
                    : baseQuery.OrderBy(t => t.Priority),

                TicketSortBy.Status => query.SortDescending
                    ? baseQuery.OrderByDescending(t => t.Status)
                    : baseQuery.OrderBy(t => t.Status),

                TicketSortBy.Title => query.SortDescending
                    ? baseQuery.OrderByDescending(t => t.Title)
                    : baseQuery.OrderBy(t => t.Title),

                _ => baseQuery.OrderByDescending(t => t.UpdatedAt)
            };

            var tickets = await orderedQuery
                .ThenBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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
                    (x, assignee) => new QueueTicketDto(
                        x.ticket.Id,
                        x.ticket.Title,
                        x.ticket.Status,
                        x.ticket.Priority,
                        x.ticket.CreatedAt,
                        x.ticket.UpdatedAt,
                        x.ticket.CreatedById,
                        x.customer.DisplayName,
                        null,
                        x.ticket.AssignedToId,
                        assignee == null ? null : assignee.DisplayName,
                        null
                    )
                )
                .ToListAsync(cancellationToken);

            PagedList<QueueTicketDto> result = new(tickets, pageNumber, pageSize, total);

            return result;
        }
    }
}
