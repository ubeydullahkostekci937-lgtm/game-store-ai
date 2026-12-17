import type { Metadata } from 'next';
import './globals.css';

export const metadata: Metadata = {
  title: 'GameStore AI — Oyun Mağazası ve Arcade Kütüphanesi',
  description: 'Yapay Zeka Destekli Yazılım Geliştirme dersi kapsamında Clean Architecture + HTML5 Canvas oyun mağazası',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="tr">
      <body>{children}</body>
    </html>
  );
}
