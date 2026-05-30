import { axios } from "@/lib/axios";
import { NextRequest, NextResponse } from "next/server";

export async function GET(request: NextRequest) {
  const searchParams = request.nextUrl.searchParams;

  const gameId = searchParams.get("gameId");

  if (!gameId) {
    return NextResponse.json({ error: "Missing gameId" }, { status: 400 });
  }

  try {
    const { data } = await axios.get(
      `/Games/${gameId}?$expand=Rooms($orderby=Sort asc)`
    );

    return NextResponse.json({ message: "success", data });
  } catch (err) {
    console.error("getRoomsByGameId error:", err);
    return NextResponse.json({ data: [] }, { status: 500 });
  }
}
