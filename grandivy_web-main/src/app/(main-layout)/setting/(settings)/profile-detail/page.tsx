"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React from "react";
import AccountDetailForm from "./components/account-detail-form";

const ProfileDetailPage = () => {
  const router = useRouter();
  return (
    <>
      <div className="p-4 pb-20   ">
        <CustomBreadcrumb />

        <Button
          className="flex items-center gap-2"
          variant="ghost"
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Profile Detail</span>
        </Button>
        <AccountDetailForm />
      </div>
    </>
  );
};

export default ProfileDetailPage;
