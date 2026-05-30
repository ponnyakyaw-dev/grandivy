/* eslint-disable @typescript-eslint/no-explicit-any */

import { axios } from "@/lib/axios";

export async function POST(request: Request) {
  try {
    const { username, password, name, invitationCode, fundPassword } =
      await request.json();

    const response = await axios.post(`/Register`, {
      username,
      password,
      name,
      invitationCode,
      fundPassword,
    });

    const data = response.data;

    return Response.json({ id: data.id, username: data.username });
  } catch (error: any) {
    console.error(
      "Registration failed:",
      error?.response?.data || error.message
    );

    return new Response(
      JSON.stringify({
        error: error?.response?.data || error.message,
        details: error?.response?.data || error.message,
      }),
      {
        status: error?.response?.status || 500,
        headers: {
          "Content-Type": "application/json",
        },
      }
    );
  }
}
