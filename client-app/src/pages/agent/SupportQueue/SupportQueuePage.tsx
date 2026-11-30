import { useEffect, useState } from "react";
import {
  getSupportQueue,
  TicketSortBy,
  type QueueTicketDto,
} from "../../../services/ticketService";
import type { PagedList } from "../../../types/commonTypes";
import styles from "./SupportQueue.module.css";
import { useApiFormErrors } from "../../../hooks/useApiFormErrors";
import { TicketPriority, TicketStatus } from "../../../types/ticketTypes";
import SupportQueueFilters from "./components/SupportQueueFilters";
import SupportQueueTable from "./components/SupportQueueTable";

export type AssignmentFilter = "all" | "mine" | "unassigned" | "specific";

export default function SupportQueuePage() {
  const [supportQueueData, setSupportQueueData] =
    useState<PagedList<QueueTicketDto>>();

  const [pageNumber, setPageNumber] = useState<number>(1);
  const [pageSize, setPageSize] = useState<number>(15);
  const [status, setStatus] = useState<TicketStatus | undefined>();
  const [priority, setPriority] = useState<TicketPriority | undefined>();
  const [searchTerm, setSearchTerm] = useState<string>("");
  const [debouncedSearchTerm, setDebouncedSearchTerm] =
    useState<string>(searchTerm);

  const [assignmentFilter, setAssignmentFilter] =
    useState<AssignmentFilter>("all");

  const [assigneeId, setAssigneeId] = useState<string | undefined>();
  const [assignedToMe, setAssignedToMe] = useState<boolean>(false);
  const [unassignedOnly, setUnassignedOnly] = useState<boolean>(false);

  const [sortBy, setSortBy] = useState<TicketSortBy>(TicketSortBy.UPDATED_AT);
  const [sortDescending, setSortDescending] = useState<boolean>(true);

  const [isLoading, setIsLoading] = useState<boolean>(true);

  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  const handleStatusChange = (value?: TicketStatus) => {
    setStatus(value);
    setPageNumber(1);
  };

  const handlePriorityChange = (value?: TicketPriority) => {
    setPriority(value);
    setPageNumber(1);
  };

  const handleAssignmentChange = (value: AssignmentFilter) => {
    setAssignmentFilter(value);
    setPageNumber(1);
  };

  const handleSortBy = (value: TicketSortBy) => {
    setSortBy(value);
    setPageNumber(1);
  };

  const handleSortDescending = (value: boolean) => {
    setSortDescending(value);
    setPageNumber(1);
  };

  const handleClearFilters = () => {
    setPageNumber(1);
    setPageSize(15);
    setStatus(undefined);
    setPriority(undefined);
    setSearchTerm("");
    setDebouncedSearchTerm("");
    setAssignmentFilter("all");
    setAssigneeId(undefined);
    setSortBy(TicketSortBy.UPDATED_AT);
    setSortDescending(true);
  };

  useEffect(() => {
    const timeout = setTimeout(() => {
      setDebouncedSearchTerm(searchTerm.trim());
      setPageNumber(1);
    }, 350);

    return () => clearTimeout(timeout);
  }, [searchTerm]);

  useEffect(() => {
    async function fetchSupportQueue() {
      clearAllErrors();
      setIsLoading(true);

      try {
        const response = await getSupportQueue({
          pageNumber,
          pageSize,
          status,
          priority,
          searchTerm: debouncedSearchTerm,
          assigneeId: assignmentFilter === "specific" ? assigneeId : undefined,
          assignedToMe: assignmentFilter === "mine",
          unassignedOnly: assignmentFilter === "unassigned",
          sortBy,
          sortDescending,
        });

        setSupportQueueData(response);
      } catch (err: unknown) {
        handleApiError(err);
      } finally {
        setIsLoading(false);
      }
    }

    fetchSupportQueue();
  }, [
    pageNumber,
    pageSize,
    status,
    priority,
    debouncedSearchTerm,
    assigneeId,
    assignedToMe,
    unassignedOnly,
    sortBy,
    sortDescending,
    clearAllErrors,
    handleApiError,
  ]);

  return (
    <div className={styles.container}>
      <div className={styles.header}>
        <div>
          <h1>Support queue</h1>
        </div>
        <p>Support queue</p>
      </div>

      <SupportQueueFilters
        status={status}
        priority={priority}
        searchTerm={searchTerm}
        assignmentFilter={assignmentFilter}
        isLoading={isLoading}
        onStatusChange={handleStatusChange}
        onPriorityChange={handlePriorityChange}
        onSearchChange={setSearchTerm}
        onAssignmentChange={handleAssignmentChange}
        onClearFilters={handleClearFilters}
      />

      <SupportQueueTable
        queueTickets={supportQueueData?.items}
        sortBy={sortBy}
        sortDescending={sortDescending}
        isLoading={isLoading}
        onSortBy={handleSortBy}
        onSortDescending={handleSortDescending}
      />
    </div>
  );
}
