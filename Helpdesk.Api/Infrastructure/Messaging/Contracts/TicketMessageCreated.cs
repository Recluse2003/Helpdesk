namespace Helpdesk.Api.Infrastructure.Messaging.Contracts
{
    public record TicketMessageCreated
    (
        Guid EventId,
        Guid MessageId, 
        Guid TicketId, 
        Guid AuthorUserId,
        string AuthorDisplayName,
        string? AuthorImageUrl,
        string Content, 
        bool IsPublic, 
        DateTime CreatedAt
    );
}