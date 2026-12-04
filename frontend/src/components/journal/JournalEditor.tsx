"use client";

import { useState, useRef } from 'react';
import { useRouter } from 'next/navigation';
import { ArrowLeft, Save, Loader2, Sparkles, X } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { RichTextEditor, type RichTextEditorHandle } from '@/components/editor/RichTextEditor';
import type { JSONContent } from '@tiptap/react';
import { cn } from '@/lib/utils';
import api, { getApiErrorMessage } from '@/lib/api';
import { format } from 'date-fns';
import { tr } from 'date-fns/locale';

const MOODS = [
  { key: 'harika', emoji: '🚀', label: 'Harika' },
  { key: 'iyi', emoji: '😊', label: 'İyi' },
  { key: 'normal', emoji: '😐', label: 'Normal' },
  { key: 'kötü', emoji: '😞', label: 'Kötü' },
  { key: 'stresli', emoji: '😤', label: 'Stresli' },
];

function extractPlainText(content: JSONContent): string {
  const texts: string[] = [];
  const walk = (node: { type?: string; text?: string; content?: unknown[] }) => {
    if (node.type === 'text' && node.text) texts.push(node.text);
    if (node.content) node.content.forEach(child => walk(child as { type?: string; text?: string; content?: unknown[] }));
  };
  walk(content);
  return texts.join(' ');
}

export interface JournalEditorInitial {
  title: string;
  mood: string;
  content: JSONContent;
}

/** Legacy düz metin girişleri de açılabilsin diye backend string'ini TipTap JSON'a çevirir. */
export function parseJournalContent(raw: string): JSONContent {
  if (raw?.trim()) {
    try {
      const parsed = JSON.parse(raw);
      if (parsed?.type === 'doc') return parsed as JSONContent;
    } catch { /* JSON değil — düz metin */ }
    // Boş text node'u üretme: ProseMirror boş metinli text node'u kabul etmez.
    const paragraphs = raw.split(/\r?\n(?:[ \t]*\r?\n)+/).map(p => p.trim()).filter(Boolean);
    return {
      type: 'doc',
      content: paragraphs.map(p => ({ type: 'paragraph', content: [{ type: 'text', text: p }] })),
    };
  }
  return { type: 'doc', content: [{ type: 'paragraph' }] };
}

/**
 * Tam ekran günlük editörü. `entryId` verilirse mevcut girişi günceller (PUT),
 * verilmezse yeni giriş oluşturur (POST).
 */
export function JournalEditor({ entryId, initial }: { entryId?: string; initial?: JournalEditorInitial }) {
  const router = useRouter();
  const editorRef = useRef<RichTextEditorHandle>(null);

  const [title, setTitle] = useState(initial?.title ?? '');
  const [mood, setMood] = useState(initial?.mood ?? 'iyi');
  const [content, setContent] = useState<JSONContent>(initial?.content ?? { type: 'doc', content: [{ type: 'paragraph' }] });
  const [isSaving, setIsSaving] = useState(false);

  const [aiOpen, setAiOpen] = useState(false);
  const [aiResult, setAiResult] = useState('');
  const [aiLoading, setAiLoading] = useState(false);

  const handleSave = async () => {
    if (!title.trim()) {
      toast.error('Başlık gerekli.');
      return;
    }
    setIsSaving(true);
    const plainText = extractPlainText(content);
    try {
      // AI tag extraction runs in parallel — failure is non-fatal
      let tags = '';
      try {
        const tagRes = await api.post('/ai/extract-journal-tags', {
          title: title.trim(),
          content: plainText,
        });
        tags = tagRes.data.result ?? '';
      } catch {
        // tag extraction failed, continue without tags
      }

      const payload = { title: title.trim(), content: JSON.stringify(content), mood, tags };
      if (entryId) {
        await api.put(`/journals/${entryId}`, payload);
      } else {
        await api.post('/journals', payload);
      }
      toast.success(entryId ? 'Günlük girişi güncellendi!' : 'Günlük girişi kaydedildi!');
      router.push('/dashboard/journal');
    } catch {
      toast.error('Günlük kaydedilemedi.');
      setIsSaving(false);
    }
  };

  const handleAIEvaluate = async () => {
    const plainText = extractPlainText(content);
    if (!plainText.trim() && !title.trim()) {
      toast.error('Önce bir şeyler yaz.');
      return;
    }
    setAiOpen(true);
    setAiLoading(true);
    setAiResult('');
    try {
      const res = await api.post('/ai/evaluate-journal', {
        title: title.trim() || '(başlıksız)',
        content: plainText,
        mood,
      });
      setAiResult(res.data.result ?? '');
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'AI değerlendirmesi alınamadı.'));
      setAiOpen(false);
    } finally {
      setAiLoading(false);
    }
  };

  const moodLabel = MOODS.find(m => m.key === mood)?.label ?? mood;

  return (
    <div className="min-h-screen flex flex-col">
      {/* Toolbar */}
      <div className="sticky top-0 z-10 flex items-center justify-between gap-4 px-6 py-3 border-b border-white/5 bg-background/80 backdrop-blur-sm">
        <button
          onClick={() => router.push('/dashboard/journal')}
          className="flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground transition-colors"
        >
          <ArrowLeft className="w-4 h-4" />
          Günlük
        </button>

        <div className="flex items-center gap-2">
          <span className="text-xs text-muted-foreground hidden sm:block">
            {format(new Date(), 'd MMMM yyyy, EEEE', { locale: tr })}
          </span>
          <Button
            variant="ghost"
            onClick={handleAIEvaluate}
            disabled={aiLoading}
            className="h-9 px-4 rounded-xl gap-2 text-primary border border-primary/30 hover:bg-primary/10"
          >
            {aiLoading ? <Loader2 className="w-4 h-4 animate-spin" /> : <Sparkles className="w-4 h-4" />}
            AI Değerlendir
          </Button>
          <Button
            onClick={handleSave}
            disabled={isSaving || !title.trim()}
            className="h-9 px-4 rounded-xl bg-primary hover:bg-primary-dark gap-2"
          >
            {isSaving ? <Loader2 className="w-4 h-4 animate-spin" /> : <Save className="w-4 h-4" />}
            Kaydet
          </Button>
        </div>
      </div>

      {/* Main layout */}
      <div className="flex flex-1 overflow-hidden">
        {/* Editor area */}
        <div className={cn('flex-1 overflow-y-auto transition-all', aiOpen ? 'lg:mr-[420px]' : '')}>
          <div className="max-w-3xl mx-auto w-full px-6 py-10 space-y-8">
            {/* Mood picker */}
            <div className="flex gap-3 flex-wrap">
              {MOODS.map(m => (
                <button
                  key={m.key}
                  onClick={() => setMood(m.key)}
                  className={cn(
                    'flex items-center gap-2 px-4 py-2 rounded-xl border text-sm font-medium transition-all',
                    mood === m.key
                      ? 'border-primary bg-primary/10 text-primary'
                      : 'border-white/10 text-muted-foreground hover:border-white/30 hover:text-foreground'
                  )}
                >
                  <span className="text-xl">{m.emoji}</span>
                  {m.label}
                </button>
              ))}
            </div>

            {/* Title */}
            <input
              type="text"
              value={title}
              onChange={e => setTitle(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && e.preventDefault()}
              placeholder="Başlık..."
              className="w-full bg-transparent text-4xl font-black tracking-tight placeholder:text-white/20 outline-none border-none"
              autoFocus
            />

            {/* Rich text editor */}
            <div className="prose prose-invert max-w-none min-h-[400px]">
              <RichTextEditor
                ref={editorRef}
                initialContent={content}
                onChange={setContent}
              />
            </div>
          </div>
        </div>

        {/* AI Panel */}
        {aiOpen && (
          <div className="fixed right-0 top-0 bottom-0 w-full lg:w-[420px] z-20 flex flex-col glass border-l border-white/10 shadow-2xl">
            {/* Panel header */}
            <div className="flex items-center justify-between px-5 py-4 border-b border-white/5">
              <div className="flex items-center gap-2">
                <Sparkles className="w-4 h-4 text-primary" />
                <span className="font-bold text-sm">AI Günlük Değerlendirmesi</span>
              </div>
              <button
                onClick={() => setAiOpen(false)}
                className="p-1.5 rounded-lg hover:bg-white/10 transition-colors text-muted-foreground hover:text-foreground"
              >
                <X className="w-4 h-4" />
              </button>
            </div>

            {/* Context chip */}
            <div className="px-5 py-3 border-b border-white/5">
              <span className="text-xs text-muted-foreground">
                {title ? `"${title}"` : '(başlıksız)'} · {moodLabel}
              </span>
            </div>

            {/* Content */}
            <div className="flex-1 overflow-y-auto px-5 py-5">
              {aiLoading ? (
                <div className="flex flex-col items-center justify-center h-full gap-4 text-muted-foreground">
                  <Loader2 className="w-8 h-8 animate-spin text-primary" />
                  <p className="text-sm">Günün değerlendiriliyor...</p>
                </div>
              ) : aiResult ? (
                <div className="text-sm leading-relaxed whitespace-pre-wrap text-foreground/90">
                  {aiResult}
                </div>
              ) : null}
            </div>

            {/* Re-evaluate button */}
            {!aiLoading && aiResult && (
              <div className="px-5 py-4 border-t border-white/5">
                <button
                  onClick={handleAIEvaluate}
                  className="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl border border-primary/30 text-primary text-sm hover:bg-primary/10 transition-colors"
                >
                  <Sparkles className="w-3.5 h-3.5" />
                  Yeniden Değerlendir
                </button>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
