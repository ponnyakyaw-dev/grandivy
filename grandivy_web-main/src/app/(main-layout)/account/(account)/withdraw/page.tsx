"use client";

import { CommonDialog } from "@/components/common-dialog";
import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { ChevronLeft } from "lucide-react";
import React, { useState } from "react";
import WithdrawCreateForm from "./components/withdraw-create-form";
import WithDrawReminder from "./components/withdraw-reminder";
import { useRouter } from "next/navigation";

const WithdrawPage = () => {
  const router = useRouter();
  const [isOpenUnauthorizedDialog, setIsOpenUnauthorizedDialog] =
    useState(false);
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
          <span className="text-base">Withdrawal Records</span>
        </Button>

        <div className="mt-10 gap-y-4 flex flex-col-reverse">
          <WithDrawReminder />
          <WithdrawCreateForm />
        </div>
      </div>

      <CommonDialog
        isOpen={isOpenUnauthorizedDialog}
        setIsOpen={setIsOpenUnauthorizedDialog}
        isShowFooter={true}
      />
    </>
  );
};

export default WithdrawPage;
