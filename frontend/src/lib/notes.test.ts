import { describe, expect, it } from 'vitest';
import { parseNoteContent, shareUrl } from '@/lib/notes';

describe('parseNoteContent', () => {
  it('returns TipTap documents as-is', () => {
    const doc = { type: 'doc', content: [{ type: 'paragraph' }] };
    expect(parseNoteContent(JSON.stringify(doc))).toEqual(doc);
  });

  it('wraps legacy plain text and ignores non-doc JSON', () => {
    expect(parseNoteContent('merhaba')).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: 'merhaba' }] }],
    });
    expect(parseNoteContent('{"a":1}')?.content?.[0]?.content?.[0]?.text).toBe('{"a":1}');
  });

  it('returns null for empty content', () => {
    expect(parseNoteContent('   ')).toBeNull();
    expect(parseNoteContent(null)).toBeNull();
  });
});

describe('shareUrl', () => {
  it('joins origin and token', () => {
    expect(shareUrl('https://chronic.app/', 'abc_-1')).toBe('https://chronic.app/s/abc_-1');
  });
});
