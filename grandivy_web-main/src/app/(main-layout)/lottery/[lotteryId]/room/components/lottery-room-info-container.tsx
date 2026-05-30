import Image from "next/image";
import {
  useFetchPlayer,
  useFetchPlayerBettingAmount,
} from "@/store/server/player/queries";
import { Badge } from "@/components/ui/badge";
import { useFetchPreviousResult } from "@/store/server/games/queries";

interface LotteryRoomInfoContainerProps {
  rounds: number;
  roomId: string;
  countDown: number;
}

export default function LotteryRoomInfoContainer({
  rounds,
  countDown,
  roomId,
}: LotteryRoomInfoContainerProps) {
  const formatCountDown = (time: number) => {
    const minutes = Math.floor(time / 60);
    const secs = time % 60;
    return `${minutes}:${secs < 10 ? `0${secs}` : secs}`;
  };
  const { data: userData } = useFetchPlayer();
  const { data: pendingBetAmount } = useFetchPlayerBettingAmount();
  const balance = userData?.data?.Wallet?.Balance ?? 0;
  const pending = pendingBetAmount?.data ?? 0;
  const playerBettableAmount = balance - pending;

  const { data: previousResult, isLoading } = useFetchPreviousResult(roomId);

  const resultArray = previousResult?.result.split(",");

  return (
    <div className="mt-6">
      <div className="flex items-center justify-center mt-2">
        {isLoading
          ? [...Array(11)].map((item, i) => (
              <div key={`${item}-${i}`} className="relative size-[40px]">
                <Image
                  src="/assets/img/ball_icon.png"
                  alt="ball icon"
                  fill
                  sizes="40px" // 👈 matches fixed container
                  className="object-contain"
                />
                <span className="absolute text-xs top-[46%] left-[46%] -translate-x-1/2 -translate-y-1/2 font-semibold">
                  0
                </span>
              </div>
            ))
          : resultArray?.map((item, i) => (
              <div key={`${item}-${i}`} className="relative size-[40px]">
                <Image
                  src="/assets/img/ball_icon.png"
                  alt="ball icon"
                  fill
                  sizes="40px" // 👈 same here
                  className="object-contain"
                />
                <span className="absolute text-xs top-[46%] left-[46%] -translate-x-1/2 -translate-y-1/2 font-semibold">
                  {item}
                </span>
              </div>
            ))}
      </div>

      <div className="mt-4 flex items-center justify-between">
        <div className="flex items-center gap-x-2">
          <p className="text-sm text-muted-foreground">{rounds} Round</p>
          <Badge variant="destructive">{formatCountDown(countDown)}</Badge>
        </div>

        <p className="text-sm">
          Your balance amount: ${playerBettableAmount.toFixed(2)}
        </p>
      </div>
    </div>
  );
}
