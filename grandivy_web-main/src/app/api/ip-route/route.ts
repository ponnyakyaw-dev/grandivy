import { axios } from "@/lib/axios";

export async function GET() {
  try {
    const response = await axios.get(`/playerips/GetMyIpAndLocation`);

    return Response.json(response.data);
  } catch (error) {
    console.error("Error fetching IP address:", error);
    return Response.json({ error: "Failed to fetch IP address" });
  }
}
