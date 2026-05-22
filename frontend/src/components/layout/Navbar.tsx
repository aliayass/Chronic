"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { motion, AnimatePresence } from 'framer-motion';
import { Terminal, Cpu, BookOpen, PenTool, LayoutDashboard, LogOut, Menu, X } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { useAuth } from '@/context/AuthContext';

const navLinks = [
  { href: '/notes', icon: BookOpen, label: 'Notlar' },
  { href: '/projects', icon: Cpu, label: 'Projeler' },
  { href: '/blog', icon: PenTool, label: 'Blog' },
];

const Navbar = () => {
  const { user, logout } = useAuth();
  const [mobileOpen, setMobileOpen] = useState(false);

  return (
    <>
      <motion.nav
        initial={{ y: -100, opacity: 0 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ duration: 0.5 }}
        className="fixed top-0 left-0 right-0 z-50 flex items-center justify-between px-4 sm:px-6 md:px-8 py-4 glass mx-2 sm:mx-4 mt-4 rounded-2xl"
      >
        <Link href="/" className="flex items-center gap-2 text-base sm:text-xl font-bold tracking-tight">
          <div className="p-2 bg-primary rounded-xl">
            <Terminal className="w-5 h-5 sm:w-6 sm:h-6 text-white" />
          </div>
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-primary to-secondary hidden sm:inline">
            Bir Mühendisin Günlüğü
          </span>
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-primary to-secondary sm:hidden">
            BMG
          </span>
        </Link>

        {/* Desktop nav links */}
        <div className="hidden md:flex items-center gap-8 text-sm font-medium">
          {navLinks.map(({ href, icon: Icon, label }) => (
            <Link key={href} href={href} className="hover:text-primary transition-colors flex items-center gap-2">
              <Icon className="w-4 h-4" /> {label}
            </Link>
          ))}
        </div>

        <div className="flex items-center gap-2 sm:gap-4">
          {user ? (
            <>
              <Link href="/dashboard">
                <Button variant="ghost" className="gap-2 hidden sm:flex">
                  <LayoutDashboard className="w-4 h-4" /> Dashboard
                </Button>
                <Button variant="ghost" size="icon" className="sm:hidden">
                  <LayoutDashboard className="w-4 h-4" />
                </Button>
              </Link>
              <Button variant="outline" className="glass border-white/10 gap-2 hidden sm:flex" onClick={logout}>
                <LogOut className="w-4 h-4" /> Çıkış Yap
              </Button>
            </>
          ) : (
            <>
              <Link href="/login">
                <Button variant="ghost" className="hidden sm:flex">Giriş Yap</Button>
              </Link>
              <Link href="/register">
                <Button className="bg-gradient-to-r from-primary to-secondary hover:opacity-90 border-none text-sm">
                  Kaydol
                </Button>
              </Link>
            </>
          )}

          {/* Hamburger — mobile only */}
          <Button
            variant="ghost"
            size="icon"
            className="md:hidden rounded-xl"
            onClick={() => setMobileOpen(!mobileOpen)}
            aria-label="Menüyü aç"
          >
            {mobileOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
          </Button>
        </div>
      </motion.nav>

      {/* Mobile drawer overlay */}
      <AnimatePresence>
        {mobileOpen && (
          <>
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              className="fixed inset-0 z-40 bg-black/50 md:hidden"
              onClick={() => setMobileOpen(false)}
            />
            <motion.div
              initial={{ x: '100%' }}
              animate={{ x: 0 }}
              exit={{ x: '100%' }}
              transition={{ type: 'spring', damping: 25, stiffness: 200 }}
              className="fixed top-0 right-0 h-full w-72 z-50 glass border-l border-white/10 flex flex-col pt-24 pb-8 px-6 md:hidden"
            >
              <nav className="flex flex-col gap-2">
                {navLinks.map(({ href, icon: Icon, label }) => (
                  <Link
                    key={href}
                    href={href}
                    onClick={() => setMobileOpen(false)}
                    className="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/5 hover:text-primary transition-all text-sm font-medium"
                  >
                    <Icon className="w-5 h-5" /> {label}
                  </Link>
                ))}
              </nav>

              <div className="mt-auto flex flex-col gap-2">
                {user ? (
                  <>
                    <Link href="/dashboard" onClick={() => setMobileOpen(false)}>
                      <Button variant="ghost" className="w-full justify-start gap-3">
                        <LayoutDashboard className="w-4 h-4" /> Dashboard
                      </Button>
                    </Link>
                    <Button
                      variant="outline"
                      className="glass border-white/10 gap-3 justify-start"
                      onClick={() => { logout(); setMobileOpen(false); }}
                    >
                      <LogOut className="w-4 h-4" /> Çıkış Yap
                    </Button>
                  </>
                ) : (
                  <>
                    <Link href="/login" onClick={() => setMobileOpen(false)}>
                      <Button variant="ghost" className="w-full">Giriş Yap</Button>
                    </Link>
                    <Link href="/register" onClick={() => setMobileOpen(false)}>
                      <Button className="w-full bg-gradient-to-r from-primary to-secondary hover:opacity-90 border-none">
                        Kaydol
                      </Button>
                    </Link>
                  </>
                )}
              </div>
            </motion.div>
          </>
        )}
      </AnimatePresence>
    </>
  );
};

export default Navbar;
