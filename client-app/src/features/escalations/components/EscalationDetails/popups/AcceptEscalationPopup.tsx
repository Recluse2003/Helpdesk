import styles from "./EscalationPopup.module.css";
import Popup from "../../../../../shared/components/Popup/Popup";
import { useState } from "react";
import type { AgentSearchResult } from "../../../../agents/types/agentTypes";
import TicketUserDisplay from "../../../../tickets/components/TicketUserDisplay/TicketUserDisplay";
import AgentSearchBar from "../../../../agents/components/AgentSearchBar/AgentSearchBar";
import { X } from "lucide-react";

interface AcceptEscalationPopupProps {
  onClose: () => void;
  onConfirm: (newSupportAgentId: string, responseReason: string) => void;
  proposedAgentId: string | null;
  proposedAgentDisplayName: string | null;
  proposedAgentImageUrl: string | null;
  isLoading: boolean;
}

export default function AcceptEscalationPopup({
  onClose,
  onConfirm,
  proposedAgentId,
  proposedAgentDisplayName,
  proposedAgentImageUrl,
  isLoading,
}: AcceptEscalationPopupProps) {
  const [selectedAgent, setSelectedAgent] = useState<AgentSearchResult | null>(
    proposedAgentId
      ? {
          agentId: proposedAgentId,
          agentDisplayName: proposedAgentDisplayName ?? "Unknown agent",
          agentImageUrl: proposedAgentImageUrl,
        }
      : null,
  );
  const [response, setResponse] = useState<string>("");

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (!selectedAgent || isLoading) return;

    onConfirm(selectedAgent.agentId, response.trim());
  };

  return (
    <Popup onClose={onClose} title="Accept escalation request">
      <form className={styles.popupContent} onSubmit={handleSubmit}>
        <p>
          Are you sure you want to accept this escalation request? You can
          optionally provide a response to the requesting agent.
        </p>

        {!selectedAgent ? (
          <AgentSearchBar onSelect={setSelectedAgent} />
        ) : (
          <div className={styles.agentSearchResult}>
            <TicketUserDisplay
              userId={selectedAgent.agentId}
              displayName={selectedAgent.agentDisplayName}
              imageUrl={selectedAgent.agentImageUrl}
            />

            <button
              type="button"
              onClick={() => setSelectedAgent(null)}
              disabled={isLoading}
              aria-label="Remove selected agent"
            >
              <X size={20} />
            </button>
          </div>
        )}

        <div className={styles.inputGroup}>
          <label htmlFor="escalation-response">Response (optional)</label>

          <textarea
            id="escalation-response"
            value={response}
            onChange={(e) => setResponse(e.target.value)}
            placeholder="Provide an explanation for your decision..."
            rows={4}
            maxLength={1000}
            disabled={isLoading}
          />

          <span className={styles.characterCount}>{response.length}/1000</span>
        </div>

        <div className={styles.actions}>
          <button type="button" onClick={onClose} disabled={isLoading}>
            Cancel
          </button>

          <button type="submit" disabled={isLoading || !selectedAgent}>
            {isLoading ? "Accepting request..." : "Accept request"}
          </button>
        </div>
      </form>
    </Popup>
  );
}
