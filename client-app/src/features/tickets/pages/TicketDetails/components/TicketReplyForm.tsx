import { useState } from "react";
import styles from "../TicketDetails.module.css";

interface TicketReplyFormProps {
  onSubmit: (content: string, isPublic: boolean) => Promise<void>;
  disabled: boolean;
  canSendPublic: boolean;
  showVisibilitySelector: boolean;
}

export default function TicketReplyForm({
  onSubmit,
  disabled,
  canSendPublic,
  showVisibilitySelector,
}: TicketReplyFormProps) {
  const [content, setContent] = useState("");
  const [isPublic, setIsPublic] = useState(canSendPublic);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (!content.trim() || isSubmitting) return;

    setIsSubmitting(true);

    try {
      await onSubmit(content.trim(), isPublic);
      setContent("");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className={styles.replyForm}>
      <h2>Write a reply</h2>

      <form onSubmit={handleSubmit}>
        <div className={styles.replyField}>
          <textarea
            id="message"
            name="message"
            value={content}
            placeholder="Write your messages here..."
            onChange={(event) => setContent(event.target.value)}
            disabled={disabled || isSubmitting}
          />
        </div>

        <div className={styles.replyFormFooter}>
          {showVisibilitySelector && (
            <fieldset className={styles.replyVisibilitySelector}>
              <label
                className={`${styles.visibilityOption} ${
                  isPublic ? styles.selected : ""
                }`}
              >
                <input
                  type="radio"
                  name="visibility"
                  checked={isPublic}
                  onChange={() => setIsPublic(true)}
                  disabled={!canSendPublic || disabled || isSubmitting}
                />
                Public reply
              </label>

              <label
                className={`${styles.visibilityOption} ${
                  !isPublic ? styles.selected : ""
                }`}
              >
                <input
                  type="radio"
                  name="visibility"
                  checked={!isPublic}
                  onChange={() => setIsPublic(false)}
                  disabled={disabled || isSubmitting}
                />
                Internal note
              </label>
            </fieldset>
          )}

          <button
            type="submit"
            disabled={!content.trim() || disabled || isSubmitting}
            className={styles.replyButton}
          >
            {isSubmitting ? "Sending..." : "Send reply"}
          </button>
        </div>
      </form>
    </div>
  );
}
