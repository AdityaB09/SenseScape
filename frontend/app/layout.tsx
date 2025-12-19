import "../styles/globals.css";
import React from "react";

export const metadata = {
  title: "SenseScape.NET",
  description: "See how the world feels — not just what it says."
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
