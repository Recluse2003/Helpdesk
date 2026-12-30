import { useMutation, useQueryClient } from "@tanstack/react-query";
import {
  addTicketMessage,
  assignTicket,
  changeTicketPriority,
  changeTicketStatus,
  claimTicket,
  respondToResolution,
} from "../services/ticketService";
import type { TicketPriority, TicketStatus } from "../types/ticketTypes";
import { useApiFormErrors } from "../../../shared/hooks/useApiFormErrors";

export default function useTicketMutations(ticketId: string) {
  const queryClient = useQueryClient();

  const {
    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  } = useApiFormErrors();

  const replyMutation = useMutation({
    mutationFn: ({
      content,
      isPublic,
    }: {
      content: string;
      isPublic: boolean;
    }) => addTicketMessage(ticketId, { content, isPublic }),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  const claimMutation = useMutation({
    mutationFn: () => claimTicket(ticketId),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  const assignMutation = useMutation({
    mutationFn: (assigneeId: string) => assignTicket(ticketId, { assigneeId }),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  const statusMutation = useMutation({
    mutationFn: (status: TicketStatus) =>
      changeTicketStatus(ticketId, { status }),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  const priorityMutation = useMutation({
    mutationFn: (priority: TicketPriority) =>
      changeTicketPriority(ticketId, { priority }),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  const resolutionMutation = useMutation({
    mutationFn: (isResolved: boolean) =>
      respondToResolution(ticketId, { isResolved }),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["ticket", ticketId],
      });
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  return {
    replyMutation,
    assignMutation,
    claimMutation,
    statusMutation,
    priorityMutation,
    resolutionMutation,

    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  };
}
