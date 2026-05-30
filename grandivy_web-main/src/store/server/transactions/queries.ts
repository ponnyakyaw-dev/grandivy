import { useQuery } from "@tanstack/react-query";
import axios from "axios";
import { endOfDay } from "date-fns";
import { DateRange } from "react-day-picker";
import { TransactionTypeRecord } from "./interface";

const fetchPlayerTransactionsRecord = async ({
  fromDate,
  toDate,
}: {
  fromDate?: string;
  toDate?: string;
}): Promise<{ data: TransactionTypeRecord[] }> => {
  const newToDate = toDate
    ? toDate
    : endOfDay(new Date(fromDate!)).toISOString();

  const response = await axios.get(
    `/api/transactions?fromDate=${fromDate}&toDate=${newToDate}`,
    {
      timeout: 10000,
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  return response.data;
};

export const useFetchPlayerTransactionRecord = (
  date: DateRange | undefined
) => {
  return useQuery({
    queryKey: ["player-transaction-record", date],
    retry: false,
    queryFn: () =>
      fetchPlayerTransactionsRecord({
        fromDate: date?.from?.toISOString(),
        toDate:
          date?.to?.getDay() === new Date().getDay()
            ? new Date().toISOString()
            : date?.to?.toISOString(),
      }),
  });
};

const fetchTransaction = async (
  type: TransactionType
): Promise<{ transactions: TransactionTypeRecord[] }> => {
  const response = await axios.get(`/api/player/transactions?type=${type}`, {
    timeout: 10000,
    headers: {
      "Content-Type": "application/json",
    },
  });
  return response.data;
};

export const useFetchTransaction = (type: TransactionType) => {
  return useQuery({
    queryKey: ["currentPlayer", "transactions", type],
    queryFn: () => fetchTransaction(type),
  });
};
