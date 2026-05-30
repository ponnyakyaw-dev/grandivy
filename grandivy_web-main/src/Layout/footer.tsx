"use client";

import { NAVIGATION } from "@/constants";
import { cn } from "@/lib/utils";
import { useSession } from "next-auth/react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import React from "react";

const Footer = () => {
  const pathname = usePathname();
  const { status } = useSession();

  return (
    <footer className=" mt-auto">
      <div className="flex items-center bg-[#0e1b2e] shadow-md fixed  left-0 right-0 bottom-0 max-w-lg justify-evenly container mx-auto">
        {NAVIGATION.map(({ Icon, name, link }) => {
          const isActive = pathname === link;

          if (name === "Account") {
            if (status === "authenticated") {
              return (
                <Link
                  href={link}
                  key={name}
                  className={cn(
                    "w-full flex items-center justify-center flex-col py-5 relative"
                    // pathname === link && "bg-[#E6EBD0]"
                  )}
                >
                  <Icon
                    className={cn(
                      "size-7 stroke-[#ab8030]",
                      isActive && "text-[#ab8030c7]"
                    )}
                  />
                  <p
                    className={cn(
                      "text-[10px] text-[#ab8030]",
                      isActive && "text-[#ab8030c7]"
                    )}
                  >
                    {name}
                  </p>
                  <div
                    className={cn(
                      "absolute bottom-0 h-0.75 w-full",
                      isActive && "bg-[#ab8030c7]"
                    )}
                  />
                </Link>
              );
            }
          } else {
            return (
              <Link
                href={link}
                key={name}
                className={cn(
                  "w-full flex items-center justify-center flex-col py-5 relative"
                  // pathname === link && "bg-[#E6EBD0]"
                )}
              >
                <Icon
                  className={cn(
                    "size-7 stroke-[#ab8030]",
                    isActive && "text-[#ab8030c7]"
                  )}
                />
                <p
                  className={cn(
                    "text-[10px] text-[#ab8030]",
                    isActive && "text-[#ab8030c7]"
                  )}
                >
                  {name}
                </p>
                <div
                  className={cn(
                    "absolute bottom-0 h-0.75 w-full",
                    isActive && "bg-[#ab8030c7]"
                  )}
                />
              </Link>
            );
          }
        })}
      </div>
    </footer>
  );
};

export default Footer;
