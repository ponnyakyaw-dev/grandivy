"use client";

import BannerSection from "./components/banner-section";
import { motion } from "motion/react";
import { useRef } from "react";
import LotterySection from "./components/lottery-section";
import ActionButtonSection from "./components/actionButton-section";
import Header from "@/Layout/header";
import { useFetchSiteSetting } from "@/store/server/setting/queries";

export default function LotteryApp() {
  const containerRef = useRef<HTMLDivElement>(null);
  const { data: siteSetting } = useFetchSiteSetting();

  return (
    <>
      <Header />
      {/* Main Banner */}
      <div className=" mb-20 ">
        <BannerSection />
        {/* Scrolling Notice */}
        <div className="overflow-hidden bg-[#0e1b2e] py-4">
          <motion.div
            ref={containerRef}
            className="flex flex-none gap-10 pr-14 whitespace-nowrap  text-[#ab8030]"
            animate={{ x: ["0%", "-50%"] }}
            transition={{
              ease: [0, 0, 1, 1],
              repeat: Infinity,
              duration: 10,
            }}
          >
            {[...Array(5)].map((_, i) => (
              <p key={i} className="font-extrabold  uppercase tracking-widest">
                {siteSetting?.BannerText ||
                  " VALUED CUSTOMER, PLEASE NOTE THAT OUR RECENT..."}
              </p>
            ))}
          </motion.div>
        </div>

        {/* Action Buttons */}
        <ActionButtonSection />

        {/* Select Lottery */}
        <LotterySection />

        {/* Bottom Navigation */}
      </div>
    </>
  );
}
