import { useContext } from "react";
import {
  PaginationContext,
  type PaginationContextValue,
} from "../components/Pagination/PaginationContext";

export function usePagination(): PaginationContextValue {
  const context = useContext(PaginationContext);

  if (!context) {
    throw new Error(
      "usePagination must be used within a <Pagination> provider",
    );
  }

  return context;
}
