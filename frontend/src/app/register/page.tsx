"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Lock, Mail, User, ArrowRight, Loader2, Cpu } from 'lucide-react';
import { Button } from '@/components/ui/button';
import api, { getApiErrorMessage } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';
import { passwordProblems, validateName } from '@/lib/account';
import type { AuthResponse } from '@/lib/session';

export default function RegisterPage() {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    password: ''
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const { login } = useAuth();

  const validateForm = () => {
    const nameError = validateName(formData.firstName, 'Ad') ?? validateName(formData.lastName, 'Soyad');
    if (nameError) {
      setError(nameError);
      return false;
    }
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(formData.email)) {
      setError('Lütfen geçerli bir e-posta adresi giriniz.');
      return false;
    }
    const problems = passwordProblems(formData.password);
    if (problems.length > 0) {
      setError(`Şifre: ${problems.join(' ')}`);
      return false;
    }
    return true;
  };

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    
    if (!validateForm()) {
      return;
    }

    setLoading(true);

    try {
      // Kayıt oturum da açar: doğrudan panele geçilir.
      const response = await api.post<AuthResponse>('/auth/register', {
        ...formData,
        firstName: formData.firstName.trim(),
        lastName: formData.lastName.trim(),
      });
      login(response.data);
    } catch (err) {
      setError(getApiErrorMessage(err, 'Kayıt işlemi başarısız oldu.'));
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData(prev => ({ ...prev, [e.target.name]: e.target.value }));
  };

  return (
    <div className="min-h-screen flex items-center justify-center p-4 sm:p-8 bg-background relative overflow-hidden">
      {/* Background Orbs */}
      <div className="absolute top-[-20%] left-[-10%] w-[50%] h-[50%] bg-accent/10 rounded-full blur-[150px] -z-10" />
      <div className="absolute bottom-[-20%] right-[-10%] w-[50%] h-[50%] bg-primary/10 rounded-full blur-[150px] -z-10" />

      <motion.div
        initial={{ opacity: 1, y: 0 }}
        animate={{ opacity: 1, y: 0 }}
        className="w-full max-w-lg space-y-8"
      >
        <div className="text-center space-y-2">
          <Link href="/" className="inline-flex items-center gap-2 mb-6">
            <div className="p-3 bg-accent rounded-2xl shadow-lg shadow-accent/20">
              <Cpu className="w-8 h-8 text-white" />
            </div>
          </Link>
          <h1 className="text-4xl font-black tracking-tight">Yeni Bir Başlangıç</h1>
          <p className="text-muted-foreground">Chronic serüvenine bugün katıl.</p>
        </div>

        <form method="post" onSubmit={handleRegister} className="glass p-5 sm:p-10 rounded-[2.5rem] border-white/5 space-y-6 shadow-2xl">
          {error && (
            <div className="p-4 bg-destructive/10 border border-destructive/20 rounded-xl text-destructive text-sm text-center">
              {error}
            </div>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="space-y-2">
              <label className="text-sm font-medium ml-1 text-muted-foreground">Ad</label>
              <div className="relative group">
                <User className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-accent transition-colors" />
                <input 
                  type="text" 
                  name="firstName"
                  value={formData.firstName}
                  onChange={handleChange}
                  placeholder="Ali"
                  className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-accent/50 transition-all"
                  required
                />
              </div>
            </div>
            <div className="space-y-2">
              <label className="text-sm font-medium ml-1 text-muted-foreground">Soyad</label>
              <div className="relative group">
                <User className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-accent transition-colors" />
                <input 
                  type="text" 
                  name="lastName"
                  value={formData.lastName}
                  onChange={handleChange}
                  placeholder="Yılmaz"
                  className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-accent/50 transition-all"
                  required
                />
              </div>
            </div>
          </div>

          <div className="space-y-2">
            <label className="text-sm font-medium ml-1 text-muted-foreground">E-posta</label>
            <div className="relative group">
              <Mail className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-accent transition-colors" />
              <input 
                type="email" 
                name="email"
                value={formData.email}
                onChange={handleChange}
                placeholder="ali@ornek.com"
                className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-accent/50 transition-all"
                required
              />
            </div>
          </div>

          <div className="space-y-2">
            <label className="text-sm font-medium ml-1 text-muted-foreground">Şifre</label>
            <div className="relative group">
              <Lock className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-muted-foreground group-focus-within:text-accent transition-colors" />
              <input 
                type="password" 
                name="password"
                value={formData.password}
                onChange={handleChange}
                placeholder="••••••••"
                className="w-full h-14 pl-12 pr-4 bg-white/5 border border-white/10 rounded-2xl focus:outline-none focus:ring-2 focus:ring-accent/50 transition-all"
                required
              />
            </div>
            <p className="text-xs text-muted-foreground ml-1">En az 8 karakter; küçük harf, büyük harf ve rakam içermeli.</p>
          </div>

          <Button 
            disabled={loading}
            className="w-full h-16 rounded-2xl bg-gradient-to-r from-accent to-primary text-lg font-bold group shadow-lg shadow-accent/20"
          >
            {loading ? <Loader2 className="w-6 h-6 animate-spin" /> : (
              <>
                Kayıt Ol
                <ArrowRight className="ml-2 w-5 h-5 group-hover:translate-x-1 transition-transform" />
              </>
            )}
          </Button>

          <div className="text-center text-sm text-muted-foreground pt-2">
            Zaten hesabın var mı? <Link href="/login" className="text-accent font-bold hover:underline">Giriş Yap</Link>
          </div>
        </form>
      </motion.div>
    </div>
  );
}
