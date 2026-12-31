import type {
  TicketActivityType,
  TicketPriority,
  TicketStatus,
} from "../../tickets/types/ticketTypes";

export interface GetAgentDashboardResponse {
  assignedTicketCount: number;
  unassignedTicketCount: number;
  awaitingCustomerResponseCount: number;
  ticketsNeedingAttention: AgentDashboardTicketDto[];
  recentActivities: AgentRecentActivityDto[];
}

export interface AgentDashboardTicketDto {
  id: string;
  title: string;
  priority: TicketPriority;
  status: TicketStatus;
  createdAt: string;
  updatedAt: string;
  customerId: string;
  customerDisplayName: string;
  customerImageUrl: string | null;
}

export interface AgentRecentActivityDto {
  ticketId: string;
  ticketTitle: string;
  activityType: TicketActivityType;
  details: string | null;
  createdAt: string;
  actorUserId: string | null;
  actorDisplayName: string | null;
  targetUserId: string | null;
  targetDisplayName: string | null;
}

export interface SearchAgentsRequest {
  searchTerm: string;
}

export interface AgentSearchResult {
  agentId: string;
  agentDisplayName: string;
  agentEmail?: string | null;
  agentImageUrl: string | null;
}
