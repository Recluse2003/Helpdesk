import { useState } from "react";
import Popup from "../../../../../shared/components/Popup/Popup";
import styles from "./EscalationPopup.module.css";

interface RejectEscalationPopupProps {
  onClose: () => void;
  onConfirm: (responseReason: string) => void;
  isLoading: boolean;
}

export default function RejectEscalationPopup({
  onClose,
  onConfirm,
  isLoading,
}: RejectEscalationPopupProps) {
  const [response, setResponse] = useState<string>("");

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    onConfirm(response.trim());
  };

  return (
    <Popup onClose={onClose} title="Reject escalation request">
      <form className={styles.popupContent} onSubmit={handleSubmit}>
        <p>
          Are you sure you want to reject this escalation request? Please
          explain why.
        </p>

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

          <button type="submit" disabled={isLoading}>
            {isLoading ? "Rejecting request..." : "Reject request"}
          </button>
        </div>
      </form>
    </Popup>
  );
}
