import { useState } from "react";
import Popup from "../../../../../shared/components/Popup/Popup";
import { Link } from "react-router";
import EscalationDetailsPage from "../../../../escalations/components/EscalationDetails/EscalationRequestDetails";
import CreateEscalationPage from "../../../../escalations/components/CreateEscalation/CreateEscalationPage";

interface TicketEscalationProps {
  ticketId: string;
  onEscalationRequested?: (escalationRequestId: string) => void;
  activeEscalationId: string | null;
  isAssignedAgent: boolean;
  isAdministrator: boolean;
  disabled: boolean;
}

export default function TicketEscalation({
  ticketId,
  onEscalationRequested,
  activeEscalationId,
  isAssignedAgent,
  isAdministrator,
  disabled,
}: TicketEscalationProps) {
  type EscalationPopup = "create" | "view" | null;

  const [activePopup, setActivePopup] = useState<EscalationPopup>(null);

  function handleEscalationRequested(escalationRequestId: string) {
    setActivePopup("view");
    onEscalationRequested?.(escalationRequestId);
  }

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
              title="Create escalation request"
            >
              <CreateEscalationPage
                ticketId={ticketId}
                onSuccess={handleEscalationRequested}
              />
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
            <Popup
              onClose={() => setActivePopup(null)}
              title="View escalation request"
            >
              <EscalationDetailsPage
                escalationRequestId={activeEscalationId}
                isRequester={isAssignedAgent}
                isAdmin={isAdministrator}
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
