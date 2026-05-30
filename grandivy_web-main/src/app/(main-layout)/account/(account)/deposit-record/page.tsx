"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Button } from "@/components/ui/button";
import { ChevronLeft } from "lucide-react";
import React from "react";
import DepositRecordItem from "./components/deposit-record-item";
import { useRouter } from "next/navigation";
import Image from "next/image";
import { useFetchTransaction } from "@/store/server/transactions/queries";

const DepositRecordPage = () => {
  const router = useRouter();
  const { data } = useFetchTransaction("Deposit");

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
          <span className="text-base">Deposit Records</span>
        </Button>

        {(data?.transactions?.length as number) > 0 ? (
          <div className="mt-10 gap-y-4 flex flex-col-reverse">
            {data?.transactions?.map((record) => (
              <DepositRecordItem key={record.Id} record={record} />
            ))}
          </div>
        ) : (
          <div className="mt-10 flex flex-col justify-center items-center">
            <Image
              src={"/assets/img/not_found_img.png"}
              alt="not found"
              priority
              width={150}
              height={150}
            />
            <p className="text-muted-foreground mt-4">No Data Found</p>
          </div>
        )}
      </div>
    </>
  );
};

export default DepositRecordPage;
