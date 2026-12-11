using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;
using Helpdesk.Api.Features.Tickets.GetSupportQueue;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketAddInternalNoteTests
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
        public void AddInternalNote_WhenCalledByAssignedAgent_AddsNote()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var agentId = Guid.NewGuid();
            var ticket = CreateTicket(creatorId);

            ticket.Claim(agentId);

            // Act
            var result = ticket.AddInternalNote("Internal note.", agentId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            
            ticket.Messages.Should().HaveCount(2);

            var internalNote = ticket.Messages
                .Should()
                .ContainSingle(m => m.Content == "Internal note.")
                .Which;

            internalNote.IsPublic.Should().BeFalse();
            internalNote.AuthorUserId.Should().Be(agentId);
        }

        [Fact]
        public void AddInternalNote_WhenCalledByAdmin_AddsNote()
        {
            // Arrange
            var ticket = CreateTicket();
            var adminId = Guid.NewGuid();

            // Act
            var result = ticket.AddInternalNote("Internal note.", adminId, true);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.Messages.Should().HaveCount(2);

            var internalNote = ticket.Messages
                .Should()
                .ContainSingle(m => m.Content == "Internal note.")
                .Which;

            internalNote.IsPublic.Should().BeFalse();
            internalNote.AuthorUserId.Should().Be(adminId);
        }

        [Fact]
        public void AddInternalNote_WhenAuthorIdIsEmpty_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateTicket();

            // Act
            var act = () => ticket.AddInternalNote("Internal note.", Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>();
            ticket.Messages.Should().ContainSingle(); // Initial ticket message made from creation. 
        }

        [Fact]
        public void AddInternalNote_WhenCalledByUnauthorisedUser_ReturnsForbidden()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var ticket = CreateTicket(creatorId);

            // Act
            var result = ticket.AddInternalNote("Internal note.", creatorId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Forbidden);
            result.Error!.Id.Should().Be("Ticket.InternalNoteForbidden");

            ticket.Messages.Should().ContainSingle();
        }

        [Fact]
        public void AddInternalNote_TicketIsClosed_ReturnsConflict()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var ticket = CreateTicket(Guid.NewGuid());

            ticket.Claim(creatorId);
            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());
                
            // Act
            var result = ticket.AddInternalNote("Internal note.", creatorId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error!.Id.Should().Be("Ticket.Closed");

            ticket.Messages.Should().ContainSingle();
        }
    }
}
