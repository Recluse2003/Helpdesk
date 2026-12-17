import { createContext } from "react";

import type { User } from "../types/authTypes";

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (email: string, password: string) => Promise<User>;
  logout: () => Promise<void>;
  refreshUser: () => Promise<User>;
}

export const AuthContext = createContext<AuthContextType | null>(null);
