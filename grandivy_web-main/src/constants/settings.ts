import { KeyRound, Lock, UserCircle } from "lucide-react";

export const SETTING_LINKS = [
  {
    name: "Profile information",
    link: "/setting/profile-detail",
    Icon: UserCircle,
  },
  {
    name: "Modify login password",
    link: "/setting/modify-password",
    Icon: Lock,
  },
  {
    name: "Set up payment password",
    link: "/setting/payment-password",
    Icon: KeyRound,
  },
];
