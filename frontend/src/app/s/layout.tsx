import type { Metadata } from 'next';

// Paylaşılan notlar arama motorlarında listelenmez; bağlantıyı bilen okur.
export const metadata: Metadata = {
  title: 'Paylaşılan not — Chronic',
  robots: { index: false, follow: false },
  referrer: 'no-referrer',
};

export default function SharedLayout({ children }: { children: React.ReactNode }) {
  return children;
}
