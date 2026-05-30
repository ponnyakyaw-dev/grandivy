import { AxiosError } from "axios";
import { auth } from "@/lib/auth";
import { NOTIFICATION_MESSAGES } from "@/constants";
import { axios } from "@/lib/axios";

// Request body shape
interface WithdrawalRequest {
  Amount: number;
  PaymentMethod: string;
  PaymentAddress: string;
}

// Transaction response shape (adjust if your API returns more fields)
interface TransactionResponse {
  Id: string;
  Amount: number;
  PaymentMethod: string;
  PaymentAddress: string;
  PlayerId: string;
  TransactionType: string;
  Status: string;
}

// Notification payload
interface NotificationPayload {
  PlayerId: string;
  Message: string;
  NotificationType: string;
  RelatedId: string;
}

export async function POST(request: Request) {
  try {
    const { Amount, PaymentMethod, PaymentAddress } =
      (await request.json()) as WithdrawalRequest;

    const session = await auth();
    if (!session) {
      return new Response("Unauthorized", { status: 401 });
    }

    let transactionData: TransactionResponse;
    try {
      const transactionRes = await axios.post<TransactionResponse>(
        `/Transactions`,
        {
          Amount,
          PaymentMethod,
          PaymentAddress,
          PlayerId: session.user.id,
          TransactionTime: new Date().toISOString(),
          TransactionType: "Withdrawal",
          Status: "Pending",
        },
        { headers: { "Content-Type": "application/json" } }
      );

      transactionData = transactionRes.data;
      if (!transactionData?.Id) {
        return new Response("Withdrawal create failed", { status: 500 });
      }
    } catch (err) {
      const error = err as AxiosError<{ message?: string }>;
      console.error("Transaction API error:", error.response?.data || error);
      return new Response(
        JSON.stringify({
          success: false,
          message: error.response?.data?.message || "Transaction failed",
        }),
        { status: error.response?.status || 500 }
      );
    }

    try {
      const notificationPayload: NotificationPayload = {
        PlayerId: session.user.id,
        Message: NOTIFICATION_MESSAGES["Withdraw-Create"],
        NotificationType: "Withdrawal",
        RelatedId: transactionData.Id,
      };

      await axios.post(`/Notifications`, notificationPayload, {
        headers: { "Content-Type": "application/json" },
      });
    } catch (err) {
      const error = err as AxiosError<{ message?: string }>;
      console.error("Notification API error:", error.response?.data || error);
      // Don’t fail the whole request if notification fails
    }

    return Response.json({ success: true });
  } catch (err) {
    const error = err as AxiosError<{ message?: string }>;
    console.error("Withdrawal API error:", error.response?.data || error);

    return new Response(
      JSON.stringify({
        success: false,
        message: error.response?.data?.message || "Something went wrong",
      }),
      { status: error.response?.status || 500 }
    );
  }
}
