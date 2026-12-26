using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Features.Tickets.AddTicketMessage
{
    /// <summary>
    /// Handles commands for adding messages or internal notes to a ticket.
    /// </summary>
    /// <remarks>
    /// Retrieves the specified ticket and delegates the creation of a public message or internal note to the 
    /// <see cref="Ticket"/> entity. Persists the changes to the database.
    /// </remarks>
    public class AddTicketMessageCommandHandler : IRequestHandler<AddTicketMessageCommand, Result>
    {
        private readonly HelpdeskDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPublishEndpoint _publishEndpoint;

        public AddTicketMessageCommandHandler(
            HelpdeskDbContext context, 
            UserManager<ApplicationUser> userManager, 
            IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _userManager = userManager;
            _publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Processes incoming add ticket message commands. 
        /// </summary>
        /// <param name="command">Contains the ticket ID, message content, author ID and visibility setting.</param>
        /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
        /// <returns>
        /// A <see cref="Result"/> if the message is added, otherwise returns a <see cref="Result"/> containing an 
        /// <see cref="Error"/> explaining why the command failed. 
        /// </returns>
        public async Task<Result> Handle(AddTicketMessageCommand command, CancellationToken cancellationToken)
        {
            // Retrieves the ticket the message is being added to, and verifies it exists. 
            Ticket? ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == command.TicketId, cancellationToken);

            if (ticket is null)
                return Error.NotFound("Ticket.NotFound", "Specified ticket not found.");

            ApplicationUser? user = await _userManager.FindByIdAsync(command.UserId.ToString());

            if (user is null)
                return Error.NotFound("User.NotFound", "User not found.");

            Result<TicketMessage> messageResult;

            if (command.IsPublic)
            {
                messageResult = ticket.AddPublicMessage(command.Content, command.UserId);
            }
            else
            {
                bool isSupportAgent = await _userManager.IsInRoleAsync(user, RoleNames.SupportAgent);

                bool isAdministrator = await _userManager.IsInRoleAsync(user, RoleNames.Administrator);

                if (!isSupportAgent && !isAdministrator)
                    return Error.Forbidden("Ticket.InternalNoteForbidden", "Only support agents and administrators can add internal notes.");

                messageResult = ticket.AddInternalNote(
                    command.Content,
                    command.UserId,
                    isAdministrator);
            }

            if (!messageResult.IsSuccess)
                return messageResult.Error!;

            TicketMessage message = messageResult.Value;

            await _publishEndpoint.Publish(
                new TicketMessageCreated(
                    Guid.NewGuid(),
                    message.Id, 
                    message.TicketId,
                    message.AuthorUserId, 
                    user.DisplayName,
                    null, 
                    message.Content, 
                    message.IsPublic,
                    message.CreatedAt
                ), 
                cancellationToken
            );

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
