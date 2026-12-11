using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.ChangeTicketPriority;
using Helpdesk.Api.Features.Tickets.ChangeTicketStatus;
using Helpdesk.Api.Infrastructure.Persistence;
using Helpdesk.Api.Infrastructure.Persistence.Models;
using Helpdesk.Tests.Unit.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Helpdesk.Tests.Unit.Features.Tickets.ChangeTicketStatus
{
    public class ChangeTicketStatusCommandHandlerTests
    {
        private readonly HelpdeskDbContext _context;
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly ChangeTicketStatusCommandHandler _handler;

        public ChangeTicketStatusCommandHandlerTests()
        {
            var options = new DbContextOptionsBuilder<HelpdeskDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new HelpdeskDbContext(options);
            _userManagerMock = IdentityMockFactory.CreateUserManager();

            _handler = new ChangeTicketStatusCommandHandler(
                _context,
                _userManagerMock.Object);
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

        private void SetupUser(ApplicationUser user, bool isAdministrator = false)
        {
            _userManagerMock
                .Setup(x => x.FindByIdAsync(user.Id.ToString()))
                .ReturnsAsync(user);

            _userManagerMock
                .Setup(x => x.IsInRoleAsync(user, RoleNames.Administrator))
                .ReturnsAsync(isAdministrator);
        }

        private async Task<Ticket> CreateTicketAsync(
            Guid creatorId,
            Guid? assignedAgentId = null)
        {
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description.",
                creatorId);

            ticketResult.IsSuccess.Should().BeTrue();

            var ticket = ticketResult.Value;

            if (assignedAgentId.HasValue)
            {
                var claimResult = ticket.Claim(assignedAgentId.Value);
                claimResult.IsSuccess.Should().BeTrue();
            }

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        private async Task CloseTicketAsync(Ticket ticket, Guid userId)
        {
            var result = ticket.ChangeStatus(TicketStatus.Closed, userId);
            result.IsSuccess.Should().BeTrue();

            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var command = new ChangeTicketStatusCommand(
                Guid.NewGuid(),
                Guid.NewGuid(),
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("User.NotFound");
        }

        [Fact]
        public async Task Handle_WhenTicketDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var user = await CreateUser();
            SetupUser(user);

            var command = new ChangeTicketStatusCommand(
                user.Id,
                Guid.NewGuid(),
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.NotFound");
        }

        [Fact]
        public async Task Handle_WhenUserIsNotAuthorAssignedAgentOrAdministrator_ReturnsForbidden()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var unrelatedUser = await CreateUser("Unrelated User");

            SetupUser(unrelatedUser);

            var ticket = await CreateTicketAsync(customer.Id);

            var command = new ChangeTicketStatusCommand(
                unrelatedUser.Id,
                ticket.Id,
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.StatusChangeForbidden");

            ticket.Status.Should().Be(TicketStatus.Open);
        }

        [Fact]
        public async Task Handle_WhenAuthorClosesOwnTicket_ReturnsSuccess()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            SetupUser(customer);

            var ticket = await CreateTicketAsync(customer.Id);

            var command = new ChangeTicketStatusCommand(
                customer.Id,
                ticket.Id,
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(TicketStatus.Closed);

            ticket.Activities.Should().ContainSingle(x =>
                x.ActivityType == TicketActivityType.StatusChanged &&
                x.ActorUserId == customer.Id);
        }

        [Fact]
        public async Task Handle_WhenAuthorAttemptsToChangeStatusToActive_ReturnsValidationError()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            SetupUser(customer);

            var ticket = await CreateTicketAsync(customer.Id);

            var command = new ChangeTicketStatusCommand(
                customer.Id,
                ticket.Id,
                TicketStatus.Active);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.InvalidStatusTransition");

            ticket.Status.Should().Be(TicketStatus.Open);
        }

        [Theory]
        [InlineData(TicketStatus.AwaitingCustomerResponse)]
        [InlineData(TicketStatus.Resolved)]
        public async Task Handle_WhenAssignedAgentChangesStatusToPermittedStatus_ReturnsSuccess(TicketStatus newStatus)
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var agent = await CreateUser("Support Agent");

            SetupUser(agent);

            var ticket = await CreateTicketAsync(customer.Id, agent.Id);

            var command = new ChangeTicketStatusCommand(
                agent.Id,
                ticket.Id,
                newStatus);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(newStatus);

            ticket.Activities.Should().ContainSingle(x =>
                x.ActivityType == TicketActivityType.StatusChanged &&
                x.ActorUserId == agent.Id);
        }

        [Fact]
        public async Task Handle_WhenAssignedAgentAttemptsToCloseTicket_ReturnsValidationError()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var agent = await CreateUser("Support Agent");

            SetupUser(agent);

            var ticket = await CreateTicketAsync(customer.Id, agent.Id);

            var command = new ChangeTicketStatusCommand(
                agent.Id,
                ticket.Id,
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.InvalidStatusTransition");

            ticket.Status.Should().Be(TicketStatus.Active);
        }

        [Fact]
        public async Task Handle_WhenAssignedAgentAttemptsToReopenClosedTicket_ReturnsValidationError()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var agent = await CreateUser("Support Agent");

            SetupUser(agent);

            var ticket = await CreateTicketAsync(customer.Id, agent.Id);
            await CloseTicketAsync(ticket, agent.Id);

            var command = new ChangeTicketStatusCommand(
                agent.Id,
                ticket.Id,
                TicketStatus.Active);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.InvalidStatusTransition");

            ticket.Status.Should().Be(TicketStatus.Closed);
        }

        [Fact]
        public async Task Handle_WhenAdministratorClosesTicket_ReturnsSuccess()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var administrator = await CreateUser("Administrator");

            SetupUser(administrator, true);

            var ticket = await CreateTicketAsync(customer.Id);

            var command = new ChangeTicketStatusCommand(
                administrator.Id,
                ticket.Id,
                TicketStatus.Closed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(TicketStatus.Closed);
        }

        [Fact]
        public async Task Handle_WhenAdministratorReopensClosedTicket_ReturnsSuccess()
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var administrator = await CreateUser("Administrator");

            SetupUser(administrator, true);

            var ticket = await CreateTicketAsync(customer.Id);
            await CloseTicketAsync(ticket, customer.Id);

            var command = new ChangeTicketStatusCommand(
                administrator.Id,
                ticket.Id,
                TicketStatus.Active);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(TicketStatus.Active);

            ticket.Activities.Should().ContainSingle(x =>
                x.ActivityType == TicketActivityType.Reopened &&
                x.ActorUserId == administrator.Id);
        }

        [Theory]
        [InlineData(TicketStatus.AwaitingCustomerResponse)]
        [InlineData(TicketStatus.Resolved)]
        public async Task Handle_WhenAdministratorAttemptsUnsupportedStatus_ReturnsValidationError(TicketStatus newStatus)
        {
            // Arrange
            var customer = await CreateUser("Customer");
            var administrator = await CreateUser("Administrator");

            SetupUser(administrator, true);

            var ticket = await CreateTicketAsync(customer.Id);

            var command = new ChangeTicketStatusCommand(
                administrator.Id,
                ticket.Id,
                newStatus);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.InvalidStatusTransition");

            ticket.Status.Should().Be(TicketStatus.Open);
        }
    }
}
