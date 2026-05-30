"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React from "react";

import InternalTransferForm from "./components/internal-transfer-form";
import InternalTransferReminder from "./components/internal-transfer-reminder";

const InternalTransferPage = () => {
  const router = useRouter();
  return (
    <>
      <div className="p-4 pb-20 ">
        <CustomBreadcrumb />
        <Button
          className="flex items-center gap-2"
          variant={"ghost"}
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Internal Transfer</span>
        </Button>

        <InternalTransferForm />
        <InternalTransferReminder />
      </div>
    </>
  );
};

export default InternalTransferPage;
