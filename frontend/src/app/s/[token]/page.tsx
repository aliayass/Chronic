"use client";

import { useEffect, useState } from 'react';
import Link from 'next/link';
import { useParams } from 'next/navigation';
import type { JSONContent } from '@tiptap/react';
import { format } from 'date-fns';
import { tr } from 'date-fns/locale';
import { Loader2, Zap } from 'lucide-react';
import api, { getApiErrorMessage } from '@/lib/api';
import { parseNoteContent } from '@/lib/notes';
import { RichTextEditor } from '@/components/editor/RichTextEditor';

interface SharedNote {
  title: string;
  content: string;
  category: string;
  updatedAt: string;
}

/** Paylaşılan notun herkese açık, salt okunur görünümü. */
export default function SharedNotePage() {
  const { token } = useParams<{ token: string }>();
  const [note, setNote] = useState<SharedNote | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    api.get<SharedNote>(`/shared/${encodeURIComponent(token)}`)
      .then((res) => { if (!cancelled) setNote(res.data); })
      .catch((err) => { if (!cancelled) setError(getApiErrorMessage(err, 'Not yüklenemedi.')); });
    return () => { cancelled = true; };
  }, [token]);

  return (
    <main className="min-h-screen bg-[#07060d] px-4 py-10">
      <div className="max-w-3xl mx-auto">
        <Link href="/" className="inline-flex items-center gap-2 mb-10 text-sm text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors">
          <span className="w-6 h-6 rounded-lg bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center">
            <Zap className="w-3 h-3 text-white" />
          </span>
          Chronic
        </Link>

        {error ? (
          <div className="glass rounded-2xl p-8 text-center space-y-2">
            <p className="text-lg font-bold text-[#f5f3ff]">Not bulunamadı</p>
            <p className="text-sm text-[#a1a1aa]">{error}</p>
          </div>
        ) : !note ? (
          <div className="min-h-[40vh] flex items-center justify-center">
            <Loader2 className="w-8 h-8 animate-spin text-primary" />
          </div>
        ) : (
          <article className="space-y-6">
            <header className="space-y-2">
              <h1 className="text-3xl sm:text-4xl font-black tracking-tight text-[#f5f3ff] break-words">{note.title || 'Başlıksız'}</h1>
              <p className="text-xs text-[#52525b]">
                {note.category && <span className="mr-2 px-2 py-0.5 rounded-md bg-white/5 text-[#a1a1aa]">{note.category}</span>}
                Son güncelleme: {format(new Date(note.updatedAt), 'd MMMM yyyy', { locale: tr })}
              </p>
            </header>
            <RichTextEditor initialContent={parseNoteContent(note.content) as JSONContent | null} editable={false} />
          </article>
        )}

        <p className="mt-16 text-xs text-[#52525b]">
          Bu not Chronic ile paylaşıldı. <Link href="/register" className="text-[#a78bfa] hover:underline">Kendi defterini oluştur</Link>
        </p>
      </div>
    </main>
  );
}
