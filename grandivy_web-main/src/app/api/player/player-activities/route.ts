import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { NextResponse } from "next/server";

export const dynamic = "force-dynamic";

export async function GET() {
  const session = await auth();

  if (!session) {
    return new Response("Unauthorized", { status: 401 });
  }

  try {
    const response = await axios.get(
      `/PlayerActivities?$filter=PlayerId eq ${session.user.id}&$count=true&$orderBy=LastLoginTime asc&$top=1`
    );

    return NextResponse.json({ data: response.data });
  } catch (err) {
    console.error("GET Activity Error:", err);
    return NextResponse.json(
      { error: "Failed to fetch activities" },
      { status: 500 }
    );
  }
}

export async function POST(req: Request) {
  const session = await auth();

  if (!session) {
    return NextResponse.json({ error: "Unauthorized" }, { status: 401 });
  }

  // Safely parse JSON
  let body: { type?: string; ipAddress?: string } = {};
  try {
    body = await req.json();
  } catch {
    return NextResponse.json({ error: "Invalid JSON body" }, { status: 400 });
  }

  const { type, ipAddress } = body;

  if (!type || !ipAddress) {
    return NextResponse.json(
      { error: "Missing type or ipAddress" },
      { status: 400 }
    );
  }

  try {
    const { data } = await axios.get(
      `/PlayerActivities?$filter=PlayerId eq ${session.user.id}`
    );

    const existingData = data.value[0];

    const requestBody = {
      PlayerId: session.user.id,
      LoginIP: ipAddress,
      LastLoginTime:
        type === "Login" ? new Date() : existingData?.LastLoginTime || null,
      LastLogoutTime:
        type === "Logout" ? new Date() : existingData?.LastLogoutTime || null,
    };

    if (!existingData) {
      await axios.post(`/PlayerActivities/`, requestBody, {
        headers: { "Content-Type": "application/json" },
      });
    } else {
      await axios.patch(`/PlayerActivities/${existingData.Id}`, requestBody, {
        headers: { "Content-Type": "application/json" },
      });
    }

    return NextResponse.json({ success: true });
  } catch (err) {
    console.error("POST Activity Error:", err);
    return NextResponse.json(
      { error: "Failed to update activity" },
      { status: 500 }
    );
  }
}
