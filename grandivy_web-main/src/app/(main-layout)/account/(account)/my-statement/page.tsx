"use client";

import CommonLoadingSkeleton from "@/components/common-loading-skeleton";
import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { DateRangePicker } from "@/components/date-range-picker";
import { Button } from "@/components/ui/button";

import { cn, maskString } from "@/lib/utils";
import { useFetchPlayerTransactionRecord } from "@/store/server/transactions/queries";
import { subDays } from "date-fns";
import { ChevronLeft, Dot } from "lucide-react";
import Image from "next/image";
import { useRouter } from "next/navigation";
import React, { useEffect, useState } from "react";
import { DateRange } from "react-day-picker";

const MyStatementPage = () => {
  const router = useRouter();
  const [date, setDate] = useState<DateRange | undefined>({
    from: subDays(new Date(), 1),
    to: new Date(),
  });
  const {
    data: playerTransactionRecord,
    isLoading,
    refetch,
  } = useFetchPlayerTransactionRecord(date);

  useEffect(() => {
    if (date?.from && date?.to) {
      refetch();
    }
  }, [date, refetch]);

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
          <span className="text-base">My Statements</span>
        </Button>

        <div className=" gap-y-4 flex flex-col-reverse">
          <div className="mt-6 space-y-4">
            <DateRangePicker date={date} setDate={setDate} />
            {isLoading ? (
              [1, 2, 3].map((number) => <CommonLoadingSkeleton key={number} />)
            ) : (playerTransactionRecord?.data.length as number) > 0 ? (
              playerTransactionRecord?.data?.map((statement, i) => (
                <div key={i} className="px-3 py-2 bg-neutral-100 rounded-md">
                  <div className="flex justify-between mb-2">
                    <div className="flex-col">
                      <div className="flex items-center">
                        <h3 className={cn("text-base font-semibold")}>
                          {statement.TransactionType}
                        </h3>
                        <Dot />
                        {statement.Status === "Success" ? (
                          <span className="text-green-500 text-sm font-semibold">
                            Success
                          </span>
                        ) : (
                          <span className="text-red-500 text-sm font-semibold">
                            Fail
                          </span>
                        )}
                      </div>
                      <p className={cn("text-sm font-semibold")}>
                        Amount: {statement.Amount}
                      </p>
                    </div>
                    <div className="flex-col items-end">
                      <h3 className="text-sm text-muted-foreground text-end mb-1">
                        {new Date(statement.TransactionTime).toLocaleString()}
                      </h3>
                    </div>
                  </div>
                  <p className="text-xs text-muted-foreground mt-1">
                    Payment Method: {statement.PaymentMethod}
                  </p>
                  <p className="text-xs text-muted-foreground mt-1">
                    Payment Address: {maskString(statement.PaymentAddress)}
                  </p>
                </div>
              ))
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
        </div>
      </div>
    </>
  );
};

export default MyStatementPage;
