import { useEffect } from "react";
import styles from "./AgentDashboard.module.css";
import AgentDashboardStatistics from "./components/AgentDashboardStatistics";
import { getAgentDashboard } from "../../services/agentService";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import AgentDashboardRecentActivities from "./components/AgentDashboardRecentActivities";
import AgentDashboardTickets from "./components/AgentDashboardTickets";
import { useQuery } from "@tanstack/react-query";

export default function AgentDashboardPage() {
  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  const {
    data: dashboardData,
    isPending,
    error,
  } = useQuery({
    queryKey: ["agentDashboard"],
    queryFn: () => getAgentDashboard(),
  });

  useEffect(() => {
    if (error) {
      handleApiError(error);
    } else {
      clearAllErrors();
    }
  }, [error, handleApiError, clearAllErrors]);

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
            isLoading={isPending}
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
