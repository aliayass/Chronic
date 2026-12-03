"use client";

import { useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Loader2, Eye, Calendar, PenTool, Search } from 'lucide-react';
import { format } from 'date-fns';
import { tr } from 'date-fns/locale';
import api from '@/lib/api';
import { cn } from '@/lib/utils';
import { tagList, type BlogPostListItem } from '@/lib/blog';

export default function PublicBlogPage() {
  const [posts, setPosts] = useState<BlogPostListItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [failed, setFailed] = useState(false);
  const [query, setQuery] = useState('');
  const [activeTag, setActiveTag] = useState<string | null>(null);

  useEffect(() => {
    api.get<BlogPostListItem[]>('/blog')
      .then(res => setPosts(res.data))
      .catch(() => setFailed(true))
      .finally(() => setLoading(false));
  }, []);

  const allTags = useMemo(
    () => Array.from(new Set(posts.flatMap(p => tagList(p.tags)))).slice(0, 20),
    [posts],
  );

  const q = query.trim().toLowerCase();
  const filtered = posts.filter(p =>
    (!activeTag || tagList(p.tags).includes(activeTag)) &&
    (!q || p.title.toLowerCase().includes(q) || p.summary.toLowerCase().includes(q) || p.tags.toLowerCase().includes(q)));

  return (
    <div className="max-w-5xl mx-auto space-y-10">
      <header className="text-center space-y-4">
        <h1 className="text-4xl sm:text-6xl font-black tracking-tight">
          Chronic <span className="text-primary">Blog</span>
        </h1>
        <p className="text-lg text-muted-foreground max-w-2xl mx-auto">
          Notlardan doğan teknik yazılar, deneyimler ve öğrenilenler.
        </p>
      </header>

      <div className="flex flex-col sm:flex-row gap-3 items-stretch sm:items-center justify-between">
        <div className="relative sm:w-80">
          <Search className="w-4 h-4 absolute left-3 top-1/2 -translate-y-1/2 text-muted-foreground" />
          <input
            value={query}
            onChange={e => setQuery(e.target.value)}
            placeholder="Yazılarda ara..."
            className="w-full glass border border-white/10 rounded-xl pl-9 pr-3 h-11 text-sm outline-none focus:border-primary transition-colors"
          />
        </div>
        {allTags.length > 0 && (
          <div className="flex gap-2 flex-wrap">
            {allTags.map(t => (
              <button
                key={t}
                onClick={() => setActiveTag(activeTag === t ? null : t)}
                className={cn(
                  'px-2.5 py-1 text-xs rounded-lg border transition-colors',
                  activeTag === t
                    ? 'bg-primary border-primary text-white'
                    : 'border-white/10 text-muted-foreground hover:text-foreground hover:border-white/30',
                )}
              >
                #{t}
              </button>
            ))}
          </div>
        )}
      </div>

      {loading ? (
        <div className="flex justify-center py-24"><Loader2 className="w-8 h-8 animate-spin text-primary" /></div>
      ) : failed ? (
        <p className="text-center text-muted-foreground py-24">Yazılar şu anda yüklenemiyor. Biraz sonra tekrar dene.</p>
      ) : posts.length === 0 ? (
        <div className="glass border border-white/10 rounded-3xl p-12 text-center space-y-3 max-w-xl mx-auto">
          <PenTool className="w-10 h-10 text-primary mx-auto" />
          <p className="text-muted-foreground">Henüz yayınlanmış yazı yok.</p>
        </div>
      ) : filtered.length === 0 ? (
        <p className="text-center text-muted-foreground py-16">Aramana uyan yazı bulunamadı.</p>
      ) : (
        <div className="grid gap-6 md:grid-cols-2">
          {filtered.map((post, i) => (
            <motion.article
              key={post.id}
              initial={{ opacity: 0, y: 12 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: Math.min(i * 0.05, 0.4) }}
              className={cn(i === 0 && !q && !activeTag && 'md:col-span-2')}
            >
              <Link
                href={`/blog/${post.slug}`}
                className="group block h-full glass border border-white/5 hover:border-primary/30 rounded-3xl overflow-hidden transition-colors"
              >
                {post.coverImageUrl && (
                  // eslint-disable-next-line @next/next/no-img-element
                  <img
                    src={post.coverImageUrl}
                    alt=""
                    className={cn('w-full object-cover border-b border-white/5', i === 0 && !q && !activeTag ? 'h-64' : 'h-44')}
                  />
                )}
                <div className="p-6 space-y-3">
                  <h2 className="text-xl sm:text-2xl font-black tracking-tight group-hover:text-primary transition-colors">
                    {post.title}
                  </h2>
                  {post.summary && <p className="text-muted-foreground line-clamp-3">{post.summary}</p>}
                  <div className="flex items-center gap-4 text-xs text-muted-foreground flex-wrap pt-1">
                    {post.authorName && <span className="font-medium text-foreground/80">{post.authorName}</span>}
                    {post.publishedAt && (
                      <span className="flex items-center gap-1">
                        <Calendar className="w-3 h-3" />
                        {format(new Date(post.publishedAt), 'd MMMM yyyy', { locale: tr })}
                      </span>
                    )}
                    <span className="flex items-center gap-1"><Eye className="w-3 h-3" /> {post.viewCount}</span>
                    {tagList(post.tags).slice(0, 3).map(t => <span key={t}>#{t}</span>)}
                  </div>
                </div>
              </Link>
            </motion.article>
          ))}
        </div>
      )}
    </div>
  );
}
