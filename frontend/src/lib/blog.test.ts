import { describe, expect, it } from 'vitest';
import {
  BLOG_LIMITS,
  apiErrorMessage,
  contentToText,
  parseBlogContent,
  readingMinutes,
  slugify,
  tagList,
  validateBlogInput,
  type BlogPostInput,
} from '@/lib/blog';

describe('slugify', () => {
  it('lowercases and joins words with dashes', () => {
    expect(slugify('Hello World')).toBe('hello-world');
  });

  it('transliterates Turkish characters', () => {
    expect(slugify('Çalışma Günlüğü')).toBe('calisma-gunlugu');
    expect(slugify('İSTANBUL Şehri Ödev ığüşöç')).toBe('istanbul-sehri-odev-igusoc');
  });

  it('strips other diacritics', () => {
    expect(slugify('Café Crème à la mode')).toBe('cafe-creme-a-la-mode');
  });

  it('collapses punctuation and repeated separators, trimming edge dashes', () => {
    expect(slugify('  --Next.js 16 & React 19!!--  ')).toBe('next-js-16-react-19');
  });

  it('returns an empty string when nothing usable remains', () => {
    expect(slugify('')).toBe('');
    expect(slugify('!!! ???')).toBe('');
    expect(slugify('日本語')).toBe('');
  });

  it(`limits the slug to ${BLOG_LIMITS.slug} characters without a trailing dash`, () => {
    const long = `${'a'.repeat(BLOG_LIMITS.slug - 1)} bbbb`;
    const slug = slugify(long);
    expect(slug).toBe('a'.repeat(BLOG_LIMITS.slug - 1));
    expect(slug.length).toBeLessThanOrEqual(BLOG_LIMITS.slug);

    expect(slugify('x'.repeat(200))).toHaveLength(BLOG_LIMITS.slug);
  });
});

describe('validateBlogInput', () => {
  const valid: BlogPostInput = {
    title: 'Başlık',
    content: '',
    summary: '',
    tags: '',
    slug: '',
    coverImageUrl: '',
  };

  it('accepts a minimal valid input', () => {
    expect(validateBlogInput(valid)).toBeNull();
  });

  it('rejects an empty or whitespace-only title', () => {
    expect(validateBlogInput({ ...valid, title: '   ' })).toBe('Başlık boş olamaz.');
  });

  it('enforces length limits', () => {
    expect(validateBlogInput({ ...valid, title: 'a'.repeat(BLOG_LIMITS.title) })).toBeNull();
    expect(validateBlogInput({ ...valid, title: 'a'.repeat(BLOG_LIMITS.title + 1) })).toMatch(/Başlık en fazla/);
    expect(validateBlogInput({ ...valid, summary: 'a'.repeat(BLOG_LIMITS.summary + 1) })).toMatch(/Özet en fazla/);
    expect(validateBlogInput({ ...valid, tags: 'a'.repeat(BLOG_LIMITS.tags + 1) })).toMatch(/Etiketler en fazla/);
  });

  it('measures the title after trimming', () => {
    expect(validateBlogInput({ ...valid, title: `  ${'a'.repeat(BLOG_LIMITS.title)}  ` })).toBeNull();
  });

  it('rejects a slug that produces nothing after slugify', () => {
    expect(validateBlogInput({ ...valid, slug: '!!!' })).toBe('Slug yalnızca harf, rakam ve tire içermeli.');
    expect(validateBlogInput({ ...valid, slug: 'Güzel Slug' })).toBeNull();
  });

  it('validates the cover image URL', () => {
    expect(validateBlogInput({ ...valid, coverImageUrl: 'https://example.com/a.png' })).toBeNull();
    expect(validateBlogInput({ ...valid, coverImageUrl: '  http://example.com/a.png  ' })).toBeNull();
    for (const url of ['ftp://example.com/a.png', 'javascript:alert(1)', 'https://exa mple.com', 'example.com']) {
      expect(validateBlogInput({ ...valid, coverImageUrl: url })).toBe('Kapak görseli geçerli bir http(s) adresi olmalı.');
    }
  });
});

describe('parseBlogContent', () => {
  it('returns null for empty or whitespace input', () => {
    expect(parseBlogContent(null)).toBeNull();
    expect(parseBlogContent(undefined)).toBeNull();
    expect(parseBlogContent('  \n ')).toBeNull();
  });

  it('passes a TipTap doc through unchanged', () => {
    const doc = { type: 'doc', content: [{ type: 'paragraph', content: [{ type: 'text', text: 'x' }] }] };
    expect(parseBlogContent(JSON.stringify(doc))).toEqual(doc);
  });

  it('treats non-doc JSON as plain text', () => {
    expect(parseBlogContent('{"type":"paragraph"}')).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: '{"type":"paragraph"}' }] }],
    });
    expect(parseBlogContent('42')).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: '42' }] }],
    });
  });

  it('splits legacy plain text into trimmed paragraphs on blank lines', () => {
    expect(parseBlogContent('  Birinci\nsatır\n\n\nİkinci  ')).toEqual({
      type: 'doc',
      content: [
        { type: 'paragraph', content: [{ type: 'text', text: 'Birinci\nsatır' }] },
        { type: 'paragraph', content: [{ type: 'text', text: 'İkinci' }] },
      ],
    });
  });

  it('never emits empty text nodes for blank segments', () => {
    const doc = parseBlogContent('\n\nmetin');
    expect(doc?.content?.[0]).toEqual({ type: 'paragraph', content: undefined });
    expect(doc?.content?.[1]).toEqual({ type: 'paragraph', content: [{ type: 'text', text: 'metin' }] });
  });
});

describe('contentToText / readingMinutes', () => {
  it('extracts plain text from stored content', () => {
    const doc = {
      type: 'doc',
      content: [
        { type: 'paragraph', content: [{ type: 'text', text: 'Bir' }] },
        { type: 'paragraph', content: [{ type: 'text', text: 'İki' }] },
      ],
    };
    expect(contentToText(JSON.stringify(doc))).toBe('Bir\nİki');
    expect(contentToText('düz\n\nmetin')).toBe('düz\nmetin');
    expect(contentToText(null)).toBe('');
  });

  it('is at least one minute', () => {
    expect(readingMinutes(null)).toBe(1);
    expect(readingMinutes('tek kelime')).toBe(1);
  });

  it('assumes ~200 words per minute, rounded', () => {
    const words = (n: number) => Array.from({ length: n }, (_, i) => `k${i}`).join(' ');
    expect(readingMinutes(words(400))).toBe(2);
    expect(readingMinutes(words(1000))).toBe(5);
    expect(readingMinutes(words(299))).toBe(1);
    expect(readingMinutes(words(300))).toBe(2);
  });
});

describe('tagList', () => {
  it('splits, trims and drops empty tags', () => {
    expect(tagList(' react, next.js ,, ,typescript ')).toEqual(['react', 'next.js', 'typescript']);
  });

  it('handles empty input', () => {
    expect(tagList('')).toEqual([]);
    expect(tagList(null)).toEqual([]);
    expect(tagList(undefined)).toEqual([]);
  });
});

describe('apiErrorMessage', () => {
  it('reads ProblemDetails detail, ignores the generic title, then falls back', () => {
    expect(apiErrorMessage({ response: { data: { title: 'Bulunamadı', detail: 'Yazı yok.' } } }, 'f')).toBe('Yazı yok.');
    expect(apiErrorMessage({ response: { data: { title: 'Bulunamadı' } } }, 'f')).toBe('f');
    expect(apiErrorMessage({ response: { data: { message: 'm' } } }, 'f')).toBe('m');
    expect(apiErrorMessage({ response: { data: {} } }, 'f')).toBe('f');
  });

  it('falls back for non-response errors', () => {
    expect(apiErrorMessage(new Error('x'), 'f')).toBe('f');
    expect(apiErrorMessage(null, 'f')).toBe('f');
    expect(apiErrorMessage(undefined, 'f')).toBe('f');
  });
});
