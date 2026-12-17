import type { TicketTimelineItemDto } from "../../../types/ticketApiTypes";
import { formatTime } from "../../../../../shared/utils/dateUtils";
import styles from "../TicketDetails.module.css";
import getActivityDescription from "../../../utils/ticketActivity";

interface TicketActivityProps {
  activity: TicketTimelineItemDto;
}

export default function TicketActivity({ activity }: TicketActivityProps) {
  return (
    <div className={styles.ticketActivity}>
      {getActivityDescription(activity)} · {formatTime(activity.createdAt)}
    </div>
  );
}
