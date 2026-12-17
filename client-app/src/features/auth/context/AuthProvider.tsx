import {
  useState,
  useEffect,
  useCallback,
  type ReactNode,
  useMemo,
} from "react";
import { AuthContext } from "./AuthContext";
import {
  setAccessToken,
  subscribeToToken,
} from "../../../shared/services/tokenStore";
import {
  getCurrentUser,
  loginUser,
  logoutUser,
  refreshAccessToken,
} from "../services/authService";
import type { User } from "../types/authTypes";

export default function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const fetchCurrentUser = useCallback(async (): Promise<User> => {
    const user = await getCurrentUser();

    setUser(user);

    return user;
  }, []);

  useEffect(() => {
    return subscribeToToken((token) => {
      if (!token) {
        setUser(null);
      }
    });
  }, []);

  useEffect(() => {
    async function restoreSession() {
      console.log("Restoring session...");

      try {
        console.log("Refreshing access token...");
        await refreshAccessToken();

        console.log("Refresh successful.");

        await fetchCurrentUser();

        console.log("User fetched successfully.");
      } catch (error) {
        console.error("Session restoration failed:", error);

        setAccessToken(null);
        setUser(null);
      } finally {
        console.log("Session restoration finished.");
        setIsLoading(false);
      }
    }

    restoreSession();
  }, [fetchCurrentUser]);

  const login = useCallback(
    async (email: string, password: string) => {
      await loginUser({ email, password });

      return fetchCurrentUser();
    },
    [fetchCurrentUser],
  );

  const logout = useCallback(async () => {
    try {
      await logoutUser();
    } finally {
      setAccessToken(null);
      setUser(null);
    }
  }, []);

  const value = useMemo(
    () => ({
      user,
      isAuthenticated: Boolean(user),
      isLoading,
      login,
      logout,
      refreshUser: fetchCurrentUser,
    }),
    [user, isLoading, login, logout, fetchCurrentUser],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
