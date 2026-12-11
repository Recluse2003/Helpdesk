using FluentAssertions;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Agents.GetAgentDashboard;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Tests.Unit.Features.Agents.GetAgentDashboard
{
    public class GetAgentDashboardQueryHandlerTests
    {
        private readonly HelpdeskDbContext _context;
        private readonly GetAgentDashboardQueryHandler _handler;

        public GetAgentDashboardQueryHandlerTests()
        {
            var options = new DbContextOptionsBuilder<HelpdeskDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            _context = new HelpdeskDbContext(options);

            _handler = new GetAgentDashboardQueryHandler(_context);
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

        private async Task<Ticket> CreateTicketAsync(Guid? assignedAgentId = null, string ticketTitle = "Test ticket", TicketPriority priority = TicketPriority.Medium)
        {
            var ticketResult = Ticket.Create(
                ticketTitle,
                "Test ticket description",
                Guid.NewGuid(),
                priority);

            var ticket = ticketResult.Value;

            if (assignedAgentId.HasValue)
                ticket.Claim(assignedAgentId.Value);

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        [Fact]
        public async Task Handle_WhenAgentHasTickets_ReturnsCorrectAssignedTicketCount()
        {
            // Arrange
            var agent = await CreateUser();

            var assignedTicket = await CreateTicketAsync(agent.Id, "Assigned ticket");

            var resolvedTicket = await CreateTicketAsync(agent.Id, "Resolved ticket");

            resolvedTicket.ChangeStatus(TicketStatus.Resolved, agent.Id);

            var anotherAgentTicket = await CreateTicketAsync(Guid.NewGuid(), "Another agent ticket");

            await _context.SaveChangesAsync();

            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.AssignedTicketCount.Should().Be(1);
        }

        [Fact]
        public async Task Handle_WhenUnassignedTicketsExist_ReturnsCorrectUnassignedTicketCount()
        {
            // Arrange
            var agent = await CreateUser();

            var unassignedTicket = await CreateTicketAsync(ticketTitle: "Unassigned ticket");

            var assignedTicket = await CreateTicketAsync(agent.Id, "Assigned ticket");

            var resolvedTicket = await CreateTicketAsync(agent.Id, "Resolved ticket");
            resolvedTicket.ChangeStatus(TicketStatus.Resolved, agent.Id);

            await _context.SaveChangesAsync();

            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Value.UnassignedTicketCount.Should().Be(1);
        }

        [Fact]
        public async Task Handle_WhenAgentHasNoTickets_ReturnsEmptyDashboardCollections()
        {
            // Arrange
            var agent = await CreateUser();
            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Value.AssignedTicketCount.Should().Be(0);
            result.Value.UnassignedTicketCount.Should().Be(0);
            result.Value.AwaitingCustomerResponseCount.Should().Be(0);

            result.Value.TicketsNeedingAttention.Should().BeEmpty();
            result.Value.RecentActivities.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ReturnsOnlyActiveTicketsAssignedToAgent()
        {
            // Arrange
            var agent = await CreateUser();
            var customer = await CreateUser();

            var ownTicket = await CreateTicketAsync(agent.Id, "My ticket");

            var anotherAgentTicket = await CreateTicketAsync(Guid.NewGuid(), "Other agent ticket");

            var unassignedTicket = await CreateTicketAsync(ticketTitle: "Unassigned ticket");

            var resolvedTicket = await CreateTicketAsync(agent.Id, "Resolved ticket");
            resolvedTicket.ChangeStatus(TicketStatus.Resolved, agent.Id);

            await _context.SaveChangesAsync();

            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Value.TicketsNeedingAttention.Should().ContainSingle();

            result.Value.TicketsNeedingAttention.First().Id.Should().Be(ownTicket.Id);
        }

        [Fact]
        public async Task Handle_ReturnsTicketsOrderedByPriorityThenCreationDate()
        {
            // Arrange
            var agent = await CreateUser();

            var lowPriorityTicket = await CreateTicketAsync(agent.Id, "Low priority", TicketPriority.Low);

            var mediumPriorityTicket = await CreateTicketAsync(agent.Id, "Medium priority", TicketPriority.Medium);

            var highPriorityTicket = await CreateTicketAsync(agent.Id, "High priority", TicketPriority.High);

            await _context.SaveChangesAsync();

            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Value.TicketsNeedingAttention
                .Select(x => x.Id)
                .Should()
                .ContainInOrder(
                    highPriorityTicket.Id,
                    mediumPriorityTicket.Id,
                    lowPriorityTicket.Id);
        }

        [Fact]
        public async Task Handle_ReturnsOnlyFiveMostRecentActivities()
        {
            // Arrange
            var agent = await CreateUser();

            var ticket = await CreateTicketAsync(agent.Id, "Test ticket");

            await _context.SaveChangesAsync();

            // Add six activities belonging to the assigned ticket.
            var activitiesResults = Enumerable.Range(1, 6)
                .Select(_ => TicketActivity.Create(
                    ticket.Id,
                    TicketActivityType.StatusChanged,
                    agent.Id))
                .ToList();

            foreach (var activitiesResult in activitiesResults)
                _context.TicketActivities.Add(activitiesResult.Value);

            await _context.SaveChangesAsync();

            var query = new GetAgentDashboardQuery(agent.Id);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Value.RecentActivities.Should().HaveCount(5);

            result.Value.RecentActivities.Should().BeInDescendingOrder(x => x.CreatedAt);
        }
    }
}