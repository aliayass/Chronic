import type { Metadata } from "next";
import { GeistSans } from "geist/font/sans";
import { GeistMono } from "geist/font/mono";
import "./globals.css";
import { AuthProvider } from "@/context/AuthContext";
import { Toaster } from "sonner";
import { ConfirmProvider } from "@/components/ui/confirm-dialog";

export const metadata: Metadata = {
  title: "Chronic — Yeni Nesil Çalışma Defteri",
  description: "Notlar, proje yönetimi, AI destekli içerik analizi ve profesyonel blog — tek platformda.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html
      lang="tr"
      className={`${GeistSans.variable} ${GeistMono.variable} h-full antialiased`}
    >
      <head>
        <link rel="preconnect" href="https://fonts.googleapis.com" />
        <link rel="preconnect" href="https://fonts.gstatic.com" crossOrigin="anonymous" />
      </head>
      <body className="min-h-full flex flex-col bg-[#07060d] text-[#f5f3ff]">
        <AuthProvider>
          <ConfirmProvider>
            {children}
            <Toaster
              richColors
              position="top-right"
              toastOptions={{
                style: {
                  background: 'rgba(13, 12, 23, 0.95)',
                  border: '1px solid rgba(255,255,255,0.1)',
                  color: '#f5f3ff',
                  backdropFilter: 'blur(20px)',
                },
              }}
            />
          </ConfirmProvider>
        </AuthProvider>
      </body>
    </html>
  );
}
