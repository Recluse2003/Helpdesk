using FluentAssertions;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Escalations.WithdrawEscalation;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Tests.Unit.Features.Escalations.WithdrawEscalation
{
    public class WithdrawEscalationCommandHandlerTests : IDisposable
    {
        private readonly HelpdeskDbContext _context;
        private readonly WithdrawEscalationCommandHandler _handler;

        public WithdrawEscalationCommandHandlerTests()
        {
            var options = new DbContextOptionsBuilder<HelpdeskDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new HelpdeskDbContext(options);

            _handler = new WithdrawEscalationCommandHandler(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private async Task<ApplicationUser> CreateUser(string displayName = "Test User")
        {
            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = $"user-{Guid.NewGuid()}@example.com",
                Email = $"user-{Guid.NewGuid()}@example.com",
                DisplayName = displayName
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return newUser;
        }

        private async Task<Ticket> CreateAssignedTicket(Guid agentId)
        {
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description.",
                Guid.NewGuid());

            var ticket = ticketResult.Value;

            ticket.Claim(agentId);

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        private async Task<EscalationRequest> CreateActiveEscalationRequest(
            Guid ticketId,
            Guid requestedByUserId,
            Guid? proposedRecipientUserId = null)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);

            var result = ticket!.RequestEscalation("Reason", requestedByUserId, proposedRecipientUserId);

            await _context.SaveChangesAsync();

            return result.Value;
        }

        [Fact]
        public async Task Handle_EscalationRequestDoesNotExist_ReturnsNotFound() 
        { 
            // Arrange
            var command = new WithdrawEscalationCommand(Guid.NewGuid(), Guid.NewGuid());

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Escalation.NotFound");
        }

        [Fact]
        public async Task Handle_WhenUserIsNotAuthor_ReturnsForbidden()
        {
            // Arrange
            var agent = await CreateUser();
            var ticket = await CreateAssignedTicket(agent.Id);
            var request = await CreateActiveEscalationRequest(ticket.Id, agent.Id);

            var command = new WithdrawEscalationCommand(Guid.NewGuid(), request.Id);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Escalation.NotEscalationRequester");
        }

        [Fact]
        public async Task Handle_WhenRequestAlreadyResponded_ReturnsConflict()
        {
            // Arrange
            var agent = await CreateUser();
            var ticket = await CreateAssignedTicket(agent.Id);
            var request = await CreateActiveEscalationRequest(ticket.Id, agent.Id);

            var command = new WithdrawEscalationCommand(agent.Id, request.Id);

            await _handler.Handle(command, CancellationToken.None);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
        }

        [Fact]
        public async Task Handle_WhenCommandIsValid_ReturnsSuccess()
        {
            // Arrange
            var agent = await CreateUser();
            var ticket = await CreateAssignedTicket(agent.Id);
            var escalationRequest = await CreateActiveEscalationRequest(ticket.Id, agent.Id);

            var command = new WithdrawEscalationCommand(agent.Id, escalationRequest.Id);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var updatedEscalationRequest = await _context.EscalationRequests.FindAsync(escalationRequest.Id);

            updatedEscalationRequest.Should().NotBeNull();

            updatedEscalationRequest.Status.Should().Be(EscalationRequestStatus.Withdrawn);
            updatedEscalationRequest.CompletedAt.Should().NotBeNull();

            var savedActivities = await _context.TicketActivities
                .Where(a => a.TicketId == ticket.Id)
                .ToListAsync();

            savedActivities.Should().ContainSingle(a =>
                a.ActivityType == TicketActivityType.EscalationWithdrawn);
        }
    }
}
