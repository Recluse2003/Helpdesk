using Helpdesk.Api.Features.Tickets.GetTicketDetails;
using Helpdesk.Api.Hubs;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace Helpdesk.Api.Infrastructure.Messaging.Consumers
{
    public class TicketMessageCreatedConsumer : IConsumer<TicketMessageCreated>
    {
        private readonly IHubContext<HelpdeskHub> _hubContext;

        public TicketMessageCreatedConsumer(IHubContext<HelpdeskHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<TicketMessageCreated> context)
        {
            var message = context.Message;

            var timelineItem = new TicketTimelineItemDto(
                Id: message.MessageId,
                Type: TicketTimelineItemType.Message,
                IsPublic: message.IsPublic,
                ActorUserId: message.AuthorUserId,
                ActorDisplayName: message.AuthorDisplayName,
                ActorImageUrl: message.AuthorImageUrl,
                TargetDisplayName: null,
                CreatedAt: message.CreatedAt,
                Content: message.Content,
                ActivityType: null,
                Details: null
            );

            var group = message.IsPublic
                ? $"ticket-{message.TicketId}"
                : $"ticket-{message.TicketId}-internal";

            await _hubContext.Clients.Group(group)
                .SendAsync("TicketTimelineItemReceived", timelineItem);
        }
    }
}
