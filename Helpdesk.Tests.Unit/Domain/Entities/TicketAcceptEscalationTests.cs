using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketAcceptEscalationTests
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

            var result = ticket.RequestEscalation(
                "Escalation reason",
                agentId,
                Guid.NewGuid());

            return (ticket, agentId, result.Value);
        }

        [Fact]
        public void AcceptEscalation_WhenValid_AcceptsRequestAndReassignsTicket()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            var administratorId = Guid.NewGuid();
            var newAgentId = Guid.NewGuid();

            var previousActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.AcceptEscalation(
                request,
                administratorId,
                newAgentId,
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeTrue();

            request.Status.Should().Be(EscalationRequestStatus.Accepted);
            request.RespondedByUserId.Should().Be(administratorId);
            request.NewSupportAgentId.Should().Be(newAgentId);

            ticket.AssignedToId.Should().Be(newAgentId);
            ticket.Activities.Should().HaveCount(previousActivityCount + 2);
        }

        [Fact]
        public void AcceptEscalation_WhenRequestIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                Guid.NewGuid());

            var ticket = ticketResult.Value;

            // Act
            var act = () => ticket.AcceptEscalation(
                null!,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Accepted.");

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void AcceptEscalation_WhenRequestBelongsToAnotherTicket_ReturnsValidationError()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            var otherTicketResult = Ticket.Create(
                "Another ticket",
                "Another description",
                Guid.NewGuid());

            var otherTicket = otherTicketResult.Value;

            // Act
            var result = otherTicket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Escalation.WrongTicket");
            otherTicket.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void AcceptEscalation_WhenRequestIsNotWaiting_ReturnsConflict()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            request.Reject(
                Guid.NewGuid(),
                "Already rejected.");

            // Act
            var result = ticket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Accepted.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Escalation.AlreadyResponded");
            ticket.AssignedToId.Should().Be(agentId);
        }

        [Fact]
        public void AcceptEscalation_WhenTicketIsClosed_ReturnsConflict()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            var statusResult = ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());
            statusResult.IsSuccess.Should().BeTrue();

            // Act
            var result = ticket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");
            ticket.AssignedToId.Should().Be(agentId);
        }

        [Fact]
        public void AcceptEscalation_WhenTicketAssignmentHasChanged_ReturnsConflict()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            var newAssignee = Guid.NewGuid();

            var assignResult = ticket.AssignTo(Guid.NewGuid(), newAssignee);
            assignResult.IsSuccess.Should().BeTrue();

            // Act
            var result = ticket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Reassigned");
            ticket.AssignedToId.Should().Be(newAssignee);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void AcceptEscalation_WhenAdministratorIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            // Act
            var act = () => ticket.AcceptEscalation(
                request,
                Guid.Empty,
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("administratorId");

            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void AcceptEscalation_WhenNewAgentIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            // Act
            var act = () => ticket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                Guid.Empty,
                "Escalation response reason.");

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("newSupportAgentId");

            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void AcceptEscalation_WhenNewAgentIsTheRequestingAgent_ReturnsValidationError()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            // Act
            var result = ticket.AcceptEscalation(
                request,
                Guid.NewGuid(),
                agentId,
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Escalation.SameAgentReassignment");
            ticket.AssignedToId.Should().Be(agentId);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }
    }
}
