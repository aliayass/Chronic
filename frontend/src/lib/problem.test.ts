import { describe, expect, it } from 'vitest';
import { problemMessage } from '@/lib/problem';

describe('problemMessage', () => {
  it('returns the ProblemDetails detail', () => {
    expect(problemMessage({ status: 401, title: 'Yetkisiz', detail: 'E-posta veya şifre hatalı.' }))
      .toBe('E-posta veya şifre hatalı.');
  });

  it('prefers the first validation error over detail', () => {
    expect(problemMessage({
      title: 'Doğrulama hatası',
      detail: 'genel',
      errors: { Email: ['Geçersiz e-posta.'], Password: ['Kısa.'] },
    })).toBe('Geçersiz e-posta.');
  });

  it('skips empty validation entries', () => {
    expect(problemMessage({ errors: { A: [], B: [''], C: ['ok'] } })).toBe('ok');
  });

  it('does not use the generic title as a message', () => {
    expect(problemMessage({ status: 404, title: 'Bulunamadı' })).toBeUndefined();
  });

  it('still reads legacy { message } and { error } bodies', () => {
    expect(problemMessage({ message: 'm' })).toBe('m');
    expect(problemMessage({ error: 'e' })).toBe('e');
  });

  it('returns undefined for non-object or empty bodies', () => {
    for (const data of [undefined, null, '', 'text', 42, {}, { detail: '   ' }]) {
      expect(problemMessage(data)).toBeUndefined();
    }
  });
});
