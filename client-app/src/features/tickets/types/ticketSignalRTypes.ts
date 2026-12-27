import type { TicketTimelineItemDto } from "./ticketApiTypes";
import type { TicketPriority, TicketStatus } from "./ticketTypes";

export const TicketSignalRHubEvents = {
  ASSIGNMENT_RECEIVED: "TicketAssignmentReceived",
  MESSAGE_RECEIVED: "TicketMessageReceived",
  STATUS_UPDATED: "TicketStatusUpdated",
  PRIORITY_UPDATED: "TicketPriorityChanged",
};

export type TicketSignalRHubEvents =
  (typeof TicketSignalRHubEvents)[keyof typeof TicketSignalRHubEvents];

export interface TicketAssignmentReceived {
  assignee: {
    assignedToId: string;
    assignedToDisplayName: string;
    assignedToImageUrl: string | null;
  };
  timelineItem: TicketTimelineItemDto;
}

export interface TicketStatusUpdated {
  newStatus: TicketStatus;
  timelineItem: TicketTimelineItemDto;
}

export interface TicketPriorityUpdated {
  newPriority: TicketPriority;
  timelineItem: TicketTimelineItemDto;
}
