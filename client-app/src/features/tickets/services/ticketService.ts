import type { PagedList } from "../../../shared/types/commonTypes";
import type {
  AddTicketMessageRequest,
  AssignTicketRequest,
  ChangeTicketPriorityRequest,
  ChangeTicketStatusRequest,
  CreateTicketRequest,
  CreateTicketResponse,
  GetMyTicketsRequest,
  GetMyTicketsResponse,
  GetSupportQueueRequest,
  QueueTicketDto,
  RespondToResolutionRequest,
  TicketDetailsResponse,
} from "../types/ticketApiTypes";

import { api } from "../../../shared/services/api";

export async function addTicketMessage(
  ticketId: string,
  request: AddTicketMessageRequest,
): Promise<void> {
  await api.post(`/tickets/${ticketId}/message`, request);
}

export async function assignTicket(
  ticketId: string,
  request: AssignTicketRequest,
): Promise<void> {
  await api.post(`/tickets/${ticketId}/assign`, request);
}

export async function changeTicketPriority(
  ticketId: string,
  request: ChangeTicketPriorityRequest,
): Promise<void> {
  await api.patch(`/tickets/${ticketId}/priority`, request);
}

export async function changeTicketStatus(
  ticketId: string,
  request: ChangeTicketStatusRequest,
): Promise<void> {
  await api.patch(`/tickets/${ticketId}/status`, request);
}

export async function claimTicket(ticketId: string): Promise<void> {
  await api.post(`/tickets/${ticketId}/claim`);
}

export async function createTicket(
  request: CreateTicketRequest,
): Promise<CreateTicketResponse> {
  const { data } = await api.post<CreateTicketResponse>("/tickets", request);

  return data;
}

export async function getSupportQueue(
  request: GetSupportQueueRequest,
): Promise<PagedList<QueueTicketDto>> {
  const { data } = await api.get<PagedList<QueueTicketDto>>("/tickets/queue", {
    params: request,
  });

  return data;
}

export async function getTicketDetails(
  ticketId: string,
): Promise<TicketDetailsResponse> {
  const { data } = await api.get<TicketDetailsResponse>(`/tickets/${ticketId}`);

  return data;
}

export async function getMyTickets(
  request: GetMyTicketsRequest,
): Promise<GetMyTicketsResponse> {
  const { data } = await api.get<GetMyTicketsResponse>("/tickets/me", {
    params: {
      pageNumber: request.pageNumber,
      pageSize: request.pageSize,
      searchTerm: request.searchTerm,
      status: request.status,
    },
  });

  return data;
}

export async function respondToResolution(
  ticketId: string,
  request: RespondToResolutionRequest,
): Promise<void> {
  await api.post(`/tickets/${ticketId}/resolution-response`, request);
}
