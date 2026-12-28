interface CreateEscalationFormProps {
  ticketId: string;
}

export default function CreateEscalationForm({
  ticketId,
}: CreateEscalationFormProps) {
  if (ticketId) return null;

  return <form></form>;
}
