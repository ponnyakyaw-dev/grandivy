import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { NextRequest } from "next/server";

export const dynamic = "force-dynamic";
export async function GET(request: NextRequest) {
  try {
    const searchParams = request.nextUrl.searchParams;
    const roomId = searchParams.get("roomId");

    const session = await auth();
    if (!session) {
      return new Response("Unauthorized", {
        status: 401,
      });
    }

    const getTodayDateTimeUTC = () => {
      const today = new Date();
      return new Date(
        Date.UTC(
          today.getFullYear(),
          today.getMonth(),
          today.getDate(),
          0,
          0,
          0
        )
      ).toISOString();
    };

    const res = await axios.get(
      `/SubRooms?$count=true&$filter=RoomId eq ${roomId}&$expand=GameTables($orderBy=Sort asc),Room($expand=Rounds($top=2;$filter=RoundStatus eq 0 and StartTime ge ${getTodayDateTimeUTC()};$orderby=StartTime desc))`,
      {
        headers: {
          "Content-Type": "application/json",
        },
      }
    );

    const roomsData = res.data;

    return Response.json({
      data: roomsData.value,
      count: roomsData["@odata.count"],
    });
  } catch {
    Response.json({ message: "Game Rounds Fetching is failed", status: 500 });
  }
}
