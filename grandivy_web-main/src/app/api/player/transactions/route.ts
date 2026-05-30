import { NextRequest, NextResponse } from "next/server";
import { AxiosError } from "axios";
import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";

// ✅ Define allowed transaction types (adjust to your domain)
type TransactionType = "Deposit" | "Withdrawal" | "Transfer";

interface Transaction {
  Id: string;
  Amount: number;
  TransactionType: TransactionType;
  CreatedAt: string;
}

interface PlayerTransactionsResponse {
  Transactions: Transaction[];
}

export async function GET(req: NextRequest) {
  try {
    // ✅ Auth check
    const session = await auth();
    if (!session) {
      return NextResponse.json({ error: "Unauthorized" }, { status: 401 });
    }

    // ✅ Validate query param
    const { searchParams } = new URL(req.url);
    const type = searchParams.get("type");

    if (!type || !["Deposit", "Withdrawal", "Transfer"].includes(type)) {
      return NextResponse.json(
        { error: "Invalid or missing transaction type" },
        { status: 400 }
      );
    }

    // ✅ Fetch player transactions
    try {
      const response = await axios.get<PlayerTransactionsResponse>(
        `/Players/${session.user.id}?$expand=Transactions($filter=TransactionType eq '${type}')`,
        {
          headers: { "Content-Type": "application/json" },
        }
      );

      return NextResponse.json({
        transactions: response.data?.Transactions ?? [],
      });
    } catch (error: unknown) {
      if (error instanceof AxiosError) {
        console.error("Axios error:", error.response?.data || error.message);
        return NextResponse.json(
          { error: "Failed to fetch player data" },
          { status: error.response?.status || 500 }
        );
      }

      if (error instanceof Error) {
        console.error("Unexpected error:", error.message);
        return NextResponse.json(
          { error: "An unexpected error occurred" },
          { status: 500 }
        );
      }

      console.error("Unknown error:", error);
      return NextResponse.json(
        { error: "Unknown error occurred" },
        { status: 500 }
      );
    }
  } catch (err: unknown) {
    console.error("Top-level handler error:", err);
    return NextResponse.json({ error: "Server error" }, { status: 500 });
  }
}
