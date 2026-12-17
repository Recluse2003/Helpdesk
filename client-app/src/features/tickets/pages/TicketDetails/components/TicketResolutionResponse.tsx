import { useState } from "react";
import styles from "../TicketDetails.module.css";

interface TicketResolutionResponseProps {
    onRespond: (isResolved: boolean) => Promise<void>;
}

export default function TicketResolutionResponse({ onRespond }: TicketResolutionResponseProps) {
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    async function handleResponse(isResolved: boolean) {
        setIsSubmitting(true);
        setError(null);

        try {
            await onRespond(isResolved);
        } catch {
            setError("Unable to submit your response. Please try again.");
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <section className={styles.resolutionResponse}>
            <h3>Has your issue been resolved?</h3>

            <p>
                Please let us know whether the solution provided has fixed your issue.
            </p>

            {error && <p role="alert">{error}</p>}

            <div className={styles.actions}>
                <button
                    type="button"
                    disabled={isSubmitting}
                    onClick={() => handleResponse(true)}
                >
                    Yes, it's resolved
                </button>

                <button
                    type="button"
                    disabled={isSubmitting}
                    onClick={() => handleResponse(false)}
                >
                    No, it's not resolved
                </button>
            </div>
        </section>
    );
}