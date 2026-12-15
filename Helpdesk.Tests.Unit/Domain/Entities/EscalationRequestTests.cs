using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class EscalationRequestTests
    {
        private static EscalationRequest CreateValidRequest(
            string reason = "Response Reason",
            Guid? proposedRecipientUserId = null, 
            Guid? requestedByUserId = null)
        {
            var result = EscalationRequest.Create(
                reason,
                Guid.NewGuid(),
                requestedByUserId ?? Guid.NewGuid(),
                proposedRecipientUserId);

            return result.Value;
        }

        [Fact]
        public void Create_WithValidDetails_ShouldCreateEscalationRequest()
        {
            // Arrange
            var reason = "Response Reason";
            var ticketId = Guid.NewGuid();
            var requestedByUserId = Guid.NewGuid();
            var proposedRecipientUserId = Guid.NewGuid();

            // Act
            var result = EscalationRequest.Create(
                reason,
                ticketId,
                requestedByUserId,
                proposedRecipientUserId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Error.Should().BeNull();

            var request = result.Value;
            request.Id.Should().NotBeEmpty();
            request.Reason.Should().Be(reason);
            request.TicketId.Should().Be(ticketId);
            request.RequestedByUserId.Should().Be(requestedByUserId);
            request.ProposedRecipientUserId.Should().Be(proposedRecipientUserId);
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
            request.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            request.ResponseReason.Should().BeNull();
            request.RespondedByUserId.Should().BeNull();
            request.NewSupportAgentId.Should().BeNull();
            request.CompletedAt.Should().BeNull();
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Create_WithMissingReason_ShouldThrowDomainException(string reason)
        {
            // Arrange
            var ticketId = Guid.NewGuid();
            var requestedByUserId = Guid.NewGuid();

            // Act
            var result = EscalationRequest.Create(reason, ticketId, requestedByUserId, null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.ReasonRequired");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithReasonExceeding5000Characters_ShouldThrowDomainException()
        {
            // Arrange
            var reason = new string('a', 5001);

            // Act
            var result = EscalationRequest.Create(reason, Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.ReasonTooLong");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithSameRequestingAndProposedRecipientUserId_ShouldReturnValidationError()
        {
            // Arrange
            var userId = Guid.NewGuid();

            // Act
            var result = EscalationRequest.Create("Valid reason", Guid.NewGuid(), userId, userId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.SelfAssignmentNotAllowed");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Create_WithEmptyTicketId_ShouldThrowArgumentException()
        {
            // Act
            Action act = () => EscalationRequest.Create("Valid reason", Guid.Empty, Guid.NewGuid(), null);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("ticketId");
        }

        [Fact]
        public void Create_WithEmptyRequestingUserId_ShouldThrowArgumentException()
        {
            // Act
            Action act = () => EscalationRequest.Create("Valid reason", Guid.NewGuid(), Guid.Empty, null);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("requestedByUserId");
        }

        [Fact]
        public void Accept_WithValidDetails_ShouldAcceptRequest()
        {
            // Arrange
            var request = CreateValidRequest();
            var respondedByUserId = Guid.NewGuid();
            var newSupportAgentId = Guid.NewGuid();
            var responseReason = "Response Reason";

            // Act
            request.Accept(
                respondedByUserId,
                newSupportAgentId,
                responseReason);

            // Assert
            request.Status.Should().Be(EscalationRequestStatus.Accepted);
            request.RespondedByUserId.Should().Be(respondedByUserId);
            request.NewSupportAgentId.Should().Be(newSupportAgentId);
            request.ResponseReason.Should().Be(responseReason);
            request.CompletedAt.Should().NotBeNull();
            request.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Accept_WithNullResponseReason_ShouldAcceptRequest()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            request.Status.Should().Be(EscalationRequestStatus.Accepted);
            request.ResponseReason.Should().BeNull();
        }

        [Fact]
        public void Accept_WithEmptyRespondingUserId_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            Action act = () => request.Accept(Guid.Empty, Guid.NewGuid(), null);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("respondedByUserId");
        }

        [Fact]
        public void Accept_WithEmptyNewSupportAgentId_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            Action act = () => request.Accept(Guid.NewGuid(), Guid.Empty, null);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("newSupportAgentId");
        }

        [Fact]
        public void Accept_WithResponseReasonExceeding5000Characters_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            var responseReason = new string('a', 5001);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), responseReason);

            // Assert
            request.Status.Should().Be(EscalationRequestStatus.Waiting);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.ResponseReasonTooLong");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Accept_WhenRequestAlreadyAccepted_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
            result.Error.Type.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public void Accept_WhenRequestAlreadyRejected_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            request.Reject(Guid.NewGuid(), null);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
            result.Error.Type.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public void Reject_WithValidDetails_ShouldRejectRequest()
        {
            // Arrange
            var request = CreateValidRequest();
            var respondedByUserId = Guid.NewGuid();
            var responseReason = "Response Reason.";

            // Act
            request.Reject(respondedByUserId, responseReason);

            // Assert
            request.Status.Should().Be(EscalationRequestStatus.Rejected);
            request.RespondedByUserId.Should().Be(respondedByUserId);
            request.ResponseReason.Should().Be(responseReason);
            request.CompletedAt.Should().NotBeNull();
            request.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            request.NewSupportAgentId.Should().BeNull();
        }

        [Fact]
        public void Reject_WithNullResponseReason_ShouldRejectRequest()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            request.Reject(Guid.NewGuid(), null);

            // Assert
            request.Status.Should().Be(EscalationRequestStatus.Rejected);
            request.ResponseReason.Should().BeNull();
        }

        [Fact]
        public void Reject_WithEmptyRespondingUserId_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            Action act = () => request.Reject(Guid.Empty, null);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("respondedByUserId");
        }

        [Fact]
        public void Reject_WithResponseReasonExceeding5000Characters_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            var responseReason = new string('a', 5001);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), responseReason);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.ResponseReasonTooLong");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }

        [Fact]
        public void Reject_WhenRequestAlreadyRejected_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            request.Reject(Guid.NewGuid(), null);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
            result.Error.Type.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public void Reject_WhenRequestAlreadyAccepted_ShouldThrowDomainException()
        {
            // Arrange
            var request = CreateValidRequest();
            request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Act
            var result = request.Accept(Guid.NewGuid(), Guid.NewGuid(), null);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
            result.Error.Type.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public void Withdraw_WithValidDetails_WithdrawRequest()
        {
            // Arrange 
            var requestedByUserId = Guid.NewGuid();
            var request = CreateValidRequest(requestedByUserId: requestedByUserId);

            // Act 
            var result = request.Withdraw(requestedByUserId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            request.Status.Should().Be(EscalationRequestStatus.Withdrawn);
            request.CompletedAt.Should().NotBeNull();
            request.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Withdraw_WithEmptyRequestedByUserId_ThrowArgumentException()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            Action act = () => request.Withdraw(Guid.Empty);

            // 
            act.Should().Throw<ArgumentException>().WithParameterName("requestedByUserId");
            request.Status.Should().Be(EscalationRequestStatus.Waiting);
            request.CompletedAt.Should().BeNull();
        }

        [Fact]
        public void Withdraw_RequestedByUserIdIsNotAuthorOfEscalation_ReturnForbiddenResult()
        {
            // Arrange 
            var request = CreateValidRequest();

            // Act 
            var result = request.Withdraw(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.NotEscalationRequester");
            result.Error.Type.Should().Be(ErrorType.Forbidden);

            request.Status.Should().Be(EscalationRequestStatus.Waiting);
            request.CompletedAt.Should().BeNull();
        }

        [Fact]
        public void Withdraw_EscalationAlreadyResponded_ReturnConflictResult()
        {
            // Arrange 
            var requestedByUserId = Guid.NewGuid();
            var request = CreateValidRequest(requestedByUserId: requestedByUserId);
            request.Reject(Guid.NewGuid());

            // Act 
            var result = request.Withdraw(requestedByUserId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().NotBeNull();
            result.Error!.Id.Should().Be("Escalation.AlreadyResponded");
            result.Error.Type.Should().Be(ErrorType.Conflict);

            request.Status.Should().Be(EscalationRequestStatus.Rejected);
            request.CompletedAt.Should().NotBeNull();
        }
    }
}
