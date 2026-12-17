import { formatDateTime } from "../../../../../shared/utils/dateUtils";
import styles from "../TicketDetails.module.css";

export interface TicketHeaderProps {
  title: string;
  creatorName: string;
  createdAt: string;
}

export default function TicketHeader({
  title,
  creatorName,
  createdAt,
}: TicketHeaderProps) {
  return (
    <header className={styles.header}>
      <h1>{title}</h1>
      <p>
        Created by {creatorName} · {formatDateTime(createdAt)}
      </p>
    </header>
  );
}
