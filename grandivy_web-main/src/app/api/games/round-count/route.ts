import { auth } from "@/lib/auth";
import { NextRequest, NextResponse } from "next/server";

import { SubRoomType } from "@/store/server/games/interface";
import { axios } from "@/lib/axios";

export const dynamic = "force-dynamic";
export async function GET(request: NextRequest) {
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
      Date.UTC(today.getFullYear(), today.getMonth(), today.getDate(), 0, 0, 0)
    ).toISOString();
  };

  try {
    const { data } = await axios.get(
      `/SubRooms?$select=Id&$filter=RoomId eq ${roomId}&$expand=GameTables($select=Id;$expand=Rounds($select=Id;$filter=Status eq 0 and StartTime ge ${getTodayDateTimeUTC()}))`
    );

    let totalGameInstances = 0;

    data.value.forEach((subRoom: SubRoomType) => {
      totalGameInstances += subRoom.Room?.Rounds?.length as number;
    });

    return NextResponse.json({ message: "success", data: totalGameInstances });
  } catch (error) {
    return NextResponse.json(
      { error: (error as Error)?.message },
      { status: 500 }
    );
  }
}
