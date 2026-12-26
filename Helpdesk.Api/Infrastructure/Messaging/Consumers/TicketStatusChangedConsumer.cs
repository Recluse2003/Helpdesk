using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.GetTicketDetails;
using Helpdesk.Api.Hubs;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace Helpdesk.Api.Infrastructure.Messaging.Consumers
{
    public class TicketStatusChangedConsumer : IConsumer<TicketStatusChanged>
    {
        private readonly IHubContext<HelpdeskHub> _hubContext;

        public TicketStatusChangedConsumer(IHubContext<HelpdeskHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<TicketStatusChanged> context)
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
                ActivityType: message.ActivityType,
                Details: message.Details
            );

            await _hubContext.Clients
                .Group($"ticket-{message.TicketId}")
                .SendAsync("TicketStatusUpdated", new
                {
                    NewStatus = message.NewStatus,
                    TimelineItem = timelineItem
                });
        }
    }
}
