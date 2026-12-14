using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Escalations.GetEscalations;
using Helpdesk.Api.Shared.Extensions;
using Helpdesk.Api.Shared.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Features.Agents.SearchAgents
{
    /// <summary>
    /// Defines the HTTP endpoint responsible for retrieving a personalised paged list of escalation requests, based on the 
    /// filters provided. 
    /// </summary>
    public class SearchAgentsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/agents", Handle)
                .WithTags("Agents")
                .WithName("SearchAgents")
                .Produces<SearchAgentsResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .RequireAuthorization(policy => policy.RequireRole(RoleNames.SupportAgent, RoleNames.Administrator));
        }

        private static async Task<IResult> Handle(
            [AsParameters] SearchAgentsRequest request,
            [FromServices] ISender mediator,
            CancellationToken cancellationToken)
        {
            var query = new SearchAgentsQuery(request.SearchTerm);

            var result = await mediator.Send(query, cancellationToken);

            return result.ToHttpResult();
        }
    }

    public record SearchAgentsRequest(string? SearchTerm = null);

    public record SearchAgentsResponse(AgentSearchResultDto[] Agents);

}
