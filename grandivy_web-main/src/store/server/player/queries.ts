import { useQuery } from "@tanstack/react-query";
import axios from "axios";
import { BettingAmount, CurrentPlayerType } from "./interface";

const fetchPlayer = async (): Promise<{ data: CurrentPlayerType }> => {
  const response = await axios.get("/api/player", {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchPlayer = () => {
  return useQuery({
    queryKey: ["currentPlayer"],
    queryFn: fetchPlayer,
    select: (data) => data,
  });
};

const fetchPlayerPendingAmount = async (): Promise<BettingAmount> => {
  const response = await axios.get("/api/player/pending-bet", {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchPlayerBettingAmount = () => {
  return useQuery({
    queryKey: ["currentPlayer", "pending-bet"],
    queryFn: fetchPlayerPendingAmount,
  });
};

// const fetchPlayerRemainBet = async(): Promise<
