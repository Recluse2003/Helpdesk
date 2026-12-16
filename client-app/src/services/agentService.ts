import type { GetAgentDashboardResponse } from "../types/agentTypes";
import { api } from "./api";

export async function getAgentDashboard(): Promise<GetAgentDashboardResponse> {
  const { data } =
    await api.get<GetAgentDashboardResponse>("/agents/dashboard");

  return data;
}
