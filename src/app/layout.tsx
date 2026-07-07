import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "DrolGandor",
  description: "A creature-collecting base-builder — build your island, breed your Drakin, raid your rivals.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en" className="h-full antialiased">
      <body className="min-h-full flex flex-col font-sans">{children}</body>
    </html>
  );
}
