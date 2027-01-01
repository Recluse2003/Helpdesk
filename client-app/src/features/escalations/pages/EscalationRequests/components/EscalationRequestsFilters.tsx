import Button from "../../../../../shared/components/Button/Button";
import { EscalationRequestStatus } from "../../../types/escalationTypes";
import styles from "../EscalationRequests.module.css";

interface EscalationRequestsFiltersProps {
  status?: EscalationRequestStatus;
  onStatusChange: (value?: EscalationRequestStatus) => void;
  onClearFilters: () => void;
}

export default function EscalationRequestsFilters({
  status,
  onStatusChange,
  onClearFilters,
}: EscalationRequestsFiltersProps) {
  return (
    <div className={styles.filtersContainer}>
      <div className={styles.filterContainer}>
        <label htmlFor="status" className={styles.hidden}>
          Filter escalation requests by status
        </label>

        <select
          id="status"
          name="status"
          value={status ?? ""}
          onChange={(e) =>
            onStatusChange(
              e.target.value === ""
                ? undefined
                : (e.target.value as EscalationRequestStatus),
            )
          }
          className={styles.filter}
        >
          <option value="">All statuses</option>

          {Object.values(EscalationRequestStatus).map((status) => (
            <option key={status} value={status}>
              {status}
            </option>
          ))}
        </select>

        <Button size={"small"} onClick={onClearFilters}>
          Clear filters
        </Button>
      </div>
    </div>
  );
}
