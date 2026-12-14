using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Agents.SearchAgents
{
    /// <summary>
    /// Handles incoming requests to retrieve agents whose display name or email address contains the specified search term. 
    /// </summary>
    public class SearchAgentsQueryHandler : IRequestHandler<SearchAgentsQuery, Result<AgentSearchResultDto[]>>
    {
        private readonly HelpdeskDbContext _context;

        public SearchAgentsQueryHandler(HelpdeskDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Processes a search supports agents request. 
        /// </summary>
        /// <param name="query">Contains the search term used to find support agents by display name or email address.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Result{T}"/> containing up to 10 matching agent summaries, ordered by display name.
        /// Returns an empty collection if the search term is empty or no matching agents are found.
        /// </returns>
        public async Task<Result<AgentSearchResultDto[]>> Handle(SearchAgentsQuery query, CancellationToken cancellationToken)
        {
            // Returns an empty collection if search term is null
            if (string.IsNullOrWhiteSpace(query.SearchTerm))
                return Array.Empty<AgentSearchResultDto>();

            // Trims the searchTerm
            string searchTerm = query.SearchTerm.Trim();

            var agents = await (
                from user in _context.Users
                join userRole in _context.UserRoles on user.Id equals userRole.UserId
                join role in _context.Roles on userRole.RoleId equals role.Id
                where role.Name == RoleNames.SupportAgent
                where user.DisplayName.Contains(searchTerm) || user.Email!.Contains(searchTerm)
                select new AgentSearchResultDto(
                    user.Id,
                    user.DisplayName,
                    user.Email!,
                    null
                ))
                .Take(10)
                .ToArrayAsync(cancellationToken);

            return agents;
        }
    }
}
