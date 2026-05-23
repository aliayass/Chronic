"use client";

import React, { useRef } from 'react';
import Link from 'next/link';
import { motion, useScroll, useTransform } from 'framer-motion';
import { ArrowRight, Zap, FileText, CheckSquare, Sparkles, TrendingUp } from 'lucide-react';
import { staggerContainer, staggerItem } from '@/lib/animations';

const floatingCards = [
  {
    icon: <Sparkles className="w-4 h-4 text-[#7c5cff]" />,
    title: 'AI Analiz',
    sub: 'Not özetlendi',
    delay: 0,
    pos: 'top-[12%] -left-4 sm:-left-12',
  },
  {
    icon: <CheckSquare className="w-4 h-4 text-[#00d4a8]" />,
    title: '3 görev tamamlandı',
    sub: 'Bugün',
    delay: 0.5,
    pos: 'top-[40%] -right-4 sm:-right-12',
  },
  {
    icon: <TrendingUp className="w-4 h-4 text-[#a78bfa]" />,
    title: '+%42 verimlilik',
    sub: 'Bu hafta',
    delay: 1,
    pos: 'bottom-[20%] -left-4 sm:-left-16',
  },
];

export function Hero() {
  const ref = useRef<HTMLDivElement>(null);
  const { scrollYProgress } = useScroll({ target: ref, offset: ['start start', 'end start'] });
  const y = useTransform(scrollYProgress, [0, 1], [0, 80]);
  const opacity = useTransform(scrollYProgress, [0, 0.6], [1, 0]);

  return (
    <section ref={ref} className="relative min-h-screen flex flex-col items-center justify-center pt-32 pb-24 px-4 overflow-hidden">
      {/* Background */}
      <div className="absolute inset-0 pointer-events-none">
        <div className="bg-orb bg-orb-1" />
        <div className="bg-orb bg-orb-2" />
        <div className="bg-orb bg-orb-3" />
        <div className="absolute inset-0 grid-pattern opacity-60" />
        <div className="absolute inset-0 bg-gradient-to-b from-transparent via-transparent to-[#07060d]" />
      </div>

      <motion.div style={{ y, opacity }} className="relative z-10 flex flex-col items-center text-center max-w-5xl mx-auto w-full">
        {/* Eyebrow badge */}
        <motion.div
          initial={{ opacity: 0, y: -12 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.6, delay: 0.1 }}
          className="inline-flex items-center gap-2.5 px-4 py-2 rounded-full glass border border-[#7c5cff]/30 text-sm font-mono text-[#a78bfa] mb-8"
        >
          <Zap className="w-3.5 h-3.5 text-[#7c5cff]" style={{ animation: 'pulse-dot 1.5s ease-in-out infinite' }} />
          <span className="text-[#7c5cff]">&lt;</span>
          <span>Yeni Nesil Çalışma Defteri</span>
          <span className="text-[#7c5cff]">/&gt;</span>
        </motion.div>

        {/* Title */}
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          animate="show"
          className="space-y-2 mb-8"
        >
          <motion.h1
            variants={staggerItem}
            className="text-[clamp(56px,10vw,120px)] font-black tracking-[-0.03em] leading-[0.92] text-[#f5f3ff]"
          >
            Geleceği
          </motion.h1>
          <motion.h1
            variants={staggerItem}
            className="text-[clamp(56px,10vw,120px)] font-black tracking-[-0.03em] leading-[0.92]"
            style={{ fontFamily: 'Instrument Serif, Georgia, serif', fontStyle: 'italic' }}
          >
            <span className="gradient-text-animate">Not Edin.</span>
          </motion.h1>
        </motion.div>

        {/* Subtitle */}
        <motion.p
          initial={{ opacity: 0, y: 16 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.55, duration: 0.6 }}
          className="text-lg md:text-xl text-[#a1a1aa] max-w-2xl leading-relaxed text-balance mb-10"
        >
          Notlar, proje yönetimi, AI destekli analiz ve profesyonel blog — hepsi tek platformda.
        </motion.p>

        {/* CTAs */}
        <motion.div
          initial={{ opacity: 0, y: 16 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.7, duration: 0.5 }}
          className="flex flex-col sm:flex-row items-center gap-4 mb-8"
        >
          <Link href="/register">
            <motion.button
              whileHover={{ scale: 1.03, boxShadow: '0 0 32px rgba(124,92,255,0.5)' }}
              whileTap={{ scale: 0.97 }}
              className="relative flex items-center gap-2.5 px-8 py-4 rounded-2xl text-base font-semibold text-white overflow-hidden group"
            >
              <span className="absolute inset-0 bg-gradient-to-r from-[#7c5cff] to-[#a78bfa]" />
              <span className="absolute inset-0 bg-gradient-to-r from-[#6344ee] to-[#7c5cff] opacity-0 group-hover:opacity-100 transition-opacity" />
              <span className="relative">Hemen Başla</span>
              <ArrowRight className="relative w-4 h-4 group-hover:translate-x-1 transition-transform" />
            </motion.button>
          </Link>
          <Link href="#how-it-works">
            <motion.button
              whileHover={{ scale: 1.02 }}
              whileTap={{ scale: 0.98 }}
              className="flex items-center gap-2 px-7 py-4 rounded-2xl text-base font-medium text-[#a1a1aa] hover:text-[#f5f3ff] glass border border-white/10 hover:border-white/20 transition-all group"
            >
              Nasıl Çalışır?
              <ArrowRight className="w-4 h-4 rotate-90 group-hover:translate-y-0.5 transition-transform" />
            </motion.button>
          </Link>
        </motion.div>

        {/* Trust */}
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{ delay: 0.9, duration: 0.5 }}
          className="flex items-center gap-3 text-sm text-[#52525b]"
        >
          <div className="flex text-amber-400 gap-0.5">
            {[...Array(5)].map((_, i) => (
              <span key={i}>★</span>
            ))}
          </div>
          <span className="text-[#a1a1aa]">4.9/5</span>
          <span className="w-px h-4 bg-white/10" />
          <span>12.000+ aktif kullanıcı</span>
          <span className="w-px h-4 bg-white/10" />
          <span>Türkçe destek</span>
        </motion.div>
      </motion.div>

      {/* App mock-up */}
      <motion.div
        initial={{ opacity: 0, y: 40 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ delay: 0.5, duration: 0.9, ease: [0.21, 0.47, 0.32, 0.98] }}
        className="relative z-10 mt-20 w-full max-w-5xl mx-auto px-4"
      >
        <div className="relative" style={{ perspective: '2000px' }}>
          {/* Main mockup frame */}
          <div
            className="relative rounded-2xl overflow-hidden border border-white/10 shadow-2xl shadow-[#7c5cff]/10"
            style={{ transform: 'rotateX(12deg) rotateY(-3deg)', transformStyle: 'preserve-3d' }}
          >
            {/* Browser chrome */}
            <div className="flex items-center gap-2 px-4 py-3 bg-[#0d0c17] border-b border-white/8">
              <div className="flex gap-1.5">
                <div className="w-3 h-3 rounded-full bg-red-500/60" />
                <div className="w-3 h-3 rounded-full bg-yellow-500/60" />
                <div className="w-3 h-3 rounded-full bg-green-500/60" />
              </div>
              <div className="flex-1 mx-4">
                <div className="h-6 bg-white/5 rounded-md flex items-center px-3">
                  <span className="text-[10px] text-[#52525b] font-mono">chronic.app/dashboard</span>
                </div>
              </div>
            </div>

            {/* App content */}
            <div className="bg-[#07060d] flex" style={{ minHeight: '380px' }}>
              {/* Sidebar */}
              <div className="w-48 bg-[#0d0c17] border-r border-white/5 p-4 flex flex-col gap-2 shrink-0 hidden sm:flex">
                <div className="h-8 w-24 bg-gradient-to-r from-[#7c5cff]/20 to-transparent rounded-lg mb-4" />
                {['Genel Bakış', 'Notlar', 'Görevler', 'Projeler', 'Blog'].map((item, i) => (
                  <div
                    key={item}
                    className={`h-9 rounded-xl flex items-center gap-2 px-3 text-xs ${i === 0 ? 'bg-[#7c5cff]/15 text-[#a78bfa]' : 'text-[#52525b]'}`}
                  >
                    <div className={`w-1.5 h-1.5 rounded-full ${i === 0 ? 'bg-[#7c5cff]' : 'bg-white/10'}`} />
                    {item}
                  </div>
                ))}
              </div>

              {/* Main content */}
              <div className="flex-1 p-6 space-y-4">
                <div className="flex items-center justify-between mb-6">
                  <div>
                    <div className="h-6 w-40 bg-white/8 rounded-lg mb-1" />
                    <div className="h-3 w-28 bg-white/4 rounded" />
                  </div>
                  <div className="h-9 w-28 bg-[#7c5cff]/20 rounded-xl border border-[#7c5cff]/20" />
                </div>

                {/* Stats row */}
                <div className="grid grid-cols-4 gap-3">
                  {[
                    { color: '#7c5cff', val: '42' },
                    { color: '#00d4a8', val: '18' },
                    { color: '#a78bfa', val: '5' },
                    { color: '#f59e0b', val: '3' },
                  ].map(({ color, val }, i) => (
                    <div key={i} className="bg-[#0d0c17] rounded-xl p-3 border border-white/5">
                      <div className="w-5 h-5 rounded-lg mb-2" style={{ background: `${color}22` }} />
                      <div className="text-lg font-bold" style={{ color }}>{val}</div>
                      <div className="h-2 w-12 bg-white/5 rounded mt-1" />
                    </div>
                  ))}
                </div>

                {/* Chart area */}
                <div className="bg-[#0d0c17] rounded-xl p-4 border border-white/5 h-32 relative overflow-hidden">
                  <div className="absolute inset-0 flex items-end px-4 pb-4 gap-1">
                    {[40, 65, 35, 80, 55, 90, 70, 85, 60, 95, 75, 88].map((h, i) => (
                      <div
                        key={i}
                        className="flex-1 rounded-sm opacity-60"
                        style={{
                          height: `${h}%`,
                          background: `linear-gradient(to top, #7c5cff, #a78bfa)`,
                        }}
                      />
                    ))}
                  </div>
                </div>
              </div>
            </div>

            {/* Reflective floor */}
            <div
              className="absolute bottom-0 left-0 right-0 h-16 pointer-events-none"
              style={{ background: 'linear-gradient(to bottom, transparent, rgba(7,6,13,0.8))' }}
            />
          </div>

          {/* Floating cards */}
          {floatingCards.map((card, i) => (
            <motion.div
              key={i}
              animate={{ y: [0, -8, 0] }}
              transition={{ duration: 3 + i, repeat: Infinity, delay: card.delay, ease: 'easeInOut' }}
              className={`absolute ${card.pos} glass border border-white/10 rounded-xl px-3 py-2.5 flex items-center gap-2.5 shadow-xl z-10 hidden sm:flex`}
            >
              <div className="p-1.5 bg-white/8 rounded-lg">{card.icon}</div>
              <div>
                <p className="text-xs font-semibold text-[#f5f3ff] whitespace-nowrap">{card.title}</p>
                <p className="text-[10px] text-[#52525b]">{card.sub}</p>
              </div>
            </motion.div>
          ))}
        </div>
      </motion.div>
    </section>
  );
}
