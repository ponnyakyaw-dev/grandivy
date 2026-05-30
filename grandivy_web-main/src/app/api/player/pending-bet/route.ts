import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { AxiosError } from "axios";

export const dynamic = "force-dynamic";

interface Bet {
  Amount: number;
}

interface PlayerData {
  Bets: Bet[];
}

export async function GET() {
  try {
    const session = await auth();

    if (!session) {
      return new Response("Unauthorized", { status: 401 });
    }

    const res = await axios.get<PlayerData>(
      `/Players/${session.user.id}?$select=Id&$expand=Bets($filter=BetStatus eq 2)`
    );

    const totalAmount = res.data.Bets.reduce(
      (total, bet) => total + bet.Amount,
      0
    );

    return Response.json({ data: totalAmount });
  } catch (error: unknown) {
    if (error instanceof AxiosError) {
      console.error("Axios error:", error.response?.data || error.message);
      return new Response("Failed to fetch player data", {
        status: error.response?.status || 500,
      });
    }

    if (error instanceof Error) {
      console.error("Unexpected error:", error.message);
      return new Response("An unexpected error occurred", { status: 500 });
    }

    console.error("Unknown error:", error);
    return new Response("Unknown error occurred", { status: 500 });
  }
}
