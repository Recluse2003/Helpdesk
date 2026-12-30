import { useQuery } from "@tanstack/react-query";
import { getEscalationDetails } from "../../services/escalationService";
import { useEffect } from "react";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import styles from "./EscalationRequestDetails.module.css";

interface EscalationRequestDetailsProp {
  escalationRequestId: string;
}

export default function EscalationDetailsPage({
  escalationRequestId,
}: EscalationRequestDetailsProp) {
  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  const {
    data: escalationData,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["escalation", escalationRequestId],
    queryFn: () => getEscalationDetails(escalationRequestId),
  });

  useEffect(() => {
    if (error) {
      handleApiError(error);
    } else {
      clearAllErrors();
    }
  }, [error, handleApiError, clearAllErrors]);

  if (isLoading) {
    return <div>Loading escalation request...</div>;
  }

  if (!escalationData) {
    return <div>{generalError ?? "Unable to load escalation request."}</div>;
  }

  return <div className={styles.content}></div>;
}
