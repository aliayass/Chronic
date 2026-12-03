"use client";

import { Suspense, useEffect, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import type { JSONContent } from '@tiptap/react';
import { toast } from 'sonner';
import { Loader2 } from 'lucide-react';
import { BlogEditor } from '@/components/blog/BlogEditor';
import api from '@/lib/api';
import { apiErrorMessage, parseBlogContent, type BlogPost, type BlogPostInput } from '@/lib/blog';

interface NoteSummary {
  id: string;
  title: string;
  content: string;
  tags: string;
}

function NewBlogPostInner() {
  const router = useRouter();
  const fromNote = useSearchParams().get('fromNote');
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [notes, setNotes] = useState<NoteSummary[]>([]);
  const [source, setSource] = useState<{ draft: Partial<BlogPostInput>; content: JSONContent | null } | null>(
    fromNote ? null : { draft: {}, content: null },
  );

  // Notları yükle: "bir nottan başla" seçici + ?fromNote= ön doldurma
  useEffect(() => {
    let cancelled = false;
    api.get<NoteSummary[]>('/notes')
      .then(res => {
        if (cancelled) return;
        setNotes(res.data);
        if (fromNote) {
          const note = res.data.find(n => n.id === fromNote);
          if (!note) toast.error('Not bulunamadı; boş yazı açıldı.');
          setSource(note
            ? { draft: { title: note.title, tags: note.tags }, content: parseBlogContent(note.content) }
            : { draft: {}, content: null });
        }
      })
      .catch(() => { if (!cancelled && fromNote) setSource({ draft: {}, content: null }); });
    return () => { cancelled = true; };
  }, [fromNote]);

  const handleSave = async (input: BlogPostInput, publish?: boolean): Promise<boolean> => {
    setIsSaving(true);
    setError(null);
    try {
      const res = await api.post<BlogPost>('/blog', { ...input, isPublished: publish === true });
      toast.success(publish ? 'Yazı yayınlandı!' : 'Taslak kaydedildi.');
      router.replace(`/dashboard/blog/${res.data.id}`);
      return true;
    } catch (err) {
      setError(apiErrorMessage(err, 'Yazı oluşturulamadı.'));
      setIsSaving(false);
      return false;
    }
  };

  if (!source) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  return (
    <BlogEditor
      key={fromNote ?? 'blank'}
      draft={source.draft}
      initialContent={source.content}
      onSave={handleSave}
      onBack={() => router.push('/dashboard/blog')}
      isSaving={isSaving}
      error={error}
      headerExtra={notes.length > 0 ? (
        <select
          value={fromNote ?? ''}
          onChange={e => {
            const id = e.target.value;
            setSource(id ? null : { draft: {}, content: null });
            router.replace(id ? `/dashboard/blog/new?fromNote=${id}` : '/dashboard/blog/new');
          }}
          className="hidden md:block max-w-48 bg-black/40 border border-white/10 rounded-xl px-2 h-9 text-xs text-muted-foreground outline-none focus:border-primary"
          title="İçeriği bir nottan al"
        >
          <option value="">Bir nottan başla…</option>
          {notes.map(n => <option key={n.id} value={n.id}>{n.title || 'Başlıksız'}</option>)}
        </select>
      ) : null}
    />
  );
}

export default function NewBlogPostPage() {
  return (
    <Suspense fallback={null}>
      <NewBlogPostInner />
    </Suspense>
  );
}
