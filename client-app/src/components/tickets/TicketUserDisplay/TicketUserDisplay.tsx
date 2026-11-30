import styles from "./TicketUserDisplay.module.css";

interface TicketUserDisplayProps {
  displayName: string;
  imageUrl: string | null;
}

export default function TicketUserDisplay({
  displayName,
  imageUrl,
}: TicketUserDisplayProps) {
  return (
    <div className={styles.ticketUser}>
      {imageUrl ? (
        <img src={imageUrl} />
      ) : (
        <div className="ticket-user-avatar">{displayName}</div>
      )}

      <span>{displayName}</span>
    </div>
  );
}
