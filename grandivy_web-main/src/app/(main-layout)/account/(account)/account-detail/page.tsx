"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React, { useEffect, useState } from "react";
import WalletSetupForm from "./components/wallet-setup-form";
import useVerifyFundPassword from "@/hooks/use-verify-fund-password";

const AccountDetail = () => {
  const router = useRouter();

  const [ConfirmDialog, confirm] = useVerifyFundPassword(
    "Verify Fund Password",
    "Verify your fund password to process"
  );

  // 👇 Local state — resets every visit to page
  const [checked, setChecked] = useState(false);

  useEffect(() => {
    const verify = async () => {
      if (checked) return;

      const isVerified = await confirm();
      if (!isVerified) {
        router.back();
        return;
      }

      setChecked(true); // Verified only for this page session
    };

    verify();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [checked]);

  return (
    <>
      <ConfirmDialog />
      <div className="p-4 pb-20 ">
        <CustomBreadcrumb />

        <Button
          className="flex items-center gap-2"
          variant={"ghost"}
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className="text-base">Account Detail</span>
        </Button>

        <div className="mt-10 gap-y-4 flex flex-col-reverse">
          <WalletSetupForm />
        </div>
      </div>
    </>
  );
};

export default AccountDetail;
