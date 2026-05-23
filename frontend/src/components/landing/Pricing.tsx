"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Check, Zap } from 'lucide-react';
import { staggerContainer, staggerItem } from '@/lib/animations';

const plans = [
  {
    name: 'Başlangıç',
    desc: 'Kişisel kullanım için ideal',
    monthlyPrice: 0,
    yearlyPrice: 0,
    color: '#00d4a8',
    features: ['100 not limiti', '3 aktif proje', 'Temel Markdown editör', 'Blog yayınlama', 'Topluluk desteği'],
    cta: 'Ücretsiz Başla',
    href: '/register',
  },
  {
    name: 'Pro',
    desc: 'Profesyoneller için',
    monthlyPrice: 9.99,
    yearlyPrice: 7.99,
    color: '#7c5cff',
    popular: true,
    features: ['Sınırsız not', 'Sınırsız proje', 'AI asistan (500 istek/ay)', 'Gelişmiş analitik', 'Öncelikli destek', 'Özel domain'],
    cta: 'Pro\'ya Geç',
    href: '/register?plan=pro',
  },
  {
    name: 'Takım',
    desc: 'Ekipler için',
    monthlyPrice: 24.99,
    yearlyPrice: 19.99,
    color: '#a78bfa',
    features: ['Pro\'nun her şeyi', '10 takım üyesi', 'Gerçek zamanlı işbirliği', 'Admin paneli', 'SSO / SAML', '7/24 destek'],
    cta: 'Ekiple Başla',
    href: '/register?plan=team',
  },
];

export function Pricing() {
  const [isYearly, setIsYearly] = useState(false);

  return (
    <section id="pricing" className="relative py-24 px-4 overflow-hidden">
      {/* Background orb */}
      <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 w-[600px] h-[600px] bg-[#7c5cff] opacity-[0.04] rounded-full blur-[120px] pointer-events-none" />

      <div className="max-w-5xl mx-auto">
        {/* Header */}
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true, margin: '-80px' }}
          className="text-center mb-12 space-y-4"
        >
          <motion.div variants={staggerItem} className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#7c5cff]/10 border border-[#7c5cff]/20 text-xs font-medium text-[#a78bfa]">
            Fiyatlandırma
          </motion.div>
          <motion.h2 variants={staggerItem} className="text-4xl md:text-5xl font-black text-[#f5f3ff] tracking-tight">
            Sana Uygun Plan
          </motion.h2>

          {/* Toggle */}
          <motion.div variants={staggerItem} className="flex items-center justify-center gap-4 mt-6">
            <span className={`text-sm font-medium transition-colors ${!isYearly ? 'text-[#f5f3ff]' : 'text-[#52525b]'}`}>Aylık</span>
            <button
              onClick={() => setIsYearly(!isYearly)}
              className={`relative w-12 h-6 rounded-full transition-colors duration-300 ${isYearly ? 'bg-[#7c5cff]' : 'bg-white/10'}`}
            >
              <motion.div
                animate={{ x: isYearly ? 24 : 2 }}
                transition={{ type: 'spring', stiffness: 400, damping: 25 }}
                className="absolute top-1 w-4 h-4 rounded-full bg-white shadow"
              />
            </button>
            <span className={`text-sm font-medium transition-colors flex items-center gap-2 ${isYearly ? 'text-[#f5f3ff]' : 'text-[#52525b]'}`}>
              Yıllık
              <span className="text-[10px] px-2 py-0.5 bg-[#00d4a8]/15 text-[#00d4a8] rounded-full border border-[#00d4a8]/20">%20 tasarruf</span>
            </span>
          </motion.div>
        </motion.div>

        {/* Cards */}
        <motion.div
          variants={staggerContainer}
          initial="hidden"
          whileInView="show"
          viewport={{ once: true, margin: '-80px' }}
          className="grid grid-cols-1 md:grid-cols-3 gap-6"
        >
          {plans.map((plan) => (
            <motion.div
              key={plan.name}
              variants={staggerItem}
              whileHover={{ y: -6 }}
              transition={{ type: 'spring', stiffness: 300, damping: 20 }}
              className={`relative rounded-2xl p-6 flex flex-col gap-5 ${plan.popular ? 'border-2' : 'glass border border-white/8'}`}
              style={plan.popular ? {
                background: 'rgba(124,92,255,0.06)',
                borderColor: '#7c5cff',
                boxShadow: '0 0 40px rgba(124,92,255,0.15), inset 0 0 40px rgba(124,92,255,0.03)',
              } : {}}
            >
              {plan.popular && (
                <div className="absolute -top-3 left-1/2 -translate-x-1/2">
                  <div className="flex items-center gap-1.5 px-3 py-1 rounded-full bg-[#7c5cff] text-white text-xs font-bold shadow-lg shadow-[#7c5cff]/40">
                    <Zap className="w-3 h-3" />
                    En Popüler
                  </div>
                </div>
              )}

              <div>
                <div className="flex items-center gap-2 mb-1">
                  <div className="w-2 h-2 rounded-full" style={{ background: plan.color }} />
                  <span className="font-bold text-[#f5f3ff]">{plan.name}</span>
                </div>
                <p className="text-sm text-[#52525b]">{plan.desc}</p>
              </div>

              <div className="flex items-end gap-1">
                <motion.span
                  key={`${plan.name}-${isYearly}`}
                  initial={{ opacity: 0, y: -8 }}
                  animate={{ opacity: 1, y: 0 }}
                  className="text-4xl font-black text-[#f5f3ff]"
                >
                  {(isYearly ? plan.yearlyPrice : plan.monthlyPrice) === 0
                    ? 'Ücretsiz'
                    : `$${isYearly ? plan.yearlyPrice : plan.monthlyPrice}`}
                </motion.span>
                {(isYearly ? plan.yearlyPrice : plan.monthlyPrice) > 0 && (
                  <span className="text-sm text-[#52525b] mb-1">/ay</span>
                )}
              </div>

              <ul className="space-y-2.5 flex-1">
                {plan.features.map((feat) => (
                  <li key={feat} className="flex items-center gap-2.5 text-sm text-[#a1a1aa]">
                    <Check className="w-4 h-4 shrink-0" style={{ color: plan.color }} />
                    {feat}
                  </li>
                ))}
              </ul>

              <Link href={plan.href}>
                <button
                  className={`w-full py-3 rounded-xl text-sm font-semibold transition-all ${
                    plan.popular
                      ? 'bg-gradient-to-r from-[#7c5cff] to-[#a78bfa] text-white hover:shadow-lg hover:shadow-[#7c5cff]/30'
                      : 'glass border border-white/10 text-[#f5f3ff] hover:border-white/20'
                  }`}
                >
                  {plan.cta}
                </button>
              </Link>
            </motion.div>
          ))}
        </motion.div>

        <motion.p
          initial={{ opacity: 0 }}
          whileInView={{ opacity: 1 }}
          viewport={{ once: true }}
          className="text-center text-sm text-[#52525b] mt-8"
        >
          Ücretsiz plan için kredi kartı gerekmez. İstediğin zaman iptal et.
        </motion.p>
      </div>
    </section>
  );
}
