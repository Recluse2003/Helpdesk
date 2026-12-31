import { useQuery } from "@tanstack/react-query";
import { getEscalationDetails } from "../../services/escalationService";
import styles from "./EscalationRequestDetails.module.css";
import EscalationStatusBadge from "../EscalationStatusBadge/EscalationStatusBadge";
import TicketUserDisplay from "../../../tickets/components/TicketUserDisplay/TicketUserDisplay";
import { formatDateTime } from "../../../../shared/utils/dateUtils";
import { EscalationRequestStatus } from "../../types/escalationTypes";
import EscalationRequestActions from "./EscalationRequestActions";
import { useState } from "react";
import WithdrawEscalationPopup from "./popups/WithdrawEscalationPopup";
import RejectEscalationPopup from "./popups/RejectEscalationPopup";
import useEscalationMutations from "../../hooks/useEscalationMutations";
import AcceptEscalationPopup from "./popups/AcceptEscalationPopup";

interface EscalationRequestDetailsProps {
  escalationRequestId: string;
  showTicketDetails?: boolean;
  isRequester: boolean;
  isAdmin: boolean;
}

export default function EscalationRequestDetails({
  escalationRequestId,
  showTicketDetails = false,
  isRequester,
  isAdmin,
}: EscalationRequestDetailsProps) {
  type EscalationActionPopup = "withdraw" | "accept" | "reject" | null;

  const [activePopup, setActivePopup] = useState<EscalationActionPopup>(null);

  const {
    withdrawEscalationMutation,
    acceptEscalationMutation,
    rejectEscalationMutation,
  } = useEscalationMutations();

  const {
    data: escalationData,
    isLoading,
    isError,
  } = useQuery({
    queryKey: ["escalation", escalationRequestId],
    queryFn: () => getEscalationDetails(escalationRequestId),
    enabled: !!escalationRequestId,
  });

  const handleWithdraw = () => {
    withdrawEscalationMutation.mutate(escalationRequestId, {
      onSuccess: () => {
        setActivePopup(null);
      },
    });
  };

  const handleAccept = (newSupportAgentId: string, responseReason: string) => {
    acceptEscalationMutation.mutate(
      {
        escalationRequestId,
        request: { newSupportAgentId, responseReason },
      },
      {
        onSuccess: () => {
          setActivePopup(null);
        },
      },
    );
  };

  const handleReject = (responseReason: string) => {
    rejectEscalationMutation.mutate(
      {
        escalationRequestId,
        request: { responseReason: responseReason },
      },
      {
        onSuccess: () => {
          setActivePopup(null);
        },
      },
    );
  };

  if (isLoading) {
    return <div>Loading escalation request...</div>;
  }

  if (isError) {
    return <div>{"Unable to load escalation request."}</div>;
  }

  if (!escalationData) {
    return <div>Escalation request not found.</div>;
  }

  const isWaiting = escalationData.status === EscalationRequestStatus.WAITING;

  const canWithdraw = isRequester && isWaiting;
  const canRespond = isAdmin && isWaiting;

  return (
    <div className={styles.content}>
      <div className={styles.header}>
        <h2>Escalation request</h2>
        <EscalationStatusBadge variant={escalationData.status} />
      </div>

      <hr />

      {showTicketDetails && (
        <>
          <div className={styles.ticketDetails}>
            <h3>Ticket</h3>
            <p className={styles.ticketTitle}>{escalationData.ticketTitle}</p>
            <p className={styles.ticketId}>{escalationData.ticketId}</p>
          </div>

          <hr />
        </>
      )}

      <div>
        <h3>Requested by</h3>
        <TicketUserDisplay
          userId={escalationData.requestedByUserId}
          displayName={escalationData.requestedByDisplayName}
          imageUrl={escalationData.requestedByImageUrl}
        />

        <h3>Proposed recipient</h3>

        {escalationData.proposedRecipientUserId ? (
          <TicketUserDisplay
            userId={escalationData.proposedRecipientUserId}
            displayName={
              escalationData.proposedRecipientDisplayName ?? "unknown"
            }
            imageUrl={escalationData.proposedRecipientImageUrl}
          />
        ) : (
          <p>None</p>
        )}

        {escalationData.newSupportAgentId && (
          <>
            <h3>New assigned agent</h3>
            <TicketUserDisplay
              userId={escalationData.newSupportAgentId}
              displayName={
                escalationData.newSupportAgentDisplayName ?? "unknown"
              }
              imageUrl={escalationData.newSupportAgentImageUrl}
            />
          </>
        )}

        <hr />

        <div className={styles.reasonDetails}>
          <h3>Reason for escalation</h3>
          <p>{escalationData.reason}</p>
        </div>

        <p>Requested on {formatDateTime(escalationData.createdAt)}</p>

        {escalationData.respondedAt && (
          <>
            <hr />

            <div className={styles.responseDetails}>
              <h3>Response</h3>

              {escalationData.respondedByUserId && (
                <TicketUserDisplay
                  userId={escalationData.respondedByUserId}
                  displayName={
                    escalationData.respondedByDisplayName ?? "Unknown"
                  }
                  imageUrl={escalationData.respondedByImageUrl}
                />
              )}

              {escalationData.responseReason && (
                <p>{escalationData.responseReason}</p>
              )}

              <p>Responded on {formatDateTime(escalationData.respondedAt)}</p>
            </div>
          </>
        )}

        {(canWithdraw || canRespond) && (
          <EscalationRequestActions
            canWithdraw={canWithdraw}
            canRespond={canRespond}
            onWithdraw={() => setActivePopup("withdraw")}
            onAccept={() => setActivePopup("accept")}
            onReject={() => setActivePopup("reject")}
          />
        )}
      </div>

      {activePopup === "withdraw" && (
        <WithdrawEscalationPopup
          onClose={() => setActivePopup(null)}
          onConfirm={handleWithdraw}
          isLoading={withdrawEscalationMutation.isPending}
        />
      )}

      {activePopup === "accept" && (
        <AcceptEscalationPopup
          onClose={() => setActivePopup(null)}
          onConfirm={handleAccept}
          proposedAgentId={escalationData.proposedRecipientUserId}
          proposedAgentDisplayName={escalationData.proposedRecipientDisplayName}
          proposedAgentImageUrl={escalationData.proposedRecipientImageUrl}
          isLoading={acceptEscalationMutation.isPending}
        />
      )}

      {activePopup === "reject" && (
        <RejectEscalationPopup
          onClose={() => setActivePopup(null)}
          onConfirm={handleReject}
          isLoading={rejectEscalationMutation.isPending}
        />
      )}
    </div>
  );
}
