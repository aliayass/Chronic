import { describe, expect, it, vi } from 'vitest';
import { parseJournalContent } from './JournalEditor';

// Bileşen dosyası TipTap editörünü ve Next router'ını içe aktarıyor; saf fonksiyonu test
// ederken bu ağır bağımlılıklara ihtiyaç yok. (vi.mock çağrıları import'ların üstüne hoist edilir.)
vi.mock('@/components/editor/RichTextEditor', () => ({ RichTextEditor: () => null }));
vi.mock('next/navigation', () => ({ useRouter: () => ({ push: vi.fn(), back: vi.fn() }) }));

const EMPTY_DOC = { type: 'doc', content: [{ type: 'paragraph' }] };

describe('parseJournalContent', () => {
  it('passes a TipTap doc through unchanged', () => {
    const doc = {
      type: 'doc',
      content: [
        { type: 'heading', attrs: { level: 2 }, content: [{ type: 'text', text: 'Bugün' }] },
        { type: 'paragraph', content: [{ type: 'text', text: 'Güzel bir gündü.' }] },
      ],
    };
    expect(parseJournalContent(JSON.stringify(doc))).toEqual(doc);
  });

  it('splits legacy plain text into paragraphs on blank lines', () => {
    expect(parseJournalContent('Birinci paragraf\ndevamı\n\nİkinci\n\n\n\nÜçüncü')).toEqual({
      type: 'doc',
      content: [
        { type: 'paragraph', content: [{ type: 'text', text: 'Birinci paragraf\ndevamı' }] },
        { type: 'paragraph', content: [{ type: 'text', text: 'İkinci' }] },
        { type: 'paragraph', content: [{ type: 'text', text: 'Üçüncü' }] },
      ],
    });
  });

  it('returns a single paragraph for single-block plain text', () => {
    expect(parseJournalContent('sadece bir satır')).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: 'sadece bir satır' }] }],
    });
  });

  it('returns an empty doc for empty or whitespace-only input', () => {
    expect(parseJournalContent('')).toEqual(EMPTY_DOC);
    expect(parseJournalContent('   \n\n\t ')).toEqual(EMPTY_DOC);
  });

  it('returns an empty doc for null/undefined coming from the API', () => {
    expect(parseJournalContent(null as unknown as string)).toEqual(EMPTY_DOC);
    expect(parseJournalContent(undefined as unknown as string)).toEqual(EMPTY_DOC);
  });

  it('treats JSON that is not a TipTap doc as plain text', () => {
    for (const raw of ['{"type":"paragraph","content":[]}', '{"foo":1}', '[1,2,3]', '42', 'null', '"metin"']) {
      expect(parseJournalContent(raw)).toEqual({
        type: 'doc',
        content: [{ type: 'paragraph', content: [{ type: 'text', text: raw }] }],
      });
    }
  });

  it('treats malformed JSON as plain text', () => {
    const raw = '{"type":"doc", "content": [';
    expect(parseJournalContent(raw)).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: raw }] }],
    });
  });

  it('does not emit empty text nodes when the text starts or ends with blank lines', () => {
    expect(parseJournalContent('\n\nmetin\n\n\n')).toEqual({
      type: 'doc',
      content: [{ type: 'paragraph', content: [{ type: 'text', text: 'metin' }] }],
    });
  });

  it('splits paragraphs separated by whitespace-only or CRLF blank lines', () => {
    expect(parseJournalContent('bir\r\n  \r\niki\n\t\nüç')).toEqual({
      type: 'doc',
      content: ['bir', 'iki', 'üç'].map(text => ({ type: 'paragraph', content: [{ type: 'text', text }] })),
    });
  });
});
