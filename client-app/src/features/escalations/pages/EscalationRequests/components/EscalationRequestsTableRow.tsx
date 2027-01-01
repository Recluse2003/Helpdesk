import { Link } from "react-router";
import type { EscalationRequestDto } from "../../../types/escalationApiTypes";
import UserDisplay from "../../../../../shared/components/UserDisplay/UserDisplay";
import EscalationStatusBadge from "../../../components/EscalationStatusBadge/EscalationStatusBadge";
import { formatDateTime } from "../../../../../shared/utils/dateUtils";
import Button from "../../../../../shared/components/Button/Button";

interface EscalationRequestsTableRowProps {
  escalationRequest: EscalationRequestDto;
}

export default function EscalationRequestsTableRow({
  escalationRequest,
}: EscalationRequestsTableRowProps) {
  return (
    <tr>
      <td>
        <Link to={`/tickets/${escalationRequest.ticketId}`}>
          {escalationRequest.ticketTitle}
        </Link>
      </td>

      <td>
        <UserDisplay
          displayName={escalationRequest.requestedByDisplayName}
          imageUrl={escalationRequest.requestedByImageUrl}
          userId={escalationRequest.requestedByUserId}
        />
      </td>

      <td>
        {escalationRequest.proposedRecipientUserId ? (
          <UserDisplay
            displayName={
              escalationRequest.proposedRecipientDisplayName ?? "unknown user"
            }
            imageUrl={escalationRequest.proposedRecipientImageUrl}
            userId={escalationRequest.proposedRecipientUserId}
          />
        ) : (
          "None"
        )}
      </td>

      <td>
        <EscalationStatusBadge variant={escalationRequest.status} />
      </td>

      <td>{formatDateTime(escalationRequest.createdAt)}</td>

      <td>
        {escalationRequest.respondedAt
          ? formatDateTime(escalationRequest.respondedAt)
          : ""}
      </td>

      <td>
        <Button size="small">View</Button>
      </td>
    </tr>
  );
}
