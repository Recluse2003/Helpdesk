using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketRequestEscalationTests
    {
        private static Ticket CreateAssignedTicket(Guid? creatorId = null, Guid? agentId = null)
        {
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                creatorId ?? Guid.NewGuid());

            var ticket = ticketResult.Value;

            ticket.Claim(agentId ?? Guid.NewGuid());

            return ticket;
        }

        private static EscalationRequest CreateEscalationRequest(Ticket ticket, Guid requestedByUserId, Guid? proposedRecipientUserId = null)
        {
            var result = ticket!.RequestEscalation("Reason", requestedByUserId, proposedRecipientUserId);

            return result.Value;
        }

        [Fact]
        public void RequestEscalation_WhenValid_AddsEscalationRequest()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var ticket = CreateAssignedTicket(agentId: agentId);

            // Act
            var result = ticket.RequestEscalation(
                "Reason",
                agentId,
                null);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();

            ticket.EscalationRequests.Should().ContainSingle();
            ticket.Activities.Should().HaveCount(3);
        }

        [Fact]
        public void RequestEscalation_WhenTicketIsClosed_ReturnsConflictError()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var ticket = CreateAssignedTicket(agentId: agentId);

            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.RequestEscalation(
                "Reason",
                agentId,
                null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");

            ticket.EscalationRequests.Should().BeEmpty();
        }

        [Fact]
        public void RequestEscalation_WhenRequestedByUnassignedUser_ReturnsForbiddenError()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var unrelatedUserId = Guid.NewGuid();

            var ticket = CreateAssignedTicket(agentId: agentId);

            // Act
            var result = ticket.RequestEscalation(
                "Reason",
                unrelatedUserId,
                null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Forbidden);
            result.Error.Id.Should().Be("Ticket.NotAssignedToUser");
        }

        [Fact]
        public void RequestEscalation_WhenAnotherRequestIsWaiting_ReturnsConflictError()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var ticket = CreateAssignedTicket(agentId: agentId);

            var firstResult = ticket.RequestEscalation(
            "First request",
            agentId,
            null);

            firstResult.IsSuccess.Should().BeTrue();

            // Act
            var result = ticket.RequestEscalation(
                "Second request",
                agentId,
                null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.AlreadyEscalated");

            ticket.EscalationRequests.Should().ContainSingle();
        }
    }
}
