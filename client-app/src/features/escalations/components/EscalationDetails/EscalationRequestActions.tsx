import styles from "./EscalationRequestActions.module.css";

interface EscalationRequestActionsProps {
  canWithdraw: boolean;
  canRespond: boolean;
  onWithdraw: () => void;
  onAccept: () => void;
  onReject: () => void;
  isLoading?: boolean;
}

export default function EscalationRequestActions({
  canWithdraw,
  canRespond,
  onWithdraw,
  onAccept,
  onReject,
  isLoading,
}: EscalationRequestActionsProps) {
  return (
    <div className={styles.actionsContainer} aria-busy={isLoading}>
      {canWithdraw && (
        <button
          type="button"
          className={styles.withdrawButton}
          onClick={onWithdraw}
          disabled={isLoading}
        >
          Withdraw request
        </button>
      )}

      {canRespond && (
        <>
          <button
            type="button"
            className={styles.acceptButton}
            onClick={onAccept}
            disabled={isLoading}
          >
            Accept
          </button>

          <button
            type="button"
            className={styles.rejectButton}
            onClick={onReject}
            disabled={isLoading}
          >
            Reject
          </button>
        </>
      )}
    </div>
  );
}
