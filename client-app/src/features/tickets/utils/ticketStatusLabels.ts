import { TicketStatus } from "../types/ticketTypes";

export const ticketStatusLabels: Record<TicketStatus, string> = {
  [TicketStatus.OPEN]: "Open",
  [TicketStatus.ACTIVE]: "Active",
  [TicketStatus.AWAITING_CUSTOMER_RESPONSE]: "Awaiting Response",
  [TicketStatus.RESOLVED]: "Resolved",
  [TicketStatus.CLOSED]: "Closed",
};
