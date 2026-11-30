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

const ASSIGNMENT_OPTIONS: { value: AssignmentFilter; label: string }[] = [
  { value: "all", label: "All tickets" },
  { value: "mine", label: "Assigned to me" },
  { value: "unassigned", label: "Unassigned" },
];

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
      <div className={styles.primaryFiltersContainer}>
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
            <option value="">All priorities</option>

            {Object.values(TicketPriority).map((priority) => (
              <option key={priority} value={priority}>
                {priority}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className={styles.assignmentContainer}>
        <fieldset className={styles.radioGroup} disabled={isLoading}>
          <legend className={styles.hidden}>
            Filter tickets by assignment
          </legend>

          {ASSIGNMENT_OPTIONS.map((option) => {
            const inputId = `assignment-${option.value}`;
            return (
              <div key={option.value} className={styles.radioOption}>
                <input
                  type="radio"
                  id={inputId}
                  name="assignment"
                  value={option.value}
                  checked={assignmentFilter === option.value}
                  onChange={(e) =>
                    onAssignmentChange(e.target.value as AssignmentFilter)
                  }
                  className={styles.assignmentFilter}
                />
                <label htmlFor={inputId} className={styles.radioLabel}>
                  {option.label}
                </label>
              </div>
            );
          })}
        </fieldset>

        <button type="button" onClick={onClearFilters}>
          Clear filters
        </button>
      </div>
    </>
  );
}
