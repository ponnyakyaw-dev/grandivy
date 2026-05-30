"use client";

import { CustomBreadcrumb } from "@/components/custom-breadcrumb";
import { useFetchPlayerGameAllResult } from "@/store/server/games/queries";
import { useParams } from "next/navigation";
import React from "react";
import GameResultCard from "./components/game-result-card";
import CommonLoadingSkeleton from "@/components/common-loading-skeleton";

const GameAllResultPage = () => {
  const { gameId } = useParams();
  const { data, isPending } = useFetchPlayerGameAllResult(
    typeof gameId === "string" ? gameId : ""
  );

  return (
    <div className="p-4 pb-20  ">
      <CustomBreadcrumb
        isShow
        items={[{ label: data?.Name ?? "", href: "" }]}
      />
      <h2 className=" text-lg font-bold">All Game Result of {data?.Name}</h2>
      <div className=" space-y-3">
        {isPending ? (
          <div className="space-y-4 mt-4">
            {[1, 2, 3].map((number) => (
              <CommonLoadingSkeleton key={number} />
            ))}
          </div>
        ) : (
          data?.Rounds?.map((round) => (
            <GameResultCard key={round.Id} results={round} />
          ))
        )}
      </div>
    </div>
  );
};

export default GameAllResultPage;
