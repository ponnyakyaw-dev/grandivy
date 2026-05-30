"use client";

import { mutatePlayerActivities } from "@/lib/server-query";
import useStore from "@/store/client/useStore";
import { useFetchIpAddres } from "@/store/server/setting/queries";
import { useQueryClient } from "@tanstack/react-query";
import { signOut, useSession } from "next-auth/react";
import { useEffect } from "react";
import { toast } from "sonner";

const UseWebSocket = () => {
  const { resetAuth, auth } = useStore();
  const { data } = useSession();
  const { data: IpAddress } = useFetchIpAddres();
  const queryClient = useQueryClient();

  useEffect(() => {
    // Safe to access `window` inside `useEffect`
    // const searchParams = new URLSearchParams(window.location.search);
    const deviceId = auth.deviceId ?? "";
    const userId = data?.user.id ?? "";

    if (!deviceId || !userId) {
      console.warn("Missing deviceId or userId");
      return;
    }

    const ws = new WebSocket(
      // `wss://a1t3yzmks4.execute-api.ap-south-1.amazonaws.com/production/?userId=${userId}&deviceId=${deviceId}&token=3ef329c2b843e91732dad908d966c2a1beeaca4f6f45e795c88756d18049a9bf`
      `wss://bkcvypdf3l.execute-api.ap-south-1.amazonaws.com/default/?userId=${userId}&deviceId=${deviceId}&token=3ef329c2b843e91732dad908d966c2a1beeaca4f6f45e795c88756d18049a9bf`
    );

    ws.onopen = () => {
      console.log("WebSocket connected");
      ws.send(
        JSON.stringify({
          action: "sendMessage",
          message: `Manual ping from ${deviceId}`,
          toUserId: userId,
        })
      );
    };

    ws.onmessage = (event) => {
      console.log({ event });
      const id = event.data.split("Manual ping from ")[1];

      // Ignore messages from self or invalid IDs
      if (!id || id === deviceId) return;

      console.log("Another device logged in, logging out...");

      // Log out user and clear state
      if (IpAddress?.ipAddress) {
        mutatePlayerActivities("Logout", IpAddress.ipAddress);
      }

      resetAuth();
      queryClient.clear();
      signOut({ redirectTo: "/" });

      ws.close();

      toast.error(
        "⚠️ Security Alert: You’ve been logged out because your account was accessed from another device.",
        { duration: 10000, dismissible: false }
      );
    };
    ws.onerror = (error) => {
      console.log("WebSocket error:", error);
    };

    ws.onclose = () => {
      console.log("WebSocket closed");
    };

    return () => {
      ws.close();
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [data?.user.id, IpAddress?.ipAddress]);
};

export default UseWebSocket;
