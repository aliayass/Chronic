import { describe, expect, it } from 'vitest';
import { exportFileName, passwordProblems, validateName } from '@/lib/account';

describe('passwordProblems', () => {
  it('accepts a password matching the server rules', () => {
    expect(passwordProblems('Passw0rd123')).toEqual([]);
    expect(passwordProblems('Şifre1234')).toEqual([]);
  });

  it('lists every missing rule', () => {
    expect(passwordProblems('abc')).toEqual([
      'En az 8 karakter olmalı.',
      'En az bir büyük harf içermeli.',
      'En az bir rakam içermeli.',
    ]);
    expect(passwordProblems('ABCDEFGH1')).toEqual(['En az bir küçük harf içermeli.']);
  });
});

describe('validateName', () => {
  it('trims and checks length', () => {
    expect(validateName('  A ', 'Ad')).toBe('Ad en az 2 karakter olmalı.');
    expect(validateName('Ada', 'Ad')).toBeNull();
    expect(validateName('x'.repeat(101), 'Soyad')).toBe('Soyad en fazla 100 karakter olabilir.');
  });
});

describe('exportFileName', () => {
  it('uses the local date', () => {
    expect(exportFileName(new Date(2026, 0, 5, 23, 59))).toBe('chronic-export-2026-01-05.json');
  });
});
