import { useState } from "react";
import type { RequestEscalationRequest } from "../../../types/escalationApiTypes";
import styles from "../CreateEscalation.module.css";
import type { AgentSearchResult } from "../../../../agents/types/agentTypes";
import AgentSearchBar from "../../../../agents/components/AgentSearchBar/AgentSearchBar";
import TicketUserDisplay from "../../../../tickets/components/TicketUserDisplay/TicketUserDisplay";
import { X } from "lucide-react";

interface EscalationFormProps {
  formData: RequestEscalationRequest;
  setFormData: React.Dispatch<React.SetStateAction<RequestEscalationRequest>>;
  onSubmit: (e: React.FormEvent<HTMLFormElement>) => void;
  isLoading: boolean;
  generalError: string | null;
  fieldErrors: Record<string, string[]>;
  clearFieldError: (field: string) => void;
}

export default function EscalationForm({
  formData,
  setFormData,
  onSubmit,
  isLoading,
  generalError,
  fieldErrors,
  clearFieldError,
}: EscalationFormProps) {
  const [selectedAgent, setSelectedAgent] = useState<AgentSearchResult>();

  function handleChange(
    e: React.ChangeEvent<
      HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement
    >,
  ) {
    const { name, value } = e.target;

    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));

    clearFieldError(name);
  }

  function handleAgentSelect(agent: AgentSearchResult) {
    setSelectedAgent(agent);

    setFormData((prev) => ({
      ...prev,
      proposedRecipientUserId: agent.agentId,
    }));

    clearFieldError("proposedRecipientUserId");
  }

  function handleRemoveAgent() {
    setSelectedAgent(undefined);

    setFormData((prev) => ({
      ...prev,
      proposedRecipientUserId: "",
    }));
  }

  return (
    <form onSubmit={onSubmit} noValidate>
      {generalError && <div role="alert">{generalError}</div>}

      <div className={styles.formField}>
        <label htmlFor="reason">Reason for escalation</label>

        <input
          id="reason"
          name="reason"
          type="text"
          value={formData.reason}
          onChange={handleChange}
          disabled={isLoading}
          className={fieldErrors.reason ? styles.inputError : ""}
        />

        {fieldErrors.reason?.map((error, index) => (
          <p key={index} className={styles.fieldError}>
            {error}
          </p>
        ))}
      </div>

      <div className={styles.formField}>
        <label htmlFor="proposedAgent">Reason for escalation</label>

        {!selectedAgent ? (
          <AgentSearchBar onSelect={handleAgentSelect} />
        ) : (
          <div className={styles.agentSearchResult}>
            <TicketUserDisplay
              userId={selectedAgent.agentId}
              displayName={selectedAgent.agentDisplayName}
              imageUrl={selectedAgent.agentImageUrl}
              email={selectedAgent.agentEmail}
            />

            <button
              type="button"
              disabled={isLoading}
              onClick={handleRemoveAgent}
            >
              <X fontSize={20} />
            </button>
          </div>
        )}
      </div>

      <div className={styles.formActions}>
        <button type="submit" disabled={isLoading}>
          {isLoading ? "Submitting request..." : "Submit request"}
        </button>
      </div>
    </form>
  );
}
