"use client";

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Zap, GitFork } from 'lucide-react';

const REPO_URL = 'https://github.com/aliayass/Chronic';

const links: Record<string, { label: string; href: string; external?: boolean }[]> = {
  Ürün: [
    { label: 'Özellikler', href: '/#features' },
    { label: 'Nasıl Çalışır?', href: '/#how-it-works' },
  ],
  Hesap: [
    { label: 'Giriş Yap', href: '/login' },
    { label: 'Kayıt Ol', href: '/register' },
  ],
  Proje: [
    { label: 'GitHub', href: REPO_URL, external: true },
    { label: 'Gizlilik', href: '/privacy' },
  ],
};

export function Footer() {
  return (
    <footer className="relative border-t border-white/5 overflow-hidden">
      <div className="max-w-7xl mx-auto px-4 pt-16 pb-8">
        <div className="grid grid-cols-2 md:grid-cols-4 gap-8 mb-16">
          {/* Brand */}
          <div className="col-span-2 md:col-span-1">
            <div className="flex items-center gap-2 mb-4">
              <div className="w-8 h-8 rounded-xl bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center">
                <Zap className="w-4 h-4 text-white" />
              </div>
              <span className="font-black text-lg text-[#f5f3ff]">Chronic</span>
            </div>
            <p className="text-sm text-[#52525b] leading-relaxed mb-4">
              Düzenli çalış, ilerlemeni kaydet.
            </p>
            <a
              href={REPO_URL}
              target="_blank"
              rel="noopener noreferrer"
              aria-label="GitHub"
              className="w-8 h-8 rounded-lg flex items-center justify-center hover:bg-white/5 transition-colors text-[#52525b] hover:text-[#a1a1aa]"
            >
              <GitFork className="w-4 h-4" />
            </a>
          </div>

          {/* Links */}
          {Object.entries(links).map(([section, items]) => (
            <div key={section}>
              <h4 className="text-xs font-bold uppercase tracking-widest text-[#52525b] mb-4">{section}</h4>
              <ul className="space-y-2.5">
                {items.map((item) => (
                  <li key={item.label}>
                    {item.external ? (
                      <a href={item.href} target="_blank" rel="noopener noreferrer" className="text-sm text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors">
                        {item.label}
                      </a>
                    ) : (
                      <Link href={item.href} className="text-sm text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors">
                        {item.label}
                      </Link>
                    )}
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </div>

        <div className="border-t border-white/5 pt-6 flex flex-col sm:flex-row items-center justify-between gap-4">
          <p className="text-xs text-[#52525b]">© {new Date().getFullYear()} Chronic</p>
          <p className="text-xs text-[#52525b]">Türkiye&apos;den 🇹🇷 ile yapıldı</p>
        </div>
      </div>

      {/* Large brand watermark */}
      <div className="absolute bottom-0 left-0 right-0 overflow-hidden pointer-events-none select-none" style={{ height: '180px' }}>
        <motion.div
          initial={{ opacity: 0 }}
          whileInView={{ opacity: 1 }}
          viewport={{ once: true }}
          className="absolute bottom-[-40px] left-1/2 -translate-x-1/2 whitespace-nowrap font-black tracking-[-0.04em] text-[180px] leading-none"
          style={{
            background: 'linear-gradient(to bottom, rgba(124,92,255,0.12), transparent)',
            WebkitBackgroundClip: 'text',
            WebkitTextFillColor: 'transparent',
            backgroundClip: 'text',
            userSelect: 'none',
          }}
        >
          CHRONIC
        </motion.div>
      </div>
    </footer>
  );
}
