import { axios } from "@/lib/axios";
import { NextRequest, NextResponse } from "next/server";

export const dynamic = "force-dynamic";
export async function GET(request: NextRequest) {
  try {
    const searchParams = request.nextUrl.searchParams;
    const roomId = searchParams.get("roomId");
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
    const response = await axios.get(
      `/Rooms/${roomId}?$expand=Rounds($orderBy=CreatedAt desc;$filter=RoundStatus eq 1 and StartTime ge ${getTodayDateTimeUTC()})`
    );

    return NextResponse.json({ message: "success", data: response.data });
  } catch (error) {
    return NextResponse.json(
      { error: (error as Error)?.message },
      { status: 500 }
    );
  }
}
