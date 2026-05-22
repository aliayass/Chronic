"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { motion, AnimatePresence } from 'framer-motion';
import { Terminal, Cpu, BookOpen, PenTool, LayoutDashboard, LogOut, Menu, X } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { useAuth } from '@/context/AuthContext';

const Navbar = () => {
  const { user, logout } = useAuth();
  const [isMenuOpen, setIsMenuOpen] = useState(false);

  return (
    <div className="fixed top-0 left-0 right-0 z-50 mx-4 mt-4">
      <motion.nav
        initial={{ y: 0, opacity: 1 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ duration: 0.5 }}
        className="flex items-center justify-between px-8 py-4 glass rounded-2xl"
      >
        <Link href="/" className="flex items-center gap-2 text-xl font-bold tracking-tight">
          <div className="p-2 bg-primary rounded-xl">
            <Terminal className="w-6 h-6 text-white" />
          </div>
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-primary to-secondary hidden sm:inline">
            Bir Mühendisin Günlüğü
          </span>
          <span className="bg-clip-text text-transparent bg-gradient-to-r from-primary to-secondary sm:hidden">
            BMG
          </span>
        </Link>

        <div className="hidden md:flex items-center gap-8 text-sm font-medium">
          <Link href="/notes" className="hover:text-primary transition-colors flex items-center gap-2">
            <BookOpen className="w-4 h-4" /> Notlar
          </Link>
          <Link href="/projects" className="hover:text-primary transition-colors flex items-center gap-2">
            <Cpu className="w-4 h-4" /> Projeler
          </Link>
          <Link href="/blog" className="hover:text-primary transition-colors flex items-center gap-2">
            <PenTool className="w-4 h-4" /> Blog
          </Link>
        </div>

        <div className="flex items-center gap-2 md:gap-4">
          {user ? (
            <>
              <Link href="/dashboard" className="hidden sm:block">
                <Button variant="ghost" className="gap-2">
                  <LayoutDashboard className="w-4 h-4" /> Dashboard
                </Button>
              </Link>
              <Button variant="outline" className="glass border-white/10 gap-2 hidden sm:flex" onClick={logout}>
                <LogOut className="w-4 h-4" /> Çıkış Yap
              </Button>
            </>
          ) : (
            <>
              <Link href="/login" className="hidden sm:block">
                <Button variant="ghost">Giriş Yap</Button>
              </Link>
              <Link href="/register" className="hidden sm:block">
                <Button className="bg-gradient-to-r from-primary to-secondary hover:opacity-90 border-none">
                  Kaydol
                </Button>
              </Link>
            </>
          )}

          <button
            className="md:hidden p-2 rounded-xl glass border border-white/10 text-foreground"
            onClick={() => setIsMenuOpen(!isMenuOpen)}
            aria-label="Menü"
          >
            {isMenuOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
          </button>
        </div>
      </motion.nav>

      <AnimatePresence>
        {isMenuOpen && (
          <motion.div
            initial={{ opacity: 0, y: -8 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -8 }}
            transition={{ duration: 0.2 }}
            className="md:hidden mt-2 glass rounded-2xl border border-white/10 p-4 flex flex-col gap-2"
          >
            <Link
              href="/notes"
              className="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/10 transition-colors text-sm font-medium"
              onClick={() => setIsMenuOpen(false)}
            >
              <BookOpen className="w-4 h-4 text-primary" /> Notlar
            </Link>
            <Link
              href="/projects"
              className="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/10 transition-colors text-sm font-medium"
              onClick={() => setIsMenuOpen(false)}
            >
              <Cpu className="w-4 h-4 text-primary" /> Projeler
            </Link>
            <Link
              href="/blog"
              className="flex items-center gap-3 px-4 py-3 rounded-xl hover:bg-white/10 transition-colors text-sm font-medium"
              onClick={() => setIsMenuOpen(false)}
            >
              <PenTool className="w-4 h-4 text-primary" /> Blog
            </Link>

            <div className="border-t border-white/10 mt-1 pt-3 flex flex-col gap-2">
              {user ? (
                <>
                  <Link href="/dashboard" onClick={() => setIsMenuOpen(false)}>
                    <Button variant="ghost" className="w-full justify-start gap-2">
                      <LayoutDashboard className="w-4 h-4" /> Dashboard
                    </Button>
                  </Link>
                  <Button variant="outline" className="glass border-white/10 gap-2 w-full justify-start" onClick={() => { logout(); setIsMenuOpen(false); }}>
                    <LogOut className="w-4 h-4" /> Çıkış Yap
                  </Button>
                </>
              ) : (
                <>
                  <Link href="/login" onClick={() => setIsMenuOpen(false)}>
                    <Button variant="ghost" className="w-full">Giriş Yap</Button>
                  </Link>
                  <Link href="/register" onClick={() => setIsMenuOpen(false)}>
                    <Button className="w-full bg-gradient-to-r from-primary to-secondary hover:opacity-90 border-none">
                      Kaydol
                    </Button>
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
