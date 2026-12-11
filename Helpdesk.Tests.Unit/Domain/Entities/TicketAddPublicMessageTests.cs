using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketAddPublicMessageTests
    {
        private static Ticket CreateTicket(Guid? creatorId = null)
        {
            var ticketResult = Ticket.Create(
                "Ticket title",
                "Ticket description",
                creatorId ?? Guid.NewGuid());

            return ticketResult.Value;
        }

        [Fact]
        public void AddPublicMessage_WhenCalledByTicketCreator_AddsMessage()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var ticket = CreateTicket(creatorId);
            var previousUpdatedAt = ticket.UpdatedAt;

            // Act
            var result = ticket.AddPublicMessage("A message.", creatorId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.Messages.Should().HaveCount(2);

            var publicMessage = ticket.Messages
                .Should()
                .ContainSingle(m => m.Content == "A message.")
                .Which;

            publicMessage.IsPublic.Should().BeTrue();
            publicMessage.AuthorUserId.Should().Be(creatorId);
        }

        [Fact]
        public void AddPublicMessage_WhenCalledByAssignedAgent_AddsMessage()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var agentId = Guid.NewGuid();
            var ticket = CreateTicket(creatorId);

            ticket.Claim(agentId);

            // Act
            var result = ticket.AddPublicMessage("A message.", agentId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.Messages.Should().HaveCount(2);

            var publicMessage = ticket.Messages
                .Should()
                .ContainSingle(m => m.Content == "A message.")
                .Which;

            publicMessage.IsPublic.Should().BeTrue();
            publicMessage.AuthorUserId.Should().Be(agentId);
        }

        [Fact]
        public void AddPublicMessage_WhenCalledByUnrelatedUser_ReturnForbiddenError()
        {
            // Arrange
            var ticket = CreateTicket();
            var unrelatedUserId = Guid.NewGuid();

            // Act
            var result = ticket.AddPublicMessage("A message.", unrelatedUserId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Forbidden);
            result.Error.Id.Should().Be("Ticket.PublicMessageForbidden");

            ticket.Messages.Should().HaveCount(1);
        }

        [Fact]
        public void AddPublicMessage_WhenAuthorIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateTicket();

            // Act
            var act = () => ticket.AddPublicMessage("A message.", Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("authorId");
            ticket.Messages.Should().ContainSingle();
        }

        [Fact]
        public void AddPublicMessage_TicketIsClosed_ReturnsConflict()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var agentId = Guid.NewGuid();
            var ticket = CreateTicket(creatorId);

            ticket.Claim(agentId);
            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.AddPublicMessage("A message.", agentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");

            ticket.Messages.Should().HaveCount(1);
        }
    }
}
