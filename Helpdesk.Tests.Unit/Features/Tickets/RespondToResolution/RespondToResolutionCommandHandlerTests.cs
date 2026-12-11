using FluentAssertions;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.RespondToResolution;
using Helpdesk.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Helpdesk.Tests.Unit.Features.Tickets.RespondToResolution
{
    public class RespondToResolutionCommandHandlerTests
    {
        private readonly HelpdeskDbContext _context;
        private readonly RespondToResolutionCommandHandler _handler;

        public RespondToResolutionCommandHandlerTests()
        {
            var options = new DbContextOptionsBuilder<HelpdeskDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new HelpdeskDbContext(options);
            _handler = new RespondToResolutionCommandHandler(_context);
        }

        private async Task<Ticket> CreateResolvedTicketAsync(Guid customerId, Guid agentId)
        {
            var ticketResult = Ticket.Create(
                "Test ticket",
                "Test description",
                customerId);

            var ticket = ticketResult.Value;

            ticket.Claim(agentId);
            ticket.ChangeStatus(TicketStatus.Resolved, agentId);

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ticket;
        }

        [Fact]
        public async Task Handle_WhenTicketDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var command = new RespondToResolutionCommand(
                Guid.NewGuid(),
                Guid.NewGuid(),
                true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.NotFound");
        }

        [Fact]
        public async Task Handle_WhenCustomerAcceptsResolution_ClosesTicketAndSavesChanges()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var agentId = Guid.NewGuid();

            var ticket = await CreateResolvedTicketAsync(customerId, agentId);

            var command = new RespondToResolutionCommand(
                customerId,
                ticket.Id,
                true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var savedTicket = await _context.Tickets
                .AsNoTracking()
                .FirstAsync(t => t.Id == ticket.Id);

            savedTicket.Status.Should().Be(TicketStatus.Closed);
        }

        [Fact]
        public async Task Handle_WhenCustomerRejectsResolution_ReopensTicketAndSavesChanges()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var agentId = Guid.NewGuid();

            var ticket = await CreateResolvedTicketAsync(customerId, agentId);

            var command = new RespondToResolutionCommand(
                customerId, 
                ticket.Id,
                false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var savedTicket = await _context.Tickets
                .AsNoTracking()
                .FirstAsync(t => t.Id == ticket.Id);

            savedTicket.Status.Should().Be(TicketStatus.Active);
        }

        [Fact]
        public async Task Handle_WhenUserIsNotTicketAuthor_ReturnsForbidden()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var agentId = Guid.NewGuid();
            var anotherUserId = Guid.NewGuid();

            var ticket = await CreateResolvedTicketAsync(customerId, agentId);

            var command = new RespondToResolutionCommand(
                anotherUserId,
                ticket.Id,
                true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.NotAuthor");
        }

        [Fact]
        public async Task Handle_WhenTicketIsNotResolved_ReturnsValidationError()
        {
            // Arrange
            var customerId = Guid.NewGuid();

            var ticketResult = Ticket.Create(
                "Test ticket",
                "Test description",
                customerId);

            ticketResult.IsSuccess.Should().BeTrue();

            var ticket = ticketResult.Value;

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var command = new RespondToResolutionCommand(
                customerId,
                ticket.Id,
                true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Id.Should().Be("Ticket.NotResolved");
        }
    }
}
