import { useEffect, useState } from "react";
import styles from "./EscalationRequests.module.css";
import type { EscalationRequestStatus } from "../../types/escalationTypes";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { getEscalations } from "../../services/escalationService";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import EscalationRequestsFilters from "./components/EscalationRequestsFilters";
import EscalationRequestsTable from "./components/EscalationRequestsTable";

export default function EscalationRequestsPage() {
  const [pageNumber, setPageNumber] = useState<number>(1);
  const [pageSize, setPageSize] = useState<number>(15);
  const [status, setStatus] = useState<EscalationRequestStatus | undefined>();
  const [ticketId, setTicketId] = useState<string | undefined>();
  const [requesterId, setRequesterId] = useState<string | undefined>();

  const { handleApiError, clearAllErrors } = useApiFormErrors();

  const queryParams = {
    pageNumber,
    pageSize,
    status,
    ticketId,
    requesterId,
  };

  const {
    data: escalationRequestsData,
    isPending,
    error,
  } = useQuery({
    queryKey: ["escalationRequests", queryParams],
    queryFn: () => getEscalations(queryParams),
    placeholderData: keepPreviousData,
  });

  useEffect(() => {
    if (error) {
      handleApiError(error);
    } else {
      clearAllErrors();
    }
  }, [error, handleApiError, clearAllErrors]);

  const handleStatusChange = (value?: EscalationRequestStatus) => {
    setPageNumber(1);
    setStatus(value);
  };

  const handleClearFilters = () => {
    setPageNumber(1);
    setPageSize(15);
    setStatus(undefined);
    setTicketId(undefined);
    setRequesterId(undefined);
  };

  return (
    <div className={styles.page}>
      <header className={styles.header}>
        <div>
          <h1>Escalation requests</h1>
        </div>
        <p>Escalation requests</p>
      </header>

      <hr />

      {isPending ? (
        <div>Loading...</div>
      ) : (
        <>
          <EscalationRequestsFilters
            status={status}
            onStatusChange={handleStatusChange}
            onClearFilters={handleClearFilters}
          />

          <EscalationRequestsTable
            escalationRequests={escalationRequestsData?.items}
          />
        </>
      )}
    </div>
  );
}
