import type { EscalationRequestStatus } from "./escalationTypes";

export interface AcceptEscalationRequest {
  newSupportAgentId: string;
  responseReason?: string | null;
}

export interface EscalationRequestDetailsDto {
  id: string;
  ticketId: string;
  ticketTitle: string;

  requestedByUserId: string;
  requestedByDisplayName: string;
  requestedByImageUrl: string | null;

  proposedRecipientUserId: string | null;
  proposedRecipientDisplayName: string | null;
  proposedRecipientImageUrl: string | null;

  reason: string;

  status: EscalationRequestStatus;

  respondedByUserId: string | null;
  respondedByDisplayName: string | null;
  respondedByImageUrl: string | null;

  newSupportAgentId: string | null;
  newSupportAgentDisplayName: string | null;
  newSupportAgentImageUrl: string | null;

  responseReason: string | null;

  createdAt: string;
  respondedAt: string | null;
}

export interface GetEscalationsRequest {
  pageNumber: number;
  pageSize: number;
  status?: EscalationRequestStatus | null;
  ticketId?: string | null;
  requestedByUserId?: string | null;
}

export interface EscalationRequestDto {
  id: string;
  ticketId: string;
  ticketTitle: string;

  requestedByUserId: string;
  requestedByDisplayName: string;
  requestedByImageUrl: string | null;

  proposedRecipientUserId: string | null;
  proposedRecipientDisplayName: string | null;
  proposedRecipientImageUrl: string | null;

  status: EscalationRequestStatus;
  createdAt: string;
  respondedAt: string | null;
}

export interface RejectEscalationRequest {
  responseReason?: string | null;
}

export interface RequestEscalationRequest {
  reason: string;
  ticketId: string;
  proposedRecipientUserId?: string | null;
}

export interface RequestEscalationResponse {
  escalationRequestId: string;
}
