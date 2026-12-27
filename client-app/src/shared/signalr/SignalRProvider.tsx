import { useEffect, useMemo, useState, type ReactNode } from "react";
import { HubConnectionBuilder, type HubConnection } from "@microsoft/signalr";
import { getAccessToken } from "../services/tokenStore";
import { SignalRContext } from "./SignalRContext";
import { useAuth } from "../../features/auth/hooks/useAuth";

interface SignalRProviderProps {
  children: ReactNode;
}

export default function SignalRProvider({ children }: SignalRProviderProps) {
  const { isAuthenticated, isLoading } = useAuth();

  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState<boolean>(false);

  useEffect(() => {
    if (isLoading || !isAuthenticated) {
      return;
    }

    const newConnection = new HubConnectionBuilder()
      .withUrl("/hubs/Helpdesk", {
        accessTokenFactory: () => getAccessToken() ?? "",
      })
      .withAutomaticReconnect()
      .build();

    let isMounted = true;

    newConnection.onreconnecting(() => {
      if (isMounted) setIsConnected(false);
    });

    newConnection.onreconnected(() => {
      if (isMounted) setIsConnected(true);
    });

    newConnection.onclose(() => {
      if (isMounted) {
        setIsConnected(false);
        setConnection(null);
      }
    });

    newConnection
      .start()
      .then(() => {
        if (isMounted) {
          setConnection(newConnection);
          setIsConnected(true);
        } else {
          newConnection.stop();
        }
      })
      .catch((err) => {
        if (isMounted) {
          console.error("SignalR connection failed:", err);
        }
      });

    return () => {
      isMounted = false;
      newConnection.stop();
    };
  }, [isAuthenticated, isLoading]);

  const value = useMemo(
    () => ({
      connection: isAuthenticated ? connection : null,
      isConnected: isAuthenticated && isConnected,
    }),
    [connection, isConnected, isAuthenticated],
  );

  return (
    <SignalRContext.Provider value={value}>{children}</SignalRContext.Provider>
  );
}
