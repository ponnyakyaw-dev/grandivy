import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { isValidDate } from "@/lib/utils";
import { BetTypeForRecord } from "@/store/server/games/interface";
import { AxiosError } from "axios";
import { revalidatePath } from "next/cache";
import { NextRequest } from "next/server";

export const dynamic = "force-dynamic";

// ---------- Handlers ----------
export async function GET(req: Request) {
  const session = await auth();
  if (!session) {
    return new Response("Unauthorized", { status: 401 });
  }

  // Extract query parameters
  const url = new URL(req.url);
  const fromDate = url.searchParams.get("fromDate") || "";
  const toDate = url.searchParams.get("toDate") || "";

  // Validate and format dates
  let formattedFromDate = "";
  let formattedToDate = "";

  if (fromDate && toDate) {
    if (!isValidDate(fromDate) || !isValidDate(toDate)) {
      return new Response(
        "Invalid date format. Dates should be in ISO 8601 format.",
        { status: 400 }
      );
    }

    formattedFromDate = new Date(fromDate).toISOString();
    formattedToDate = new Date(toDate).toISOString();
  } else {
    // Fallback to last 30 days
    const fallbackFromDate = new Date();
    fallbackFromDate.setDate(fallbackFromDate.getDate() - 30);
    formattedFromDate = fallbackFromDate.toISOString();
    formattedToDate = new Date().toISOString();
  }

  const betFilterQuery = `PlayerId eq ${session.user.id} and CreatedAt ge ${formattedFromDate} and CreatedAt le ${formattedToDate}`;

  // const apiUrl = `${config.apiService}/bets?$count=true&$filter=${betFilterQuery}&$orderby=CreatedAt asc&$expand=Round($expand=GameTable($expand=SubRoom($expand=Room)))`;
  const apiUrl = `/bets?$expand=SubRoom,Round($expand=Room)&$filter=${betFilterQuery}&$orderby=CreatedAt asc`;
  const totalBettingUrl = `/bets?$count=true&$filter=${betFilterQuery} and BetStatus ne 'Cancel'`;
  const totalAmountUrl = `/bets?$count=true&$filter=${betFilterQuery} and BetStatus ne 'Cancel' and BetStatus ne 'Pending'`;
  const totalWinAmountUrl = `/bets?$count=true&$filter=${betFilterQuery} and BetStatus eq 'Win'`;
  const totalLoseAmountUrl = `/bets?$count=true&$filter=${betFilterQuery} and BetStatus eq 'Lose'`;

  try {
    const [
      betDataResponse,
      winCountResponse,
      amountResponse,
      winResponse,
      loseResponse,
    ] = await Promise.all([
      axios.get<ODataResponse<BetTypeForRecord[]>>(apiUrl),
      axios.get<ODataResponse<BetTypeForRecord[]>>(totalBettingUrl),
      axios.get<ODataResponse<BetTypeForRecord[]>>(totalAmountUrl),
      axios.get<ODataResponse<BetTypeForRecord[]>>(totalWinAmountUrl),
      axios.get<ODataResponse<BetTypeForRecord[]>>(totalLoseAmountUrl),
    ]);

    const totalBettingCount = winCountResponse.data["@odata.count"] ?? 0;

    const totalAmount = amountResponse.data.value.reduce(
      (sum, bet) => sum + bet.Amount,
      0
    );

    const totalPayout = winResponse.data.value.reduce(
      (sum, bet) => sum + bet.Payout,
      0
    );
    const totalWin = winResponse.data.value.reduce(
      (sum, bet) => sum + bet.Amount,
      0
    );
    const totalWinAmount = totalPayout - totalWin;

    const totalLoseAmount = loseResponse.data.value.reduce(
      (sum, bet) => sum + bet.Amount,
      0
    );

    const totalProfit = totalWinAmount - totalLoseAmount;

    return Response.json({
      data: betDataResponse.data.value,
      count: betDataResponse.data["@odata.count"] ?? 0,
      totalBettingCount,
      totalWinAmount,
      totalAmount,
      totalLoseAmount,
      totalProfit,
    });
  } catch (error: unknown) {
    if (error instanceof AxiosError) {
      console.error("Axios error:", error.response?.data || error.message);
      return new Response("Failed to fetch betting data", {
        status: error.response?.status || 500,
      });
    }

    if (error instanceof Error) {
      console.error("Unexpected error:", error.message);
      return new Response("Unexpected error occurred", { status: 500 });
    }

    console.error("Unknown error:", error);
    return new Response("Unknown error occurred", { status: 500 });
  }
}

export async function POST(request: Request) {
  try {
    const body: Omit<BetTypeForRecord, "Id" | "CreatedAt" | "Payout"> =
      await request.json();

    const response = await axios.post<BetTypeForRecord>(
      `/Bets`,
      {
        ...body,
        CreatedAt: new Date().toISOString(),
        Payout: 0,
      },
      {
        headers: { "Content-Type": "application/json" },
      }
    );

    return Response.json(response.data);
  } catch (error: unknown) {
    if (error instanceof AxiosError) {
      console.error("Axios error:", error.response?.data || error.message);
      return new Response("Failed to create bet", {
        status: error.response?.status || 500,
      });
    }

    if (error instanceof Error) {
      console.error("Unexpected error:", error.message);
      return new Response("Unexpected error occurred", { status: 500 });
    }

    return new Response("Unknown error occurred", { status: 500 });
  }
}

export async function PATCH(request: NextRequest) {
  try {
    const searchParams = request.nextUrl.searchParams;
    const bettingId = searchParams.get("bettingId");

    if (!bettingId) {
      return new Response("Missing bettingId", { status: 400 });
    }

    const reqBody: Partial<BetTypeForRecord> = await request.json();

    await axios.patch(`/Bets/${bettingId}`, reqBody);

    revalidatePath("/account/my-order");
    return Response.json({ success: true });
  } catch (error: unknown) {
    if (error instanceof AxiosError) {
      console.error("Axios error:", error.response?.data || error.message);
      return new Response("Failed to update bet", {
        status: error.response?.status || 500,
      });
    }

    if (error instanceof Error) {
      console.error("Unexpected error:", error.message);
      return new Response("Unexpected error occurred", { status: 500 });
    }

    return new Response("Unknown error occurred", { status: 500 });
  }
}
