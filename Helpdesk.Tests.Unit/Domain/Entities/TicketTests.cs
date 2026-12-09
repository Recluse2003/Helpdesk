using FluentAssertions;
using Helpdesk.Api.Domain.Common;
using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Domain.Exceptions;

namespace Helpdesk.Tests.Unit.Domain.Entities
{
    public class TicketTests
    {
        private static Ticket CreateValidTicket(
            string title = "Ticket title",
            string description = "Ticket description.",
            Guid? createdById = null,
            TicketPriority priority = TicketPriority.Medium)
        {
            var ticketResult = Ticket.Create(
                title,
                description,
                createdById ?? Guid.NewGuid(),
                priority);

            ticketResult.IsSuccess.Should().BeTrue();

            return ticketResult.Value;
        }

        private static void SetTicketStatus(Ticket ticket, TicketStatus targetStatus)
        {
            if (ticket.Status == targetStatus)
                return;

            var transitions = new Dictionary<TicketStatus, TicketStatus[]>
            {
                [TicketStatus.Open] =
                [
                    TicketStatus.Active,
                    TicketStatus.Closed
                ],
                [TicketStatus.Active] =
                [
                    TicketStatus.AwaitingCustomerResponse,
                    TicketStatus.Resolved,
                    TicketStatus.Closed
                ],
                [TicketStatus.AwaitingCustomerResponse] =
                [
                    TicketStatus.Active,
                    TicketStatus.Resolved,
                    TicketStatus.Closed
                ],
                [TicketStatus.Resolved] =
                [
                    TicketStatus.Active,
                    TicketStatus.Closed
                ],
                [TicketStatus.Closed] =
                [
                    TicketStatus.Active
                ]
            };

            var userId = Guid.NewGuid();

            while (ticket.Status != targetStatus)
            {
                var nextStatus = transitions[ticket.Status]
                    .FirstOrDefault(status =>
                        status == targetStatus ||
                        (targetStatus == TicketStatus.Resolved && status == TicketStatus.Active) ||
                        (targetStatus == TicketStatus.Closed && status == TicketStatus.Active));

                var result = ticket.ChangeStatus(nextStatus, userId);
                result.IsSuccess.Should().BeTrue();
            }
        }

        [Fact]
        public void Create_WithValidDetails_ShouldCreateTicket()
        {
            // Arrange
            var title = "Ticket title";
            var description = "Ticket description.";
            var createdById = Guid.NewGuid();

            // Act
            var result = Ticket.Create(title, description, createdById);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var ticket = result.Value;

            ticket.Id.Should().NotBeEmpty();
            ticket.Title.Should().Be(title);
            ticket.Description.Should().Be(description);
            ticket.CreatedById.Should().Be(createdById);
            ticket.Priority.Should().Be(TicketPriority.Medium);
            ticket.Status.Should().Be(TicketStatus.Open);
            ticket.AssignedToId.Should().BeNull();

            ticket.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            ticket.UpdatedAt.Should().Be(ticket.CreatedAt);

            ticket.Activities.Should().ContainSingle()
                .Which.ActivityType.Should().Be(TicketActivityType.Created);

            // The original description is also the first public message.
            ticket.Messages.Should().ContainSingle().Which.Content.Should().Be(description);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Create_WithMissingTitle_ReturnsValidationError(string title)
        {
            // Act
            var result = Ticket.Create(title, "Ticket description.", Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.TitleRequired");
        }

        [Fact]
        public void Create_WithTitleExceeding200Characters_ReturnsValidationError()
        {
            // Arrange
            var title = new string('a', 201);

            // Act
            var result = Ticket.Create(title, "Ticket description.", Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.TitleTooLong");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Create_WithMissingDescription_ReturnsValidationError(string description)
        {
            // Act
            var result = Ticket.Create("Ticket title", description, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.DescriptionRequired");
        }

        [Fact]
        public void Create_WithDescriptionExceeding5000Characters_ReturnsValidationError()
        {
            // Arrange
            var description = new string('a', 5001);

            // Act
            var result = Ticket.Create("Ticket title", description, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.DescriptionTooLong");
        }

        [Fact]
        public void Create_WithEmptyCreatorId_ThrowsArgumentException()
        {
            // Act
            var act = () => Ticket.Create(
                "Ticket title",
                "Ticket description.",
                Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("createdById");
        }

        [Fact]
        public void Create_WithCustomPriority_UsesSpecifiedPriority()
        {
            // Arrange
            var priority = Enum.GetValues<TicketPriority>()
                .First(x => x != TicketPriority.Medium);

            // Act
            var result = Ticket.Create(
                "Ticket title",
                "Ticket description.",
                Guid.NewGuid(),
                priority);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Priority.Should().Be(priority);
        }

        [Fact]
        public void Create_WithValidDetails_TrimsTitleAndDescription()
        {
            // Act
            var result = Ticket.Create(
                "  Ticket title  ",
                "  Ticket description  ",
                Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Title.Should().Be("Ticket title");
            result.Value.Description.Should().Be("Ticket description");
        }

        [Fact]
        public void Claim_WithValidAgentId_AssignsTicket()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var agentId = Guid.NewGuid();

            // Act
            var result = ticket.Claim(agentId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.AssignedToId.Should().Be(agentId);
            ticket.Status.Should().Be(TicketStatus.Active);
            ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

            ticket.Activities.Should().ContainSingle(x => x.ActivityType == TicketActivityType.Assigned);
        }

        [Fact]
        public void Claim_WithEmptyAgentId_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            var act = () => ticket.Claim(Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("agentId");
        }

        [Fact]
        public void Claim_WhenAlreadyAssigned_ReturnsConflictError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var originalAgentId = Guid.NewGuid();

            ticket.Claim(originalAgentId);

            // Act
            var result = ticket.Claim(Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.AlreadyAssigned");

            ticket.AssignedToId.Should().Be(originalAgentId);
        }

        [Fact]
        public void AssignTo_WhenUnassigned_AssignsTicket()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var assignerId = Guid.NewGuid();
            var assigneeId = Guid.NewGuid();

            // Act
            var result = ticket.AssignTo(assignerId, assigneeId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.AssignedToId.Should().Be(assigneeId);
            ticket.Status.Should().Be(TicketStatus.Active);

            ticket.Activities.Should().ContainSingle(
                x => x.ActivityType == TicketActivityType.Assigned);
        }

        [Fact]
        public void AssignTo_WhenAlreadyAssigned_ReassignsTicket()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var oldAssigneeId = Guid.NewGuid();
            var newAssigneeId = Guid.NewGuid();

            ticket.Claim(oldAssigneeId);

            // Act
            var result = ticket.AssignTo(Guid.NewGuid(), newAssigneeId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.AssignedToId.Should().Be(newAssigneeId);

            ticket.Activities.Should().ContainSingle(
                x => x.ActivityType == TicketActivityType.Reassigned);
        }

        [Fact]
        public void AssignTo_WhenAlreadyAssignedToSameAgent_ReturnsValidationError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var agentId = Guid.NewGuid();

            ticket.Claim(agentId);

            var previousUpdatedAt = ticket.UpdatedAt;
            var previousActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.AssignTo(Guid.NewGuid(), agentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.SameAgentReassignment");

            ticket.AssignedToId.Should().Be(agentId);
            ticket.UpdatedAt.Should().Be(previousUpdatedAt);
            ticket.Activities.Should().HaveCount(previousActivityCount);
        }

        [Fact]
        public void AssignTo_WithEmptyAssignerId_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            var act = () => ticket.AssignTo(Guid.Empty, Guid.NewGuid());

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("assignerId");
        }

        [Fact]
        public void AssignTo_WithEmptyAssigneeId_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            var act = () => ticket.AssignTo(Guid.NewGuid(), Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("assigneeId");
        }

        [Fact]
        public void AssignTo_WhenTicketIsClosed_ReturnsValidationError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.AssignTo(Guid.NewGuid(), Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.Closed");
            ticket.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void Unassign_WhenAssigned_ShouldRemoveAssignment()
        {
            // Arrange
            var ticket = CreateValidTicket();
            ticket.Claim(Guid.NewGuid());

            // Act
            ticket.Unassign();

            // Assert
            ticket.AssignedToId.Should().BeNull();
            ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Unassign_WhenAlreadyUnassigned_ShouldRemainUnassigned()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            ticket.Unassign();

            // Assert
            ticket.AssignedToId.Should().BeNull();
        }

        [Fact]
        public void ChangePriority_WithDifferentPriority_UpdatesPriority()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var newPriority = Enum.GetValues<TicketPriority>()
                .First(x => x != ticket.Priority);

            // Act
            var result = ticket.ChangePriority(newPriority, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeTrue();

            ticket.Priority.Should().Be(newPriority);
            ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

            ticket.Activities.Should().ContainSingle(
                x => x.ActivityType == TicketActivityType.PriorityChanged);
        }

        [Fact]
        public void ChangePriority_WithSamePriority_ReturnsValidationError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var previousUpdatedAt = ticket.UpdatedAt;
            var previousActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.ChangePriority(ticket.Priority, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Validation);
            result.Error.Id.Should().Be("Ticket.SamePriority");

            ticket.Priority.Should().Be(TicketPriority.Medium);
            ticket.UpdatedAt.Should().Be(previousUpdatedAt);
            ticket.Activities.Should().HaveCount(previousActivityCount);
        }

        [Fact]
        public void ChangePriority_WithEmptyUserId_ThrowsArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            var act = () => ticket.ChangePriority(
                TicketPriority.High,
                Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("userId");
        }

        [Fact]
        public void ChangePriority_WhenTicketIsClosed_ReturnsConflictError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            ticket.ChangeStatus(TicketStatus.Closed, Guid.NewGuid());

            // Act
            var result = ticket.ChangePriority(TicketPriority.High, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error!.Type.Should().Be(ErrorType.Conflict);
            result.Error.Id.Should().Be("Ticket.Closed");
        }

        [Fact]
        public void ChangeStatus_WhenTransitionIsValid_ShouldUpdateStatusAndAddActivity()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var userId = Guid.NewGuid();
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.ChangeStatus(TicketStatus.Active, userId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(TicketStatus.Active);
            ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));

            ticket.Activities.Should().HaveCount(originalActivityCount + 1);

            var activity = ticket.Activities.Last();
            activity.ActivityType.Should().Be(TicketActivityType.StatusChanged);
            activity.ActorUserId.Should().Be(userId);
            activity.Details.Should().Be("Open to Active");
        }

        [Fact]
        public void ChangeStatus_WhenUserIdIsEmpty_ShouldThrowArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();

            // Act
            var act = () => ticket.ChangeStatus(TicketStatus.Active, Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("userId");
        }

        [Fact]
        public void ChangeStatus_WhenRequestedStatusIsCurrentStatus_ShouldReturnValidationError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var originalUpdatedAt = ticket.UpdatedAt;
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.ChangeStatus(TicketStatus.Open, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().BeEquivalentTo(Error.Validation("Ticket.SameStatus", "The ticket already has the requested status."));

            ticket.Status.Should().Be(TicketStatus.Open);
            ticket.UpdatedAt.Should().Be(originalUpdatedAt);
            ticket.Activities.Should().HaveCount(originalActivityCount);
        }

        [Theory]
        [InlineData(TicketStatus.Open, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Open, TicketStatus.Active)] // If Open -> Active is not permitted
        [InlineData(TicketStatus.Closed, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Resolved, TicketStatus.AwaitingCustomerResponse)]
        public void ChangeStatus_WhenTransitionIsInvalid_ShouldReturnValidationError(
            TicketStatus currentStatus,
            TicketStatus newStatus)
        {
            // Arrange
            var ticket = CreateValidTicket();
            SetTicketStatus(ticket, currentStatus);

            var originalUpdatedAt = ticket.UpdatedAt;
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.ChangeStatus(newStatus, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().BeEquivalentTo(
                Error.Validation(
                    "Ticket.InvalidStatusTransition",
                    $"Cannot change ticket status from '{currentStatus}' to '{newStatus}'."));

            ticket.Status.Should().Be(currentStatus);
            ticket.UpdatedAt.Should().Be(originalUpdatedAt);
            ticket.Activities.Should().HaveCount(originalActivityCount);
        }

        [Fact]
        public void ChangeStatus_WhenReopeningClosedTicket_ShouldAddReopenedActivity()
        {
            // Arrange
            var ticket = CreateValidTicket();
            SetTicketStatus(ticket, TicketStatus.Closed);

            var userId = Guid.NewGuid();
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.ChangeStatus(TicketStatus.Active, userId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(TicketStatus.Active);
            ticket.Activities.Should().HaveCount(originalActivityCount + 1);

            var activity = ticket.Activities.Last();
            activity.ActivityType.Should().Be(TicketActivityType.Reopened);
            activity.ActorUserId.Should().Be(userId);
            activity.Details.Should().BeNull();
        }


        [Theory]
        [InlineData(true, TicketStatus.Closed, TicketActivityType.ResolutionAccepted)]
        [InlineData(false, TicketStatus.Active, TicketActivityType.ResolutionRejected)]
        public void RespondToResolution_WhenCalledByAuthor_ShouldUpdateStatusAndAddActivity(
            bool isResolved,
            TicketStatus expectedStatus,
            TicketActivityType expectedActivityType)
        {
            // Arrange
            var ticket = CreateValidTicket();
            SetTicketStatus(ticket, TicketStatus.Resolved);

            var userId = ticket.CreatedById;
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.RespondToResolution(isResolved, userId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            ticket.Status.Should().Be(expectedStatus);
            ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));

            ticket.Activities.Should().HaveCount(originalActivityCount + 1);

            var activity = ticket.Activities.Last();
            activity.ActivityType.Should().Be(expectedActivityType);
            activity.ActorUserId.Should().Be(userId);
            activity.Details.Should().BeNull();
        }

        [Fact]
        public void RespondToResolution_WhenUserIdIsEmpty_ShouldThrowArgumentException()
        {
            // Arrange
            var ticket = CreateValidTicket();
            SetTicketStatus(ticket, TicketStatus.Resolved);

            // Act
            var act = () => ticket.RespondToResolution(true, Guid.Empty);

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("userId");
        }

        [Fact]
        public void RespondToResolution_WhenUserIsNotAuthor_ShouldReturnForbiddenError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            SetTicketStatus(ticket, TicketStatus.Resolved);

            var originalUpdatedAt = ticket.UpdatedAt;
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.RespondToResolution(true, Guid.NewGuid());

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().BeEquivalentTo(Error.Forbidden("Ticket.NotAuthor","Only the author of the ticket may respond to a resolution confirmation."));

            ticket.Status.Should().Be(TicketStatus.Resolved);
            ticket.UpdatedAt.Should().Be(originalUpdatedAt);
            ticket.Activities.Should().HaveCount(originalActivityCount);
        }

        [Fact]
        public void RespondToResolution_WhenTicketIsNotResolved_ShouldReturnValidationError()
        {
            // Arrange
            var ticket = CreateValidTicket();
            var originalUpdatedAt = ticket.UpdatedAt;
            var originalActivityCount = ticket.Activities.Count;

            // Act
            var result = ticket.RespondToResolution(true, ticket.CreatedById);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Error.Should().BeEquivalentTo(Error.Validation("Ticket.NotResolved", "The ticket is not awaiting a resolution confirmation."));

            ticket.Status.Should().Be(TicketStatus.Open);
            ticket.UpdatedAt.Should().Be(originalUpdatedAt);
            ticket.Activities.Should().HaveCount(originalActivityCount);
        }
        

    }
}