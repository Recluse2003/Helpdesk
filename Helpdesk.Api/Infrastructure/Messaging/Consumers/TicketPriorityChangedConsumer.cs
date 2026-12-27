using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.GetTicketDetails;
using Helpdesk.Api.Hubs;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace Helpdesk.Api.Infrastructure.Messaging.Consumers
{
    public class TicketPriorityChangedConsumer : IConsumer<TicketPriorityChanged>
    {
        private readonly IHubContext<HelpdeskHub> _hubContext;

        public TicketPriorityChangedConsumer(IHubContext<HelpdeskHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<TicketPriorityChanged> context)
        {
            var message = context.Message;

            var timelineItem = new TicketTimelineItemDto(
                Id: message.ActivityId,
                Type: TicketTimelineItemType.Activity,
                IsPublic: true, 
                ActorUserId: message.ActorUserId,
                ActorDisplayName: message.ActorDisplayName,
                ActorImageUrl: null,
                TargetDisplayName: null,
                CreatedAt: message.CreatedAt,
                Content: null,
                ActivityType: TicketActivityType.PriorityChanged,
                Details: message.Details
            );

            await _hubContext.Clients
                .Group($"ticket-{message.TicketId}")
                .SendAsync("TicketPriorityUpdated", new
                {
                    NewPriority = message.NewPriority,
                    TimelineItem = timelineItem
                });
        }
    }
}
