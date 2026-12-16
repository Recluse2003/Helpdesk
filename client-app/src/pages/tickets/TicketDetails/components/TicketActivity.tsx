import type { TicketTimelineItemDto } from "../../../../types/ticketApiTypes";
import { formatTime } from "../../../../utils/dateUtils";
import getActivityDescription from "../../../../utils/ticketActivity";
import styles from "../TicketDetails.module.css";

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
