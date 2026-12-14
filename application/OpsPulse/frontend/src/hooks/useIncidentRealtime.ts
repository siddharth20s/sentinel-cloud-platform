import { useEffect, useRef, useState } from "react";
import {
  HubConnection,
  HubConnectionBuilder,
} from "@microsoft/signalr";

export function useIncidentRealtime(onIncidentChanged: () => void) {
  const [connectionState, setConnectionState] = useState("Connecting");

  const callbackRef = useRef(onIncidentChanged);

  callbackRef.current = onIncidentChanged;

  useEffect(() => {
    let disposed = false;

    const connection: HubConnection = new HubConnectionBuilder()
      .withUrl(import.meta.env.VITE_SIGNALR_HUB_URL)
      .withAutomaticReconnect()
      .build();

    connection.on("IncidentChanged", () => {
      callbackRef.current();
    });

    connection.onreconnecting(() => {
      if (!disposed) {
        setConnectionState("Reconnecting");
      }
    });

    connection.onreconnected(() => {
      if (!disposed) {
        setConnectionState("Connected");
        callbackRef.current();
      }
    });

    connection.onclose(() => {
      if (!disposed) {
        setConnectionState("Disconnected");
      }
    });

    connection
      .start()
      .then(() => {
        if (!disposed) {
          setConnectionState("Connected");
        }
      })
      .catch((error) => {
        if (!disposed) {
          console.error("SignalR connection failed:", error);
          setConnectionState("Disconnected");
        }
      });

    return () => {
      disposed = true;
      void connection.stop();
    };
  }, []);

  return connectionState;
}