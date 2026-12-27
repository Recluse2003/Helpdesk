export const TicketActivityType = {
  CREATED: "Created",
  ASSIGNED: "Assigned",
  REASSIGNED: "Reassigned",
  UNASSIGNED: "Unassigned",
  STATUS_CHANGED: "StatusChanged",
  PRIORITY_CHANGED: "PriorityChanged",
  ESCALATION_REQUESTED: "EscalationRequested",
  ESCALATION_ACCEPTED: "EscalationAccepted",
  ESCALATION_REJECTED: "EscalationRejected",
  REOPENED: "Reopened",
  RESOLUTION_ACCEPTED: "ResolutionAccepted",
  RESOLUTION_REJECTED: "ResolutionRejected",
};

export type TicketActivityType =
  (typeof TicketActivityType)[keyof typeof TicketActivityType];

export const TicketPriority = {
  LOW: "Low",
  MEDIUM: "Medium",
  HIGH: "High",
  URGENT: "Urgent",
} as const;

export type TicketPriority =
  (typeof TicketPriority)[keyof typeof TicketPriority];

export const TicketSortBy = {
  CREATED_AT: "CreatedAt",
  UPDATED_AT: "UpdatedAt",
  PRIORITY: "Priority",
  STATUS: "Status",
  TITLE: "Title",
} as const;

export type TicketSortBy = (typeof TicketSortBy)[keyof typeof TicketSortBy];

export const TicketStatus = {
  OPEN: "Open",
  ACTIVE: "Active",
  AWAITING_CUSTOMER_RESPONSE: "AwaitingCustomerResponse",
  RESOLVED: "Resolved",
  CLOSED: "Closed",
};

export type TicketStatus = (typeof TicketStatus)[keyof typeof TicketStatus];
