import { ChevronUp, ChevronDown, ArrowDown, ArrowUp } from "lucide-react";
import {
  TicketSortBy,
  type QueueTicketDto,
} from "../../../../services/ticketService";
import SupportQueueTableRow from "./SupportQueueTableRow";

interface SupportQueueTableProps {
  queueTickets: QueueTicketDto[] | undefined;
  sortBy: TicketSortBy;
  sortDescending: boolean;
  isLoading: boolean;
  onSortBy: (value: TicketSortBy) => void;
  onSortDescending: (value: boolean) => void;
}

export default function SupportQueueTable({
  queueTickets,
  sortBy,
  sortDescending,
  isLoading,
  onSortBy,
  onSortDescending,
}: SupportQueueTableProps) {
  function handleSort(column: TicketSortBy) {
    if (sortBy === column) {
      onSortDescending(!sortDescending);
    } else {
      onSortBy(column);
      onSortDescending(true);
    }
  }

  return (
    <table>
      <tr>
        <th>
          <button onClick={() => handleSort(TicketSortBy.TITLE)}>
            Ticket
            {sortBy === TicketSortBy.TITLE &&
              (sortDescending ? <ArrowDown /> : <ArrowUp />)}
          </button>
        </th>

        <th>
          <button onClick={() => handleSort(TicketSortBy.STATUS)}>
            Status
            {sortBy === TicketSortBy.STATUS &&
              (sortDescending ? <ArrowDown /> : <ArrowUp />)}
          </button>
        </th>

        <th>
          <button onClick={() => handleSort(TicketSortBy.PRIORITY)}>
            Priority
            {sortBy === TicketSortBy.PRIORITY &&
              (sortDescending ? <ArrowDown /> : <ArrowUp />)}
          </button>
        </th>

        <th>Requester</th>
        <th>Assigned To</th>

        <th>
          <button onClick={() => handleSort(TicketSortBy.UPDATED_AT)}>
            Last Updated
            {sortBy === TicketSortBy.UPDATED_AT &&
              (sortDescending ? <ArrowDown /> : <ArrowUp />)}
          </button>
        </th>
      </tr>

      {queueTickets?.map((queueTicket: QueueTicketDto) => (
        <SupportQueueTableRow key={queueTicket.id} queueTicket={queueTicket} />
      ))}
    </table>
  );
}
