"use client";

import { useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import type { JSONContent } from '@tiptap/react';
import Link from 'next/link';
import {
  ArrowLeft, Save, Loader2, Globe, EyeOff, ExternalLink, Eye, Link2, Image as ImageIcon, Info,
} from 'lucide-react';
import { formatDistanceToNow } from 'date-fns';
import { tr } from 'date-fns/locale';
import { Button } from '@/components/ui/button';
import { RichTextEditor } from '@/components/editor/RichTextEditor';
import { jsonToText } from '@/lib/ai';
import { cn } from '@/lib/utils';
import { BLOG_LIMITS, slugify, tagList, validateBlogInput, type BlogPost, type BlogPostInput } from '@/lib/blog';

const EMPTY_DOC: JSONContent = { type: 'doc', content: [{ type: 'paragraph' }] };

interface BlogEditorProps {
  /** Düzenlenen yazı; yeni yazıda undefined. */
  post?: BlogPost;
  initialContent?: JSONContent | null;
  /** Yeni yazı için ön doldurma (ör. bir nottan başlarken). */
  draft?: Partial<BlogPostInput>;

  /** publish: true → kaydet ve yayınla, false → yayından kaldır, undefined → yayın durumunu değiştirme. */
  /** Başarılıysa true dönmeli; editör kaydedilmemiş değişiklik durumunu buna göre sıfırlar. */
  onSave: (input: BlogPostInput, publish?: boolean) => Promise<boolean>;
  onBack: () => void;
  isSaving?: boolean;
  /** Değişiklik olduğunda (kaydedilmemiş) bildirir. */
  onDirtyChange?: (dirty: boolean) => void;
  headerExtra?: ReactNode;
  error?: string | null;
}

export function BlogEditor({
  post, initialContent = null, draft, onSave, onBack, isSaving = false, onDirtyChange, headerExtra, error,
}: BlogEditorProps) {
  const [title, setTitle] = useState(post?.title ?? draft?.title ?? '');
  const [summary, setSummary] = useState(post?.summary ?? draft?.summary ?? '');
  const [tags, setTags] = useState(post?.tags ?? draft?.tags ?? '');
  const [slug, setSlug] = useState(post?.slug ?? '');
  const [coverImageUrl, setCoverImageUrl] = useState(post?.coverImageUrl ?? draft?.coverImageUrl ?? '');
  const [content, setContent] = useState<JSONContent | null>(initialContent);
  const [localError, setLocalError] = useState<string | null>(null);

  const isPublished = post?.isPublished ?? false;
  const isNew = !post;

  // Son kaydedilen hal ile karşılaştırarak "kaydedilmemiş değişiklik" hesaplanır.
  const snapshot = JSON.stringify([title, summary, tags, slug, coverImageUrl, content]);
  const [savedSnapshot, setSavedSnapshot] = useState(snapshot);
  const dirty = snapshot !== savedSnapshot;

  useEffect(() => { onDirtyChange?.(dirty); }, [dirty, onDirtyChange]);

  // Kaydedilmemiş değişiklikle sayfadan ayrılırken uyar.
  useEffect(() => {
    if (!dirty) return;
    const handler = (e: BeforeUnloadEvent) => { e.preventDefault(); };
    window.addEventListener('beforeunload', handler);
    return () => window.removeEventListener('beforeunload', handler);
  }, [dirty]);

  const buildInput = (): BlogPostInput => ({
    title: title.trim(),
    summary: summary.trim(),
    tags,
    slug: slug.trim(),
    coverImageUrl: coverImageUrl.trim(),
    content: JSON.stringify(content ?? EMPTY_DOC),
  });

  const submit = async (publish?: boolean) => {
    const input = buildInput();
    const err = validateBlogInput(input);
    setLocalError(err);
    if (err) return;
    const snapshotAtSubmit = snapshot;
    if (await onSave(input, publish)) setSavedSnapshot(snapshotAtSubmit);
  };

  // Ctrl/Cmd + S → kaydet
  const submitRef = useRef(submit);
  useEffect(() => { submitRef.current = submit; });
  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 's') {
        e.preventDefault();
        void submitRef.current();
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  const text = useMemo(() => jsonToText(content), [content]);
  const wordCount = text.split(/\s+/).filter(Boolean).length;
  const minutes = Math.max(1, Math.round(wordCount / 200));
  const slugPreview = slug.trim() ? slugify(slug) : slugify(title);
  const tagsArr = tagList(tags);
  const shownError = localError ?? error;

  const settings = (
    <>
      <Field label="Slug (URL)" icon={<Link2 className="w-3 h-3" />}>
        <input
          type="text"
          value={slug}
          onChange={e => setSlug(e.target.value)}
          placeholder={slugify(title) || 'otomatik-olusturulur'}
          maxLength={BLOG_LIMITS.slug}
          className="w-full bg-black/40 border border-white/10 rounded-xl px-3 py-2 text-sm outline-none focus:border-primary transition-colors font-mono"
        />
        <p className="text-[11px] text-muted-foreground mt-1.5 break-all">
          /blog/<span className="text-foreground">{slugPreview || '...'}</span>
        </p>
        {isPublished && post && slug.trim() && slugify(slug) !== post.slug && (
          <p className="text-[11px] text-amber-300 mt-1">Yayındaki yazının linki değişecek; eski link çalışmaz.</p>
        )}
      </Field>

      <Field label="Etiketler">
        <input
          type="text"
          value={tags}
          onChange={e => setTags(e.target.value)}
          maxLength={BLOG_LIMITS.tags}
          placeholder="dotnet, mimari, react"
          className="w-full bg-black/40 border border-white/10 rounded-xl px-3 py-2 text-sm outline-none focus:border-primary transition-colors"
        />
        {tagsArr.length > 0 && (
          <div className="flex flex-wrap gap-1.5 mt-2">
            {tagsArr.map(t => (
              <span key={t} className="text-xs text-muted-foreground bg-white/5 border border-white/10 rounded px-1.5 py-0.5">#{t}</span>
            ))}
          </div>
        )}
      </Field>

      <Field label="Kapak görseli (URL)" icon={<ImageIcon className="w-3 h-3" />}>
        <input
          type="url"
          value={coverImageUrl}
          onChange={e => setCoverImageUrl(e.target.value)}
          placeholder="https://..."
          className="w-full bg-black/40 border border-white/10 rounded-xl px-3 py-2 text-sm outline-none focus:border-primary transition-colors"
        />
      </Field>

      <Field label="Bilgiler" icon={<Info className="w-3 h-3" />}>
        <div className="space-y-1.5 text-xs text-muted-foreground">
          <p>{wordCount} kelime · ~{minutes} dk okuma</p>
          {post?.publishedAt && (
            <p>Yayın: {formatDistanceToNow(new Date(post.publishedAt), { addSuffix: true, locale: tr })}</p>
          )}
          {post && (
            <p className="flex items-center gap-1"><Eye className="w-3 h-3" /> {post.viewCount} okunma</p>
          )}
          {post?.createdAt && (
            <p>Oluşturulma: {formatDistanceToNow(new Date(post.createdAt), { addSuffix: true, locale: tr })}</p>
          )}
        </div>
      </Field>
    </>
  );

  return (
    <div className="min-h-full flex flex-col">
      <header className="sticky top-0 z-20 glass border-b border-white/5 px-4 sm:px-6 py-3 flex items-center justify-between gap-3">
        <div className="flex items-center gap-3 min-w-0">
          <Button variant="ghost" size="icon" onClick={onBack} className="rounded-xl shrink-0" aria-label="Geri">
            <ArrowLeft className="w-5 h-5" />
          </Button>
          <span
            className={cn(
              'text-xs font-semibold px-2 py-1 rounded-md border shrink-0',
              isPublished
                ? 'bg-accent/10 text-accent border-accent/30'
                : 'bg-white/5 text-muted-foreground border-white/10',
            )}
          >
            {isPublished ? 'Yayında' : 'Taslak'}
          </span>
          <span className="text-sm text-muted-foreground hidden sm:block truncate">
            {isSaving ? 'Kaydediliyor...' : dirty ? 'Kaydedilmemiş değişiklikler' : post?.updatedAt
              ? `${formatDistanceToNow(new Date(post.updatedAt), { addSuffix: true, locale: tr })} kaydedildi`
              : null}
          </span>
          {headerExtra}
        </div>

        <div className="flex items-center gap-2 shrink-0">
          {isPublished && post && (
            <Link
              href={`/blog/${post.slug}`}
              target="_blank"
              className="hidden sm:flex items-center gap-1.5 px-3 h-10 rounded-xl text-sm text-muted-foreground hover:text-foreground hover:bg-white/5 transition-colors"
            >
              <ExternalLink className="w-4 h-4" /> Görüntüle
            </Link>
          )}

          {isPublished ? (
            <Button
              variant="ghost"
              onClick={() => submit(false)}
              disabled={isSaving}
              className="h-10 px-4 rounded-xl gap-2 text-muted-foreground hover:text-foreground"
              title="Yazıyı yayından kaldırıp taslağa çevir"
            >
              <EyeOff className="w-4 h-4" />
              <span className="hidden sm:inline">Yayından kaldır</span>
            </Button>
          ) : (
            <Button
              variant="ghost"
              onClick={() => submit(true)}
              disabled={isSaving || !title.trim()}
              className="h-10 px-4 rounded-xl gap-2 text-accent hover:bg-accent/10"
              title="Kaydet ve herkese açık yayınla"
            >
              <Globe className="w-4 h-4" />
              <span className="hidden sm:inline">Yayınla</span>
            </Button>
          )}

          <Button
            onClick={() => submit()}
            disabled={isSaving || !title.trim()}
            className="h-10 px-5 rounded-xl bg-primary hover:bg-primary-dark gap-2 shadow-lg shadow-primary/20"
          >
            {isSaving ? <Loader2 className="w-4 h-4 animate-spin" /> : <Save className="w-4 h-4" />}
            <span>{isNew ? 'Taslak kaydet' : 'Kaydet'}</span>
          </Button>
        </div>
      </header>

      {shownError && (
        <div className="mx-4 sm:mx-6 mt-4 rounded-xl border border-red-500/30 bg-red-500/10 px-4 py-2 text-sm text-red-300">
          {shownError}
        </div>
      )}

      <main className="flex flex-1 overflow-hidden">
        <div className="flex-1 overflow-y-auto">
          <div className="max-w-3xl mx-auto px-6 sm:px-10 py-12 sm:py-20">
            {coverImageUrl.trim() && /^https?:\/\//i.test(coverImageUrl.trim()) && (
              // eslint-disable-next-line @next/next/no-img-element
              <img
                src={coverImageUrl.trim()}
                alt=""
                className="w-full h-56 object-cover rounded-2xl border border-white/10 mb-10"
              />
            )}

            <textarea
              value={title}
              onChange={e => setTitle(e.target.value.replace(/\n/g, ' '))}
              onKeyDown={e => { if (e.key === 'Enter') e.preventDefault(); }}
              placeholder="Yazı başlığı"
              maxLength={BLOG_LIMITS.title}
              autoFocus={isNew}
              rows={1}
              className="w-full field-sizing-content resize-none text-4xl sm:text-5xl font-black tracking-tight leading-tight bg-transparent outline-none border-none placeholder:text-muted-foreground/25 mb-4"
            />

            <textarea
              value={summary}
              onChange={e => setSummary(e.target.value)}
              placeholder="Kısa özet — listede ve paylaşım önizlemesinde görünür (isteğe bağlı)"
              maxLength={BLOG_LIMITS.summary}
              rows={1}
              className="w-full field-sizing-content resize-none text-lg text-muted-foreground bg-transparent outline-none border-none placeholder:text-muted-foreground/25 mb-8"
            />

            <details className="lg:hidden mb-8 rounded-2xl border border-white/10 bg-white/[0.02]">
              <summary className="cursor-pointer select-none px-4 py-3 text-sm font-medium text-muted-foreground">
                Yayın ayarları (slug, etiketler, kapak)
              </summary>
              <div className="px-4 pb-4 space-y-6">{settings}</div>
            </details>

            <RichTextEditor initialContent={initialContent} onChange={setContent} />
          </div>
        </div>

        <aside className="shrink-0 hidden lg:block lg:w-80 overflow-y-auto border-l border-white/5">
          <div className="p-5 space-y-6">
            {settings}
          </div>
        </aside>
      </main>
    </div>
  );
}

function Field({ label, icon, children }: { label: string; icon?: ReactNode; children: ReactNode }) {
  return (
    <div>
      <label className="text-xs font-semibold text-muted-foreground uppercase tracking-wider mb-2 flex items-center gap-1.5">
        {icon}{label}
      </label>
      {children}
    </div>
  );
}
