import { ArrowUpDown, Bell, Download, Wallet } from "lucide-react";
import Link from "next/link";
import React from "react";

const ActionButtonSection = () => {
  const actionButtons = [
    {
      icon: <Wallet className="w-6 h-6" />,
      label: "Deposit Now",
      color: "bg-green-400",
      link: "/deposit",
      textColor: "text-green-800",
    },
    {
      icon: <ArrowUpDown className="w-6 h-6" />,
      label: "Cash-out",
      color: "bg-orange-400",
      link: "/account/withdraw",
      textColor: "text-orange-800",
    },
    {
      icon: <Download className="w-6 h-6" />,
      label: "Download",
      color: "bg-blue-400",
      link: "/download",
      textColor: "text-blue-800",
    },
    {
      icon: <Bell className="w-6 h-6" />,
      label: "Notification",
      color: "bg-red-400",
      link: "/notification",
      textColor: "text-red-800",
      hasNotification: true,
    },
  ];
  return (
    <div className=" grid grid-cols-4 my-3">
      {actionButtons.map((item) => {
        const isNotificationIcon = item.label === "Notification";
        return (
          <Link
            href={item.link}
            key={item.label}
            className="relative flex items-center justify-center flex-col cursor-pointer"
          >
            <div
              className={`relative size-12 ${item.color} rounded-full flex items-center justify-center text-white shadow-lg`}
            >
              {item.icon}
              {isNotificationIcon && (
                <div className="absolute top-0 right-1 size-2 bg-green-500 rounded-full animate-pulse" />
              )}
            </div>
            <p className="text-green-900 text-center font-semibold text-[12px] my-3">
              {item.label}
            </p>
          </Link>
        );
      })}
    </div>
  );
};

export default ActionButtonSection;
