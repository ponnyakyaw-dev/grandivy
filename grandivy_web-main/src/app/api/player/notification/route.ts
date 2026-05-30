import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";

export const dynamic = "force-dynamic";
export async function GET() {
  const session = await auth();

  if (!session) {
    return new Response("Unauthorized", {
      status: 401,
    });
  }

  const res = await axios.get(
    `/Announcements?$filter=PlayerAnnouncements/any(p: p/PlayerId eq ${session.user.id}) or IsForAll eq true`,
    {
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  const data = res.data;

  return Response.json({
    data: data.value,
  });
}
