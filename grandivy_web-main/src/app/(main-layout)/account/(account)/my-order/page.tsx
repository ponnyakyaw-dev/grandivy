"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { DateRangePicker } from "@/components/date-range-picker";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import { subDays } from "date-fns";
import { ChevronLeft, Trash2 } from "lucide-react";
import { useRouter } from "next/navigation";
import React, { useEffect, useState, useRef } from "react";
import { DateRange } from "react-day-picker";
import dayjs from "dayjs";
import CommonLoadingSkeleton from "@/components/common-loading-skeleton";
import Image from "next/image";
import { useFetchBettingRecord } from "@/store/server/games/queries";
import { useBettingCancelGame } from "@/store/server/games/mutation";
import { toast } from "sonner";

const MyOrderPage = () => {
  const router = useRouter();
  const [date, setDate] = useState<DateRange | undefined>({
    from: subDays(new Date(), 1),
    to: new Date(),
  });

  const {
    data: playerBettingRecord,
    isLoading,
    refetch,
  } = useFetchBettingRecord(date);

  useEffect(() => {
    if (date?.from && date?.to) {
      refetch();
    }
  }, [date, refetch]);

  const [buttonStates, setButtonStates] = useState<Record<string, boolean>>({});
  const [cancelingId, setCancelingId] = useState<string | null>(null);

  const totalWins = playerBettingRecord?.totalWinAmount ?? 0;
  const totalLose = playerBettingRecord?.totalLoseAmount ?? 0;
  const totalProfit = playerBettingRecord?.totalProfit ?? 0;
  const totalBettingOrder = playerBettingRecord?.totalBettingCount ?? 0;

  const bettingCancel = useBettingCancelGame();

  const handleCancelBet = async (id: string) => {
    try {
      setCancelingId(id);
      await bettingCancel.mutateAsync({
        id,
        BetStatus: "Cancel",
      });
      toast.success("Bet canceled successfully");
    } catch {
      toast.error("Failed to cancel bet");
    } finally {
      setCancelingId(null);
    }
  };

  // ✅ Interval for disabling cancel buttons after draw time
  useEffect(() => {
    if (!playerBettingRecord?.data || playerBettingRecord.data.length === 0) {
      return;
    }

    const interval = setInterval(() => {
      setButtonStates((prevStates) => {
        const updated: Record<string, boolean> = { ...prevStates };

        playerBettingRecord.data.forEach((bet) => {
          if (bet.BetStatus === "Pending") {
            const now = Date.now();
            const drawTime = new Date(bet.Round.DrawTime).getTime();
            updated[bet.Id] = now >= drawTime;
          }
        });

        return updated;
      });
    }, 1000);

    return () => clearInterval(interval);
  }, [playerBettingRecord?.data]);

  const viewCreatedRef = useRef<Set<string>>(new Set());

  const makeBetViewCreate = async (id: string) => {
    if (viewCreatedRef.current.has(id)) return; // skip if already created
    viewCreatedRef.current.add(id);

    try {
      const res = await fetch(`/api/betting/view`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ BetId: id }),
      });

      if (!res.ok) {
        toast.error("Error when creating betting view record");
      }
    } catch (err) {
      toast.error("Network error when creating betting view record");
      console.error(err);
    }
  };

  useEffect(() => {
    if (!isLoading && playerBettingRecord?.data?.length) {
      let isCancelled = false;

      (async () => {
        try {
          // Filter only pending bets and create view for each
          const pendingBets = playerBettingRecord.data.filter(
            (pbr) => pbr.BetStatus === "Pending"
          );

          await Promise.all(
            pendingBets.map((pbr) => {
              if (!isCancelled) return makeBetViewCreate(pbr.Id);
            })
          );
        } catch (err) {
          if (!isCancelled) console.error(err);
        }
      })();

      return () => {
        isCancelled = true;
      };
    }
  }, [playerBettingRecord, isLoading]);

  return (
    <div className="p-4 pb-20">
      <CustomBreadcrumb />
      <Button
        className="flex items-center gap-2"
        variant="ghost"
        onClick={() => router.back()}
      >
        <ChevronLeft />
        <span className="text-base">Betting Records</span>
      </Button>

      <div className="mt-6">
        <DateRangePicker date={date} setDate={setDate} />
        <div className="mt-4 grid grid-cols-2 gap-y-3 bg-[#FAFDEB] p-4">
          <div className="flex flex-col">
            <h3 className="text-sm text-muted-foreground">Total Loss</h3>
            <span className="text-red-600 text-2xl font-bold">
              ${totalLose.toFixed(2)}
            </span>
          </div>
          <div className="flex flex-col">
            <h3 className="text-sm text-muted-foreground">Total Win</h3>
            <span className="text-[#94A34B] text-2xl font-bold">
              ${totalWins.toFixed(2)}
            </span>
          </div>
          <div className="flex flex-col">
            <h3 className="text-sm text-muted-foreground">Total Earning</h3>
            <span
              className={cn(
                "text-2xl font-bold",
                totalProfit < 0 ? "text-red-600" : "text-[#94A34B]"
              )}
            >
              ${totalProfit.toFixed(2)}
            </span>
          </div>
          <div className="flex flex-col">
            <h3 className="text-sm text-muted-foreground">
              Total Betting Order
            </h3>
            <span className="text-[#94A34B] text-2xl font-bold">
              {totalBettingOrder}
            </span>
          </div>
        </div>
      </div>

      {isLoading ? (
        <div className="space-y-4 mt-4">
          {[1, 2, 3].map((n) => (
            <CommonLoadingSkeleton key={n} />
          ))}
        </div>
      ) : playerBettingRecord?.data?.length ? (
        <div className="mt-10 gap-y-4 flex flex-col-reverse">
          {playerBettingRecord.data.map((bet) => (
            <div key={bet.Id} className="px-3 py-2 bg-neutral-100 rounded-md">
              <div className="flex flex-col justify-between gap-y-3 gap-x-1">
                <div className="flex flex-col gap-1">
                  <h3 className="text-sm text-gray-500">
                    Game Rounds ({bet.Round.RoundNumber})
                  </h3>
                  <span className="text-sm font-bold text-gray-800">
                    {bet.SubRoom.GameModel}&gt;
                    {bet.Round.Room?.Name}&gt;{bet.SubRoom.Name}&gt;
                    {bet.GameTableName}
                  </span>
                </div>
                <div className="flex items-center gap-x-4">
                  <div className="flex flex-col gap-1">
                    <h3 className="text-sm text-gray-500">Amount</h3>
                    <span className="text-lg font-medium text-gray-800">
                      ${bet.Amount.toFixed(2)}
                    </span>
                  </div>
                  <div className="flex flex-col gap-1">
                    <h3 className="text-sm text-gray-500">Payout</h3>
                    <span
                      className={`text-lg font-medium ${
                        bet.Payout > 0 ? "text-green-600" : "text-red-600"
                      }`}
                    >
                      ${bet.Payout.toFixed(2)}
                    </span>
                  </div>
                  <div className="flex flex-col gap-1">
                    <h3 className="text-sm text-gray-500">Status</h3>
                    <span
                      className={`text-lg font-semibold ${
                        bet.BetStatus === "Win"
                          ? "text-green-600"
                          : "text-red-600"
                      }`}
                    >
                      {bet.BetStatus}
                    </span>
                  </div>
                </div>
              </div>
              <div className="mt-3 flex items-center justify-between">
                <div className="flex flex-col sm:flex-row gap-4 sm:gap-8">
                  <div className="flex flex-col gap-1">
                    <h3 className="text-sm text-gray-500">Start Time</h3>
                    <span className="text-sm text-gray-800">
                      {dayjs(bet.Round.StartTime).format("DD/MM/YYYY HH:mm:ss")}
                    </span>
                  </div>
                  <div className="flex flex-col gap-1">
                    <h3 className="text-sm text-gray-500">End Time</h3>
                    <span className="text-sm text-gray-800">
                      {dayjs(bet.Round.EndTime).format("DD/MM/YYYY HH:mm:ss")}
                    </span>
                  </div>
                </div>
                {bet.BetStatus === "Pending" && (
                  <Button
                    variant="destructive"
                    size="sm"
                    disabled={buttonStates[bet.Id] || cancelingId === bet.Id}
                    onClick={() => handleCancelBet(bet.Id)}
                  >
                    <Trash2 className="w-4 h-4" /> Cancel
                  </Button>
                )}
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="mt-10 flex flex-col justify-center items-center">
          <Image
            src={"/assets/img/not_found_img.png"}
            alt="not found"
            width={150}
            priority
            height={150}
          />
          <p className="text-muted-foreground">No Data Found</p>
        </div>
      )}
    </div>
  );
};

export default MyOrderPage;
