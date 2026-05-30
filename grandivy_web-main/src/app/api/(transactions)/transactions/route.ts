import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { isValidDate } from "@/lib/utils";

export const dynamic = "force-dynamic";
export async function GET(req: Request) {
  const session = await auth();
  if (!session) {
    return new Response("Unauthorized", { status: 401 });
  }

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
  }

  let transactionFilterQuery = `TransactionType ne 'Bet' and PlayerId eq ${session.user.id} and`;
  if (formattedFromDate && formattedToDate) {
    transactionFilterQuery += ` TransactionTime ge ${formattedFromDate} and TransactionTime le ${formattedToDate}`;
  }

  if (!formattedFromDate && !formattedToDate) {
    const fallbackFromDate = new Date();
    fallbackFromDate.setDate(fallbackFromDate.getDate() - 30); // 30 days ago
    formattedFromDate = fallbackFromDate.toISOString();
    formattedToDate = new Date().toISOString(); // current date
    transactionFilterQuery += ` TransactionTime ge ${formattedFromDate} and TransactionTime le ${formattedToDate}`;
  }

  const apiUrl = `/Transactions?$filter=${transactionFilterQuery}&$orderBy=TransactionTime desc`;

  try {
    const res = await axios.get(apiUrl);

    const data = res.data;

    return Response.json({ data: data.value });
  } catch (error) {
    console.error("Error fetching Transactions data:", error);
    return new Response(
      "An error occurred while fetching the Transactions data.",
      {
        status: 500,
      }
    );
  }
}
