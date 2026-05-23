import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // ngrok ve benzeri tüneller için host kontrolünü kapat
  allowedDevOrigins: ["*.trycloudflare.com", "*"],
  async rewrites() {
    return [
      {
        source: "/api/:path*",
        destination: `${process.env.BACKEND_URL || "http://localhost:5000"}/api/:path*`,
      },
    ];
  },
};

export default nextConfig;
