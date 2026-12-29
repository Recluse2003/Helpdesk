import { useState } from "react";
import type { RequestEscalationRequest } from "../../types/escalationApiTypes";
import EscalationForm from "./components/EscalationForm";
import styles from "./CreateEscalation.module.css";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import { useMutation } from "@tanstack/react-query";
import { requestEscalation } from "../../services/escalationService";

interface CreateEscalationPageProps {
  ticketId: string;
  onSuccess?: (escalationRequestId: string) => void;
}

export default function CreateEscalationPage({
  ticketId,
  onSuccess,
}: CreateEscalationPageProps) {
  const [formData, setFormData] = useState<RequestEscalationRequest>({
    ticketId: ticketId,
    reason: "",
    proposedRecipientUserId: null,
  });

  const {
    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  } = useApiFormErrors();

  const requestEscalationMutation = useMutation({
    mutationFn: requestEscalation,

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: ({ escalationRequestId }) => {
      console.log(escalationRequestId);
      if (onSuccess) onSuccess(escalationRequestId);
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    requestEscalationMutation.mutate(formData);
  }

  const isLoading = requestEscalationMutation.isPending;

  return (
    <div className={styles.content}>
      <h2>Request Escalation</h2>
      <p>
        Describe the reason why you believe the issue should be passed to
        another agent.
      </p>

      <hr />

      <EscalationForm
        formData={formData}
        setFormData={setFormData}
        onSubmit={handleSubmit}
        isLoading={isLoading}
        generalError={generalError}
        fieldErrors={fieldErrors}
        clearFieldError={clearFieldError}
      />
    </div>
  );
}
