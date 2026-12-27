import { useParams } from "react-router";
import styles from "./TicketDetails.module.css";
import { useEffect, useState } from "react";
import {
  addTicketMessage,
  assignTicket,
  changeTicketPriority,
  changeTicketStatus,
  claimTicket,
  getTicketDetails,
  respondToResolution,
} from "../../services/ticketService";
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
import type {
  TicketDetailsResponse,
  TicketTimelineItemDto,
} from "../../types/ticketApiTypes";
import TicketEscalation from "./components/TicketEscalation";
import useSignalR from "../../../../shared/signalr/useSignalR";
import {
  TicketSignalRHubEvents,
  type TicketAssignmentReceived,
  type TicketPriorityUpdated,
  type TicketStatusUpdated,
} from "../../types/ticketSignalRTypes";

export default function TicketDetailsPage() {
  const { ticketId } = useParams<{ ticketId: string }>();
  const { user } = useAuth();
  const { connection, isConnected } = useSignalR();

  const [ticketData, setTicketData] = useState<TicketDetailsResponse>();

  const [isLoading, setIsLoading] = useState<boolean>(true);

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

  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  useEffect(() => {
    if (!ticketId) return;

    let cancelled = false;

    async function fetchTicketDetails() {
      setIsLoading(true);
      setTicketData(undefined);
      clearAllErrors();

      try {
        const response = await getTicketDetails(ticketId!);

        if (!cancelled) {
          setTicketData(response);
        }
      } catch (err: unknown) {
        if (!cancelled) {
          handleApiError(err);
        }
      } finally {
        if (!cancelled) {
          setIsLoading(false);
        }
      }
    }

    fetchTicketDetails();

    return () => {
      cancelled = true;
    };
  }, [ticketId, clearAllErrors, handleApiError]);

  useEffect(() => {
    if (!ticketId || !connection || !isConnected) return;

    const handleAssignmentReceived = (payload: TicketAssignmentReceived) => {
      setTicketData((previous) => {
        if (!previous || previous.id !== ticketId) return previous;

        const alreadyExists = previous.timeline.some(
          (item) => item.id === payload.timelineItem.id,
        );

        return {
          ...previous,
          assignedAgentId: payload.assignee.assignedToId,
          assignedAgentDisplayName: payload.assignee.assignedToDisplayName,
          assignedAgentImageUrl: payload.assignee.assignedToImageUrl,
          timeline: alreadyExists
            ? previous.timeline
            : [...previous.timeline, payload.timelineItem],
        };
      });
    };

    const handleMessageReceived = (payload: TicketTimelineItemDto) => {
      setTicketData((previous) => {
        if (!previous || previous.id !== ticketId) return previous;

        if (previous.timeline.some((item) => item.id === payload.id)) {
          return previous;
        }

        return {
          ...previous,
          timeline: [...previous.timeline, payload],
        };
      });
    };

    const handleStatusUpdate = (payload: TicketStatusUpdated) => {
      setTicketData((previous) => {
        if (!previous || previous.id !== ticketId) return previous;

        const alreadyExists = previous.timeline.some(
          (item) => item.id === payload.timelineItem.id,
        );

        return {
          ...previous,
          status: payload.newStatus,
          timeline: alreadyExists
            ? previous.timeline
            : [...previous.timeline, payload.timelineItem],
        };
      });
    };

    const handlePriorityUpdate = (payload: TicketPriorityUpdated) => {
      setTicketData((previous) => {
        if (!previous || previous.id !== ticketId) return previous;

        const alreadyExists = previous.timeline.some(
          (item) => item.id === payload.timelineItem.id,
        );

        return {
          ...previous,
          priority: payload.newPriority,
          timeline: alreadyExists
            ? previous.timeline
            : [...previous.timeline, payload.timelineItem],
        };
      });
    };

    connection.on(
      TicketSignalRHubEvents.ASSIGNMENT_RECEIVED,
      handleAssignmentReceived,
    );

    connection.on(
      TicketSignalRHubEvents.MESSAGE_RECEIVED,
      handleMessageReceived,
    );

    connection.on(TicketSignalRHubEvents.STATUS_UPDATED, handleStatusUpdate);

    connection.on(
      TicketSignalRHubEvents.PRIORITY_UPDATED,
      handlePriorityUpdate,
    );

    void connection
      .invoke("JoinTicketGroup", ticketId)
      .catch((err) => console.error("Failed to join ticket group:", err));

    return () => {
      connection.off(
        TicketSignalRHubEvents.ASSIGNMENT_RECEIVED,
        handleAssignmentReceived,
      );

      connection.off(
        TicketSignalRHubEvents.MESSAGE_RECEIVED,
        handleMessageReceived,
      );

      connection.off(TicketSignalRHubEvents.STATUS_UPDATED, handleStatusUpdate);

      connection.off(
        TicketSignalRHubEvents.PRIORITY_UPDATED,
        handlePriorityUpdate,
      );

      void connection
        .invoke("LeaveTicketGroup", ticketId)
        .catch((err) => console.error("Failed to leave ticket group:", err));
    };
  }, [ticketId, isConnected, connection]);

  async function handleReplySubmit(content: string, isPublic: boolean) {
    try {
      await addTicketMessage(ticketData!.id, { content, isPublic });
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
      throw err;
    }
  }

  async function handleClaimTicket() {
    if (!ticketData || !canClaim) return;

    try {
      await claimTicket(ticketData.id);
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
      throw err;
    }
  }

  async function handleAssignTicket(agentId: string) {
    if (!ticketData || !canAssign) return;

    try {
      await assignTicket(ticketData.id, { assigneeId: agentId });
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
    }
  }

  async function handleStatusChange(status: TicketStatus) {
    if (!ticketData || !availableStatuses.includes(status)) return;

    try {
      await changeTicketStatus(ticketData.id, { status });
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
    }
  }

  async function handlePriorityChange(priority: TicketPriority) {
    if (!ticketData || !canChangePriority) return;

    try {
      await changeTicketPriority(ticketData.id, { priority });
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
    }
  }

  async function handleResolutionResponse(isResolved: boolean) {
    if (!ticketData || !canRespondToResolution) return;

    try {
      await respondToResolution(ticketData.id, { isResolved });
      await refreshTicket();
    } catch (err: unknown) {
      handleApiError(err);
    }
  }

  // TODO: Temporary method to simulate ticket updates. Will be replaced with signalR later to allow realtime updates between multiple users.
  async function refreshTicket() {
    if (!ticketId) return;

    const response = await getTicketDetails(ticketId);
    setTicketData(response);
  }

  if (isLoading) {
    return <div>Loading ticket...</div>;
  }

  if (!ticketData) {
    return <div>{generalError ?? "Unable to load ticket."}</div>;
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
            disabled={false}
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
