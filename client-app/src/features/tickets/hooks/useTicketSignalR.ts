import { useQueryClient } from "@tanstack/react-query";
import useSignalR from "../../../shared/signalr/useSignalR";
import { useEffect } from "react";
import {
  TicketSignalRHubEvents,
  type TicketAssignmentReceived,
  type TicketPriorityUpdated,
  type TicketStatusUpdated,
} from "../types/ticketSignalRTypes";
import type {
  TicketDetailsResponse,
  TicketTimelineItemDto,
} from "../types/ticketApiTypes";

export default function useTicketSignalR(ticketId: string) {
  const { connection, isConnected } = useSignalR();
  const queryClient = useQueryClient();

  useEffect(() => {
    if (!ticketId || !connection || !isConnected) return;

    const queryKey = ["ticket", ticketId];

    const handleAssignmentReceived = (payload: TicketAssignmentReceived) => {
      queryClient.setQueryData<TicketDetailsResponse>(queryKey, (previous) => {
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
      queryClient.setQueryData<TicketDetailsResponse>(queryKey, (previous) => {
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
      queryClient.setQueryData<TicketDetailsResponse>(queryKey, (previous) => {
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
      queryClient.setQueryData<TicketDetailsResponse>(queryKey, (previous) => {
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
  }, [ticketId, isConnected, connection, queryClient]);
}
