import { Geist, Geist_Mono } from "next/font/google";
import localFont from "next/font/local";

const geistSans = Geist({
  variable: "--font-geist-sans",
  subsets: ["latin"],
  preload: false,
});

const geistMono = Geist_Mono({
  variable: "--font-geist-mono",
  subsets: ["latin"],
  preload: false, // disable fetching fonts at build
});

const vietnamProFont = localFont({
  src: [
    {
      path: "../assets/fonts/BeVietnamPro-Bold.ttf",
      weight: "500",
      style: "normal",
    },
    {
      path: "../assets/fonts/BeVietnamPro-Regular.ttf",
      weight: "300",
      style: "normal",
    },
  ],
  variable: "--font-BeVietnamPro",
});

export { geistSans, geistMono, vietnamProFont };
