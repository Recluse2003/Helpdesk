export const EscalationRequestStatus = {
  WAITING: "Waiting",
  ACCEPTED: "Accepted",
  REJECTED: "Rejected",
  WITHDRAWN: "Withdrawn",
};

export type EscalationRequestStatus =
  (typeof EscalationRequestStatus)[keyof typeof EscalationRequestStatus];
