using Helpdesk.Api.Domain.Common;
using MediatR;

namespace Helpdesk.Api.Features.Agents.SearchAgents
{
    /// <summary>
    /// Represents a request to retrieve a collection of support agents who display name or email address partially 
    /// contains the supplied search term.
    /// </summary>
    /// <param name="SearchTerm">Optional search term used to filter support agents. If null, returns nothing.</param>
    public record SearchAgentsQuery(string? SearchTerm) : IRequest<Result<AgentSearchResultDto[]>>;
}
