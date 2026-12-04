import type { JSONContent } from '@tiptap/react';
import { jsonToText } from '@/lib/ai';
import { problemMessage } from '@/lib/problem';

export interface BlogPostListItem {
  id: string;
  title: string;
  slug: string;
  summary: string;
  tags: string;
  coverImageUrl: string | null;
  isPublished: boolean;
  publishedAt: string | null;
  viewCount: number;
  authorName: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface BlogPost extends BlogPostListItem {
  content: string;
  userId: string;
}

export interface BlogPostInput {
  title: string;
  content: string;
  summary: string;
  tags: string;
  slug: string;
  coverImageUrl: string;
}

export const BLOG_LIMITS = {
  title: 200,
  summary: 500,
  tags: 300,
  slug: 80,
} as const;

/** Backend'deki SlugHelper ile aynı kural — önizleme için. Sunucu son sözü söyler. */
export function slugify(text: string): string {
  const map: Record<string, string> = {
    ç: 'c', Ç: 'c', ğ: 'g', Ğ: 'g', ı: 'i', I: 'i', İ: 'i',
    ö: 'o', Ö: 'o', ş: 's', Ş: 's', ü: 'u', Ü: 'u',
  };
  return text
    .trim()
    .split('')
    .map(ch => map[ch] ?? ch)
    .join('')
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/-{2,}/g, '-')
    .replace(/^-+|-+$/g, '')
    .slice(0, BLOG_LIMITS.slug)
    .replace(/-+$/, '');
}

/** Gönderim öncesi istemci doğrulaması. Hata mesajı ya da null döner. */
export function validateBlogInput(input: BlogPostInput): string | null {
  const title = input.title.trim();
  if (!title) return 'Başlık boş olamaz.';
  if (title.length > BLOG_LIMITS.title) return `Başlık en fazla ${BLOG_LIMITS.title} karakter olabilir.`;
  if (input.summary.length > BLOG_LIMITS.summary) return `Özet en fazla ${BLOG_LIMITS.summary} karakter olabilir.`;
  if (input.tags.length > BLOG_LIMITS.tags) return `Etiketler en fazla ${BLOG_LIMITS.tags} karakter olabilir.`;
  if (input.slug.trim() && !slugify(input.slug)) return 'Slug yalnızca harf, rakam ve tire içermeli.';
  if (input.coverImageUrl.trim() && !/^https?:\/\/\S+$/i.test(input.coverImageUrl.trim())) {
    return 'Kapak görseli geçerli bir http(s) adresi olmalı.';
  }
  return null;
}

/** Backend'den gelen string içeriği TipTap JSON'a çevirir (düz metin desteği ile). */
export function parseBlogContent(raw: string | null | undefined): JSONContent | null {
  if (!raw?.trim()) return null;
  try {
    const parsed = JSON.parse(raw);
    if (parsed?.type === 'doc') return parsed as JSONContent;
  } catch { /* JSON değil — düz metin */ }
  return {
    type: 'doc',
    content: raw.split(/\n{2,}/).map(p => ({
      type: 'paragraph',
      content: p.trim() ? [{ type: 'text', text: p.trim() }] : undefined,
    })),
  };
}

export function contentToText(raw: string | null | undefined): string {
  return jsonToText(parseBlogContent(raw));
}

/** Dakika cinsinden tahmini okuma süresi (~200 kelime/dk). */
export function readingMinutes(raw: string | null | undefined): number {
  const words = contentToText(raw).split(/\s+/).filter(Boolean).length;
  return Math.max(1, Math.round(words / 200));
}

export function tagList(tags: string | null | undefined): string[] {
  return (tags ?? '').split(',').map(t => t.trim()).filter(Boolean);
}

/** Axios hatasından sunucu mesajını çıkarır (API hataları ProblemDetails; bkz. `lib/problem.ts`). */
export function apiErrorMessage(err: unknown, fallback: string): string {
  const data = (err as { response?: { data?: unknown } } | null | undefined)?.response?.data;
  return problemMessage(data) ?? fallback;
}
