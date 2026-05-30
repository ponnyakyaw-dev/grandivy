import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";
import { AxiosError } from "axios";

// ---- Types ----

interface UpdatePlayerInput {
  Username?: string;
  Name?: string;
  FundPassword?: string;
  Status?: string;
}

// ---- Helpers ----
function handleAxiosError(err: unknown, context: string): Response {
  const axiosErr = err as AxiosError<{ message?: string }>;
  console.error(
    `${context}:`,
    axiosErr.response?.data ?? axiosErr.message ?? err
  );
  return new Response(`${context}`, { status: 500 });
}

// ---- GET ----
export const dynamic = "force-dynamic";
export async function GET(): Promise<Response> {
  try {
    const session = await auth();
    if (!session) {
      return new Response("Unauthorized", { status: 401 });
    }

    try {
      const response = await axios.get<OdataUserResponse>(
        `/Players/${session.user.id}?$expand=Wallet`
      );

      return Response.json({ data: response.data });
    } catch (err) {
      return handleAxiosError(err, "Failed to fetch player data");
    }
  } catch (err) {
    console.error("Authentication error:", err);
    return new Response("Authentication failed", { status: 401 });
  }
}

// ---- PATCH ----
export async function PATCH(request: Request): Promise<Response> {
  try {
    const session = await auth();
    if (!session) {
      return new Response("Unauthorized", { status: 401 });
    }

    let updateInput: UpdatePlayerInput;
    try {
      updateInput = (await request.json()) as UpdatePlayerInput;
    } catch (err) {
      console.error("Invalid request body:", err);
      return new Response("Invalid request body", { status: 400 });
    }

    try {
      await axios.patch(`/Players/${session.user.id}`, updateInput);
      return Response.json({ success: true });
    } catch (err) {
      return handleAxiosError(err, "Failed to update player data");
    }
  } catch (err) {
    console.error("Authentication error:", err);
    return new Response("Authentication failed", { status: 401 });
  }
}
