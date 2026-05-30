"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";

import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React from "react";
import ModifyPasswordForm from "./components/modify-password-form";

const ModifyPasswordPage = () => {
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
          <span className="text-base">Lottery Game Rooms</span>
        </Button>
        <ModifyPasswordForm />
      </div>
    </>
  );
};

export default ModifyPasswordPage;
