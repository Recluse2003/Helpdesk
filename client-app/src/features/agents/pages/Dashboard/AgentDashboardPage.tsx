import { useEffect, useState } from "react";
import styles from "./AgentDashboard.module.css";
import AgentDashboardStatistics from "./components/AgentDashboardStatistics";
import { getAgentDashboard } from "../../services/agentService";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import AgentDashboardRecentActivities from "./components/AgentDashboardRecentActivities";
import AgentDashboardTickets from "./components/AgentDashboardTickets";
import type { GetAgentDashboardResponse } from "../../types/agentTypes";

export default function AgentDashboardPage() {
  const [dashboardData, setDashboardData] =
    useState<GetAgentDashboardResponse | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);

  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  useEffect(() => {
    async function fetchDashboard() {
      clearAllErrors();
      setIsLoading(true);

      try {
        const response = await getAgentDashboard();
        setDashboardData(response);
      } catch (err: unknown) {
        handleApiError(err);
      } finally {
        setIsLoading(false);
      }
    }

    fetchDashboard();
  }, [clearAllErrors, handleApiError]);

  return (
    <div className={styles.container}>
      <header className={styles.header}>
        <h1>Dashboard</h1>
        <p>Here's what's happening with your tickets today.</p>
      </header>

      <hr />

      {generalError ? (
        <p className={styles.errorMessage}>{generalError}</p>
      ) : (
        <div className={styles.mainContent}>
          <AgentDashboardStatistics
            assignedTicketCount={dashboardData?.assignedTicketCount ?? 0}
            unassignedTicketCount={dashboardData?.unassignedTicketCount ?? 0}
            awaitingCustomerResponseCount={
              dashboardData?.awaitingCustomerResponseCount ?? 0
            }
            isLoading={isLoading}
          />

          <AgentDashboardRecentActivities
            recentActivities={dashboardData?.recentActivities ?? []}
          />

          <AgentDashboardTickets
            tickets={dashboardData?.ticketsNeedingAttention ?? []}
          />
        </div>
      )}
    </div>
  );
}
