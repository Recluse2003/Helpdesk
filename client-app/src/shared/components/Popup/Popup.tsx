import type { ReactNode } from "react";
import styles from "./Popup.module.css";
import { X } from "lucide-react";

interface PopupProps {
  title?: string;
  onClose: () => void;
  children: ReactNode;
}

export default function Popup({ title, onClose, children }: PopupProps) {
  return (
    <div className={styles.overlay} onClick={onClose}>
      <div
        className={styles.popupContainer}
        onClick={(e) => e.stopPropagation()}
      >
        <div className={styles.popupHeader}>
          {title && <h2>{title}</h2>}

          <button
            type="button"
            onClick={onClose}
            className={styles.popupCloseButton}
            aria-label="Close dialog"
          >
            <X size={20} />
          </button>
        </div>

        <hr />

        <div className={styles.popupContent}>{children}</div>
      </div>
    </div>
  );
}
