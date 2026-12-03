"use client";

import React, { useState, useEffect } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { motion, AnimatePresence } from 'framer-motion';
import {
  LayoutDashboard,
  BookOpen,
  Cpu,
  PenTool,
  LogOut,
  Menu,
  X,
  Search,
  Bell,
  CheckSquare,
  BookMarked,
  Zap,
  BookA,
} from 'lucide-react';
import { cn } from '@/lib/utils';
import { useAuth } from '@/context/AuthContext';
import { useRouter } from 'next/navigation';
import { SearchProvider, useSearch } from '@/context/SearchContext';

const navItems = [
  { name: 'Genel Bakış', href: '/dashboard', icon: LayoutDashboard },
  { name: 'Teknik Notlar', href: '/dashboard/notes', icon: BookOpen },
  { name: 'Görevler', href: '/dashboard/tasks', icon: CheckSquare },
  { name: 'Günlük', href: '/dashboard/journal', icon: BookMarked },
  { name: 'Projeler', href: '/dashboard/projects', icon: Cpu },
  { name: 'Sözlük', href: '/dashboard/dictionary', icon: BookA },
  { name: 'Blog Yönetimi', href: '/dashboard/blog', icon: PenTool },
];

function isMobileViewport() {
  return typeof window !== 'undefined' && window.innerWidth < 768;
}

function DashboardInner({ children }: { children: React.ReactNode }) {
  // Start collapsed on mobile. The sidebar is only rendered after auth has loaded on the
  // client, so reading `window` here cannot cause a hydration mismatch.
  const [isSidebarOpen, setSidebarOpen] = useState(() => !isMobileViewport());
  const pathname = usePathname();
  const { user, loading, logout } = useAuth();
  const router = useRouter();
  const { searchQuery, setSearchQuery } = useSearch();

  // Close the sidebar on mobile after navigating (state adjusted during render, not in an effect).
  const [lastPathname, setLastPathname] = useState(pathname);
  if (pathname !== lastPathname) {
    setLastPathname(pathname);
    if (isMobileViewport()) setSidebarOpen(false);
  }

  useEffect(() => {
    if (!loading && !user) router.push('/login');
  }, [user, loading, router]);

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-[#07060d]">
        <div className="flex flex-col items-center gap-4">
          <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center animate-pulse">
            <Zap className="w-5 h-5 text-white" />
          </div>
          <p className="text-sm text-[#52525b]">Yükleniyor...</p>
        </div>
      </div>
    );
  }

  if (!user) return null;

  const initials = user.fullName.split(' ').map((n: string) => n[0]).join('').substring(0, 2).toUpperCase();

  return (
    <div className="min-h-screen bg-[#07060d] flex overflow-hidden">
      {/* Fixed background */}
      <div className="fixed inset-0 overflow-hidden z-0 pointer-events-none">
        <div className="absolute inset-0 grid-pattern opacity-30" />
        <div className="bg-orb bg-orb-1" style={{ opacity: 0.04 }} />
        <div className="bg-orb bg-orb-2" style={{ opacity: 0.03 }} />
      </div>

      {/* Mobile backdrop */}
      <AnimatePresence>
        {isSidebarOpen && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 bg-black/60 z-30 md:hidden backdrop-blur-sm"
            onClick={() => setSidebarOpen(false)}
          />
        )}
      </AnimatePresence>

      {/* Sidebar */}
      <aside
        className={cn(
          'glass-dark h-screen border-r border-white/5 z-40 flex flex-col shrink-0 overflow-hidden',
          'fixed md:relative transition-all duration-300',
          isSidebarOpen
            ? 'w-60 translate-x-0'
            : '-translate-x-full md:translate-x-0 md:w-[72px]'
        )}
      >
        <div className={cn('flex flex-col h-full w-full', !isSidebarOpen && 'md:items-center')}>
          {/* Logo row */}
          <div className={cn('p-4 flex items-center border-b border-white/5 h-16 shrink-0', isSidebarOpen ? 'justify-between' : 'justify-center')}>
            {isSidebarOpen && (
              <div className="flex items-center gap-2">
                <div className="w-7 h-7 rounded-lg bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center">
                  <Zap className="w-3.5 h-3.5 text-white" />
                </div>
                <span className="font-black text-sm tracking-tight gradient-text">Chronic</span>
              </div>
            )}
            <button
              onClick={() => setSidebarOpen(!isSidebarOpen)}
              className="p-2 rounded-xl hover:bg-white/5 transition-colors text-[#52525b] hover:text-[#a1a1aa]"
            >
              {isSidebarOpen ? <X className="w-4 h-4" /> : <Menu className="w-4 h-4" />}
            </button>
          </div>

          {/* Nav */}
          <nav className="flex-1 px-3 py-4 space-y-1 overflow-y-auto">
            {navItems.map((item) => {
              const isActive = item.href === '/dashboard'
                ? pathname === item.href
                : pathname.startsWith(item.href);

              return (
                <Link key={item.name} href={item.href}>
                  <div
                    className={cn(
                      'relative flex items-center gap-3 px-3 py-2.5 rounded-xl transition-colors duration-150 cursor-pointer group',
                      isActive
                        ? 'text-[#f5f3ff]'
                        : 'text-[#52525b] hover:text-[#a1a1aa] hover:bg-white/4',
                      !isSidebarOpen && 'justify-center'
                    )}
                  >
                    {/* Animated active background */}
                    {isActive && (
                      <motion.div
                        layoutId="sidebar-active-bg"
                        className="absolute inset-0 rounded-xl"
                        style={{ background: 'rgba(124,92,255,0.12)' }}
                        transition={{ type: 'spring', stiffness: 350, damping: 30 }}
                      />
                    )}

                    {/* Left accent bar */}
                    {isActive && (
                      <motion.div
                        layoutId="sidebar-accent-bar"
                        className="absolute left-0 top-1/2 -translate-y-1/2 w-0.5 h-5 rounded-full bg-[#7c5cff]"
                        transition={{ type: 'spring', stiffness: 350, damping: 30 }}
                      />
                    )}

                    <item.icon
                      className={cn(
                        'w-[18px] h-[18px] shrink-0 relative z-10 transition-colors',
                        isActive ? 'text-[#a78bfa]' : 'group-hover:text-[#7c5cff]'
                      )}
                    />
                    {isSidebarOpen && (
                      <span className="text-sm font-medium relative z-10 truncate">{item.name}</span>
                    )}
                  </div>
                </Link>
              );
            })}
          </nav>

          {/* User card */}
          <div className="p-3 border-t border-white/5 shrink-0 space-y-2">
            {isSidebarOpen && user && (
              <div className="flex items-center gap-3 p-3 rounded-xl bg-white/4 border border-white/6">
                <div className="relative shrink-0">
                  <div className="w-8 h-8 rounded-lg bg-gradient-to-tr from-[#7c5cff] to-[#00d4a8] flex items-center justify-center text-white text-xs font-bold">
                    {initials}
                  </div>
                  <span className="absolute -bottom-0.5 -right-0.5 w-2.5 h-2.5 rounded-full bg-[#00d4a8] border-2 border-[#07060d]" style={{ animation: 'pulse-dot 3s ease-in-out infinite' }} />
                </div>
                <div className="flex-1 overflow-hidden">
                  <p className="text-xs font-semibold text-[#f5f3ff] truncate">{user.fullName}</p>
                  <p className="text-[10px] text-[#52525b] truncate">{user.email}</p>
                </div>
              </div>
            )}

            {!isSidebarOpen && (
              <div className="flex justify-center">
                <div className="relative w-8 h-8 rounded-lg bg-gradient-to-tr from-[#7c5cff] to-[#00d4a8] flex items-center justify-center text-white text-xs font-bold">
                  {initials}
                  <span className="absolute -bottom-0.5 -right-0.5 w-2 h-2 rounded-full bg-[#00d4a8] border-2 border-[#07060d]" />
                </div>
              </div>
            )}

            <button
              onClick={logout}
              className={cn(
                'flex items-center gap-3 px-3 py-2.5 rounded-xl text-red-400/70 hover:text-red-400 hover:bg-red-400/8 transition-all w-full text-sm font-medium',
                !isSidebarOpen && 'justify-center'
              )}
            >
              <LogOut className="w-4 h-4 shrink-0" />
              {isSidebarOpen && 'Çıkış Yap'}
            </button>
          </div>
        </div>
      </aside>

      {/* Main content */}
      <main className="flex-1 flex flex-col h-screen overflow-hidden min-w-0 relative z-10">
        {/* Topbar */}
        <header className="h-16 border-b border-white/5 flex items-center justify-between px-4 md:px-6 gap-4 glass-dark shrink-0">
          <div className="flex items-center gap-3 min-w-0 flex-1">
            <button
              className="md:hidden p-2 rounded-xl hover:bg-white/5 transition-colors text-[#52525b]"
              onClick={() => setSidebarOpen(true)}
            >
              <Menu className="w-5 h-5" />
            </button>

            <div className="relative w-full sm:w-72 group">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#52525b] group-focus-within:text-[#7c5cff] transition-colors" />
              <input
                type="text"
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                placeholder="Ara... (Ctrl+K)"
                className="w-full h-10 pl-10 pr-4 bg-white/4 border border-white/8 rounded-xl focus:outline-none focus:border-[#7c5cff]/50 focus:bg-white/6 transition-all text-sm text-[#f5f3ff] placeholder:text-[#52525b]"
              />
              {searchQuery && (
                <button
                  onClick={() => setSearchQuery('')}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-[#52525b] hover:text-[#a1a1aa] transition-colors"
                >
                  <X className="w-3.5 h-3.5" />
                </button>
              )}
            </div>
          </div>

          <div className="flex items-center gap-2 shrink-0">
            <button className="relative p-2 rounded-xl hover:bg-white/5 transition-colors text-[#52525b] hover:text-[#a1a1aa]">
              <Bell className="w-4.5 h-4.5" />
              <span className="absolute top-1.5 right-1.5 w-1.5 h-1.5 bg-[#7c5cff] rounded-full" />
            </button>

            <div className="w-8 h-8 rounded-xl bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] p-[1.5px] cursor-pointer">
              <div className="w-full h-full rounded-[10px] bg-[#07060d] flex items-center justify-center font-bold text-xs text-[#f5f3ff]">
                {initials}
              </div>
            </div>
          </div>
        </header>

        {/* Page content */}
        <section className="flex-1 overflow-y-auto p-4 md:p-6 custom-scrollbar">
          <AnimatePresence mode="wait" initial={false}>
            <motion.div
              key={pathname}
              initial={{ opacity: 0, y: 8 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -6 }}
              transition={{ duration: 0.2, ease: 'easeOut' }}
            >
              {children}
            </motion.div>
          </AnimatePresence>
        </section>
      </main>
    </div>
  );
}

export default function DashboardLayout({ children }: { children: React.ReactNode }) {
  return (
    <SearchProvider>
      <DashboardInner>{children}</DashboardInner>
    </SearchProvider>
  );
}
