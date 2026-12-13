import { UserRound } from "lucide-react";
import styles from "./TicketUserDisplay.module.css";

interface TicketUserDisplayProps {
  displayName: string; 
  imageUrl: string | null;
  userId?: string | null;
}

export default function TicketUserDisplay({
  displayName,
  imageUrl,
}: TicketUserDisplayProps) {
  return (
    <div className={styles.ticketUser}>
      <div className={styles.avatar}>
        {imageUrl ? <img src={imageUrl} alt="" /> : <UserRound />}
      </div>

      <span>{displayName}</span>
    </div>
  );
}
