import { useState } from "react";
import { useNavigate } from "react-router";
import { TicketPriority } from "../../types/ticketTypes";
import styles from "./CreateTicket.module.css";
import { createTicket } from "../../services/ticketService";
import TicketForm from "./components/TicketForm";
import TicketGuidance from "./components/TicketGuidance";
import TicketExpectations from "./components/TicketExpectations";
import type {
  CreateTicketRequest,
  CreateTicketResponse,
} from "../../types/ticketApiTypes";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import { useMutation } from "@tanstack/react-query";

export default function CreateTicketPage() {
  const navigate = useNavigate();

  const [formData, setFormData] = useState<CreateTicketRequest>({
    title: "",
    description: "",
    priority: TicketPriority.MEDIUM,
  });

  const {
    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  } = useApiFormErrors();

  const createMutation = useMutation({
    mutationFn: (formData: CreateTicketRequest) => createTicket(formData),

    onMutate: () => {
      clearAllErrors();
    },

    onSuccess: ({ ticketId }: CreateTicketResponse) => {
      navigate(`/tickets/${ticketId}`);
    },

    onError: (err) => {
      handleApiError(err);
    },
  });

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    createMutation.mutate(formData);
  }

  return (
    <div className={styles.content}>
      <div className={styles.formContainer}>
        <header className={styles.header}>
          <h1>Create a Ticket</h1>
          <p>Describe your issue and our support team will help you.</p>
        </header>

        <hr />

        <TicketForm
          formData={formData}
          setFormData={setFormData}
          onSubmit={handleSubmit}
          isLoading={createMutation.isPending}
          generalError={generalError}
          fieldErrors={fieldErrors}
          clearFieldError={clearFieldError}
        />
      </div>

      <div className={styles.infoSection}>
        <TicketGuidance />
        <TicketExpectations />
      </div>
    </div>
  );
}
