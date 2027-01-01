import { useEffect, useState } from "react";
import UserDisplay from "../../../../shared/components/UserDisplay/UserDisplay";
import { useQuery } from "@tanstack/react-query";
import { searchAgents } from "../../services/agentService";
import styles from "./AgentSearchBar.module.css";
import type { AgentSearchResult } from "../../types/agentTypes";

interface AgentSearchBarProps {
  onSelect: (agent: AgentSearchResult) => void;
}

export default function AgentSearchBar({ onSelect }: AgentSearchBarProps) {
  const [searchTerm, setSearchTerm] = useState("");
  const [debouncedSearchTerm, setDebouncedSearchTerm] = useState("");

  useEffect(() => {
    const timeoutId = setTimeout(() => {
      setDebouncedSearchTerm(searchTerm.trim());
    }, 300);

    return () => clearTimeout(timeoutId);
  }, [searchTerm]);

  const {
    data: agents = [],
    isLoading,
    isError,
  } = useQuery({
    queryKey: ["agents", "search", searchTerm],
    queryFn: () => searchAgents({ searchTerm }),
    enabled: searchTerm.trim().length >= 2,
  });

  return (
    <div className={styles.searchContainer}>
      <input
        type="text"
        className={styles.searchBar}
        value={searchTerm}
        onChange={(e) => setSearchTerm(e.target.value)}
        placeholder="Search for an agent..."
      />

      <div className={styles.dropdown}>
        {isLoading && <p>Searching...</p>}

        {isError && <p>Unable to search for agents.</p>}

        {agents.map((agent: AgentSearchResult) => (
          <button
            key={agent.agentId}
            type="button"
            onClick={() => onSelect(agent)}
          >
            <UserDisplay
              displayName={agent.agentDisplayName}
              email={agent.agentEmail}
              imageUrl={agent.agentImageUrl}
            />
          </button>
        ))}

        {!isLoading &&
          !isError &&
          debouncedSearchTerm.length >= 2 &&
          agents.length === 0 && <p>No agents found.</p>}
      </div>
    </div>
  );
}
