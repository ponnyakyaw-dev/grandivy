import Cookies from "js-cookie";
import { StateCreator } from "zustand";

type Auth = {
  deviceId: string;
};

export interface AuthSlice {
  auth: Auth;
  setAuth: (auth: Auth) => void;
  resetAuth: () => void;
}

const initialAuth: Auth = { deviceId: "" };

const createAuthSlice: StateCreator<AuthSlice> = (set) => {
  const cookieDeviceId = Cookies.get("device_Id");
  const initialAuthState: Auth = cookieDeviceId
    ? { deviceId: cookieDeviceId }
    : initialAuth;

  return {
    auth: initialAuthState,
    setAuth: (auth) =>
      set((state) => {
        Cookies.set("device_Id", auth.deviceId, {
          expires: 7,
          path: "/",
        });
        return { ...state, auth };
      }),
    resetAuth: () =>
      set((state) => {
        Cookies.remove("device_Id");
        return { ...state, auth: initialAuth };
      }),
  };
};

export default createAuthSlice;
