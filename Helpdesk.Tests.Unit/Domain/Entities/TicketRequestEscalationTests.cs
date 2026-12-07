using FluentAssertions;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketRequestEscalationTests
    {
        private static Ticket CreateAssignedTicket(Guid? creatorId = null, Guid? agentId = null)
        {
            var ticket = new Ticket(
                "Ticket title",
                "Ticket description",
                creatorId ?? Guid.NewGuid());

            ticket.Claim(agentId ?? Guid.NewGuid(), "Support Agent");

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
            ticket.RequestEscalation(
                "Reason",
                agentId,
                null);

            // Assert
            ticket.EscalationRequests.Should().ContainSingle();

            ticket.Activities.Should().HaveCount(3);
        }

        [Fact]
        public void RequestEscalation_WhenTicketIsClosed_ThrowsDomainException()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var ticket = CreateAssignedTicket(agentId: agentId);

            ticket.Resolve();
            ticket.Close();

            // Act
            var act = () => ticket.RequestEscalation(
                "Reason",
                agentId,
                null);

            // Assert
            act.Should().Throw<DomainException>();
            ticket.EscalationRequests.Should().BeEmpty();
        }

        [Fact]
        public void RequestEscalation_WhenRequestedByUnassignedUser_ThrowsDomainException()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var unrelatedUserId = Guid.NewGuid();

            var ticket = CreateAssignedTicket(agentId: agentId);

            // Act
            var act = () => ticket.RequestEscalation(
                "Reason",
                unrelatedUserId,
                null);

            // Assert
            act.Should().Throw<DomainException>();
            ticket.EscalationRequests.Should().BeEmpty();
        }

        [Fact]
        public void RequestEscalation_WhenAnotherRequestIsWaiting_ThrowsDomainException()
        {
            // Arrange
            var agentId = Guid.NewGuid();
            var ticket = CreateAssignedTicket(agentId: agentId);

            ticket.RequestEscalation("First request", agentId, null);

            // Act
            var act = () => ticket.RequestEscalation(
                "Second request",
                agentId,
                null);

            // Assert
            act.Should().Throw<DomainException>();
            ticket.EscalationRequests.Should().ContainSingle();
        }
    }
}
