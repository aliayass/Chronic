"use client";

import { useEffect, useMemo, useRef, useState } from 'react';
import Link from 'next/link';
import { useParams } from 'next/navigation';
import { ArrowLeft, Calendar, Clock, Eye, Loader2, Share2 } from 'lucide-react';
import { format } from 'date-fns';
import { tr } from 'date-fns/locale';
import { toast } from 'sonner';
import api from '@/lib/api';
import { BlogContent } from '@/components/blog/BlogContent';
import { parseBlogContent, readingMinutes, tagList, type BlogPost } from '@/lib/blog';

export default function BlogPostPage() {
  const { slug } = useParams<{ slug: string }>();
  const [post, setPost] = useState<BlogPost | null>(null);
  const [state, setState] = useState<'loading' | 'ready' | 'notfound' | 'error'>('loading');
  // Geliştirme modunda (StrictMode) effect iki kez çalışır; okunma sayısı iki kez artmasın.
  const fetchedFor = useRef<string | null>(null);

  useEffect(() => {
    if (!slug || fetchedFor.current === slug) return;
    fetchedFor.current = slug;
    setState('loading');
    api.get<BlogPost>(`/blog/slug/${encodeURIComponent(slug)}`)
      .then(res => {
        setPost(res.data);
        setState('ready');
        document.title = `${res.data.title} — Chronic Blog`;
      })
      .catch(err => setState(err?.response?.status === 404 ? 'notfound' : 'error'));
  }, [slug]);

  const content = useMemo(() => parseBlogContent(post?.content), [post?.content]);

  const share = async () => {
    const url = window.location.href;
    try {
      if (navigator.share) await navigator.share({ title: post?.title, url });
      else {
        await navigator.clipboard.writeText(url);
        toast.success('Bağlantı kopyalandı.');
      }
    } catch { /* kullanıcı iptal etti */ }
  };

  if (state === 'loading') {
    return <div className="flex justify-center py-32"><Loader2 className="w-8 h-8 animate-spin text-primary" /></div>;
  }

  if (state !== 'ready' || !post) {
    return (
      <div className="max-w-xl mx-auto text-center glass border border-white/10 rounded-3xl p-12 space-y-4">
        <h1 className="text-2xl font-black">{state === 'notfound' ? 'Yazı bulunamadı' : 'Yazı yüklenemedi'}</h1>
        <p className="text-muted-foreground">
          {state === 'notfound'
            ? 'Bu yazı kaldırılmış ya da henüz yayınlanmamış olabilir.'
            : 'Bir sorun oluştu. Biraz sonra tekrar dene.'}
        </p>
        <Link href="/blog" className="inline-flex items-center gap-2 text-primary hover:underline">
          <ArrowLeft className="w-4 h-4" /> Tüm yazılar
        </Link>
      </div>
    );
  }

  return (
    <article className="max-w-3xl mx-auto">
      <Link href="/blog" className="inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground mb-10 transition-colors">
        <ArrowLeft className="w-4 h-4" /> Tüm yazılar
      </Link>

      <header className="space-y-5 mb-10">
        <h1 className="text-4xl sm:text-5xl font-black tracking-tight leading-tight">{post.title}</h1>
        {post.summary && <p className="text-xl text-muted-foreground leading-relaxed">{post.summary}</p>}
        <div className="flex items-center gap-4 text-sm text-muted-foreground flex-wrap">
          {post.authorName && <span className="font-semibold text-foreground">{post.authorName}</span>}
          {post.publishedAt && (
            <span className="flex items-center gap-1.5">
              <Calendar className="w-4 h-4" />
              {format(new Date(post.publishedAt), 'd MMMM yyyy', { locale: tr })}
            </span>
          )}
          <span className="flex items-center gap-1.5"><Clock className="w-4 h-4" /> {readingMinutes(post.content)} dk okuma</span>
          <span className="flex items-center gap-1.5"><Eye className="w-4 h-4" /> {post.viewCount}</span>
          <button onClick={share} className="flex items-center gap-1.5 hover:text-foreground transition-colors ml-auto">
            <Share2 className="w-4 h-4" /> Paylaş
          </button>
        </div>
      </header>

      {post.coverImageUrl && (
        // eslint-disable-next-line @next/next/no-img-element
        <img src={post.coverImageUrl} alt="" className="w-full max-h-[28rem] object-cover rounded-3xl border border-white/10 mb-12" />
      )}

      <BlogContent content={content} className="prose-lg" />

      {tagList(post.tags).length > 0 && (
        <footer className="mt-16 pt-8 border-t border-white/10 flex gap-2 flex-wrap">
          {tagList(post.tags).map(t => (
            <span key={t} className="text-sm text-muted-foreground bg-white/5 border border-white/10 rounded-lg px-2.5 py-1">#{t}</span>
          ))}
        </footer>
      )}
    </article>
  );
}
