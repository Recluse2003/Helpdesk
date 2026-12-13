using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Shared.Extensions;
using Helpdesk.Api.Shared.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Helpdesk.Api.Features.Tickets.RespondToResolution
{
    /// <summary>
    /// Defines the HTTP endpoint responsible for responding to a ticket's resolution. 
    /// </summary>
    public class RespondToResolutionEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/tickets/{ticketId:guid}/resolution-response", Handle)
                .WithTags("Tickets")
                .WithName("ResolutionResponse")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .RequireAuthorization(policy =>
                    policy.RequireRole(RoleNames.Customer));
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal user,
            Guid ticketId,
            [FromBody] ResolutionResponseRequest request,
            [FromServices] ISender sender,
            CancellationToken cancellationToken)
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Results.Unauthorized();

            var command = new RespondToResolutionCommand(userId, ticketId, request.IsResolved);

            var result = await sender.Send(command, cancellationToken);

            return result.ToNoContentResult();
        }

        
    }

    public record ResolutionResponseRequest(bool IsResolved);
}
