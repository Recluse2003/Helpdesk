import { Search, X } from "lucide-react";
import { TicketPriority, TicketStatus } from "../../../../types/ticketTypes";
import type { AssignmentFilter } from "../SupportQueuePage";
import styles from "../SupportQueue.module.css";
import { ticketStatusLabels } from "../../../../utils/ticketStatusLabels";

interface SupportQueueFiltersProps {
  status?: TicketStatus;
  priority?: TicketPriority;
  searchTerm: string;
  assignmentFilter: AssignmentFilter;
  isLoading: boolean;

  onStatusChange: (value?: TicketStatus) => void;
  onPriorityChange: (value?: TicketPriority) => void;
  onSearchChange: (value: string) => void;
  onAssignmentChange: (value: AssignmentFilter) => void;
  onClearFilters: () => void;
}

export default function SupportQueueFilters({
  status,
  priority,
  searchTerm,
  assignmentFilter,
  isLoading,
  onStatusChange,
  onPriorityChange,
  onSearchChange,
  onAssignmentChange,
  onClearFilters,
}: SupportQueueFiltersProps) {
  return (
    <>
      <div className={styles.searchContainer}>
        <label htmlFor="search" className={styles.hidden}>
          Filter tickets by search term
        </label>

        <Search size={18} />

        <input
          id="search"
          name="search"
          type="search"
          value={searchTerm}
          onChange={(e) => onSearchChange(e.target.value)}
          disabled={isLoading}
          placeholder="Search tickets..."
          aria-label="Search tickets"
        />

        {searchTerm && (
          <button
            type="button"
            onClick={() => onSearchChange("")}
            disabled={isLoading}
            aria-label="Clear search"
          >
            <X size={18} />
          </button>
        )}
      </div>

      <div className={styles.filterContainer}>
        <label htmlFor="status" className={styles.hidden}>
          Filter tickets by status
        </label>

        <select
          id="status"
          name="status"
          value={status ?? ""}
          onChange={(e) =>
            onStatusChange(
              e.target.value === ""
                ? undefined
                : (e.target.value as TicketStatus),
            )
          }
          disabled={isLoading}
          className={styles.filter}
        >
          <option value="">All statuses</option>

          {Object.values(TicketStatus).map((status) => (
            <option key={status} value={status}>
              {ticketStatusLabels[status]}
            </option>
          ))}
        </select>

        <label htmlFor="priority" className={styles.hidden}>
          Filter tickets by priority
        </label>

        <select
          id="priority"
          name="priority"
          value={priority ?? ""}
          onChange={(e) =>
            onPriorityChange(
              e.target.value === ""
                ? undefined
                : (e.target.value as TicketPriority),
            )
          }
          disabled={isLoading}
          className={styles.filter}
        >
          <option value="">All statuses</option>

          {Object.values(TicketPriority).map((priority) => (
            <option key={priority} value={priority}>
              {priority}
            </option>
          ))}
        </select>
      </div>

      <div className={styles.assignmentContainer}>
        <label htmlFor="assignment" className={styles.hidden}>
          Filter tickets by assignment
        </label>

        <select
          id="assignment"
          name="assignment"
          value={assignmentFilter}
          onChange={(e) =>
            onAssignmentChange(e.target.value as AssignmentFilter)
          }
          disabled={isLoading}
          className={styles.assignmentFilter}
        >
          <option value="all">All tickets</option>
          <option value="mine">Assigned to me</option>
          <option value="unassigned">Unassigned</option>
        </select>

        <button type="button" onClick={onClearFilters}>
          Clear filters
        </button>
      </div>
    </>
  );
}
