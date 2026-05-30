import { useMutation, useQueryClient } from "@tanstack/react-query";
import axios, { AxiosError } from "axios";
import { toast } from "sonner";
import {
  ModifyPasswordPayload,
  PlayerActivityPayload,
  UpdatePlayer,
  UpdatePlayerWallet,
} from "./interface";

const playerActivity = async (payload: PlayerActivityPayload) => {
  const response = await axios.post("/api/player/player-activities", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export function usePlayerActivity() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: PlayerActivityPayload) => playerActivity(payload),
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["pending-bet"] });
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg || "Withdrawal create failed! Try Again");
    },
  });
}

const modifyPassword = async (payload: ModifyPasswordPayload) => {
  const response = await axios.post("/api/modify-password", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useModifyPassword = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: ModifyPasswordPayload) => modifyPassword(payload),
    onSuccess: () => {
      toast.success("Password modified successfully");
    },
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["pending-bet"] });
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg || "Failed to modify password");
    },
  });
};

const updatePlayer = async (payload: UpdatePlayer) => {
  const response = await axios.patch("/api/player", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useUpdatePlayer = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdatePlayer) => updatePlayer(payload),
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg || "Failed to update player");
    },
  });
};

const updatePlayerWallet = async (payload: UpdatePlayerWallet) => {
  const response = await axios.patch("/api/player/wallet", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });

  return response.data;
};

export const useUpdatePlayerWallet = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: UpdatePlayerWallet) => updatePlayerWallet(payload),
    onSettled: () => {
      queryClient.invalidateQueries({ queryKey: ["currentPlayer"] });
    },
    onError: (error) => {
      const errMsg =
        error instanceof AxiosError
          ? error?.response?.data?.error
          : "Something went wrong";
      toast.error(errMsg || "Failed to update player");
    },
  });
};
