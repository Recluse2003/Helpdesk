import { Lock } from "lucide-react";
import TicketUserDisplay from "../../../../components/tickets/TicketUserDisplay/TicketUserDisplay";
import { formatTime } from "../../../../utils/dateUtils";
import styles from "../TicketDetails.module.css";
import type { TicketTimelineItemDto } from "../../../../types/ticketApiTypes";

interface TicketMessageProps {
  message: TicketTimelineItemDto;
}

export default function TicketMessage({ message }: TicketMessageProps) {
  return (
    <div
      className={`${styles.ticketMessage} ${
        !message.isPublic ? styles.internalNote : ""
      }`}
    >
      <div className={styles.ticketMessageHeader}>
        <TicketUserDisplay
          displayName={message.actorDisplayName}
          imageUrl={message.actorImageUrl}
          userId={message.actorUserId}
        />

        <span className={styles.ticketMessageTime}>
          {formatTime(message.createdAt)}
        </span>
      </div>

      {!message.isPublic && (
        <div className={styles.internalNoteLabel}>
          <Lock size={12} />
          <span>Internal note</span>
        </div>
      )}

      <p>{message.content}</p>
    </div>
  );
}
