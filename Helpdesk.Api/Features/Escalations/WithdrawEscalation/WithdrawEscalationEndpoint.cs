using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Shared.Extensions;
using Helpdesk.Api.Shared.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Helpdesk.Api.Features.Escalations.WithdrawEscalation
{
    /// <summary>
    /// Defines the HTTP endpoint responsible for withdrawing an existing escalation request.
    /// </summary>
    public class WithdrawEscalationEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/escalations/{escalationRequestId:guid}/withdraw", Handle)
                .WithTags("Escalations")
                .WithName("WithdrawEscalation")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .RequireAuthorization(policy =>
                    policy.RequireRole(RoleNames.SupportAgent));
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal user, 
            Guid escalationRequestId,
            [FromServices] ISender sender, 
            CancellationToken cancellationToken)
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Results.Unauthorized();

            var command = new WithdrawEscalationCommand(userId, escalationRequestId);

            var result = await sender.Send(command, cancellationToken);

            return result.ToNoContentResult();
        }
    }
}
