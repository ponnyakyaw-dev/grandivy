import { axios } from "@/lib/axios";
import { NextRequest, NextResponse } from "next/server";

export const dynamic = "force-dynamic";
export async function GET(request: NextRequest) {
  try {
    const searchParams = request.nextUrl.searchParams;
    const roomId = searchParams.get("roomId");
    const response = await axios.get(
      `/Rooms/${roomId}?$expand=Rounds($top=1;$orderBy=CreatedAt desc;$filter=RoundStatus eq 1)`
    );

    return NextResponse.json({
      message: "success",
      data: response.data.Rounds?.[0],
    });
  } catch (error) {
    return NextResponse.json(
      { error: (error as Error)?.message },
      { status: 500 }
    );
  }
}
