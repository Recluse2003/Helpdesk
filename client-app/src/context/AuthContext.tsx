import { createContext } from "react";


import { Role } from "../types/authTypes";

export interface User {
  id: string;
  email: string;
  displayName: string;
  roles: Role[];
}

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (email: string, password: string) => Promise<User>;
  logout: () => Promise<void>;
  refreshUser: () => Promise<User>;
}

export const AuthContext = createContext<AuthContextType | null>(null);