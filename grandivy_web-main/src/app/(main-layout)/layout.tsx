"use client";

import React, { FC, useEffect, useState } from "react";
import SalesSmartlyWidget from "@/components/Chatwidget";
import { signOut, useSession } from "next-auth/react";
import Footer from "@/Layout/footer";
import UseWebSocket from "@/hooks/use-websocket";
import { useFetchPlayer } from "@/store/server/player/queries";
import { toast } from "sonner";

interface ContentLayoutProps {
  children?: React.ReactNode;
}

const ContentLayout: FC<ContentLayoutProps> = ({ children }) => {
  const [isClient, setIsClient] = useState(false);
  const { data: userSession } = useSession();

  const { data: players } = useFetchPlayer();
  React.useEffect(() => {
    setIsClient(true);
  }, []);

  UseWebSocket();

  useEffect(() => {
    if (players?.data.Status === "Banned") {
      signOut({ redirectTo: "/" });
      toast.error("⚠️ You Account has banned");
    }
  }, [players]);

  if (!isClient) return;
  return (
    <div className="  bg-[#0e1b2e] flex flex-col max-w-lg mx-auto">
      <div className=" rounded-br-4xl rounded-bl-4xl bg-[#ffff] min-h-[90vh] mb-20">
        {children}
      </div>

      <Footer />
      <SalesSmartlyWidget user={userSession?.user} />
    </div>
  );
};

export default ContentLayout;
