import { useState } from "react";
import Popup from "../../../../../shared/components/Popup/Popup";
import { Link } from "react-router";
import EscalationRequestDetails from "../../../../escalations/components/EscalationRequestDetails/EscalationRequestDetails";
import CreateEscalationForm from "../../../../escalations/components/CreateEscalationForm/CreateEscalationForm";

interface TicketEscalationProps {
  ticketId: string;
  activeEscalationId: string | null;
  isAssignedAgent: boolean;
  isAdministrator: boolean;
  disabled: boolean;
}

export default function TicketEscalation({
  ticketId,
  activeEscalationId,
  isAssignedAgent,
  isAdministrator,
  disabled,
}: TicketEscalationProps) {
  type EscalationPopup = "create" | "view" | null;

  const [activePopup, setActivePopup] = useState<EscalationPopup>(null);

  if (!isAssignedAgent && !isAdministrator) return null;

  return (
    <section>
      <h2>Escalation</h2>

      {!activeEscalationId && isAssignedAgent && (
        <section>
          <button
            type="button"
            onClick={() => setActivePopup("create")}
            disabled={disabled}
          >
            Create Escalation
          </button>

          {activePopup === "create" && (
            <Popup
              onClose={() => setActivePopup(null)}
              title="Create Escalation"
            >
              <CreateEscalationForm ticketId={ticketId} />
            </Popup>
          )}
        </section>
      )}

      {activeEscalationId && (
        <section>
          <button
            type="button"
            disabled={disabled}
            onClick={() => setActivePopup("view")}
          >
            View Escalation
          </button>

          {activePopup === "view" && (
            <Popup onClose={() => setActivePopup(null)} title="View Escalation">
              <EscalationRequestDetails
                escalationRequestId={activeEscalationId}
              />
            </Popup>
          )}
        </section>
      )}

      {isAdministrator && (
        <Link to={`/escalations?ticketId=${ticketId}`}>
          View escalation requests
        </Link>
      )}
    </section>
  );
}
