import { GameRoundType } from "@/store/server/games/interface";
import Image from "next/image";
import React, { FC } from "react";

interface GameResultCardProps {
  results?: GameRoundType;
}

const GameResultCard: FC<GameResultCardProps> = ({ results }) => {
  const resultArray = results?.Result?.split(",");
  return (
    <div className="bg-white rounded-lg overflow-hidden shadow-lg">
      <div className="p-4 flex items-center justify-between border-b border-gray-200">
        <div className="flex items-center space-x-1 md:space-x-3">
          {resultArray?.map((item, i) => (
            <div
              key={`${item}-${i}`}
              className="relative size-[28px] md:size-[35px]"
            >
              <Image
                src="/assets/img/ball_icon.png"
                alt="ball icon"
                fill
                sizes="35px" // 👈 matches the max container size
                className="object-contain"
              />
              <span className="absolute  md:text-xs text-[10px] top-[46%] left-[46%] -translate-x-1/2 -translate-y-1/2 font-semibold">
                {item}
              </span>
            </div>
          ))}
        </div>
      </div>
      <div className="p-4 bg-gray-50">
        <div className="flex justify-between text-sm">
          Round number :({results?.RoundNumber})
        </div>
      </div>
    </div>
  );
};

export default GameResultCard;
