import { useState, useEffect, useCallback, type ReactNode, useMemo } from "react";
import { AuthContext, type User } from "./AuthContext";
import { authApi } from "../services/axiosInstances";
import { setAccessToken, subscribeToToken } from "../services/tokenStore";
import { loginUser, logoutUser, refreshAccessToken } from "../services/authService";

export default function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const fetchCurrentUser = useCallback(async (): Promise<User> => {
    const { data } = await authApi.get<User>("/auth/me");

    setUser(data);

    return data;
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
      try {
        // Calls /api/auth/refresh endpoint
        await refreshAccessToken();

        // Fetch the user profile using the new access token
        const meResponse = await authApi.get<User>("/auth/me");
        setUser(meResponse.data);
      } catch {
        setAccessToken(null);
        setUser(null);
      } finally {
        setIsLoading(false);
      }
    }

    restoreSession();
  }, []);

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

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}
