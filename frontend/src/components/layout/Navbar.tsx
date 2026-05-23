"use client";

import React, { useState, useEffect } from 'react';
import Link from 'next/link';
import { motion, AnimatePresence, useScroll, useTransform } from 'framer-motion';
import { BookOpen, Cpu, PenTool, LayoutDashboard, LogOut, Menu, X, Zap } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { useAuth } from '@/context/AuthContext';
import { cn } from '@/lib/utils';

const navLinks = [
  { label: 'Notlar', href: '/notes', icon: BookOpen },
  { label: 'Projeler', href: '/projects', icon: Cpu },
  { label: 'Blog', href: '/blog', icon: PenTool },
];

const Navbar = () => {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [scrolled, setScrolled] = useState(false);
  const { scrollY } = useScroll();

  useEffect(() => {
    const unsub = scrollY.on('change', (y) => setScrolled(y > 60));
    return unsub;
  }, [scrollY]);

  return (
    <div
      className={cn(
        'fixed top-0 left-0 right-0 z-50 transition-all duration-500',
        scrolled ? 'mt-3 mx-4 sm:mx-8' : 'mt-4 mx-4'
      )}
    >
      <motion.nav
        initial={{ y: -20, opacity: 0 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ duration: 0.6, ease: [0.21, 0.47, 0.32, 0.98] }}
        className={cn(
          'flex items-center justify-between px-5 py-3 rounded-2xl transition-all duration-500',
          scrolled
            ? 'glass-dark shadow-xl shadow-black/40 py-2.5'
            : 'glass'
        )}
      >
        {/* Logo */}
        <Link href="/" className="flex items-center gap-2.5 group">
          <div className="relative w-8 h-8 rounded-xl bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center shadow-lg shadow-[#7c5cff]/30">
            <Zap className="w-4 h-4 text-white" />
            <span className="absolute -top-0.5 -right-0.5 w-2 h-2 rounded-full bg-[#00d4a8]" style={{ animation: 'pulse-dot 2s ease-in-out infinite' }} />
          </div>
          <span className="font-black text-lg tracking-tight text-[#f5f3ff] hidden sm:inline">
            Chronic
          </span>
        </Link>

        {/* Desktop links */}
        <div className="hidden md:flex items-center gap-1">
          {navLinks.map((link) => (
            <Link
              key={link.href}
              href={link.href}
              className="relative flex items-center gap-1.5 px-4 py-2 text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors group rounded-xl hover:bg-white/5"
            >
              <link.icon className="w-3.5 h-3.5" />
              {link.label}
              <span className="absolute bottom-1 left-4 right-4 h-px bg-gradient-to-r from-[#7c5cff] to-[#00d4a8] scale-x-0 group-hover:scale-x-100 transition-transform duration-300 origin-left" />
            </Link>
          ))}
        </div>

        {/* CTAs */}
        <div className="flex items-center gap-2">
          {user ? (
            <>
              <Link href="/dashboard" className="hidden sm:block">
                <button className="flex items-center gap-2 px-4 py-2 text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors rounded-xl hover:bg-white/5">
                  <LayoutDashboard className="w-4 h-4" />
                  Dashboard
                </button>
              </Link>
              <button
                onClick={logout}
                className="hidden sm:flex items-center gap-2 px-4 py-2 text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors rounded-xl hover:bg-white/5"
              >
                <LogOut className="w-4 h-4" />
                Çıkış
              </button>
            </>
          ) : (
            <>
              <Link href="/login" className="hidden sm:block">
                <button className="px-4 py-2 text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors rounded-xl hover:bg-white/5">
                  Giriş Yap
                </button>
              </Link>
              <Link href="/register" className="hidden sm:block">
                <button className="relative px-5 py-2.5 text-sm font-semibold text-white rounded-xl overflow-hidden group">
                  <span className="absolute inset-0 bg-gradient-to-r from-[#7c5cff] to-[#a78bfa] transition-all duration-300" />
                  <span className="absolute inset-0 bg-gradient-to-r from-[#7c5cff] to-[#00d4a8] opacity-0 group-hover:opacity-100 transition-opacity duration-300" />
                  <span className="relative">Ücretsiz Başla</span>
                </button>
              </Link>
            </>
          )}

          <button
            type="button"
            className="md:hidden p-2 rounded-xl hover:bg-white/5 transition-colors text-[#a1a1aa]"
            onClick={() => setIsMenuOpen((p) => !p)}
            aria-label="Menü"
          >
            {isMenuOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
          </button>
        </div>
      </motion.nav>

      {/* Mobile menu */}
      <AnimatePresence>
        {isMenuOpen && (
          <motion.div
            initial={{ opacity: 0, y: -8, scale: 0.98 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -8, scale: 0.98 }}
            transition={{ duration: 0.2 }}
            className="md:hidden mt-2 glass-dark rounded-2xl p-3 flex flex-col gap-1"
          >
            {navLinks.map((link) => (
              <Link
                key={link.href}
                href={link.href}
                onClick={() => setIsMenuOpen(false)}
                className="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/5 transition-colors text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff]"
              >
                <link.icon className="w-4 h-4 text-[#7c5cff]" />
                {link.label}
              </Link>
            ))}
            <div className="border-t border-white/8 mt-1 pt-2 flex flex-col gap-1">
              {user ? (
                <>
                  <Link href="/dashboard" onClick={() => setIsMenuOpen(false)}>
                    <button className="w-full flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/5 transition-colors text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff]">
                      <LayoutDashboard className="w-4 h-4 text-[#7c5cff]" />
                      Dashboard
                    </button>
                  </Link>
                  <button
                    onClick={() => { logout(); setIsMenuOpen(false); }}
                    className="w-full flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/5 transition-colors text-sm font-medium text-red-400"
                  >
                    <LogOut className="w-4 h-4" />
                    Çıkış Yap
                  </button>
                </>
              ) : (
                <>
                  <Link href="/login" onClick={() => setIsMenuOpen(false)}>
                    <button className="w-full px-4 py-3 text-sm font-medium text-[#a1a1aa] hover:text-[#f5f3ff] rounded-xl hover:bg-white/5 transition-colors text-left">
                      Giriş Yap
                    </button>
                  </Link>
                  <Link href="/register" onClick={() => setIsMenuOpen(false)}>
                    <button className="w-full px-4 py-3 text-sm font-semibold text-white bg-gradient-to-r from-[#7c5cff] to-[#a78bfa] rounded-xl">
                      Ücretsiz Başla
                    </button>
                  </Link>
                </>
              )}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
};

export default Navbar;
