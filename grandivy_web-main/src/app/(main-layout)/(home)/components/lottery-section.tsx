"use client";

import { Card } from "@/components/ui/card";
import { useFetchGame } from "@/store/server/games/queries";
import Image from "next/image";
import Link from "next/link";
import React from "react";

const LotterySection = () => {
  const { data: games, isLoading } = useFetchGame();

  return (
    <div className="py-1 px-6">
      <h2 className="font-semibold text-xl">Select Lottery</h2>

      {isLoading ? (
        <div className="flex justify-center h-[200px] items-center mt-10">
          <p className="text-muted-foreground text-lg animate-pulse">
            Loading games...
          </p>
        </div>
      ) : games && games.length > 0 ? (
        <div className="mt-6 grid grid-cols-3 md:grid-cols-4 gap-x-2 gap-y-3">
          {games.map((game) => (
            <Card
              key={game.Id}
              className="cursor-pointer hover:shadow-lg transition-shadow p-0"
            >
              <Link
                href={`/lottery/${game.Id}`}
                className="cursor-pointer group"
              >
                <div className="relative aspect-square rounded-lg overflow-hidden">
                  <Image
                    src={game.Image || "/assets/PNG/5 Mins Lotto.png"}
                    alt={game.Name}
                    fill
                    priority
                    sizes="(max-width: 768px) 100vw,
                    (max-width: 1200px) 50vw,
                    33vw"
                    className="object-cover rounded-lg"
                  />
                </div>
                <p className="my-2 text-center text-xs font-normal text-muted-foreground group-hover:text-green-800">
                  {game.Name}
                </p>
              </Link>
            </Card>
          ))}
        </div>
      ) : (
        <p className="mt-3 text-muted-foreground text-lg">No games to show</p>
      )}
    </div>
  );
};

export default LotterySection;
