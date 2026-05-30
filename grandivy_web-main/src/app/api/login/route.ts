import { axios } from "@/lib/axios";
import { AxiosError } from "axios";

export async function POST(request: Request) {
  const { username, password, deviceId, ipAddress, location, deviceType } =
    await request.json();

  try {
    const response = await axios.post(`/Login`, {
      username,
      password,
      deviceId,
      ipAddress,
      location,
      deviceType,
    });

    const data = response.data;

    return Response.json({
      id: data.id,
      username: data.username,
      lastloginTime: data.lastLoginAt,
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
