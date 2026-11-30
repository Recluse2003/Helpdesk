import TicketPriorityBadge from "../../../../components/tickets/TicketPriorityBadge/TicketPriorityBadge";
import TicketStatusBadge from "../../../../components/tickets/TicketStatusBadge/TicketStatusBadge";
import TicketUserDisplay from "../../../../components/tickets/TicketUserDisplay/TicketUserDisplay";
import type { QueueTicketDto } from "../../../../services/ticketService";
import { Link } from "react-router";
import { formatDateTime } from "../../../../utils/dateUtils";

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
        <small>#{queueTicket.id}</small>
      </td>

      <td>
        <TicketStatusBadge variant={queueTicket.status} />
      </td>

      <td>
        <TicketPriorityBadge variant={queueTicket.priority} />
      </td>

      <td>
        <TicketUserDisplay
          displayName={queueTicket.createdByDisplayName}
          imageUrl={queueTicket.createdByImageUrl}
        />
      </td>

      <td>
        {queueTicket.assignedAgentDisplayName ? (
          <TicketUserDisplay
            displayName={queueTicket.assignedAgentDisplayName}
            imageUrl={queueTicket.assignedAgentImageUrl}
          />
        ) : (
          <span>Unassigned</span>
        )}
      </td>

      <td>{formatDateTime(queueTicket.updatedAt)}</td>
    </tr>
  );
}
