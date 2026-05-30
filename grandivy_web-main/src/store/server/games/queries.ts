import { useQuery } from "@tanstack/react-query";
import axios from "axios";
import { DateRange } from "react-day-picker";
import {
  AllGameType,
  BettingRecordType,
  GameDataType,
  GameIdByType,
  GameRoundType,
  ParamsType,
  RoomOdataType,
  SubRoomType,
} from "./interface";
import { endOfDay } from "date-fns";

const fetchGame = async (): Promise<
  ApiResponse<ODataResponse<AllGameType[]>>
> => {
  const response = await axios.get("/api/games", {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchGame = () => {
  return useQuery({
    queryKey: ["games"],
    queryFn: fetchGame,
    select: (data) => data.data.value,
  });
};

const fetchGameRoomById = async (
  gameId: string
): Promise<ApiResponse<GameIdByType>> => {
  const response = await axios.get(`/api/games/gameId?gameId=${gameId}`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchGameRomById = (gameId: string) => {
  return useQuery({
    queryKey: ["rooms", gameId],
    queryFn: () => fetchGameRoomById(gameId),
    enabled: !!gameId,
    select: (data) => data.data,
  });
};

const fetchSubRoomsAndGameInstance = async (
  roomId: string
): Promise<{ data: SubRoomType[]; count: true }> => {
  const response = await axios.get(`/api/games/rounds?roomId=${roomId}`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchSubRoomAndGameInstance = (roomId: string) => {
  return useQuery({
    queryKey: ["SubRoomsAndGameInstances", roomId],
    queryFn: () => fetchSubRoomsAndGameInstance(roomId),
    select: (data) => ({
      data: data.data,
      count: data.count,
    }),
    enabled: !!roomId,
  });
};

const fetchRoundCounts = async (roomId: string): Promise<{ data: number }> => {
  const response = await axios.get(`/api/games/round-count?roomId=${roomId}`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchRoundCount = (roomId: string) => {
  return useQuery({
    queryKey: ["round-count", roomId],
    queryFn: () => fetchRoundCounts(roomId),
  });
};

const fetchPreviousRoundResult = async (
  roomId: string
): Promise<{
  data: GameRoundType;
}> => {
  const response = await axios.get(
    `/api/games/complete-result?roomId=${roomId}`,
    {
      timeout: 10000,
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

interface PreviousSelectType {
  result: string;
  roundNumber: number;
}
export const useFetchPreviousResult = (roomId: string) => {
  return useQuery({
    queryKey: ["previous-result", roomId],
    queryFn: () => fetchPreviousRoundResult(roomId),
    select: (data): PreviousSelectType => {
      return {
        result: data.data.Result,
        roundNumber: data.data.RoundNumber,
      };
    },
  });
};

const fetchPlayerBettingRecord = async ({
  fromDate,
  toDate,
}: ParamsType): Promise<BettingRecordType> => {
  const newToDate = toDate
    ? toDate
    : endOfDay(new Date(fromDate!)).toISOString();
  const response = await axios.get(
    `/api/betting?fromDate=${fromDate}&toDate=${newToDate}`,
    {
      timeout: 10000,
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

export const useFetchBettingRecord = (date: DateRange | undefined) => {
  const getTodayDateTimeUTC = () => {
    return new Date(
      Date.UTC(
        date?.from?.getFullYear() ?? new Date().getFullYear(),
        date?.from?.getMonth(),
        date?.from?.getDate(),
        0,
        0,
        0
      )
    ).toISOString();
  };

  const getTodayEndDateTimeUTC = () => {
    const now = date?.to ?? new Date();
    return new Date(
      Date.UTC(
        now.getFullYear(),
        now.getMonth(),
        now.getDate(),
        23,
        59,
        59,
        999
      )
    ).toISOString();
  };
  return useQuery({
    queryKey: ["player-betting-record", date],
    retry: false,
    queryFn: () =>
      fetchPlayerBettingRecord({
        fromDate: getTodayDateTimeUTC(),
        toDate: getTodayEndDateTimeUTC(),
      }),
    enabled: !!date?.from && !!date?.to,
  });
};

const fetchPlayerGameResult = async (): Promise<
  ApiResponse<ODataResponse<GameDataType[]>>
> => {
  const response = await axios.get("/api/games/game-result", {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useFetchPlayerGameResult = () => {
  return useQuery({
    queryKey: ["game-result"],
    queryFn: () => fetchPlayerGameResult(),
    select: (data) => data.data.value,
  });
};

const fetchPlayerGameAllResult = async (
  roomId: string
): Promise<ApiResponse<RoomOdataType>> => {
  const response = await axios.get(
    `/api/games/game-result/roomId?roomId=${roomId}`,
    {
      timeout: 10000,
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

export const useFetchPlayerGameAllResult = (roomId: string) => {
  return useQuery({
    queryKey: ["game-all-result", roomId],
    queryFn: () => fetchPlayerGameAllResult(roomId),
    select: (data) => data.data,
  });
};

const fetchPendingRounds = async (): Promise<ApiResponse<RoomOdataType>> => {
  const response = await axios.get("/api/games/pending-rounds", {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchPendingRounds = () => {
  return useQuery({
    queryKey: ["pending-rounds"],
    queryFn: fetchPendingRounds,
    select: (res) => res.data.Rounds,
  });
};
