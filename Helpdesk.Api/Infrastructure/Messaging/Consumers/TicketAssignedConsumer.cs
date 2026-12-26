using Helpdesk.Api.Domain.Enums;
using Helpdesk.Api.Features.Tickets.GetTicketDetails;
using Helpdesk.Api.Hubs;
using Helpdesk.Api.Infrastructure.Messaging.Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;

namespace Helpdesk.Api.Infrastructure.Messaging.Consumers
{
    public class TicketAssignedConsumer : IConsumer<TicketAssigned>
    {
        private readonly IHubContext<HelpdeskHub> _hubContext;

        public TicketAssignedConsumer(IHubContext<HelpdeskHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<TicketAssigned> context)
        {
            var message = context.Message;

            var timelineItem = new TicketTimelineItemDto(
                Id: message.ActivityId,
                Type: TicketTimelineItemType.Activity,
                IsPublic: true,
                ActorUserId: message.ActorUserId,
                ActorDisplayName: message.ActorDisplayName,
                ActorImageUrl: null,
                TargetDisplayName: message.AssignedToDisplayName,
                CreatedAt: message.CreatedAt,
                Content: null,
                ActivityType: message.ActivityType,
                Details: null
            );

            await _hubContext.Clients
                .Group($"ticket-{message.TicketId}")
                .SendAsync("TicketAssignmentReceived", new
                {
                    Assignee = new
                    {
                        message.AssignedToId,
                        message.AssignedToDisplayName, 
                        message.AssignedToImageUrl
                    },
                    TimelineItem = timelineItem
                });
        }
    }


}
