import TicketPriorityBadge from "../../../components/TicketPriorityBadge/TicketPriorityBadge";
import TicketStatusBadge from "../../../components/TicketStatusBadge/TicketStatusBadge";
import UserDisplay from "../../../../../shared/components/UserDisplay/UserDisplay";
import { Link } from "react-router";
import { formatDateTime } from "../../../../../shared/utils/dateUtils";
import type { QueueTicketDto } from "../../../types/ticketApiTypes";

interface SupportQueueTableRowProps {
  queueTicket: QueueTicketDto;
}

export default function SupportQueueTableRow({
  queueTicket,
}: SupportQueueTableRowProps) {
  return (
    <tr>
      <td>
        <Link to={`/tickets/${queueTicket.id}`}>{queueTicket.title}</Link>
      </td>

      <td>
        <TicketStatusBadge variant={queueTicket.status} />
      </td>

      <td>
        <TicketPriorityBadge variant={queueTicket.priority} />
      </td>

      <td>
        <UserDisplay
          displayName={queueTicket.createdByDisplayName}
          imageUrl={queueTicket.createdByImageUrl}
          userId={queueTicket.createdById}
        />
      </td>

      <td>
        {queueTicket.assignedAgentDisplayName ? (
          <UserDisplay
            displayName={queueTicket.assignedAgentDisplayName}
            imageUrl={queueTicket.assignedAgentImageUrl}
            userId={queueTicket.assignedAgentId}
          />
        ) : (
          <span>Unassigned</span>
        )}
      </td>

      <td>{formatDateTime(queueTicket.updatedAt)}</td>
    </tr>
  );
}
