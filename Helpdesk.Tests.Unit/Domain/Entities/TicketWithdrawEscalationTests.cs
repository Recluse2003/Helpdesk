using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketWithdrawEscalationTests
    {
        private static (Ticket Ticket, Guid AgentId, EscalationRequest Request) CreateTicketWithEscalationRequest()
        {
            var agentId = Guid.NewGuid();

            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                Guid.NewGuid());

            var ticket = ticketResult.Value;

            ticket.Claim(agentId);

            var escalationResult = ticket.RequestEscalation(
                "Escalation reason",
                agentId,
                Guid.NewGuid());

            return (ticket, agentId, escalationResult.Value);
        }

        [Fact]
        public void WithdrawEscalation_WhenValid_WithdrawRequest()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            var previousActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.WithdrawEscalation(
                request,
                agentId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            request.Status.Should().Be(EscalationRequestStatus.Withdrawn);
            request.RespondedByUserId.Should().Be(null);

            ticket.AssignedToId.Should().Be(agentId);
            ticket.Activities.Should().HaveCount(previousActivityCount + 1);
        }


        [Fact]
        public void WithdrawEscalation_WhenRequestIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                Guid.NewGuid());

            var ticket = ticketResult.Value;

            // Act
            var act = () => ticket.WithdrawEscalation(
                null!,
                Guid.NewGuid());

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void WithdrawEscalation_WhenRequestBelongsToAnotherTicket_ReturnsValidationError()
        {
            // Arrange
            var (_, agentId, request) = CreateTicketWithEscalationRequest();

            var otherTicketResult = Ticket.Create(
                "Another ticket",
                "Another description",
                Guid.NewGuid());

            var otherTicket = otherTicketResult.Value;

            // Act
            var result = otherTicket.WithdrawEscalation(
                request,
                agentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Escalation.WrongTicket");
        }

        [Fact]
        public void WithdrawEscalation_WhenTicketIsClosed_ReturnsConflictError()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.WithdrawEscalation(
                request,
                agentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");
            ticket.AssignedToId.Should().Be(agentId);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void WithdrawEscalation_WhenRequestIsNotWaiting_ReturnsConflictError()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            request.Accept(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Already accepted.");

            // Act
            var result = ticket.WithdrawEscalation(
                request,
                agentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Escalation.AlreadyResponded");
            ticket.AssignedToId.Should().Be(agentId);
        }

        [Fact]
        public void RejectEscalation_WhenRequestedByUserIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            // Act
            var act = () => ticket.WithdrawEscalation(
                request,
                Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("requestedByUserId");

            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }
    }
}
