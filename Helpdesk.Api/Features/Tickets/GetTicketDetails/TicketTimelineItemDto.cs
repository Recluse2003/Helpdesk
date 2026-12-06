using Helpdesk.Api.Domain.Entities;
using Helpdesk.Api.Domain.Enums;

namespace Helpdesk.Api.Features.Tickets.GetTicketDetails
{
    /// <summary>
    /// Represents an individual <see cref="TicketMessage"/> or <see cref="TicketActivity"/> displayed in a 
    /// <see cref="Ticket"/>'s timeline.
    /// </summary>
    /// <param name="Id">The unique identifier of the <see cref="TicketMessage"/> or <see cref="TicketActivity"/>.</param>
    /// <param name="Type">Indicates whether the timeline item is a <see cref="TicketMessage"/> or an <see cref="TicketActivity"/>.</param>
    /// <param name="ActorUserId">An optional attribute for a <see cref="TicketMessage"/> timeline item, that store the unique identifier
    /// of the author of the message.</param>
    /// <param name="ActorDisplayName">The display name of the user who performed the <see cref="TicketActivity"/> or authored the 
    /// <see cref="TicketMessage"/>, or System for system-generated activities.</param>
    /// <param name="ActorImageUrl">An optional attribute for a <see cref="TicketMessage"/> timeline item, that store the profile image url
    /// of the author of the message.</param>
    /// <param name="TargetDisplayName">An optional attribute for a <see cref="TicketActivity"/> timeline item, that store the display name
    /// of the target user of the activity.</param>
    /// <param name="CreatedAt">The date and time the timeline item was created.</param>
    /// <param name="Content">The <see cref="TicketMessage"/> content, or null when the item represents an 
    /// <see cref="TicketActivity"/>.</param>
    /// <param name="ActivityType">The specific <see cref="TicketActivity"/> type, or null when the item represents 
    /// a <see cref="TicketMessage"/>.</param>
    /// <param name="Details">A description of the <see cref="TicketActivity"/>, or null when the item represents 
    /// a <see cref="TicketMessage"/>.</param>
    public record TicketTimelineItemDto(
        Guid Id,
        TicketTimelineItemType Type,
        bool isPublic,

        Guid? ActorUserId,
        string ActorDisplayName,
        string? ActorImageUrl,
        string? TargetDisplayName,

        DateTime CreatedAt,

        string? Content,

        TicketActivityType? ActivityType,
        string? Details
    );
}