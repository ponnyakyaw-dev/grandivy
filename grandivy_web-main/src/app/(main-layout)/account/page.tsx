"use client";

import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import {
  CalendarDays,
  Clipboard,
  ClipboardCheck,
  File,
  Headphones,
  Settings,
  UserCircle,
} from "lucide-react";
import Link from "next/link";
import { useState } from "react";
import AccountInfo from "./components/account-info";
import Image from "next/image";
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { useFetchBettingRecord } from "@/store/server/games/queries";
import { subDays } from "date-fns";
import { DateRange } from "react-day-picker";

const AccountPage = () => {
  const [isCopyId, setIsCopyId] = useState(false);
  const { data: userData, isPending } = useFetchPlayer();
  const [date] = useState<DateRange | undefined>({
    from: subDays(new Date(), 1),
    to: new Date(),
  });
  const { data: pendingBetAmount } = useFetchPlayerBettingAmount();
  const { data: playerBettingRecord } = useFetchBettingRecord(date);
  const playerAvailableAmount = pendingBetAmount
    ? Number.isNaN(
        (userData?.data?.Wallet?.Balance as number) - pendingBetAmount.data
      )
      ? "---"
      : (
          (userData?.data?.Wallet?.Balance as number) - pendingBetAmount.data
        ).toFixed(2)
    : "---";

  const dailyProfit = playerBettingRecord?.totalProfit;
  return (
    <div className="">
      <div className="flex flex-col justify-end items-center bg-linear-to-t from-slate-50 to-[#bd9c61]  h-70 relative">
        <div className=" relative  w-full  ">
          <Avatar className="size-27.5 mx-auto ">
            <AvatarImage
              src="/assets/img/account_profile.png"
              alt="account profile"
            />
            <AvatarFallback>
              <div className="w-full h-full bg-gray-400" />
            </AvatarFallback>
          </Avatar>

          <Link href="/setting" className=" absolute right-3 -top-2">
            <Button
              variant="outline"
              className="  hover:bg-gray-50 group bg-transparent"
              size="icon"
            >
              <Settings
                className=" group-hover:stroke-black stroke-white"
                size={24}
                strokeWidth={2}
                absoluteStrokeWidth
              />
            </Button>
          </Link>
        </div>

        <div className="md:mt-5 mt-0 relative flex flex-col items-center">
          <div className="flex items-center gap-x-4">
            <h2 className="text-base font-bold">
              ID:{" "}
              {isPending
                ? "-----"
                : userData?.data.Id.slice(0, 6).toUpperCase()}
            </h2>
            <Button
              disabled={isPending}
              onClick={() => {
                window.navigator.clipboard.writeText(userData?.data.Id ?? "");
                setIsCopyId(true);
                setTimeout(() => {
                  setIsCopyId(false);
                }, 2000);
              }}
              variant={"outline"}
              size={"icon"}
            >
              {isCopyId ? <ClipboardCheck /> : <Clipboard />}
            </Button>
          </div>
          <h3 className="text-base font-bold text-center">
            {isPending ? "-----" : userData?.data.Username}
          </h3>
          <div className=" flex justify-between my-5">
            <p className=" border-r-2 pr-5 md:text-start text-center">
              Wallet Amount:{" "}
              <span className="text-green-500">${playerAvailableAmount}</span>
            </p>

            <p className=" pl-5 md:text-start text-center">
              Daily Profit:{" "}
              <span
                className={cn(
                  (dailyProfit as number) < 0
                    ? " text-red-500"
                    : "text-green-500"
                )}
              >
                ${dailyProfit?.toFixed(2) ?? "0.00"}
              </span>
            </p>
          </div>
        </div>
      </div>
      <div className="p-4 mt-4">
        <AccountInfo />
        <div className="relative w-full h-20 mt-6">
          <Image
            src="/assets/img/you_win_img.png"
            alt="you_win_img"
            fill
            className=" object-cover"
          />
        </div>
        <div className="grid grid-cols-3 mt-6">
          {SETTINGS_LINKS.map(({ name, Icon, link }) => (
            <Link
              href={link}
              key={name}
              className="flex flex-col items-center justify-center border px-1 py-4 hover:bg-neutral-200 transition-all cursor-pointer"
            >
              <Icon className="size-4.75" />
              <span className="text-xs mt-2 text-muted-foreground">{name}</span>
            </Link>
          ))}

          <div
            onClick={() => window.ssq.push("chatOpen")}
            className="flex flex-col items-center justify-center border px-1 py-4 hover:bg-neutral-200 transition-all cursor-pointer"
          >
            <Headphones className=" size-4.75" />
            <span className="text-xs mt-2 text-muted-foreground">
              Online service
            </span>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AccountPage;

const SETTINGS_LINKS = [
  {
    name: "Betting Record",
    Icon: CalendarDays,
    link: "/account/my-order",
  },
  {
    name: "Deposit Record",
    Icon: CalendarDays,
    link: "/account/deposit-record",
  },
  {
    name: "Withdraw Record",
    Icon: CalendarDays,
    link: "/account/withdraw-record",
  },
  {
    name: "Statement",
    Icon: File,
    link: "/account/my-statement",
  },
  {
    name: "Account Details",
    Icon: UserCircle,
    link: "/account/account-detail",
  },
  // {
  //   name: "Online Service",
  //   Icon: Headphones,
  //   link: "/",
  // },
];
