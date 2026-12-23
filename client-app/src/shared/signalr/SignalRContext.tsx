import type { HubConnection } from "@microsoft/signalr";
import { createContext } from "react";

interface SignalRContextType {
  connection: HubConnection | null;
  isConnected: boolean;
}

export const SignalRContext = createContext<SignalRContextType | null>(null);
