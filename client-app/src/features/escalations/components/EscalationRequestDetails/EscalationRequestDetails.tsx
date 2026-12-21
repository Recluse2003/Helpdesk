interface EscalationRequestDetailsProp {
  escalationRequestId: string;
}

export default function EscalationRequestDetails({
  escalationRequestId,
}: EscalationRequestDetailsProp) {
  if (!escalationRequestId) return null;
}
