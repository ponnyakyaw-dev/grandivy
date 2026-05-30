import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";

export const dynamic = "force-dynamic";

export async function GET() {
  try {
    const session = await auth();
    if (!session) {
      return new Response("Unauthorized", { status: 401 });
    }

    // ✅ ORIGINAL QUERY YOU WANTED
    const res = await axios.get(
      `/Rooms?$expand=Rounds($top=1;$filter=RoundStatus eq 0)&$filter=Rounds/any(r: r/RoundStatus eq 0)&$count=true`,
      {
        headers: {
          "Content-Type": "application/json",
        },
      }
    );

    return Response.json(res.data);
  } catch (err) {
    return Response.json(
      { message: "Pending rounds fetching failed",err },
      { status: 500 }
    );
  }
}
