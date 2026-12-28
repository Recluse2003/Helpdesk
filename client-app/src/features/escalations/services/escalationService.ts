import { api } from "../../../shared/services/api";
import type { PagedList } from "../../../shared/types/commonTypes";
import type {
  AcceptEscalationRequest,
  EscalationRequestDetailsDto,
  EscalationRequestDto,
  GetEscalationsRequest,
  RejectEscalationRequest,
  RequestEscalationRequest,
  RequestEscalationResponse,
} from "../types/escalationApiTypes";

export async function acceptEscalation(
  escalationRequestId: string,
  request: AcceptEscalationRequest,
): Promise<void> {
  await api.post(`/escalations/${escalationRequestId}/accept`, request);
}

export async function getEscalationDetails(
  escalationRequestId: string,
): Promise<EscalationRequestDetailsDto> {
  const { data } = await api.get<EscalationRequestDetailsDto>(
    `/escalations/${escalationRequestId}`,
  );

  return data;
}

export async function getEscalations(
  request: GetEscalationsRequest,
): Promise<PagedList<EscalationRequestDto>> {
  const { data } = await api.get<PagedList<EscalationRequestDto>>(
    `/escalations`,
    {
      params: request,
    },
  );

  return data;
}

export async function rejectEscalation(
  escalationRequestId: string,
  request: RejectEscalationRequest,
): Promise<void> {
  await api.post(`/escalations/${escalationRequestId}/reject`, request);
}

export async function requestEscalation(
  request: RequestEscalationRequest,
): Promise<RequestEscalationResponse> {
  const { data } = await api.post<RequestEscalationResponse>(
    `/escalations`,
    request,
  );

  return data;
}

export async function withdrawEscalation(
  escalationRequestId: string,
): Promise<void> {
  await api.post(`/escalations/${escalationRequestId}/withdraw`);
}
