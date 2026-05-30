/* eslint-disable @typescript-eslint/no-explicit-any */

import { axios } from "@/lib/axios";

export async function POST(request: Request) {
  const { amount, transferFrom, transferTo } = await request.json();

  try {
    const response = await axios.post(`/Transfer`, {
      amount,
      transferFrom,
      transferTo,
    });

    const data = await response.data;

    return Response.json({ ...data });
  } catch (error) {
    const errorMessage =
      (error as any)?.response?.data || "An unknown error occurred";

    if ((error as any).response?.status === 500) {
      return new Response(JSON.stringify({ error: "UserId is not valid" }), {
        status: 500,
        headers: { "Content-Type": "application/json" },
      });
    }
    return new Response(JSON.stringify({ error: errorMessage }), {
      status: 400,
      headers: { "Content-Type": "application/json" },
    });
  }
}
