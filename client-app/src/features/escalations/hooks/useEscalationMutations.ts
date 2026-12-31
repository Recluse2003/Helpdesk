import { useMutation } from "@tanstack/react-query";
import { useApiFormErrors } from "../../../shared/hooks/useApiFormErrors";
import {
  acceptEscalation,
  rejectEscalation,
  requestEscalation,
  withdrawEscalation,
} from "../services/escalationService";
import type {
  AcceptEscalationRequest,
  RejectEscalationRequest,
} from "../types/escalationApiTypes";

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

  const acceptEscalationMutation = useMutation({
    mutationFn: ({
      escalationRequestId,
      request,
    }: {
      escalationRequestId: string;
      request: AcceptEscalationRequest;
    }) => acceptEscalation(escalationRequestId, request),

    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  const rejectEscalationMutation = useMutation({
    mutationFn: ({
      escalationRequestId,
      request,
    }: {
      escalationRequestId: string;
      request: RejectEscalationRequest;
    }) => rejectEscalation(escalationRequestId, request),

    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  const requestEscalationMutation = useMutation({
    mutationFn: requestEscalation,
    onMutate: clearAllErrors,

    onSuccess: ({ escalationRequestId }) => {
      onEscalationRequested?.(escalationRequestId);
    },

    onError: handleApiError,
  });

  const withdrawEscalationMutation = useMutation({
    mutationFn: withdrawEscalation,
    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  return {
    acceptEscalationMutation,
    rejectEscalationMutation,
    requestEscalationMutation,
    withdrawEscalationMutation,

    generalError,
    fieldErrors,
    clearFieldError,
    clearAllErrors,
  };
}
