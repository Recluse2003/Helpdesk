import styles from "../EscalationRequests.module.css";
import type { EscalationRequestDto } from "../../../types/escalationApiTypes";
import EscalationRequestsTableRow from "./EscalationRequestsTableRow";

interface EscalationRequestsTable {
  escalationRequests: EscalationRequestDto[] | undefined;
}

export default function EscalationRequestsTable({
  escalationRequests,
}: EscalationRequestsTable) {
  return (
    <div className={styles.tableContainer}>
      <table className={styles.table}>
        <thead>
          <tr>
            <th>Ticket title</th>
            <th>Requested by</th>
            <th>Proposed agent</th>
            <th>Status</th>
            <th>Created at</th>
            <th>Responded at</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {escalationRequests?.map(
            (escalationRequest: EscalationRequestDto) => (
              <EscalationRequestsTableRow
                key={escalationRequest.id}
                escalationRequest={escalationRequest}
              />
            ),
          )}
        </tbody>
      </table>
    </div>
  );
}
