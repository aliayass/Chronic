"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Terminal, Mail, ArrowRight, Loader2, CheckCircle } from 'lucide-react';
import { Button } from '@/components/ui/button';
import api from '@/lib/api';

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);
  const [submitted, setSubmitted] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.post('/auth/forgot-password', { email });
    } catch {
      // her durumda başarılı göster
    } finally {
      setLoading(false);
      setSubmitted(true);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center p-4 sm:p-8 bg-background relative overflow-hidden">
      <div className="absolute top-[-20%] right-[-10%] w-[50%] h-[50%] bg-primary/10 rounded-full blur-[150px] -z-10" />
      <div className="absolute bottom-[-20%] left-[-10%] w-[50%] h-[50%] bg-secondary/10 rounded-full blur-[150px] -z-10" />

      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        className="w-full max-w-md space-y-8"
      >
        <div className="text-center space-y-2">
          <Link href="/" className="inline-flex items-center gap-2 mb-6">
            <div className="p-3 bg-primary rounded-2xl">
              <Terminal className="w-8 h-8 text-white" />
            </div>
          </Link>
          <h1 className="text-4xl font-black tracking-tight">Şifreni Unuttun mu?</h1>
          <p className="text-muted-foreground">
            {submitted
              ? 'E-postanı kontrol et.'
              : 'E-posta adresini gir, sıfırlama bağlantısı gönderelim.'}
          </p>
        </div>

        {submitted ? (
          <div className="glass p-8 rounded-[2rem] border-white/5 shadow-2xl text-center space-y-6">
            <div className="flex justify-center">
              <CheckCircle className="w-16 h-16 text-accent" />
            </div>
            <div className="space-y-2">
              <h2 className="text-xl font-bold">E-posta Gönderildi</h2>
              <p className="text-muted-foreground text-sm">
                <span className="font-medium text-foreground">{email}</span> adresine şifre
                sıfırlama bağlantısı gönderdik. Gelen kutunu ve spam klasörünü kontrol et.
              </p>
            </div>
            <Link
              href="/login"
              className="inline-flex items-center gap-2 text-sm text-primary hover:underline font-medium"
            >
              Girişe dön
              <ArrowRight className="w-4 h-4" />
            </Link>
          </div>
        ) : (
          <form method="post" onSubmit={handleSubmit} className="glass p-5 sm:p-8 rounded-[2rem] border-white/5 space-y-6 shadow-2xl">
            <div className="space-y-2">
              <label className="text-sm font-medium ml-1">E-posta</label>
              <div className="relative group">
                <Mail className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-primary transition-colors" />
                <input
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="isim@sirket.com"
                  className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-primary/50 transition-all"
                  required
                />
              </div>
            </div>

            <Button
              disabled={loading}
              className="w-full h-14 rounded-2xl bg-gradient-to-r from-primary to-secondary text-lg font-bold group"
            >
              {loading ? (
                <Loader2 className="w-6 h-6 animate-spin" />
              ) : (
                <>
                  Sıfırlama Bağlantısı Gönder
                  <ArrowRight className="ml-2 w-5 h-5 group-hover:translate-x-1 transition-transform" />
                </>
              )}
            </Button>

            <div className="text-center text-sm text-muted-foreground pt-2">
              <Link href="/login" className="text-primary font-bold hover:underline">
                Girişe dön
              </Link>
            </div>
          </form>
        )}
      </motion.div>
    </div>
  );
}
