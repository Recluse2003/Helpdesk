import {} from "../../../services/ticketService";
import {
  TicketTimelineItemType,
  type TicketTimelineItemDto,
} from "../../../types/ticketApiTypes";
import { formatDate } from "../../../../../shared/utils/dateUtils";
import styles from "../TicketDetails.module.css";
import TicketActivity from "./TicketActivity";
import TicketMessage from "./TicketMessage";

interface TicketTimelineProps {
  timelineItems: TicketTimelineItemDto[];
}

export default function TicketTimeline({ timelineItems }: TicketTimelineProps) {
  const groupedItems = timelineItems.reduce<
    { date: string; items: TicketTimelineItemDto[] }[]
  >((groups, item) => {
    const date = formatDate(item.createdAt);

    const existingGroup = groups.find((group) => group.date === date);

    if (existingGroup) {
      existingGroup.items.push(item);
    } else {
      groups.push({ date, items: [item] });
    }

    return groups;
  }, []);

  return (
    <div className={styles.timeline}>
      {groupedItems.map((group) => (
        <div key={group.date}>
          <div className={styles.dateDivider}>
            <span>{formatDate(group.items[0].createdAt)}</span>
          </div>

          <div className={styles.timelineGroup}>
            {group.items.map((item) => {
              switch (item.type) {
                case TicketTimelineItemType.ACTIVITY:
                  return <TicketActivity key={item.id} activity={item} />;

                case TicketTimelineItemType.MESSAGE:
                  return <TicketMessage key={item.id} message={item} />;

                default:
                  return null;
              }
            })}
          </div>
        </div>
      ))}
    </div>
  );
}
