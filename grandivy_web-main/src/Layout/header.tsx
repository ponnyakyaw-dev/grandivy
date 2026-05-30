"use client";

import { Button } from "@/components/ui/button";
import Image from "next/image";
import Link from "next/link";
import React from "react";
import useStore from "@/store/client/useStore";
import { useRouter } from "next/navigation";
import { signOut, useSession } from "next-auth/react";
import {
  useFetchIpAddres,
  useFetchSiteSetting,
} from "@/store/server/setting/queries";
import { toast } from "sonner";
import { usePlayerActivity } from "@/store/server/player/mutation";

const Header = () => {
  const router = useRouter();
  const { status } = useSession();
  const { data: ipAddress } = useFetchIpAddres();
  const { data: setting } = useFetchSiteSetting();
  const playerActivities = usePlayerActivity();
  const { resetAuth } = useStore();

  return (
    <header className="bg-[#0e1b2e] px-4 py-3 flex items-center justify-between shadow-sm">
      <div className="flex items-center gap-2">
        <Link href={"/"} className="relative w-12 h-12">
          <Image
            src={setting?.Logo || "/1.png"}
            alt="logo"
            fill
            priority
            className=" object-contain"
          />
        </Link>
      </div>
      {status !== "authenticated" ? (
        <Button
          variant="secondary"
          className="bg-[#ab8030] hover:bg-[#ab8030c7]  rounded-md font-bold px-6"
          onClick={() => {
            router.push("/auth");
          }}
        >
          Sign in
        </Button>
      ) : (
        <Button
          variant="secondary"
          className="bg-[#ab8030] hover:bg-[#ab8030c7]  rounded-md font-bold px-6"
          onClick={async () => {
            try {
              playerActivities.mutate({
                type: "Logout",
                ipAddress: ipAddress?.ipAddress ?? "",
              });
              signOut({ redirectTo: "/" });
              resetAuth();
              toast.error("Logout successful");
            } catch (err) {
              console.log(err);
              toast.error("Logout failed! Try again");
            }
          }}
        >
          Sign out
        </Button>
      )}
    </header>
  );
};

export default Header;
