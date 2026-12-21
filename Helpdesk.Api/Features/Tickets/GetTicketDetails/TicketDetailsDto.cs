using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Features.Tickets.GetTicketDetails
{
    /// <summary>
    /// Represents the details of a <see cref="Ticket"/>, including its current state, associated users and timeline.
    /// </summary>
    /// <param name="Id">The unique identifier of the <see cref="Ticket"/>.</param>
    /// <param name="Title">The title of the <see cref="Ticket"/>.</param>
    /// <param name="Description">The description of the issue reported.</param>
    /// <param name="Status">The current status of the <see cref="Ticket"/>.</param>
    /// <param name="Priority">The priority  of the <see cref="Ticket"/>.</param>
    /// <param name="CreatedAt">The date and time the <see cref="Ticket"/> was created.</param>
    /// <param name="UpdatedAt">The date and time the <see cref="Ticket"/> was last updated.</param>
    /// <param name="CreatedById">The unique identifier of the customer who created the <see cref="Ticket"/>.</param>
    /// <param name="CreatedByDisplayName">The display name of the customer who created the <see cref="Ticket"/>.</param>
    /// <param name="CreatedByDisplayName">The url of the customer's profile image who created the <see cref="Ticket"/>, or null if they have none.</param>
    /// <param name="AssignedAgentId">The unique identifier of the assigned support agent, or null if the <see cref="Ticket"/> is unassigned.</param>
    /// <param name="AssignedAgentDisplayName">The display name of the assigned support agent, or null if the <see cref="Ticket"/> is unassigned.</param>
    /// <param name="AssignedAgentImageUrl">The url of the assigned support agent's profile image, or null if the <see cref="Ticket"/> is unassigned.</param>
    /// <param name="ActiveEscalationId">The unique identifier of a <see cref="EscalationRequest"/> if the ticket has a waiting one.</param>
    /// <param name="Timeline">The chronological collection of messages and activities associated with the <see cref="Ticket"/>.</param>
    public record TicketDetailsDto(
        Guid Id,
        string Title,
        string Description,
        TicketStatus Status,
        TicketPriority Priority,
        DateTime CreatedAt,
        DateTime UpdatedAt,

        Guid CreatedById,
        string CreatedByDisplayName,
        string? CreatedByImageUrl,

        Guid? AssignedAgentId,
        string? AssignedAgentDisplayName,
        string? AssignedAgentImageUrl,

        Guid? ActiveEscalationId,

        IReadOnlyList<TicketTimelineItemDto> Timeline
    );
}