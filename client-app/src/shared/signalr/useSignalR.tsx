import { useContext } from "react";
import { SignalRContext } from "./SignalRContext";

export default function useSignalR() {
  const context = useContext(SignalRContext);

  if (!context) {
    throw new Error(
      "useHubConnection must be used within a HubConnectionProvider",
    );
  }

  return context;
}
