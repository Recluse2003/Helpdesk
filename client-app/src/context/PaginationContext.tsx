import { createContext } from "react";

export interface PaginationContextValue {
  currentPage: number;
  totalPages: number;
  onPageChange: (page: number) => void;
  siblingCount?: number | null;
}

export const PaginationContext = createContext<PaginationContextValue | null>(
  null,
);

