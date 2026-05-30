import { axios } from "@/lib/axios";

export const dynamic = "force-dynamic";
export async function GET() {
  try {
    const response = await axios.get(`/Settings`);
    const firstData = response.data?.value?.[0];
    return Response.json({
      data: firstData,
    });
  } catch (error) {
    return new Response(`An error occurred: ${error}`, {
      status: 500,
    });
  }
}
