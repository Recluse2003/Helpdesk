import TicketPriorityBadge from "../../../../components/tickets/TicketPriorityBadge/TicketPriorityBadge";
import TicketStatusBadge from "../../../../components/tickets/TicketStatusBadge/TicketStatusBadge";
import TicketUserDisplay from "../../../../components/tickets/TicketUserDisplay/TicketUserDisplay";
import type {
  TicketPriority,
  TicketStatus,
} from "../../../../types/ticketTypes";
import { formatDateTime } from "../../../../utils/dateUtils";
import styles from "../TicketDetails.module.css";

interface TicketInfoProps {
  status: TicketStatus;
  priority: TicketPriority;
  createdByDisplayName: string;
  createdByImageUrl: string | null;
  assignedToDisplayName: string | null;
  assignedToImageUrl: string | null;
  createdAt: string;
  updatedAt: string;
}

export default function TicketInfo({
  status,
  priority,
  createdByDisplayName,
  createdByImageUrl,
  assignedToDisplayName,
  assignedToImageUrl,
  createdAt,
  updatedAt,
}: TicketInfoProps) {
  return (
    <section className={styles.ticketInfo}>
      <h2>Ticket details</h2>

      <h3>Status</h3>
      <TicketStatusBadge variant={status} />

      <h3>Priority</h3>
      <TicketPriorityBadge variant={priority} />

      <hr />

      <h3>Requester</h3>
      <TicketUserDisplay
        displayName={createdByDisplayName}
        imageUrl={createdByImageUrl}
      />

      <h3>Assigned To</h3>
      {assignedToDisplayName ? (
        <TicketUserDisplay
          displayName={assignedToDisplayName}
          imageUrl={assignedToImageUrl}
        />
      ) : (
        <span>Unassigned</span>
      )}

      <hr />

      <h3>Created</h3>
      {formatDateTime(createdAt)}

      <h3>Last Updated</h3>
      {formatDateTime(updatedAt)}
    </section>
  );
}
