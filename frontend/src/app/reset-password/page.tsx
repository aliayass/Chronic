"use client";

import React, { Suspense, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Terminal, Lock, ArrowRight, Loader2, CheckCircle, AlertCircle } from 'lucide-react';
import { Button } from '@/components/ui/button';
import api, { getApiErrorMessage } from '@/lib/api';
import { useSearchParams } from 'next/navigation';

function ResetPasswordForm() {
  const searchParams = useSearchParams();
  const token = searchParams.get('token');
  const email = searchParams.get('email');

  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  if (!token || !email) {
    return (
      <div className="glass p-8 rounded-[2rem] border-white/5 shadow-2xl text-center space-y-6">
        <AlertCircle className="w-16 h-16 text-destructive mx-auto" />
        <div className="space-y-2">
          <h2 className="text-xl font-bold">Geçersiz Bağlantı</h2>
          <p className="text-muted-foreground text-sm">
            Bu şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.
          </p>
        </div>
        <Link href="/forgot-password" className="inline-flex items-center gap-2 text-sm text-primary hover:underline font-medium">
          Yeni bağlantı talep et
          <ArrowRight className="w-4 h-4" />
        </Link>
      </div>
    );
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (newPassword.length < 6) {
      setError('Şifreniz en az 6 karakter olmalıdır.');
      return;
    }
    if (newPassword !== confirmPassword) {
      setError('Şifreler eşleşmiyor.');
      return;
    }

    setLoading(true);
    try {
      await api.post('/auth/reset-password', { email, token, newPassword });
      setSuccess(true);
    } catch (err) {
      setError(getApiErrorMessage(err, 'Şifre sıfırlanamadı. Bağlantı geçersiz veya süresi dolmuş olabilir.'));
    } finally {
      setLoading(false);
    }
  };

  if (success) {
    return (
      <div className="glass p-8 rounded-[2rem] border-white/5 shadow-2xl text-center space-y-6">
        <CheckCircle className="w-16 h-16 text-accent mx-auto" />
        <div className="space-y-2">
          <h2 className="text-xl font-bold">Şifren Güncellendi</h2>
          <p className="text-muted-foreground text-sm">
            Şifren başarıyla değiştirildi. Yeni şifrenle giriş yapabilirsin.
          </p>
        </div>
        <Link href="/login" className="inline-flex items-center gap-2 text-sm text-primary hover:underline font-medium">
          Giriş yap
          <ArrowRight className="w-4 h-4" />
        </Link>
      </div>
    );
  }

  return (
    <form method="post" onSubmit={handleSubmit} className="glass p-5 sm:p-8 rounded-[2rem] border-white/5 space-y-6 shadow-2xl">
      {error && (
        <div className="p-4 bg-destructive/10 border border-destructive/20 rounded-xl text-destructive text-sm text-center">
          {error}
        </div>
      )}

      <div className="space-y-4">
        <div className="space-y-2">
          <label className="text-sm font-medium ml-1">Yeni Şifre</label>
          <div className="relative group">
            <Lock className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-primary transition-colors" />
            <input
              type="password"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              placeholder="••••••••"
              className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-primary/50 transition-all"
              required
            />
          </div>
        </div>

        <div className="space-y-2">
          <label className="text-sm font-medium ml-1">Şifre Tekrar</label>
          <div className="relative group">
            <Lock className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-primary transition-colors" />
            <input
              type="password"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="••••••••"
              className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-primary/50 transition-all"
              required
            />
          </div>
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
            Şifremi Güncelle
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
  );
}

export default function ResetPasswordPage() {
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
          <h1 className="text-4xl font-black tracking-tight">Yeni Şifre</h1>
          <p className="text-muted-foreground">Hesabın için güçlü bir şifre seç.</p>
        </div>

        <Suspense fallback={<div className="glass p-8 rounded-[2rem] text-center text-muted-foreground">Yükleniyor...</div>}>
          <ResetPasswordForm />
        </Suspense>
      </motion.div>
    </div>
  );
}
