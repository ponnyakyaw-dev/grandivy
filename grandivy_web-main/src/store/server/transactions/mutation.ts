import { useMutation, useQueryClient } from "@tanstack/react-query";
import axios, { AxiosError } from "axios";
import { toast } from "sonner";
import {
  DepositPayload,
  TransferPayload,
  WithdrawPaymentPayload,
} from "./interface";

const transferPayment = async (payload: TransferPayload) => {
  const response = await axios.post("/api/transfer", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useTransferPayment = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: TransferPayload) => transferPayment(payload),
    onSuccess: () => {
      toast.success("Transfer successful");
    },
    onSettled: () => {
      queryClient.invalidateQueries({
        queryKey: ["currentPlayer", "pending-bet"],
      });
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

const depositPayment = async (payload: DepositPayload) => {
  const response = await axios.post("/api/deposit", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useDepositPayment = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: DepositPayload) => depositPayment(payload),
    onSuccess: () => {
      toast.success("Successfully create Deposit");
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
      toast.error(errMsg);
    },
  });
};

const withdrawPayment = async (payload: WithdrawPaymentPayload) => {
  const response = await axios.post("/api/withdraw", payload, {
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useWithdrawPayment = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: WithdrawPaymentPayload) => withdrawPayment(payload),
    onSuccess: () => {
      toast.success("Successfully create withdrawal");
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
      toast.error(errMsg || "Withdrawal create failed! Try Again");
    },
  });
};
