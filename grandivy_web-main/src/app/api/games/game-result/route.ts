import { axios } from "@/lib/axios";
import { NextResponse } from "next/server";

export const dynamic = "force-dynamic";
export async function GET() {
  try {
    const { data } = await axios.get(
      "/Games?$expand=Rooms($expand=Rounds($top=1;$orderBy=CreatedAt desc;$filter=RoundStatus eq 1))"
    );
    return Response.json({ message: "success", data });
  } catch (error) {
    return NextResponse.json(
      { error: (error as Error)?.message },
      { status: 500 }
    );
  }
}
