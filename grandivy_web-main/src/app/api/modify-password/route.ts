import { NextRequest, NextResponse } from "next/server";
import { AxiosError } from "axios";
import { axios } from "@/lib/axios";

export async function POST(request: NextRequest) {
  try {
    const { playerId, oldPassword, newPassword, confirmPassword } =
      await request.json();

    if (!playerId || !oldPassword || !newPassword || !confirmPassword) {
      return NextResponse.json({ message: "Missing fields" }, { status: 400 });
    }

    if (newPassword !== confirmPassword) {
      return NextResponse.json(
        { message: "Passwords do not match" },
        { status: 400 }
      );
    }

    const response = await axios.post(
      `/Password`,
      {
        playerId,
        oldPassword,
        newPassword,
      },
      {
        headers: {
          "Content-Type": "application/json",
        },
      }
    );

    return NextResponse.json({
      message: response.data.message,
      logout: true,
    });
  } catch (error) {
    if (error instanceof AxiosError) {
      const { code, message } = error.response?.data || {
        code: 500,
        message: "Unexpected error from external API",
      };
      return NextResponse.json({ message }, { status: code });
    }

    return NextResponse.json(
      { message: "Internal Server Error" },
      { status: 500 }
    );
  }
}
