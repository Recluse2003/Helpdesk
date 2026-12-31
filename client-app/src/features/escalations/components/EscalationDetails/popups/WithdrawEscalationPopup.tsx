import Popup from "../../../../../shared/components/Popup/Popup";
import styles from "./EscalationPopup.module.css";

interface WithdrawEscalationPopupProps {
  onClose: () => void;
  onConfirm: () => void;
  isLoading: boolean;
}

export default function WithdrawEscalationPopup({
  onClose,
  onConfirm,
  isLoading,
}: WithdrawEscalationPopupProps) {
  return (
    <Popup onClose={onClose} title="Withdraw escalation request">
      <div className={styles.popupContent}>
        <p>Are you sure you want to withdraw this escalation request?</p>

        <p>
          The request will no longer be available for an administrator to accept
          or reject.
        </p>

        <div className={styles.popupActions}>
          <button
            type="button"
            className={styles.cancelButton}
            onClick={onClose}
            disabled={isLoading}
          >
            Cancel
          </button>

          <button
            type="button"
            className={styles.withdrawButton}
            onClick={onConfirm}
            disabled={isLoading}
          >
            {isLoading ? "Withdrawing..." : "Withdraw request"}
          </button>
        </div>
      </div>
    </Popup>
  );
}
