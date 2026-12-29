import { useEffect, useState } from "react";
import styles from "./MyTickets.module.css";
import { getMyTickets } from "../../services/ticketService";
import { TicketStatus } from "../../types/ticketTypes";
import { Link } from "react-router";
import TicketSummary from "./components/TicketSummary";
import TicketStatistics from "./components/TicketStatistics";
import TicketSearch from "./components/TicketSearch";
import TicketStatusFilter from "./components/TicketStatusFilter";
import { Pagination } from "../../../../shared/components/Pagination/Pagination";
import {
  ChevronLeft,
  ChevronRight,
  ChevronsLeft,
  ChevronsRight,
} from "lucide-react";
import { useApiFormErrors } from "../../../../shared/hooks/useApiFormErrors";
import { keepPreviousData, useQuery } from "@tanstack/react-query";

export default function MyTicketsPage() {
  const [pageNumber, setPageNumber] = useState<number>(1);
  const pageSize = 10;
  const [searchTerm, setSearchTerm] = useState<string>("");
  const [debouncedSearchTerm, setDebouncedSearchTerm] = useState(searchTerm);
  const [status, setStatus] = useState<TicketStatus | undefined>(undefined);

  const { generalError, handleApiError, clearAllErrors } = useApiFormErrors();

  useEffect(() => {
    const timeout = setTimeout(() => {
      setDebouncedSearchTerm(searchTerm);
      setPageNumber(1);
    }, 400);

    return () => clearTimeout(timeout);
  }, [searchTerm]);

  const queryParams = {
    pageNumber,
    pageSize,
    searchTerm: debouncedSearchTerm,
    status,
  };

  const {
    data: myTicketsPageData,
    isPending,
    isFetching,
    error,
  } = useQuery({
    queryKey: ["myTickets", queryParams],
    queryFn: () => getMyTickets(queryParams),
    placeholderData: keepPreviousData,
  });

  const ticketData = myTicketsPageData?.tickets ?? null;
  const statistics = myTicketsPageData?.statistics ?? null;

  useEffect(() => {
    if (error) {
      handleApiError(error);
    } else {
      clearAllErrors();
    }
  }, [error, handleApiError, clearAllErrors]);

  function handleStatusChange(newStatus: TicketStatus | undefined) {
    setStatus(newStatus);
    setPageNumber(1);
  }

  return (
    <div className={styles.container}>
      <header className={styles.header}>
        <div>
          <h1>My Tickets</h1>
          <Link to="/tickets/create">Create Ticket</Link>
        </div>
        <p>Manage and track your support requests</p>
      </header>

      <hr />

      <TicketStatistics statistics={statistics} isLoading={isPending} />

      <hr />

      <h2>Your tickets</h2>

      <div className={styles.ticketFilters}>
        <TicketSearch
          searchTerm={searchTerm}
          onSearchChange={setSearchTerm}
          isLoading={isPending}
        />

        <TicketStatusFilter
          status={status}
          onStatusChange={handleStatusChange}
          isLoading={isPending}
        />
      </div>

      {generalError && <p className={styles.errorMessage}>{generalError}</p>}

      {isPending && !ticketData ? (
        <p>Retrieving your tickets...</p>
      ) : ticketData?.items.length === 0 ? (
        <div className={styles.emptyState}>
          <h3>
            {searchTerm || status ? "No matching tickets" : "No tickets yet"}
          </h3>
          <p>
            {searchTerm || status
              ? "Try changing your search or status filter."
              : "You haven't submitted any tickets yet."}
          </p>
        </div>
      ) : (
        <>
          {isFetching && !isPending && <p>Updating tickets...</p>}

          {ticketData?.items.map((ticket) => (
            <TicketSummary key={ticket.id} ticket={ticket} />
          ))}

          {ticketData && ticketData.totalPages > 1 && (
            <div className={styles.footer}>
              <span>
                Showing {pageSize * (pageNumber - 1) + 1}-
                {Math.min(pageSize * pageNumber, ticketData.totalCount)} of{" "}
                {ticketData.totalCount} tickets
              </span>

              <Pagination
                currentPage={pageNumber}
                totalPages={ticketData.totalPages}
                onPageChange={setPageNumber}
                className={styles.pagination}
              >
                <>
                  <Pagination.First>
                    <ChevronsLeft />
                  </Pagination.First>

                  <Pagination.Prev>
                    <ChevronLeft />
                  </Pagination.Prev>

                  <Pagination.JumpTo value={pageNumber} />

                  <Pagination.Next>
                    <ChevronRight />
                  </Pagination.Next>

                  <Pagination.Last>
                    <ChevronsRight />
                  </Pagination.Last>
                </>
              </Pagination>
            </div>
          )}
        </>
      )}
    </div>
  );
}
