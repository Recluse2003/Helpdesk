import type { AgentRecentActivityDto } from "../../agents/types/agentTypes";
import type { TicketTimelineItemDto } from "../types/ticketApiTypes";
import { TicketActivityType } from "../types/ticketTypes";

export default function getActivityDescription(
  activity: AgentRecentActivityDto | TicketTimelineItemDto,
): string {
  const actor = activity.actorDisplayName ?? "System";
  const target = activity.targetDisplayName;

  switch (activity.activityType) {
    case TicketActivityType.CREATED:
      return `${actor} created this ticket`;

    case TicketActivityType.ASSIGNED:
      return target
        ? `${actor} assigned this ticket to ${target}`
        : `${actor} claimed this ticket`;

    case TicketActivityType.REASSIGNED:
      return target
        ? `${actor} reassigned this ticket to ${target}`
        : `${actor} reassigned this ticket`;

    case TicketActivityType.UNASSIGNED:
      return target
        ? `${actor} unassigned ${target} from this ticket`
        : `${actor} unassigned this ticket`;

    case TicketActivityType.STATUS_CHANGED:
      return activity.details
        ? `${actor} changed the ticket status: ${activity.details}`
        : `${actor} changed the ticket status`;

    case TicketActivityType.PRIORITY_CHANGED:
      return activity.details
        ? `${actor} changed the ticket priority: ${activity.details}`
        : `${actor} changed the ticket priority`;

    case TicketActivityType.ESCALATION_REQUESTED:
      return `${actor} requested an escalation`;

    case TicketActivityType.ESCALATION_ACCEPTED:
      return `${actor} accepted the escalation`;

    case TicketActivityType.ESCALATION_REJECTED:
      return `${actor} rejected the escalation`;

    case TicketActivityType.REOPENED:
      return `${actor} has reopened this ticket`;

    case TicketActivityType.RESOLUTION_ACCEPTED:
      return `${actor} has accepted the support agent's resolution`;

    case TicketActivityType.RESOLUTION_REJECTED:
      return `${actor} has rejected the support agent's resolution`;

    default:
      return "Ticket activity recorded";
  }
}
