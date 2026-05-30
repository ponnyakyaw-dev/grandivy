import { Button } from "@/components/ui/button";
import { ArrowLeftRight, Coins, Wallet } from "lucide-react";
import Link from "next/link";
import React from "react";

const AccountInfo = () => {
  return (
    <div className="flex items-center justify-center md:gap-5 gap-2 w-full">
      <Button
        variant="primary"
        size="sm"
        className=" rounded-full hover:bg-[#ab8030c7] md:text-sm text-xs"
      >
        <Link
          href={"/deposit"}
          className="flex items-center justify-center gap-x-2 "
        >
          <Wallet className=" size-4" /> Deposit
        </Link>
      </Button>
      <Button
        variant="primary"
        size="sm"
        className=" rounded-full hover:bg-[#ab8030c7] md:text-sm text-xs"
      >
        <Link
          href={"/account/withdraw"}
          className="flex items-center justify-center gap-x-2 w-full"
        >
          <Coins className=" size-4" /> Withdraw
        </Link>
      </Button>
      <Button
        variant="primary"
        size="sm"
        className=" rounded-full hover:bg-[#ab8030c7] md:text-sm text-xs"
      >
        <Link
          href={"/account/internal-transfer"}
          className="flex items-center justify-center gap-x-2 w-full"
        >
          <ArrowLeftRight className=" size-4" />
          Internal Transfer
        </Link>
      </Button>
    </div>
  );
};

export default AccountInfo;
