import Axios from "axios";

const isServer = typeof window === "undefined";
const baseURL = isServer
  ? process.env.API_URL || "https://grandivy.biz" // Server-side: Use internal Service Discovery or fallback to public
  : process.env.NEXT_PUBLIC_API_URL || "https://grandivy.biz";

export const axios = Axios.create({
  baseURL: baseURL + "/v1", // All API endpoints are under /v1
  headers: {
    Accept: "application/json",
    "Content-Type": "application/json",
  },
  timeout: 10000,
});
