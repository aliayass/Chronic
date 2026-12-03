import { AxiosError, AxiosHeaders, CanceledError } from 'axios';
import { afterEach, describe, expect, it, vi } from 'vitest';
import api from '@/lib/api';
import { chatWithNoteContext, jsonToText, parseProposal, stripOuterFence } from '@/lib/ai';

describe('parseProposal', () => {
  it('parses a replace proposal and trims the content', () => {
    const result = parseProposal('[ÖNERI:DEĞİŞTİR]\n# Yeni başlık\n\nYeni içerik\n');
    expect(result).toEqual({
      proposal: { action: 'replace', content: '# Yeni başlık\n\nYeni içerik' },
      text: '',
    });
  });

  it('parses an insert proposal', () => {
    const result = parseProposal('[ÖNERI:EKLE]\n- madde 1\n- madde 2');
    expect(result).toEqual({
      proposal: { action: 'insert', content: '- madde 1\n- madde 2' },
      text: '',
    });
  });

  it('accepts the tag and content on the same line', () => {
    expect(parseProposal('[ÖNERI:EKLE] tek satır').proposal).toEqual({
      action: 'insert',
      content: 'tek satır',
    });
  });

  it('ignores surrounding whitespace before the tag', () => {
    expect(parseProposal('  \n[ÖNERI:DEĞİŞTİR]\nmetin  \n').proposal).toEqual({
      action: 'replace',
      content: 'metin',
    });
  });

  it('unwraps a proposal wrapped in an outer code fence', () => {
    const raw = '```markdown\n[ÖNERI:DEĞİŞTİR]\nİçerik\n```';
    expect(parseProposal(raw)).toEqual({
      proposal: { action: 'replace', content: 'İçerik' },
      text: '',
    });
  });

  it('returns an empty-content proposal when only the tag is present', () => {
    expect(parseProposal('[ÖNERI:EKLE]').proposal).toEqual({ action: 'insert', content: '' });
  });

  it('treats a plain reply as text', () => {
    expect(parseProposal('  Merhaba, nasıl yardımcı olabilirim?  ')).toEqual({
      proposal: null,
      text: 'Merhaba, nasıl yardımcı olabilirim?',
    });
  });

  it('only detects the tag at the very start of the reply', () => {
    const raw = 'İşte önerim:\n[ÖNERI:DEĞİŞTİR]\nyeni metin';
    expect(parseProposal(raw)).toEqual({ proposal: null, text: raw });
  });

  it('does not match malformed or partial tags', () => {
    for (const raw of ['[ÖNERI:DEĞİŞTİR', 'ÖNERI:EKLE] metin', '[ÖNERI:SİL]\nmetin', '[öneri:ekle]\nmetin']) {
      expect(parseProposal(raw).proposal).toBeNull();
      expect(parseProposal(raw).text).toBe(raw);
    }
  });

  it('does not treat JSON-looking replies as proposals', () => {
    const raw = '{"action":"replace","content":"x"';
    expect(parseProposal(raw)).toEqual({ proposal: null, text: raw });
  });

  it('handles an empty reply', () => {
    expect(parseProposal('')).toEqual({ proposal: null, text: '' });
  });
});

describe('stripOuterFence', () => {
  it('strips a fence with a language tag', () => {
    expect(stripOuterFence('```md\nsatır 1\nsatır 2\n```')).toBe('satır 1\nsatır 2');
  });

  it('strips a fence without a language tag', () => {
    expect(stripOuterFence('\n```\nmetin\n```\n')).toBe('metin');
  });

  it('leaves text without an outer fence untouched (apart from trimming)', () => {
    expect(stripOuterFence('  önce\n```js\nkod\n```')).toBe('önce\n```js\nkod\n```');
  });

  it('does not strip a bare ``````', () => {
    expect(stripOuterFence('``````')).toBe('``````');
  });

  it('keeps the content of a single-line fence such as ```metin```', () => {
    expect(stripOuterFence('```metin```')).toBe('metin');
  });

  it('does not strip when the reply starts and ends with two separate code blocks', () => {
    const raw = '```js\na()\n```\naçıklama\n```py\nb()\n```';
    expect(stripOuterFence(raw)).toBe(raw);
  });

  it('handles CRLF line endings', () => {
    expect(stripOuterFence('```\r\nmetin\r\n```')).toBe('metin');
  });
});

describe('jsonToText', () => {
  it('returns an empty string for null/undefined', () => {
    expect(jsonToText(null)).toBe('');
    expect(jsonToText(undefined)).toBe('');
  });

  it('joins block nodes with newlines and collapses extra blank lines', () => {
    const doc = {
      type: 'doc',
      content: [
        { type: 'heading', attrs: { level: 1 }, content: [{ type: 'text', text: 'Başlık' }] },
        { type: 'paragraph' },
        { type: 'paragraph' },
        { type: 'paragraph' },
        {
          type: 'paragraph',
          content: [
            { type: 'text', text: 'Merhaba ' },
            { type: 'text', text: 'dünya', marks: [{ type: 'bold' }] },
          ],
        },
        {
          type: 'bulletList',
          content: [
            { type: 'listItem', content: [{ type: 'paragraph', content: [{ type: 'text', text: 'a' }] }] },
          ],
        },
      ],
    };
    expect(jsonToText(doc)).toBe('Başlık\n\nMerhaba dünya\na');
  });
});

describe('chatWithNoteContext', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  const options = {
    context: { title: 'Not', text: 'içerik' },
    history: [{ role: 'user' as const, content: 'selam' }],
    message: 'özetle',
  };

  it('posts the note context and returns the result', async () => {
    const post = vi.spyOn(api, 'post').mockResolvedValue({ data: { result: 'yanıt' } });
    await expect(chatWithNoteContext(options)).resolves.toBe('yanıt');
    expect(post).toHaveBeenCalledWith(
      '/ai/chat',
      { title: 'Not', noteText: 'içerik', history: options.history, message: 'özetle' },
      { signal: undefined },
    );
  });

  it('returns an empty string when the result is missing', async () => {
    vi.spyOn(api, 'post').mockResolvedValue({ data: {} });
    await expect(chatWithNoteContext(options)).resolves.toBe('');
  });

  it('maps a cancellation to an AbortError', async () => {
    vi.spyOn(api, 'post').mockRejectedValue(new CanceledError());
    await expect(chatWithNoteContext(options)).rejects.toMatchObject({ name: 'AbortError' });
  });

  it('surfaces the server message from an Axios error', async () => {
    const err = new AxiosError('fail', 'ERR_BAD_RESPONSE', undefined, undefined, {
      status: 500,
      statusText: 'Server Error',
      data: { message: 'Kota aşıldı' },
      headers: {},
      config: { headers: new AxiosHeaders() },
    });
    vi.spyOn(api, 'post').mockRejectedValue(err);
    await expect(chatWithNoteContext(options)).rejects.toThrow('Kota aşıldı');
  });

  it('falls back to the status code, or a network error label', async () => {
    const withStatus = new AxiosError('fail', 'ERR_BAD_RESPONSE', undefined, undefined, {
      status: 503,
      statusText: 'Unavailable',
      data: {},
      headers: {},
      config: { headers: new AxiosHeaders() },
    });
    vi.spyOn(api, 'post').mockRejectedValueOnce(withStatus);
    await expect(chatWithNoteContext(options)).rejects.toThrow('AI isteği başarısız (503)');

    vi.spyOn(api, 'post').mockRejectedValueOnce(new AxiosError('Network Error', 'ERR_NETWORK'));
    await expect(chatWithNoteContext(options)).rejects.toThrow('AI isteği başarısız (ağ hatası)');
  });

  it('rethrows non-Axios errors unchanged', async () => {
    const boom = new TypeError('boom');
    vi.spyOn(api, 'post').mockRejectedValue(boom);
    await expect(chatWithNoteContext(options)).rejects.toBe(boom);
  });
});
