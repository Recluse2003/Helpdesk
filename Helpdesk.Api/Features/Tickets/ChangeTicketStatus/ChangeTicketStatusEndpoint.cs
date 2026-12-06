using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.ChangeTicketPriority;
using Helpdesk.Api.Shared.Extensions;
using Helpdesk.Api.Shared.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Helpdesk.Api.Features.Tickets.ChangeTicketStatus
{
    /// <summary>
    /// Defines the HTTP endpoint responsible for changing the status of a support ticket. 
    /// </summary>
    public class ChangeTicketStatusEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPatch("/api/tickets/{ticketId:guid}/status", Handle)
                .WithTags("Tickets")
                .WithName("ChangeTicketStatus")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .RequireAuthorization();
        }

        private static async Task<IResult> Handle(
            ClaimsPrincipal user,
            Guid ticketId,
            [FromBody] ChangeTicketStatusRequest request,
            [FromServices] ISender sender,
            CancellationToken cancellationToken)
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Results.Unauthorized();

            var command = new ChangeTicketStatusCommand(userId, ticketId, request.Status);

            var result = await sender.Send(command, cancellationToken);

            return result.ToNoContentResult();
        }
    }

    public record ChangeTicketStatusRequest(TicketStatus Status);
}
