import { maskString } from "@/lib/utils";
import { TransactionTypeRecord } from "@/store/server/transactions/interface";
import { format } from "date-fns";
import {
  ArrowDownIcon,
  ArrowUpIcon,
  CheckCircleIcon,
  XCircleIcon,
} from "lucide-react";
import React, { FC } from "react";

interface WithdrawRecordItemProps {
  record: TransactionTypeRecord;
}
const WithdrawRecordItem: FC<WithdrawRecordItemProps> = ({ record }) => {
  const isSuccess = record.Status === "Success";
  return (
    <div className="bg-white rounded-lg shadow-md overflow-hidden">
      <div className="p-4 flex items-center justify-between border-b border-gray-200">
        <div className="flex items-center space-x-3">
          <div
            className={`p-2 rounded-full ${
              isSuccess ? "bg-green-100" : "bg-red-100"
            }`}
          >
            {isSuccess ? (
              <ArrowUpIcon className="w-5 h-5 text-green-600" />
            ) : (
              <ArrowDownIcon className="w-5 h-5 text-red-600" />
            )}
          </div>
          <div>
            <h3 className="text-lg font-semibold">{record.TransactionType}</h3>
            <p className="text-sm text-gray-500">
              {format(
                new Date(record.TransactionTime),
                "MMM d, yyyy 'at' HH:mm"
              )}
            </p>
          </div>
        </div>
        <div className="text-right">
          <p className="text-xl font-bold">${record.Amount.toFixed(2)}</p>
          <p
            className={`text-sm font-medium flex items-center justify-end ${
              isSuccess ? "text-green-600" : "text-red-600"
            }`}
          >
            {isSuccess ? (
              <CheckCircleIcon className="w-4 h-4 mr-1" />
            ) : (
              <XCircleIcon className="w-4 h-4 mr-1" />
            )}
            {record.Status}
          </p>
        </div>
      </div>
      <div className="p-4 bg-gray-50">
        <div className="flex justify-between text-sm">
          <div>
            <p className="text-gray-500">Payment Method:</p>
            <p className="font-medium">{record.PaymentMethod}</p>
          </div>
          <div className="text-right">
            <p className="text-gray-500">Address:</p>
            <p className="font-medium">{maskString(record.PaymentAddress)}</p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default WithdrawRecordItem;
