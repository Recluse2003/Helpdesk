using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Escalations.RequestEscalation
{
    /// <summary>
    /// Handles incoming commands to create a new <see cref="EscalationRequest"/>.
    /// </summary>
    public class RequestEscalationCommandHandler : IRequestHandler<RequestEscalationCommand, Result<Guid>>
    {
        private readonly HelpdeskDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RequestEscalationCommandHandler(HelpdeskDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Processes an escalation creation request
        /// </summary>
        /// <param name="command">Contains the ID of the requesting user, the reason for the escalation, ID of the ticket
        /// being escalated, and optionally the ID of a possible replacement support agent.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>
        /// A <see cref="Result"/> containing the newly created <see cref="EscalationRequest"/> unique identifier, 
        /// otherwise returns a <see cref="Result"/> containing an <see cref="Error"/> explaining why the command failed. 
        /// </returns>
        public async Task<Result<Guid>> Handle(RequestEscalationCommand command, CancellationToken cancellationToken)
        {
            // Verifiies the requester exists and is a support agent. 
            ApplicationUser? user = await _userManager.FindByIdAsync(command.UserId.ToString());

            if (user == null)
                return Error.NotFound("User.NotFound", "User not found.");

            if (!await _userManager.IsInRoleAsync(user, RoleNames.SupportAgent))
                return Error.Forbidden("Ticket.EscalationRequestForbidden", "You are not authorised to request ticket escalation.");

            // If provided, verifies the proposed new support agent isn't the requester, that they exist, and that they are 
            // a support agent. 
            ApplicationUser? proposedRecipient = null;

            if (command.ProposedRecipientUserId.HasValue)
            {
                proposedRecipient = await _userManager.FindByIdAsync(command.ProposedRecipientUserId.Value.ToString());

                if (proposedRecipient == null)
                    return Error.NotFound("Escalation.ProposedRecipientNotFound", "The proposed recipient was not found.");

                if (!await _userManager.IsInRoleAsync(proposedRecipient, RoleNames.SupportAgent))
                    return Error.Validation("Escalation.InvalidProposedRecipient", "The proposed recipient must be a support agent.");
            }

            // Verifies the ticket being escalated exists
            Ticket? ticket = await _context.Tickets
                .Include(t => t.EscalationRequests)
                .FirstOrDefaultAsync(t => t.Id == command.TicketId, cancellationToken);

            if (ticket == null)
                return Error.NotFound("Ticket.NotFound", "Ticket not found.");

            // Creates the escalation request, and persists it. 
            Result<EscalationRequest> escalationResult = ticket.RequestEscalation(
                command.Reason,
                command.UserId,
                command.ProposedRecipientUserId);

            if (!escalationResult.IsSuccess)
                return escalationResult.Error!;

            // Persist and return the new escalation request's ID
            await _context.SaveChangesAsync(cancellationToken);

            return escalationResult.Value.Id;
        }
    }
}
