import { useMutation, useQueryClient } from "@tanstack/react-query";
import axios, { AxiosError } from "axios";
import { toast } from "sonner";
import { BettingGamePayload } from "./interface";

const bettingGame = async (payload: BettingGamePayload) => {
  const response = await axios.post("/api/betting", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useBettingGame = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: BettingGamePayload) => bettingGame(payload),
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["games"] });
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg);
    },
  });
};

const bettingCancel = async ({
  id,
  BetStatus,
}: {
  id: string;
  BetStatus: "Cancel";
}) => {
  const response = await axios.patch(
    `/api/betting?bettingId=${id}`,
    { BetStatus },
    {
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

export const useBettingCancelGame = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: { id: string; BetStatus: "Cancel" }) =>
      bettingCancel(payload),
    onSuccess: () => {
      toast.success("Game Betting Successfully!");
    },
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["player-betting-record"] });
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg);
    },
  });
};
