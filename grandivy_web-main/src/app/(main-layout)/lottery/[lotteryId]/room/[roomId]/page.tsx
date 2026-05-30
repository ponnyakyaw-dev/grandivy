"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { Skeleton } from "@/components/ui/skeleton";
import {
  useFetchGameRomById,
  useFetchSubRoomAndGameInstance,
} from "@/store/server/games/queries";
import Image from "next/image";
import { useParams } from "next/navigation";
import React, { useState } from "react";
import BettingContainer from "../components/betting-container";
import { GameRoomType } from "@/store/server/games/interface";

const GameRoomPage = () => {
  const { roomId, lotteryId } = useParams();
  const subRoomId = Array.isArray(roomId) ? roomId[0] : roomId ?? "";
  const [activeTab, setActiveTab] = useState<GameRoomType>("all");
  const { data: subRooms, isLoading: subRoomsLoading } =
    useFetchSubRoomAndGameInstance(subRoomId);
  const { data: gameRooms, isLoading: gameRoomsLoading } = useFetchGameRomById(
    Array.isArray(lotteryId) ? lotteryId[0] : lotteryId ?? ""
  );
  const gameRoomMinBet = gameRooms?.Rooms?.filter((game) => game.Id === roomId);

  const LoadingSkeleton = () => (
    <div className="space-y-4 mt-10">
      <Skeleton className="h-12 w-full" />
      <div className="grid grid-cols-1 gap-4">
        {[...Array(3)].map((_, index) => (
          <Skeleton key={index} className="h-48 w-full" />
        ))}
      </div>
      <Skeleton className="h-24 w-full" />
    </div>
  );

  const hasGameTables = subRooms?.data?.some(
    (room) => (room?.GameTables?.length as number) > 0
  );

  return (
    <>
      <div className="p-4 mb-20">
        {!gameRoomsLoading && (
          <CustomBreadcrumb
            isShow
            items={[
              { label: gameRooms?.Name ?? "", href: `/lottery/${lotteryId}` },
              { label: gameRoomMinBet?.[0]?.Name ?? "", href: "#" },
            ]}
          />
        )}

        {subRoomsLoading ? (
          <LoadingSkeleton />
        ) : hasGameTables ? (
          <BettingContainer
            subRoomId={subRoomId}
            subRooms={subRooms?.data ?? []}
            gameRoomMinBet={gameRoomMinBet}
            setActiveTab={setActiveTab}
            activeTab={activeTab}
          />
        ) : (
          <div className="mt-10 flex flex-col justify-center items-center">
            <Image
              src="/assets/img/not_found_img.png"
              alt="not found"
              width={150}
              height={150}
              priority
            />
            <p className="text-muted-foreground">No Games Found</p>
          </div>
        )}
      </div>
    </>
  );
};

export default GameRoomPage;
