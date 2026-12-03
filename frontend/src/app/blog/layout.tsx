import type { Metadata } from 'next';
import Navbar from '@/components/layout/Navbar';

export const metadata: Metadata = {
  title: 'Blog — Chronic',
  description: 'Chronic kullanıcılarının teknik yazıları, notları ve deneyimleri.',
};

export default function BlogLayout({ children }: { children: React.ReactNode }) {
  return (
    <main className="relative min-h-screen overflow-hidden bg-[#07060d]">
      <div className="fixed inset-0 overflow-hidden z-0 pointer-events-none">
        <div className="absolute inset-0 grid-pattern opacity-30" />
        <div className="bg-orb bg-orb-1" style={{ opacity: 0.05 }} />
        <div className="bg-orb bg-orb-2" style={{ opacity: 0.04 }} />
      </div>
      <Navbar />
      <div className="relative z-10 pt-32 pb-24 px-4 sm:px-6">{children}</div>
    </main>
  );
}
