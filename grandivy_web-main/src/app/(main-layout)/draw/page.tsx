"use client";

import { Button } from "@/components/ui/button";

import { useFetchPlayerGameResult } from "@/store/server/games/queries";
import { ChevronLeft } from "lucide-react";
import { useRouter } from "next/navigation";
import React from "react";
import GameResultCard from "./components/game-result-card";
import CommonLoadingSkeleton from "@/components/common-loading-skeleton";

const GameDrawPage = () => {
  const router = useRouter();
  const { data, isPending } = useFetchPlayerGameResult();

  return (
    <div className="p-4 pb-20  ">
      <Button
        className="flex items-center gap-2"
        variant={"ghost"}
        onClick={() => router.back()}
      >
        <ChevronLeft />
        <span className="text-base">Game Results</span>
      </Button>

      {isPending && (
        <div className="space-y-4 mt-4">
          {[1, 2, 3].map((number) => (
            <CommonLoadingSkeleton key={number} />
          ))}
        </div>
      )}
      {data?.map((result) => (
        <div key={result.Id} className="mt-5 gap-y-4 flex flex-col">
          <h2 className=" text-lg font-bold">{result.Name}</h2>
          {result.Rooms?.map((room) => (
            <div className="" key={room.Id}>
              <h2 className=" font-bold my-1 ms-2">
                {room.Name}
                <span className=" text-xs ms-2">
                  Round number :({room?.Rounds?.[0]?.RoundNumber})
                </span>
              </h2>
              <GameResultCard
                key={room.Id}
                roomId={room.Id}
                results={room?.Rounds?.[0]}
              />
            </div>
          ))}
        </div>
      ))}
    </div>
  );
};

export default GameDrawPage;
