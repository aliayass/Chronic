"use client";

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { motion } from 'framer-motion';
import {
  PenTool, Plus, Loader2, Trash2, Eye, Globe, EyeOff, ExternalLink, Clock,
} from 'lucide-react';
import { formatDistanceToNow } from 'date-fns';
import { tr } from 'date-fns/locale';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { useSearch } from '@/context/SearchContext';
import api from '@/lib/api';
import { cn } from '@/lib/utils';
import { apiErrorMessage, tagList, type BlogPost, type BlogPostListItem } from '@/lib/blog';

type Filter = 'all' | 'published' | 'draft';

export default function BlogDashboardPage() {
  const [posts, setPosts] = useState<BlogPostListItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<Filter>('all');
  const [busyId, setBusyId] = useState<string | null>(null);
  const { searchQuery } = useSearch();
  const router = useRouter();

  useEffect(() => {
    let cancelled = false;
    api.get<BlogPostListItem[]>('/blog/mine')
      .then(res => { if (!cancelled) setPosts(res.data); })
      .catch(() => { if (!cancelled) toast.error('Yazılar yüklenemedi.'); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, []);

  const togglePublish = async (post: BlogPostListItem, e: React.MouseEvent) => {
    e.stopPropagation();
    setBusyId(post.id);
    try {
      const res = await api.patch<BlogPost>(`/blog/${post.id}/publish`, { isPublished: !post.isPublished });
      setPosts(prev => prev.map(p => p.id === post.id ? { ...p, ...res.data } : p));
      toast.success(res.data.isPublished ? 'Yazı yayınlandı.' : 'Yazı taslağa alındı.');
    } catch (err) {
      toast.error(apiErrorMessage(err, 'Yayın durumu değiştirilemedi.'));
    } finally {
      setBusyId(null);
    }
  };

  const handleDelete = (post: BlogPostListItem, e: React.MouseEvent) => {
    e.stopPropagation();
    toast(`"${post.title}" silinsin mi?`, {
      description: post.isPublished ? 'Yazı yayından da kalkacak.' : undefined,
      action: {
        label: 'Evet, Sil',
        onClick: async () => {
          try {
            await api.delete(`/blog/${post.id}`);
            setPosts(prev => prev.filter(p => p.id !== post.id));
            toast.success('Yazı silindi.');
          } catch (err) {
            toast.error(apiErrorMessage(err, 'Yazı silinemedi.'));
          }
        },
      },
      cancel: { label: 'Vazgeç', onClick: () => {} },
    });
  };

  const publishedCount = posts.filter(p => p.isPublished).length;
  const draftCount = posts.length - publishedCount;
  const totalViews = posts.reduce((sum, p) => sum + p.viewCount, 0);

  const q = searchQuery.toLowerCase();
  let filtered = posts;
  if (filter === 'published') filtered = filtered.filter(p => p.isPublished);
  if (filter === 'draft') filtered = filtered.filter(p => !p.isPublished);
  if (q) {
    filtered = filtered.filter(p =>
      p.title.toLowerCase().includes(q) ||
      p.summary.toLowerCase().includes(q) ||
      p.tags.toLowerCase().includes(q));
  }

  if (loading) {
    return (
      <div className="min-h-[50vh] flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  const filters: { key: Filter; label: string; count: number }[] = [
    { key: 'all', label: 'Tümü', count: posts.length },
    { key: 'published', label: 'Yayında', count: publishedCount },
    { key: 'draft', label: 'Taslak', count: draftCount },
  ];

  return (
    <div className="space-y-8 pb-12">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-black tracking-tight">Blog Yönetimi</h1>
          <p className="text-muted-foreground">
            {searchQuery
              ? `"${searchQuery}" için ${filtered.length} sonuç`
              : `${publishedCount} yayında · ${draftCount} taslak · ${totalViews} okunma`}
          </p>
        </div>
        <div className="flex items-center gap-2">
          <Link href="/blog" target="_blank">
            <Button variant="ghost" className="h-12 px-4 rounded-xl gap-2 text-muted-foreground hover:text-foreground">
              <ExternalLink className="w-4 h-4" /> Blogu görüntüle
            </Button>
          </Link>
          <Button
            onClick={() => router.push('/dashboard/blog/new')}
            className="h-12 px-6 rounded-xl bg-primary hover:bg-primary-dark gap-2 shadow-lg shadow-primary/20"
          >
            <Plus className="w-5 h-5" /> Yeni Yazı
          </Button>
        </div>
      </div>

      <div className="flex gap-2 flex-wrap">
        {filters.map(f => (
          <button
            key={f.key}
            onClick={() => setFilter(f.key)}
            className={cn(
              'px-3 py-1.5 text-xs font-medium rounded-lg border transition-all',
              filter === f.key
                ? 'bg-primary border-primary text-white'
                : 'border-white/10 text-muted-foreground hover:border-white/30 hover:text-foreground',
            )}
          >
            {f.label} ({f.count})
          </button>
        ))}
      </div>

      {posts.length === 0 ? (
        <div className="glass border border-white/10 rounded-3xl p-12 text-center space-y-4 max-w-xl mx-auto">
          <div className="mx-auto w-16 h-16 bg-primary/10 rounded-full flex items-center justify-center">
            <PenTool className="w-8 h-8 text-primary" />
          </div>
          <h2 className="text-xl font-bold">Henüz yazın yok</h2>
          <p className="text-muted-foreground">İlk blog yazını oluştur; taslak olarak kaydedip hazır olunca yayınlayabilirsin.</p>
          <Button
            onClick={() => router.push('/dashboard/blog/new')}
            className="rounded-xl bg-primary hover:bg-primary-dark gap-2"
          >
            <Plus className="w-4 h-4" /> İlk yazını yaz
          </Button>
        </div>
      ) : filtered.length === 0 ? (
        <p className="text-center text-muted-foreground py-12">Bu filtrede yazı yok.</p>
      ) : (
        <div className="grid gap-3">
          {filtered.map((post, i) => (
            <motion.div
              key={post.id}
              initial={{ opacity: 0, y: 8 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: Math.min(i * 0.03, 0.3) }}
              onClick={() => router.push(`/dashboard/blog/${post.id}`)}
              className="group glass border border-white/5 hover:border-primary/30 rounded-2xl p-5 cursor-pointer transition-colors flex flex-col sm:flex-row sm:items-center gap-4"
            >
              <div className="flex-1 min-w-0 space-y-1.5">
                <div className="flex items-center gap-2">
                  <span
                    className={cn(
                      'text-[10px] font-bold uppercase tracking-wider px-1.5 py-0.5 rounded border shrink-0',
                      post.isPublished
                        ? 'bg-accent/10 text-accent border-accent/30'
                        : 'bg-white/5 text-muted-foreground border-white/10',
                    )}
                  >
                    {post.isPublished ? 'Yayında' : 'Taslak'}
                  </span>
                  <h3 className="font-bold truncate group-hover:text-primary transition-colors">{post.title}</h3>
                </div>
                {post.summary && <p className="text-sm text-muted-foreground line-clamp-1">{post.summary}</p>}
                <div className="flex items-center gap-3 text-xs text-muted-foreground flex-wrap">
                  <span className="flex items-center gap-1">
                    <Clock className="w-3 h-3" />
                    {formatDistanceToNow(new Date(post.updatedAt ?? post.createdAt), { addSuffix: true, locale: tr })}
                  </span>
                  {post.isPublished && (
                    <span className="flex items-center gap-1"><Eye className="w-3 h-3" /> {post.viewCount}</span>
                  )}
                  <span className="font-mono truncate">/blog/{post.slug}</span>
                  {tagList(post.tags).slice(0, 3).map(t => <span key={t}>#{t}</span>)}
                </div>
              </div>

              <div className="flex items-center gap-1 shrink-0" onClick={e => e.stopPropagation()}>
                {post.isPublished && (
                  <Link
                    href={`/blog/${post.slug}`}
                    target="_blank"
                    className="p-2 rounded-xl text-muted-foreground hover:text-foreground hover:bg-white/5 transition-colors"
                    title="Yayındaki yazıyı aç"
                  >
                    <ExternalLink className="w-4 h-4" />
                  </Link>
                )}
                <button
                  type="button"
                  onClick={e => togglePublish(post, e)}
                  disabled={busyId === post.id}
                  className={cn(
                    'p-2 rounded-xl transition-colors disabled:opacity-40',
                    post.isPublished
                      ? 'text-muted-foreground hover:text-foreground hover:bg-white/5'
                      : 'text-accent hover:bg-accent/10',
                  )}
                  title={post.isPublished ? 'Yayından kaldır' : 'Yayınla'}
                >
                  {busyId === post.id
                    ? <Loader2 className="w-4 h-4 animate-spin" />
                    : post.isPublished ? <EyeOff className="w-4 h-4" /> : <Globe className="w-4 h-4" />}
                </button>
                <button
                  type="button"
                  onClick={e => handleDelete(post, e)}
                  className="p-2 rounded-xl text-muted-foreground hover:text-red-400 hover:bg-red-500/10 transition-colors"
                  title="Sil"
                >
                  <Trash2 className="w-4 h-4" />
                </button>
              </div>
            </motion.div>
          ))}
        </div>
      )}
    </div>
  );
}
