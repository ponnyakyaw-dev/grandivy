import type { NextConfig } from "next";

const withBundleAnalyzer = require("@next/bundle-analyzer")({
  enabled: process.env.ANALYZE === "true",
});
const nextConfig: NextConfig = {
  /* config options here */
  output: "standalone",
  images: {
    remotePatterns: [
      {
        hostname: "loto-images.s3.amazonaws.com",
        protocol: "https",
        port: "",
        pathname: "/**",
      },
      {
        hostname: "grandivy.s3.amazonaws.com",
        protocol: "https",
        port: "",
        pathname: "/**",
      },
      {
        hostname: "grandivy.s3.ap-south-1.amazonaws.com",
        protocol: "https",
        port: "",
        pathname: "/**",
      },
    ],
  },
};

module.exports = withBundleAnalyzer(nextConfig);
