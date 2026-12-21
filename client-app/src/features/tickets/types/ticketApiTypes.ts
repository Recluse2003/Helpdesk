import type { PagedList } from "../../../shared/types/commonTypes";
import type {
  TicketActivityType,
  TicketPriority,
  TicketSortBy,
  TicketStatus,
} from "./ticketTypes";

export interface AddTicketMessageRequest {
  content: string;
  isPublic: boolean;
}

export interface AssignTicketRequest {
  assigneeId: string;
}

export interface ChangeTicketPriorityRequest {
  priority: TicketPriority;
}

export interface ChangeTicketStatusRequest {
  status: TicketStatus;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: TicketPriority;
}

export interface CreateTicketResponse {
  ticketId: string;
}

export interface GetSupportQueueRequest {
  pageNumber?: number;
  pageSize?: number;
  status?: TicketStatus;
  priority?: TicketPriority;
  searchTerm?: string;
  assigneeId?: string;
  assignedToMe?: boolean;
  unassignedOnly?: boolean;
  sortBy?: TicketSortBy;
  sortDescending?: boolean;
}

export interface QueueTicketDto {
  id: string;
  title: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdAt: string;
  updatedAt: string;
  createdById: string;
  createdByDisplayName: string;
  createdByImageUrl: string | null;
  assignedAgentId: string | null;
  assignedAgentDisplayName: string | null;
  assignedAgentImageUrl: string | null;
}

export interface TicketDetailsResponse {
  id: string;
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdAt: string;
  updatedAt: string;

  createdById: string;
  createdByDisplayName: string;
  createdByImageUrl: string | null;

  assignedAgentId: string | null;
  assignedAgentDisplayName: string | null;
  assignedAgentImageUrl: string | null;

  activeEscalationId: string | null;

  timeline: TicketTimelineItemDto[];
}

export interface TicketTimelineItemDto {
  id: string;
  type: TicketTimelineItemType;
  isPublic: boolean;

  actorUserId: string | null;
  actorDisplayName: string;
  actorImageUrl: string | null;
  targetDisplayName: string | null;

  createdAt: string;

  content: string | null;

  activityType: TicketActivityType | null;
  details: string | null;
}

export const TicketTimelineItemType = {
  MESSAGE: "Message",
  ACTIVITY: "Activity",
};

export type TicketTimelineItemType =
  (typeof TicketTimelineItemType)[keyof typeof TicketTimelineItemType];

export interface GetMyTicketsRequest {
  pageNumber: number;
  pageSize: number;
  searchTerm: string;
  status?: TicketStatus;
}

export interface GetMyTicketsResponse {
  tickets: PagedList<TicketSummaryDto>;
  statistics: TicketStatisticsDto;
}

export interface TicketSummaryDto {
  id: string;
  title: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdAt: string;
  updatedAt: string;
  assignedAgentId: string | null;
  assignedAgentUsername: string | null;
  assignedAgentImageUrl: string | null;
}

export interface TicketStatisticsDto {
  totalTickets: number;
  openTickets: number;
  activeTickets: number;
  awaitingCustomerResponseTickets: number;
  resolvedTickets: number;
  closedTickets: number;
}

export interface RespondToResolutionRequest {
  isResolved: boolean;
}
