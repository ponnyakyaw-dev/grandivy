/* eslint-disable @typescript-eslint/no-explicit-any */

"use client";
import { useEffect } from "react";

declare global {
  interface Window {
    ssq: {
      push: (command: string, data?: any) => void;
    };
  }
}

export default function SalesSmartlyWidget({
  user,
}: {
  user?: {
    id: string;
    username: string;
    fundPassword: string;
    deviceId: string;
    isLocked: boolean;
  };
}) {
  useEffect(() => {
    const PLUGIN_SRC = process.env.NEXT_PUBLIC_CHAT_SALES as string;

    if (document.getElementById("salesmartly-script")) {
      if (user && window.ssq) {
        window.ssq.push("setLoginInfo", {
          user_id: user.id,
          user_name: user.username,
          email: `${user.username.toLowerCase().replace(/\s/g, "")}@gmail.com`,
          label_names: ["LoggedInUser"],
          description: "Loto user",
        });
      }
      return;
    }

    const script = document.createElement("script");
    script.id = "salesmartly-script";
    script.src = PLUGIN_SRC;
    script.async = true;
    script.defer = true;

    script.onload = () => {
      if (user && window.ssq) {
        window.ssq.push("setLoginInfo", {
          user_id: user.id,
          user_name: user.username,
          email: `${user.username.toLowerCase()}@gmail.com`,
          label_names: ["LoggedInUser"],
          description: "Next.js App User",
        });
      }
    };

    document.body.appendChild(script);
  }, [user]);

  return null;
}
