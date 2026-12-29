interface EscalationRequestDetailsProp {
  escalationRequestId: string;
}

export default function EscalationDetailsPage({
  escalationRequestId,
}: EscalationRequestDetailsProp) {
  if (!escalationRequestId) return null;
}
