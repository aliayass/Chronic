"use client";

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import Navbar from '@/components/layout/Navbar';
import { Hero } from '@/components/landing/Hero';
import { Features } from '@/components/landing/Features';
import { Pricing } from '@/components/landing/Pricing';
import { Footer } from '@/components/landing/Footer';
import { ArrowRight, FileText, Zap, Book } from 'lucide-react';
import { staggerContainer, staggerItem } from '@/lib/animations';

function HowItWorks() {
  const steps = [
    {
      num: '01',
      title: 'Not Oluştur',
      desc: 'Markdown ile hızlıca teknik notlar, fikirler veya günlükler yaz. Hiyerarşik yapı ile düzenle.',
      icon: FileText,
      color: '#7c5cff',
    },
    {
      num: '02',
      title: 'AI Analiz',
      desc: 'Notunuzu AI ile özetle, eksikleri bul, benzer içeriklerle karşılaştır ve akıllı öneriler al.',
      icon: Zap,
      color: '#00d4a8',
    },
    {
      num: '03',
      title: 'Blog\'a Dönüştür',
      desc: 'Tek tıkla notunu profesyonel bir blog yazısına dönüştür ve dünyayla paylaş.',
      icon: Book,
      color: '#a78bfa',
    },
  ];

  return (
    <section id="how-it-works" className="relative py-24 px-4">
      <div className="max-w-6xl mx-auto">
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true, margin: '-80px' }}
          className="text-center mb-16 space-y-4"
        >
          <motion.div variants={staggerItem} className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#00d4a8]/10 border border-[#00d4a8]/20 text-xs font-medium text-[#00d4a8]">
            Nasıl Çalışır?
          </motion.div>
          <motion.h2 variants={staggerItem} className="text-4xl md:text-5xl font-black text-[#f5f3ff] tracking-tight">
            3 Adımda Üret
          </motion.h2>
        </motion.div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 relative">
          {/* Connector line */}
          <div className="absolute top-10 left-1/6 right-1/6 h-px bg-gradient-to-r from-transparent via-white/10 to-transparent hidden md:block" />

          {steps.map((step, i) => (
            <motion.div
              key={step.num}
              initial={{ opacity: 0, y: 32 }}
              whileInView={{ opacity: 1, y: 0 }}
              viewport={{ once: true }}
              transition={{ delay: i * 0.15, duration: 0.5, ease: 'easeOut' }}
              whileHover={{ y: -6 }}
              className="glass rounded-2xl p-8 border border-white/8 hover:border-white/15 relative group transition-all"
            >
              <div
                className="absolute inset-0 rounded-2xl opacity-0 group-hover:opacity-100 transition-opacity duration-500 pointer-events-none"
                style={{ background: `radial-gradient(circle at 30% 20%, ${step.color}12, transparent 60%)` }}
              />

              <div className="relative z-10">
                <div className="flex items-center justify-between mb-6">
                  <div
                    className="w-12 h-12 rounded-xl flex items-center justify-center"
                    style={{ background: `${step.color}18`, border: `1px solid ${step.color}30` }}
                  >
                    <step.icon className="w-5 h-5" style={{ color: step.color }} />
                  </div>
                  <span className="text-5xl font-black" style={{ color: `${step.color}20` }}>{step.num}</span>
                </div>
                <h3 className="text-xl font-bold text-[#f5f3ff] mb-3">{step.title}</h3>
                <p className="text-[#a1a1aa] text-sm leading-relaxed">{step.desc}</p>
              </div>
            </motion.div>
          ))}
        </div>
      </div>
    </section>
  );
}

function CTASection() {
  return (
    <section className="relative py-24 px-4 overflow-hidden">
      <div className="absolute inset-0 pointer-events-none">
        <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 w-[700px] h-[400px] bg-[#7c5cff] opacity-[0.07] rounded-full blur-[100px]" />
        <div className="absolute inset-0 dot-pattern opacity-40" />
      </div>

      <motion.div
        initial={{ opacity: 0, y: 32 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true }}
        transition={{ duration: 0.6 }}
        className="max-w-3xl mx-auto text-center relative z-10"
      >
        <div className="inline-flex items-center gap-2 px-4 py-2 rounded-full glass border border-[#7c5cff]/30 text-sm font-medium text-[#a78bfa] mb-8">
          <Zap className="w-4 h-4 text-[#7c5cff]" />
          Hemen Başla
        </div>

        <h2 className="text-5xl md:text-6xl font-black text-[#f5f3ff] tracking-tight mb-6 leading-tight">
          Üretkenliğini{' '}
          <span className="gradient-text-animate" style={{ fontFamily: 'Instrument Serif, Georgia, serif', fontStyle: 'italic' }}>
            bugün başlat.
          </span>
        </h2>

        <p className="text-lg text-[#a1a1aa] mb-10 max-w-xl mx-auto">
          12.000+ kullanıcıya katıl. Kredi kartı gerekmez.
        </p>

        <Link href="/register">
          <motion.button
            whileHover={{ scale: 1.04, boxShadow: '0 0 40px rgba(124,92,255,0.6)' }}
            whileTap={{ scale: 0.97 }}
            className="inline-flex items-center gap-3 px-10 py-5 rounded-2xl text-base font-semibold text-white relative overflow-hidden group"
          >
            <span className="absolute inset-0 bg-gradient-to-r from-[#7c5cff] to-[#a78bfa]" />
            <span className="absolute inset-0 bg-gradient-to-r from-[#6344ee] to-[#7c5cff] opacity-0 group-hover:opacity-100 transition-opacity" />
            <span className="relative">Ücretsiz Hesap Oluştur</span>
            <ArrowRight className="relative w-5 h-5 group-hover:translate-x-1 transition-transform" />
          </motion.button>
        </Link>
      </motion.div>
    </section>
  );
}

export default function Home() {
  return (
    <main className="relative min-h-screen overflow-hidden bg-[#07060d]">
      <Navbar />
      <Hero />
      <Features />
      <HowItWorks />
      <Pricing />
      <CTASection />
      <Footer />
    </main>
  );
}
