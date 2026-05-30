import { useState, useEffect, Dispatch, SetStateAction, useRef } from "react";
import { Button } from "@/components/ui/button";
import { cn, debounce } from "@/lib/utils";
import LotteryRoomInfoContainer from "./lottery-room-info-container";
import BettingConsole from "./betting-console";
import HowToPlayDialog from "./how-to-play-dialog";
import ShowGameFinishAlert from "./show-game-finish-alert";
import {
  GameRoomById,
  GameRoomType,
  SubRoomType,
} from "@/store/server/games/interface";
import { useQueryClient } from "@tanstack/react-query";
import { useFetchPlayerBettingAmount } from "@/store/server/player/queries";
import { CommonDialog } from "@/components/common-dialog";

interface BettingContainerProps {
  subRooms: SubRoomType[];
  subRoomId: string;
  setActiveTab: Dispatch<SetStateAction<GameRoomType>>;
  activeTab: GameRoomType;
  gameRoomMinBet?: GameRoomById[];
}

export default function BettingContainer({
  subRooms,
  subRoomId,
  gameRoomMinBet,
  setActiveTab,
  activeTab = "all",
}: BettingContainerProps) {
  const [showGameFinishAlert, setShowGameFinishAlert] = useState(false);
  const [gameInstancesRoundNumber, setGameInstancesRoundNumber] = useState(0);
  const [countDown, setCountDown] = useState(0);
  const [bettingValueRadioGroup, setBettingValueRadioGroup] = useState(10);
  const [roundId, setRoundId] = useState("");
  const [subRoomid, setSubRoomId] = useState("");
  const [disabledStates, setDisabledStates] = useState<Record<string, boolean>>(
    {}
  );
  const [showLimitDialog, setShowLimitDialog] = useState(false);
  const [hasShownLimitDialogMap, setHasShownLimitDialogMap] = useState<
    Record<string, boolean>
  >({});

  const { data: pendingBetAmount } = useFetchPlayerBettingAmount();

  const minimumAmount = Math.min(
    ...(gameRoomMinBet?.map((room) => room.MinBet) || [])
  );

  const maximumBettingAmount = Math.min(
    ...(gameRoomMinBet?.map((room) => room.MaximumBettingAmount) || [])
  );

  const pending = pendingBetAmount?.data ?? 0;
  const maxAllowedBet = Math.max(0, maximumBettingAmount - pending);

  const [open, setOpen] = useState(false);
  const [gameTableName, setGameTableName] = useState("");
  const [gameRule, setGameRule] = useState("");
  const queryClient = useQueryClient();
  const [gameOdd, setGameOdd] = useState(0);

  const checkTimeIsWithin = (startTime: string, endTime: string) => {
    const now = new Date();
    return now >= new Date(startTime) && now <= new Date(endTime);
  };

  const hasSpecialNumber = subRooms?.some(
    (room) => room.GameRoomType === "specialNumber"
  );

  const hasGameTables = subRooms?.some((room) => room.GameRoomType === "all");

  const filterAllGame = subRooms.filter(
    (subRoom) => subRoom.GameRoomType === "all"
  );

  const filterSpecialGame = subRooms.filter(
    (subRoom) => subRoom.GameRoomType === "specialNumber"
  );

  const filterGame = activeTab === "all" ? filterAllGame : filterSpecialGame;

  useEffect(() => {
    if (hasSpecialNumber && !hasGameTables) {
      setActiveTab("specialNumber");
    }
  }, [hasSpecialNumber, hasGameTables, setActiveTab]);

  useEffect(() => {
    if (!subRoomId) return;

    const hasShown = hasShownLimitDialogMap[subRoomId] ?? false;

    if (maxAllowedBet <= 0 && !hasShown) {
      setShowLimitDialog(true);
      setHasShownLimitDialogMap((prev) => ({
        ...prev,
        [subRoomId]: true,
      }));
    }
  }, [maxAllowedBet, subRoomId, hasShownLimitDialogMap]);

  const debouncedInvalidateQueries = useRef(
    debounce((id: string) => {
      [
        ["SubRoomsAndGameInstances", id],
        ["games"],
        ["round-count", subRoomId],
        ["currentPlayer", "pending-bet"],
        ["previous-result"],
        ["player-betting-record"],
      ].forEach((queryKey) => {
        queryClient.invalidateQueries({ queryKey });
      });
    }, 500)
  );

  useEffect(() => {
    const interval = setInterval(() => {
      const updatedDisabledStates: Record<string, boolean> = {};
      let hasActiveInstances = false;
      let stopCountdown = false;

      subRooms.forEach((subRoom) => {
        const roomRounds = subRoom.Room?.Rounds || [];
        subRoom.GameTables?.forEach((gameTable) => {
          const key = `${gameTable.SubRoomId}-${gameTable.Id}`;
          const activeInstances = roomRounds.filter(
            (gi) =>
              gi.RoomId === subRoom.Room?.Id &&
              gi.RoundStatus === "Pending" &&
              checkTimeIsWithin(gi.StartTime, gi.EndTime)
          );

          if ((activeInstances?.length as number) > 0) {
            hasActiveInstances = true;
            const currentInstance = activeInstances?.[0];
            setGameInstancesRoundNumber(currentInstance?.RoundNumber as number);
            setShowGameFinishAlert(false);

            const now = new Date();
            const startTime = new Date(currentInstance?.StartTime as string);

            let elapsed = Math.floor(
              (now.getTime() - startTime.getTime()) / 1000
            );

            if (elapsed >= 300) {
              elapsed = 300;
              stopCountdown = true;
              queryClient.invalidateQueries({
                queryKey: ["SubRoomsAndGameInstances"],
              });
            }

            setCountDown(elapsed);

            updatedDisabledStates[key] =
              currentInstance?.RoundStatus !== "Pending" ||
              !checkTimeIsWithin(
                currentInstance.StartTime,
                currentInstance.EndTime
              ) ||
              elapsed >= 300;
          } else {
            updatedDisabledStates[key] = true;
          }
        });
      });

      if (!hasActiveInstances || stopCountdown) {
        setShowGameFinishAlert(true);
        clearInterval(interval);
        debouncedInvalidateQueries.current(subRoomId);
      }

      setDisabledStates(updatedDisabledStates);
    }, 1000);

    return () => clearInterval(interval);
  }, [subRoomId, subRooms, queryClient]);

  const handleOpenConsole = (
    gameTableName: string,
    gameRule: string,
    gameOdd: number,
    subRoomid: string,
    roundId: string
    // key: string // Add this parameter
  ) => {
    setGameOdd(gameOdd);
    setGameRule(gameRule);
    setGameTableName(gameTableName);
    setRoundId(roundId);
    setSubRoomId(subRoomid);
    // setSelectedGameTable(key); // Set the selected game table
    setOpen(true);
  };

  return (
    <div>
      {showGameFinishAlert && <ShowGameFinishAlert />}
      <LotteryRoomInfoContainer
        rounds={gameInstancesRoundNumber}
        roomId={subRooms?.[0]?.RoomId}
        countDown={Math.round(countDown)}
      />
      <div className="flex w-full mt-6">
        <div className="flex flex-col">
          {hasGameTables && (
            <Button
              variant={activeTab === "all" ? "primary" : "ghost"}
              className="rounded-none"
              onClick={() => setActiveTab("all")}
            >
              ALL
            </Button>
          )}
          {hasSpecialNumber && (
            <Button
              variant={activeTab === "specialNumber" ? "primary" : "ghost"}
              className="rounded-none"
              onClick={() => setActiveTab("specialNumber")}
            >
              Special
            </Button>
          )}
        </div>
        <div className="flex-1">
          {filterGame?.map((subRoom) => (
            <div key={subRoom?.Id} className="w-full">
              <p className="text-center py-2 bg-[#FAFDEB] text-[#77862E]">
                {subRoom.Name}
              </p>
              <div className="grid grid-cols-1">
                {subRoom.GameTables?.map((gameTable, i) => {
                  const key = `${gameTable.SubRoomId}-${gameTable.Id}`;
                  const roundId = subRoom.Room?.Rounds?.[0]?.Id as string;
                  return (
                    <div
                      key={`${key}-${i}`}
                      className={cn(
                        "grid",
                        gameTable.SecondLayoutName
                          ? "grid-cols-2"
                          : "grid-cols-1"
                      )}
                    >
                      <div
                        onClick={() => {
                          if (disabledStates[key]) return;
                          handleOpenConsole(
                            gameTable.FirstLayoutName,
                            gameTable.FirstRule,
                            gameTable.FirstOdds,
                            gameTable.SubRoomId,
                            roundId
                          );
                        }}
                        className={cn(
                          "flex items-center justify-center flex-col border flex-1 p-4 hover:bg-neutral-200 cursor-pointer transition-all",
                          disabledStates[key] &&
                            "opacity-50 cursor-not-allowed pointer-events-none"
                        )}
                      >
                        <p className="text-sm mb-3">
                          {gameTable.FirstLayoutName}
                        </p>
                        <span className="text-[10px] text-muted-foreground">
                          Odds {gameTable.FirstOdds}
                        </span>
                      </div>
                      {gameTable.SecondLayoutName && (
                        <div
                          onClick={() => {
                            if (disabledStates[key]) return;
                            handleOpenConsole(
                              gameTable.SecondLayoutName,
                              gameTable.SecondRule,
                              gameTable.SecondOdds,
                              gameTable.SubRoomId,
                              roundId
                            );
                          }}
                          className={cn(
                            "flex items-center justify-center flex-col border flex-1 p-4 hover:bg-neutral-200 cursor-pointer transition-all",
                            disabledStates[key] &&
                              "opacity-50 cursor-not-allowed pointer-events-none"
                          )}
                        >
                          <p className="text-sm mb-3">
                            {gameTable.SecondLayoutName}
                          </p>
                          <span className="text-[10px] text-muted-foreground">
                            Odds {gameTable.SecondOdds}
                          </span>
                        </div>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      </div>
      <div className="my-10">
        <HowToPlayDialog />
      </div>
      {(countDown <= 300 || gameInstancesRoundNumber <= 0) && (
        <BettingConsole
          key={roundId}
          open={open}
          gameRule={gameRule}
          gameOdd={gameOdd}
          subRoomId={subRoomid}
          roundId={roundId}
          gameTableName={gameTableName}
          minimumAmount={minimumAmount}
          maximumAmount={maxAllowedBet}
          bettingValueRadioGroup={bettingValueRadioGroup}
          setOpen={setOpen}
          setBettingValueRadioGroup={setBettingValueRadioGroup}
        />
      )}
      <CommonDialog
        isOpen={showLimitDialog}
        setIsOpen={setShowLimitDialog}
        title="Bet Amount Limited!"
        description="You have reached the maximum betting limit. Please wait for the next round."
        isShowFooter={false}
      />
    </div>
  );
}
