import { Link } from "react-router";
import type { AgentRecentActivityDto } from "../../../../services/agentService";
import { formatDateTime } from "../../../../utils/dateUtils";
import styles from "../AgentDashboard.module.css";
import getActivityDescription from "../../../../utils/ticketActivity";

interface AgentDashboardRecentActivitiesProps {
  recentActivities: AgentRecentActivityDto[];
}

export default function AgentDashboardRecentActivities({
  recentActivities,
}: AgentDashboardRecentActivitiesProps) {
  return (
    <section className={styles.recentActivities}>
      <div className={styles.sectionHeader}>
        <h2>Recent activity</h2>
      </div>

      {recentActivities.length === 0 ? (
        <p className={styles.emptyMessage}>No recent activity to display.</p>
      ) : (
        <div className={styles.activityList}>
          {recentActivities.map((activity, index) => (
            <article
              key={`${activity.ticketId}-${activity.createdAt}-${index}`}
              className={styles.activityItem}
            >
              <div className={styles.activityIndicator} />

              <div className={styles.activityContent}>
                <p className={styles.activityDescription}>
                  {getActivityDescription(activity)}
                </p>

                <Link
                  to={`/tickets/${activity.ticketId}`}
                  className={styles.activityTicket}
                >
                  {activity.ticketTitle}
                </Link>

                {activity.details && (
                  <p className={styles.activityDetails}>{activity.details}</p>
                )}

                <span className={styles.activityTime}>
                  {formatDateTime(activity.createdAt)}
                </span>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  );
}
