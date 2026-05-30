"use client";

import React, { FC, useState } from "react";
import Footer from "./footer";
import SalesSmartlyWidget from "@/components/Chatwidget";
import { useSession } from "next-auth/react";

interface ContentLayoutProps {
  children?: React.ReactNode;
}

const ContentLayout: FC<ContentLayoutProps> = ({ children }) => {
  const [isClient, setIsClient] = useState(false);
  const { data: userSession } = useSession();
  React.useEffect(() => {
    setIsClient(true);
  }, []);

  if (!isClient) return;
  return (
    <div className="  bg-gray-50 flex flex-col max-w-lg  mx-auto">
      {children}
      <Footer />
      <SalesSmartlyWidget user={userSession?.user} />
    </div>
  );
};

export default ContentLayout;
