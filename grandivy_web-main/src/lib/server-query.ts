import axios from "axios";
import config from "@/config";
import { auth } from "./auth";

export async function mutatePlayerActivities(
  type: "Login" | "Logout",
  ipAddress: string
) {
  const session = await auth();
  if (!session) {
    return null;
  }

  try {
    const { data } = await axios.get(
      `${config.apiService}/PlayerActivities?$filter=PlayerId eq ${session.user.id}`
    );

    const existingData = data.value[0];

    const requestBody = {
      PlayerId: session.user.id,
      LoginIP: ipAddress,
      LastLoginTime:
        type === "Login" ? new Date() : existingData?.LastLoginTime || null,
      LastLogoutTime:
        type === "Logout" ? new Date() : existingData?.LastLogoutTime || null,
    };

    if (!existingData) {
      await axios.post(`${config.apiService}/PlayerActivities/`, requestBody, {
        headers: { "Content-Type": "application/json" },
      });
    } else {
      await axios.patch(
        `${config.apiService}/PlayerActivities/${existingData.Id}`,
        requestBody,
        { headers: { "Content-Type": "application/json" } }
      );
    }

    return data;
  } catch (err) {
    // throw new Error(err);
    throw err;
  }
}
