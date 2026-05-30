import { auth } from "@/lib/auth";
import { axios } from "@/lib/axios";

export async function PATCH(request: Request) {
  const { walletAddress, walletId } = await request.json();
  const session = await auth();

  if (!session) {
    return new Response("Unauthorized", {
      status: 401,
    });
  }

  try {
    if (walletId) {
      await axios.patch(
        `/Wallets/${walletId}`,
        {
          WalletAddress: walletAddress,
        },
        {
          headers: {
            "Content-Type": "application/json",
          },
        }
      );
    } else {
      await axios.post(
        `/Wallets`,
        {
          WalletAddress: walletAddress,
          PlayerId: session.user.id,
          Balance: 0,
        },
        {
          headers: {
            "Content-Type": "application/json",
          },
        }
      );
    }

    return Response.json({ success: true });
  } catch (error) {
    console.log("Error updating player wallet:", error);
    return new Response(`Player information update failed: ${error}`, {
      status: 500,
    });
  }
}
