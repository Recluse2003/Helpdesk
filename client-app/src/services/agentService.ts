import type {
  AgentSearchResult,
  GetAgentDashboardResponse,
  SearchAgentsRequest,
} from "../types/agentTypes";
import { api } from "./api";

export async function getAgentDashboard(): Promise<GetAgentDashboardResponse> {
  const { data } =
    await api.get<GetAgentDashboardResponse>("/agents/dashboard");

  return data;
}

export async function searchAgents(
  request: SearchAgentsRequest,
): Promise<AgentSearchResult[]> {
  const { data } = await api.get<AgentSearchResult[]>("/agents", {
    params: request,
  });

  return data;
}
