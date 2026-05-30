import { DownloadIcon, Gamepad2, Home, UserCircle2 } from "lucide-react";

export const NOTIFICATION_MESSAGES = {
  "Withdraw-Create": "Withdraw Alert",
  "Deposit-Create": "Deposit Alert",
};

export const NAVIGATION = [
  {
    name: "Home",
    link: "/",
    Icon: Home,
  },
  {
    name: "Draw",
    link: "/draw",
    Icon: Gamepad2,
  },
  {
    name: "APP",
    link: "/app",
    Icon: DownloadIcon,
  },
  {
    name: "Account",
    link: "/account",
    Icon: UserCircle2,
  },
];
