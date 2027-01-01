import { UserRound } from "lucide-react";
import styles from "./UserDisplay.module.css";

interface UserDisplayProps {
  displayName: string;
  imageUrl: string | null;
  userId?: string | null;
  email?: string | null;
}

export default function UserDisplay({
  displayName,
  imageUrl,
  email,
}: UserDisplayProps) {
  return (
    <div className={styles.ticketUser}>
      <div className={styles.avatar}>
        {imageUrl ? <img src={imageUrl} alt="" /> : <UserRound />}
      </div>

      <div className={styles.userDetails}>
        <span className={styles.displayName}>{displayName}</span>

        {email && <span className={styles.email}>{email}</span>}
      </div>
    </div>
  );
}
