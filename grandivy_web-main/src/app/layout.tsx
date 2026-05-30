import type { Metadata } from "next";
import "@/styles/global.css";
import Providers from "./providers";
import { geistMono, geistSans, vietnamProFont } from "@/styles/font";

export const metadata: Metadata = {
  title: "Grandivy",
  icons: "/logo.png",
  description:
    "Play Grandivy – your chance to win big with every spin! Simple, fun, and full of surprises. Try your luck today!",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body
        lang="en"
        className={`${vietnamProFont.variable} ${geistMono.variable} ${geistSans.variable} antialiased bg-[#999999]`}
        suppressHydrationWarning
      >
        <Providers>{children}</Providers>
      </body>
    </html>
  );
}
