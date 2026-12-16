import { ChevronUp, ChevronDown } from "lucide-react";
import {
} from "../../../../services/ticketService";
import SupportQueueTableRow from "./SupportQueueTableRow";
import styles from "../SupportQueue.module.css";
import type { QueueTicketDto } from "../../../../types/ticketApiTypes";
import { TicketSortBy } from "../../../../types/ticketTypes";

interface SupportQueueTableProps {
  queueTickets: QueueTicketDto[] | undefined;
  sortBy: TicketSortBy;
  sortDescending: boolean;
  onSortBy: (value: TicketSortBy) => void;
  onSortDescending: (value: boolean) => void;
}

export default function SupportQueueTable({
  queueTickets,
  sortBy,
  sortDescending,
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
    <div className={styles.tableContainer}>
      <table className={styles.table}>
        <thead>
          <tr>
            <th>
              <button
                className={styles.sortButton}
                onClick={() => handleSort(TicketSortBy.TITLE)}
              >
                Ticket
                {sortBy === TicketSortBy.TITLE &&
                  (sortDescending ? <ChevronDown /> : <ChevronUp />)}
              </button>
            </th>

            <th>
              <button
                className={styles.sortButton}
                onClick={() => handleSort(TicketSortBy.STATUS)}
              >
                Status
                {sortBy === TicketSortBy.STATUS &&
                  (sortDescending ? <ChevronDown /> : <ChevronUp />)}
              </button>
            </th>

            <th>
              <button
                className={styles.sortButton}
                onClick={() => handleSort(TicketSortBy.PRIORITY)}
              >
                Priority
                {sortBy === TicketSortBy.PRIORITY &&
                  (sortDescending ? <ChevronDown /> : <ChevronUp />)}
              </button>
            </th>

            <th>Requester</th>
            <th>Assigned To</th>

            <th>
              <button
                className={styles.sortButton}
                onClick={() => handleSort(TicketSortBy.UPDATED_AT)}
              >
                Updated
                {sortBy === TicketSortBy.UPDATED_AT &&
                  (sortDescending ? <ChevronDown /> : <ChevronUp />)}
              </button>
            </th>
          </tr>
        </thead>

        <tbody>
          {queueTickets?.map((queueTicket: QueueTicketDto) => (
            <SupportQueueTableRow
              key={queueTicket.id}
              queueTicket={queueTicket}
            />
          ))}
        </tbody>
      </table>
    </div>
  );
}
