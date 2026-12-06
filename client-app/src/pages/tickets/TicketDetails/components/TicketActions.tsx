import { TicketPriority, TicketStatus } from "../../../../types/ticketTypes";
import { ticketStatusLabels } from "../../../../utils/ticketStatusLabels";

interface TicketActionsProps {
  status: TicketStatus;
  priority: TicketPriority;

  canClaim: boolean;
  canAssign: boolean;
  canChangePriority: boolean;

  availableStatuses: TicketStatus[];

  disabled: boolean;

  onClaim: () => Promise<void>;
  onAssign: (agentId: string) => Promise<void>;
  onStatusChange: (status: TicketStatus) => Promise<void>;
  onPriorityChange: (priority: TicketPriority) => Promise<void>;
}

export default function TicketActions({
  status,
  priority,
  canClaim,
  canAssign,
  canChangePriority,
  availableStatuses,
  disabled,
  onClaim,
  onAssign,
  onStatusChange,
  onPriorityChange,
}: TicketActionsProps) {
  return (
    <section>
      <h2>Ticket actions</h2>

      {canClaim && (
        <section>
          <h3>Assignment</h3>
          <button
            type="button"
            disabled={disabled}
            onClick={() => void onClaim()}
          >
            Claim ticket
          </button>
        </section>
      )}

      {canAssign && (
        <section>
          <h3>Assignment</h3>
          {/* TODO: Add agent selector here */}
        </section>
      )}

      {canChangePriority && (
        <section>
          <h3>Priority</h3>
          <select
            value={priority}
            disabled={disabled}
            onChange={(event) =>
              void onPriorityChange(event.target.value as TicketPriority)
            }
          >
            {Object.values(TicketPriority).map((priorityOption) => (
              <option key={priorityOption} value={priorityOption}>
                {priorityOption}
              </option>
            ))}
          </select>
        </section>
      )}

      {availableStatuses.length > 0 && (
        <section>
          <h3>Status</h3>

          {availableStatuses.map((newStatus) => (
            <button
              key={newStatus}
              type="button"
              disabled={disabled}
              onClick={() => void onStatusChange(newStatus)}
            >
              {getStatusActionLabel(status, newStatus)}
            </button>
          ))}
        </section>
      )}
    </section>
  );
}

function getStatusActionLabel(
  currentStatus: TicketStatus,
  newStatus: TicketStatus,
): string {
  if (newStatus === TicketStatus.CLOSED) {
    return "Close ticket";
  }

  if (
    currentStatus === TicketStatus.CLOSED &&
    newStatus === TicketStatus.ACTIVE
  ) {
    return "Reopen ticket";
  }

  if (newStatus === TicketStatus.ACTIVE) {
    return "Set active";
  }

  return `Set ${ticketStatusLabels[newStatus].toLowerCase()}`;
}
