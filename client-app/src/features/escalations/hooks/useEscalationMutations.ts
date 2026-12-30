import { useMutation } from "@tanstack/react-query";
import { useApiFormErrors } from "../../../shared/hooks/useApiFormErrors";
import { requestEscalation } from "../services/escalationService";

interface UseEscalationMutationsOptions {
  onEscalationRequested?: (escalationRequestId: string) => void;
}

export default function useEscalationMutations({
  onEscalationRequested,
}: UseEscalationMutationsOptions = {}) {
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
      onEscalationRequested?.(escalationRequestId);
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  return {
    requestEscalationMutation,

    generalError,
    fieldErrors,
    clearFieldError,
    clearAllErrors,
  };
}
