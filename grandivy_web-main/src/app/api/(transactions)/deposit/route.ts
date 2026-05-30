/* eslint-disable @typescript-eslint/no-explicit-any */
import { NOTIFICATION_MESSAGES } from "@/constants";
import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";

export async function POST(request: Request) {
  const { Amount, PaymentMethod, ImageUrl, PaymentAddress } =
    await request.json();
  const session = await auth();

  if (!session) {
    return new Response("Unauthorized", { status: 401 });
  }

  try {
    const response = await axios.post(`/Transactions`, {
      Amount,
      PaymentMethod,
      PaymentAddress,
      PlayerId: session.user.id,
      TransactionTime: new Date().toISOString(),
      TransactionType: "Deposit",
      Status: "Pending",
      Evident: `${ImageUrl}`,
    });

    const transactionData = response.data;
    if (!transactionData.Id) {
      return new Response("Deposit create failed", { status: 500 });
    }

    // ✅ fixed payload
    await axios.post(`/Notifications`, {
      PlayerId: session.user.id,
      Message: NOTIFICATION_MESSAGES["Deposit-Create"],
      NotificationType: "Deposit",
      RelatedId: transactionData.Id,
      CreatedAt: new Date().toISOString(),
    });

    return Response.json({ success: true });
  } catch (error: any) {
    console.error(
      "Error creating deposit transaction:",
      error.response?.data || error.message
    );
    return new Response(
      `An error occurred: ${JSON.stringify(
        error.response?.data || error.message
      )}`,
      { status: error.response?.status || 500 }
    );
  }
}
