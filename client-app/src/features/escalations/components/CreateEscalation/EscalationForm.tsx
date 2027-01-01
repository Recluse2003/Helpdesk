import { useState } from "react";
import styles from "./CreateEscalation.module.css";
import { X } from "lucide-react";
import type { RequestEscalationRequest } from "../../types/escalationApiTypes";
import type { AgentSearchResult } from "../../../agents/types/agentTypes";
import AgentSearchBar from "../../../agents/components/AgentSearchBar/AgentSearchBar";
import UserDisplay from "../../../../shared/components/UserDisplay/UserDisplay";
import Button from "../../../../shared/components/Button/Button";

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
    <form className={styles.createForm} onSubmit={onSubmit} noValidate>
      {generalError && (
        <div className={styles.error} role="alert">
          {generalError}
        </div>
      )}

      <div className={styles.formField}>
        <label htmlFor="reason">Reason for escalation</label>

        <textarea
          id="reason"
          name="reason"
          value={formData.reason}
          onChange={handleChange}
          disabled={isLoading}
          className={fieldErrors.reason ? styles.inputError : ""}
        />

        {fieldErrors.reason?.map((error, index) => (
          <p key={index} className={styles.error}>
            {error}
          </p>
        ))}
      </div>

      <div className={styles.formField}>
        <label htmlFor="proposedAgent">
          Proposed new agent{" "}
          <span className={styles.mutedText}>(optional)</span>
        </label>

        {!selectedAgent ? (
          <AgentSearchBar onSelect={handleAgentSelect} />
        ) : (
          <div className={styles.agentSearchResult}>
            <UserDisplay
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
        <Button
          disabled={isLoading}
          isLoading={isLoading}
          loadingChildren={"Submitting request..."}
        >
          Submit request
        </Button>
      </div>
    </form>
  );
}
