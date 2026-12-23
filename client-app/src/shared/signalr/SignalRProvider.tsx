import { useEffect, useMemo, useState, type ReactNode } from "react";
import { HubConnectionBuilder, type HubConnection } from "@microsoft/signalr";
import { getAccessToken } from "../services/tokenStore";
import { SignalRContext } from "./SignalRContext";

interface SignalRProviderProps {
  children: ReactNode;
}

export default function SignalRProvider({ children }: SignalRProviderProps) {
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState<boolean>(false);

  useEffect(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl("/hubs/Helpdesk", {
        accessTokenFactory: () => getAccessToken() ?? "",
      })
      .withAutomaticReconnect()
      .build();

    newConnection.onreconnecting(() => setIsConnected(false));
    newConnection.onreconnected(() => setIsConnected(true));
    newConnection.onclose(() => setIsConnected(false));

    let isMounted = true;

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
      .catch((err) => console.error("SignalR connection failed:", err));

    return () => {
      isMounted = false;
      newConnection.stop();
    };
  }, []);

  const value = useMemo(
    () => ({
      connection,
      isConnected,
    }),
    [connection, isConnected],
  );

  return (
    <SignalRContext.Provider value={value}>{children}</SignalRContext.Provider>
  );
}
