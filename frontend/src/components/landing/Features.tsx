"use client";

import React from 'react';
import { motion } from 'framer-motion';
import { Brain, FileText, ListTodo, BookHeart, FolderOpen, BarChart2 } from 'lucide-react';
import { staggerContainer, staggerItem } from '@/lib/animations';

const features = [
  {
    id: 'ai',
    icon: Brain,
    title: 'AI Asistan',
    desc: 'Notlarını özetle, kod bloklarını açıklat, etiket önerisi al ya da not üzerinde sohbet et.',
    color: '#7c5cff',
    size: 'col-span-2 row-span-1',
    animation: (
      <div className="flex gap-1.5 mt-4">
        {[1, 2, 3].map((i) => (
          <motion.div
            key={i}
            animate={{ scaleY: [1, 2, 1] }}
            transition={{ duration: 0.8, repeat: Infinity, delay: i * 0.15, ease: 'easeInOut' }}
            className="w-1.5 h-3 bg-[#7c5cff] rounded-full opacity-70"
          />
        ))}
        <span className="text-xs text-[#52525b] ml-2 self-center">Analiz yapılıyor...</span>
      </div>
    ),
  },
  {
    id: 'notes',
    icon: FileText,
    title: 'Teknik Notlar',
    desc: 'Zengin metin editörü, kod blokları, kategori, etiket ve sabitleme.',
    color: '#00d4a8',
    size: 'col-span-1 row-span-1',
  },
  {
    id: 'journal',
    icon: BookHeart,
    title: 'Günlük',
    desc: 'Günü ruh halinle kaydet; AI günlüğünü değerlendirsin, öne çıkan terimleri etiketlesin.',
    color: '#a78bfa',
    size: 'col-span-2 row-span-1',
  },
  {
    id: 'tasks',
    icon: ListTodo,
    title: 'Görev Yönetimi',
    desc: 'Kanban panosu, öncelik ve son tarih.',
    color: '#f59e0b',
    size: 'col-span-1 row-span-1',
  },
  {
    id: 'projects',
    icon: FolderOpen,
    title: 'Proje Takibi',
    desc: 'Görevleri projelere ayır, ilerlemeyi izle.',
    color: '#00d4a8',
    size: 'col-span-1 row-span-1',
  },
  {
    id: 'analytics',
    icon: BarChart2,
    title: 'Genel Bakış',
    desc: 'Son 7/14/30 günün not ve görev grafikleri, günün AI özeti.',
    color: '#7c5cff',
    size: 'col-span-1 row-span-2',
    animation: (
      <div className="mt-4 flex items-end gap-1 h-16">
        {[40, 65, 45, 80, 55, 90, 70].map((h, i) => (
          <motion.div
            key={i}
            initial={{ height: 0 }}
            whileInView={{ height: `${h}%` }}
            transition={{ duration: 0.6, delay: i * 0.08 }}
            className="flex-1 rounded-sm"
            style={{ background: `linear-gradient(to top, #7c5cff, #a78bfa)`, opacity: 0.7 }}
          />
        ))}
      </div>
    ),
  },
];

export function Features() {
  return (
    <section id="features" className="relative py-24 px-4 overflow-hidden">
      <div className="max-w-6xl mx-auto">
        {/* Header */}
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true, margin: '-80px' }}
          className="text-center mb-16 space-y-4"
        >
          <motion.div variants={staggerItem} className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#7c5cff]/10 border border-[#7c5cff]/20 text-xs font-medium text-[#a78bfa]">
            Özellikler
          </motion.div>
          <motion.h2 variants={staggerItem} className="text-4xl md:text-5xl font-black text-[#f5f3ff] tracking-tight">
            Her Şey Üretkenliğin İçin
          </motion.h2>
          <motion.p variants={staggerItem} className="text-[#a1a1aa] text-lg max-w-xl mx-auto">
            Karmaşık projeleri ve fikirleri düzene sokun.
          </motion.p>
        </motion.div>

        {/* Bento grid */}
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true, margin: '-80px' }}
          className="grid grid-cols-3 grid-rows-3 gap-4 auto-rows-[160px]"
        >
          {features.map((feat) => (
            <motion.div
              key={feat.id}
              variants={staggerItem}
              whileHover={{ scale: 1.02, y: -4 }}
              transition={{ type: 'spring', stiffness: 300, damping: 20 }}
              className={`${feat.size} glass rounded-2xl p-6 border border-white/8 hover:border-white/16 relative overflow-hidden group cursor-default`}
            >
              {/* Hover glow */}
              <div
                className="absolute inset-0 opacity-0 group-hover:opacity-100 transition-opacity duration-500 pointer-events-none rounded-2xl"
                style={{ background: `radial-gradient(circle at 30% 30%, ${feat.color}15, transparent 60%)` }}
              />

              <div className="relative z-10 h-full flex flex-col">
                <div
                  className="w-10 h-10 rounded-xl flex items-center justify-center mb-3 shrink-0"
                  style={{ background: `${feat.color}18`, border: `1px solid ${feat.color}30` }}
                >
                  <feat.icon className="w-5 h-5" style={{ color: feat.color }} />
                </div>
                <h3 className="font-bold text-[#f5f3ff] text-base mb-1">{feat.title}</h3>
                <p className="text-[#a1a1aa] text-sm leading-relaxed flex-1">{feat.desc}</p>
                {feat.animation && feat.animation}

                <div className="mt-auto pt-3">
                  <span className="text-xs font-medium opacity-0 group-hover:opacity-100 transition-opacity" style={{ color: feat.color }}>
                    Keşfet →
                  </span>
                </div>
              </div>
            </motion.div>
          ))}
        </motion.div>
      </div>
    </section>
  );
}
