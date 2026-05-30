"use client";

import { CommonDialog } from "@/components/common-dialog";
import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { cn } from "@/lib/utils";
import { useFetchGameRomById } from "@/store/server/games/queries";
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { useSession } from "next-auth/react";
import Image from "next/image";
import { useParams, useRouter } from "next/navigation";
import React, { useState } from "react";

const LotteryRoom = () => {
  const router = useRouter();
  const { lotteryId } = useParams();

  const [isOpenNoEnoughCoinDialog, setIsOpenNoEnoughCoinDialog] =
    useState(false);
  const [isOpenUnauthorizedDialog, setIsOpenUnauthorizedDialog] =
    useState(false);
  const [isOpenMaxBetExceededDialog, setIsOpenMaxBetExceededDialog] =
    useState(false);
  const [maxBetLimit, setMaxBetLimit] = useState(0);

  const { data: userData } = useFetchPlayer();
  const { status } = useSession();

  const { data: gameRooms, isLoading: gameRoomsLoading } = useFetchGameRomById(
    Array.isArray(lotteryId) ? lotteryId[0] : lotteryId ?? ""
  );

  const { data: amount } = useFetchPlayerBettingAmount();

  return (
    <>
      <CommonDialog
        isOpen={isOpenUnauthorizedDialog}
        setIsOpen={setIsOpenUnauthorizedDialog}
        isShowFooter={true}
      />

      <div className="p-4 pb-20">
        {!gameRoomsLoading && (
          <CustomBreadcrumb
            isShow
            items={[{ label: gameRooms?.Name ?? "", href: "/" }]}
          />
        )}

        {(gameRooms?.Rooms?.length as number) > 0 ? (
          <div className="grid grid-cols-1 mt-6 gap-4">
            {gameRooms?.Rooms?.map((room, i) => {
              return (
                <div
                  onClick={() => {
                    if (status === "unauthenticated") {
                      setIsOpenUnauthorizedDialog(true);
                    } else if (
                      (userData?.data.Wallet.Balance as number) <
                      room.BalanceRequirement
                    ) {
                      setIsOpenNoEnoughCoinDialog(true);
                    } else if (
                      (amount?.data as number) >= room.MaximumBettingAmount
                    ) {
                      setMaxBetLimit(room.MaximumBettingAmount);
                      setIsOpenMaxBetExceededDialog(true);
                    } else {
                      router.push(`/lottery/${lotteryId}/room/${room.Id}`);
                    }
                  }}
                  key={`${room.Id}-${i}`}
                  className={cn(
                    "relative flex items-center w-full h-37.5 rounded-md cursor-pointer",
                    i % 2 === 0 ? "justify-end" : "justify-start"
                  )}
                >
                  <div className="flex items-end gap-x-5">
                    <Image
                      src={`/assets/vip/vip${i + 1}.png`}
                      alt="lottery_card"
                      fill
                      priority
                      className="rounded-md object-fill"
                    />
                    <div
                      className={cn(
                        "relative flex-1 top-0 ",
                        i % 2 === 0
                          ? " right-10 text-end"
                          : "left-10 text-start"
                      )}
                    >
                      <h3 className=" select-none font-mono text-[12px] text-shadow-accent  text-amber-100 font-extrabold">
                        Minimum bet : {room.MinBet}
                      </h3>
                      <h3 className=" font-mono select-none  text-[12px] text-amber-200 font-extrabold">
                        Balance requirement : {room.BalanceRequirement}
                      </h3>
                      <h3 className=" font-mono select-none  text-[12px] text-amber-200 font-extrabold">
                        Maximum Betting Amount : {room.MaximumBettingAmount}
                      </h3>
                    </div>
                  </div>
                </div>
              );
            })}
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
            <p className="text-muted-foreground">No Games Rooms</p>
          </div>
        )}
      </div>

      <CommonDialog
        isOpen={isOpenNoEnoughCoinDialog}
        setIsOpen={setIsOpenNoEnoughCoinDialog}
        title="No enough coin"
        description="Please fill the required coin amount before play the game"
        isShowFooter={false}
      />

      <CommonDialog
        isOpen={isOpenMaxBetExceededDialog}
        setIsOpen={setIsOpenMaxBetExceededDialog}
        title="Maximum Bet Exceeded"
        description={`Your betting amount exceeds the maximum allowed limit of ${maxBetLimit}. Please adjust your bet amount.`}
        isShowFooter={false}
      />
    </>
  );
};

export default LotteryRoom;
