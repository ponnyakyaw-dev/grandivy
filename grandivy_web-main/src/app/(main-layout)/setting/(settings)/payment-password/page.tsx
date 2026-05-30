"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";

import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React from "react";
import PaymentPasswordForm from "./components/payment-password-form";

const PaymentPassword = () => {
  const router = useRouter();
  return (
    <>
      <div className=" p-4  pb-20  ">
        <CustomBreadcrumb />

        <Button
          className=" flex items-center gap-2"
          variant="ghost"
          onClick={() => router.back()}
        >
          <ChevronLeft />
          <span className=" text-base">Payment password</span>
        </Button>
        <PaymentPasswordForm />
      </div>
    </>
  );
};

export default PaymentPassword;
