import { useParams } from "react-router";
import styles from "./TicketDetails.module.css";
import { useEffect } from "react";
import { getTicketDetails } from "../../services/ticketService";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import TicketHeader from "./components/TicketHeader";
import TicketInfo from "./components/TicketInfo";
import TicketReplyForm from "./components/TicketReplyForm";
import { TicketPriority, TicketStatus } from "../../types/ticketTypes";
import { Role } from "../../../auth/types/authTypes";
import TicketActions from "./components/TicketActions";
import TicketTimeline from "./components/TicketTimeline";
import { useAuth } from "../../../auth/hooks/useAuth";
import TicketResolutionResponse from "./components/TicketResolutionResponse";
import TicketEscalation from "./components/TicketEscalation";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import useTicketSignalR from "../../hooks/useTicketSignalR";
import useTicketMutations from "../../hooks/useTicketMutations";
import type { TicketDetailsResponse } from "../../types/ticketApiTypes";

export default function TicketDetailsPage() {
  const queryClient = useQueryClient();
  const { ticketId } = useParams<{ ticketId: string }>();
  const { user } = useAuth();

  const {
    replyMutation,
    assignMutation,
    claimMutation,
    statusMutation,
    priorityMutation,
    resolutionMutation,
  } = useTicketMutations(ticketId!);

  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  const {
    data: ticketData,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["ticket", ticketId],
    queryFn: () => getTicketDetails(ticketId!),
    enabled: !!ticketId,
  });

  useEffect(() => {
    if (error) {
      handleApiError(error);
    } else {
      clearAllErrors();
    }
  }, [error, handleApiError, clearAllErrors]);

  useTicketSignalR(ticketId ?? "");

  if (isLoading) {
    return <div>Loading ticket...</div>;
  }

  if (!ticketData) {
    return <div>{generalError ?? "Unable to load ticket."}</div>;
  }

  const isCustomer = !!user && user.id === ticketData?.createdById;

  const isAssignedAgent = !!user && user.id === ticketData?.assignedAgentId;
  const isAdministrator = user?.roles.includes(Role.ADMINISTRATOR) ?? false;
  const isSupportAgent = user?.roles.includes(Role.SUPPORT_AGENT) ?? false;

  const canClaim =
    isSupportAgent &&
    !isCustomer &&
    !isAssignedAgent &&
    !isAdministrator &&
    ticketData?.status === TicketStatus.OPEN;

  const canAssign = isAdministrator;

  const canChangePriority = isAssignedAgent || isAdministrator;

  const canRespondToResolution =
    isCustomer && ticketData.status === TicketStatus.RESOLVED;

  const showVisibilitySelector = isSupportAgent || isAdministrator;

  const canSendPublic = isCustomer || isAssignedAgent;

  const availableStatuses = (() => {
    if (isCustomer) {
      return ticketData?.status !== TicketStatus.CLOSED
        ? [TicketStatus.CLOSED]
        : [];
    }

    if (isAssignedAgent) {
      if (
        ticketData?.status === TicketStatus.OPEN ||
        ticketData?.status === TicketStatus.CLOSED
      ) {
        return [];
      }

      return [
        TicketStatus.ACTIVE,
        TicketStatus.AWAITING_CUSTOMER_RESPONSE,
        TicketStatus.RESOLVED,
      ].filter((status) => status !== ticketData?.status);
    }

    if (isAdministrator) {
      if (ticketData?.status === TicketStatus.CLOSED) {
        return [TicketStatus.ACTIVE];
      }

      if (ticketData?.status === TicketStatus.OPEN) {
        return [TicketStatus.CLOSED];
      }

      return [TicketStatus.ACTIVE, TicketStatus.CLOSED].filter(
        (status) => status !== ticketData?.status,
      );
    }

    return [];
  })();

  async function handleReplySubmit(content: string, isPublic: boolean) {
    return replyMutation.mutateAsync({ content, isPublic });
  }

  async function handleClaimTicket() {
    return claimMutation.mutateAsync();
  }

  async function handleAssignTicket(agentId: string) {
    return assignMutation.mutateAsync(agentId);
  }

  async function handleStatusChange(status: TicketStatus) {
    return statusMutation.mutateAsync(status);
  }

  async function handlePriorityChange(priority: TicketPriority) {
    return priorityMutation.mutateAsync(priority);
  }

  async function handleResolutionResponse(isResolved: boolean) {
    return resolutionMutation.mutateAsync(isResolved);
  }

  function handleEscalationRequested(escalationRequestId: string) {
    queryClient.setQueryData(
      ["ticket", ticketId],
      (previous: TicketDetailsResponse | undefined) => {
        if (!previous) return previous;

        return {
          ...previous,
          activeEscalationId: escalationRequestId,
        };
      },
    );
  }

  return (
    <div className={styles.page}>
      <TicketHeader
        title={ticketData?.title}
        creatorName={ticketData.createdByDisplayName}
        createdAt={ticketData.createdAt}
      />

      <div className={styles.content}>
        <div className={styles.conversation}>
          <h2>Timeline</h2>

          <TicketTimeline timelineItems={ticketData.timeline} />

          {canRespondToResolution && (
            <TicketResolutionResponse onRespond={handleResolutionResponse} />
          )}

          <TicketReplyForm
            onSubmit={handleReplySubmit}
            disabled={replyMutation.isPending}
            canSendPublic={canSendPublic}
            showVisibilitySelector={showVisibilitySelector}
          />
        </div>

        <aside className={styles.sidebar}>
          <TicketInfo
            status={ticketData.status}
            priority={ticketData.priority}
            createdByDisplayName={ticketData.createdByDisplayName}
            createdByImageUrl={ticketData.createdByImageUrl}
            assignedToDisplayName={ticketData.assignedAgentDisplayName}
            assignedToImageUrl={ticketData.assignedAgentImageUrl}
            createdAt={ticketData.createdAt}
            updatedAt={ticketData.updatedAt}
          />

          <hr />

          <TicketActions
            status={ticketData.status}
            priority={ticketData.priority}
            canClaim={canClaim}
            canAssign={canAssign}
            canChangePriority={canChangePriority}
            availableStatuses={availableStatuses}
            disabled={false}
            onClaim={handleClaimTicket}
            onAssign={handleAssignTicket}
            onStatusChange={handleStatusChange}
            onPriorityChange={handlePriorityChange}
          />

          <hr />

          <TicketEscalation
            ticketId={ticketData.id}
            onEscalationRequested={handleEscalationRequested}
            activeEscalationId={ticketData.activeEscalationId}
            isAssignedAgent={isAssignedAgent}
            isAdministrator={isAdministrator}
            disabled={false}
          />
        </aside>
      </div>
    </div>
  );
}
