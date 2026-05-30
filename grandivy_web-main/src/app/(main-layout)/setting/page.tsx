"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { SETTING_LINKS } from "@/constants/settings";
import useStore from "@/store/client/useStore";
import { usePlayerActivity } from "@/store/server/player/mutation";
import { useFetchIpAddres } from "@/store/server/setting/queries";
import { ChevronLeft, ChevronRight, Headphones, LogOut } from "lucide-react";
import { signOut } from "next-auth/react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import React from "react";
import { toast } from "sonner";

const SettingPage = () => {
  const router = useRouter();
  const { data: ipAddress } = useFetchIpAddres();

  const playerActivities = usePlayerActivity();
  const { resetAuth } = useStore();

  return (
    <>
      <div className="p-4 space-y-3 pb-20">
        <CustomBreadcrumb />
        <Button
          className="flex items-center gap-2"
          variant={"ghost"}
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Settings</span>
        </Button>
        <div className="mt-6 space-y-3">
          {SETTING_LINKS.map(({ name, Icon, link }, i) => (
            <Link
              href={link}
              key={`${name}-${i}`}
              className="flex items-center gap-x-2 px-3 py-2 bg-neutral-100 hover:bg-neutral-200 rounded-md cursor-pointer transition-all"
            >
              <Icon className="size-[24px] text-[#94A34B]" />
              <span className="text-sm">{name}</span>
              <ChevronRight className="size-[24px] ml-auto" />
            </Link>
          ))}
          <div
            onClick={() => window.ssq.push("chatOpen")}
            className="flex items-center gap-x-2 px-3 py-2 bg-neutral-100 hover:bg-neutral-200 rounded-md cursor-pointer transition-all"
          >
            <Headphones className="size-[24px] text-[#94A34B]" />

            <span className="text-sm">Online service</span>

            <ChevronRight className="size-[24px] ml-auto" />
          </div>
        </div>

        <Button
          variant="primary"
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
          size="lg"
          className=" w-full rounded-full"
        >
          Logout <LogOut className=" size-5" />
        </Button>
      </div>
    </>
  );
};

export default SettingPage;
