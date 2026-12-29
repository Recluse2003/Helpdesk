import type { EscalationRequestStatus } from "../../types/escalationTypes";
import styles from "./EscalationStatusBadge.module.css";

interface EscalationStatusBadgeProps {
  variant: EscalationRequestStatus;
}

export default function EscalationStatusBadge({
  variant,
}: EscalationStatusBadgeProps) {
  return (
    <span className={`${styles.badge} ${styles[variant]}`}>{variant}</span>
  );
}
