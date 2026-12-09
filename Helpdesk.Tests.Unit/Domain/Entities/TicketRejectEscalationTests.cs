using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketRejectEscalationTests
    {
        private static (Ticket Ticket, Guid AgentId, EscalationRequest Request)
            CreateTicketWithEscalationRequest()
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
        public void RejectEscalation_WhenValid_RejectsRequestAndKeepsOriginalAssignment()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            var administratorId = Guid.NewGuid();
            var previousActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.RejectEscalation(
                request,
                administratorId,
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeTrue();

            request.Status.Should().Be(EscalationRequestStatus.Rejected);
            request.RespondedByUserId.Should().Be(administratorId);

            ticket.AssignedToId.Should().Be(agentId);
            ticket.Activities.Should().HaveCount(previousActivityCount + 1);
        }

        [Fact]
        public void RejectEscalation_WhenRequestIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                Guid.NewGuid());

            var ticket = ticketResult.Value;

            // Act
            var act = () => ticket.RejectEscalation(
                null!,
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void RejectEscalation_WhenRequestBelongsToAnotherTicket_ReturnsValidationError()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            var otherTicketResult = Ticket.Create(
                "Another ticket",
                "Another description",
                Guid.NewGuid());

            var otherTicket = otherTicketResult.Value;

            // Act
            var result = otherTicket.RejectEscalation(
                request,
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Escalation.WrongTicket");
        }

        [Fact]
        public void RejectEscalation_WhenRequestIsNotWaiting_ReturnsConflictError()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            request.Accept(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "Already accepted.");

            // Act
            var result = ticket.RejectEscalation(
                request,
                Guid.NewGuid(),
                "Rejected.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Escalation.AlreadyResponded");
            ticket.AssignedToId.Should().Be(agentId);
        }

        [Fact]
        public void RejectEscalation_WhenTicketIsClosed_ReturnsConflictError()
        {
            // Arrange
            var (ticket, agentId, request) = CreateTicketWithEscalationRequest();

            ticket.Claim(Guid.NewGuid());
            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.RejectEscalation(
                request,
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");
            ticket.AssignedToId.Should().Be(agentId);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void RejectEscalation_WhenTicketAssignmentHasChanged_ReturnsConflictError()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            var newAssigneeId = Guid.NewGuid();

            ticket.AssignTo(
                Guid.NewGuid(),
                newAssigneeId);

            // Act
            var result = ticket.RejectEscalation(
                request,
                Guid.NewGuid(),
                "Escalation response reason.");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Reassigned");
            ticket.AssignedToId.Should().Be(newAssigneeId);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }

        [Fact]
        public void RejectEscalation_WhenAdministratorIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var (ticket, _, request) = CreateTicketWithEscalationRequest();

            // Act
            var act = () => ticket.RejectEscalation(
                request,
                Guid.Empty,
                "Escalation response reason.");

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("administratorId");

            request.Status.Should().Be(EscalationRequestStatus.Waiting);
        }
    }
}
