import { axios } from "@/lib/axios";
import { AxiosError } from "axios";

export async function POST(request: Request) {
  const { BetId } = await request.json();

  try {
    const response = await axios.post("/BetViews", {
      BetId,
    });

    const data = response.data;

    return Response.json({
      data,
    });
  } catch (error) {
    if (error instanceof AxiosError) {
      const { code, message } = error.response?.data;

      return new Response(JSON.stringify({ message }), {
        status: code,
      });
    }

    return new Response(`An error occurred: ${error}`, {
      status: 500,
    });
  }
}
