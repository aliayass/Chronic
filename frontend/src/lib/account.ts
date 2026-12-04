/**
 * Hesap yardımcıları — saf TypeScript (DOM/Next yok), mobil ile paylaşılacak.
 * Şifre kuralları backend'deki Identity ayarlarıyla aynıdır: en az 8 karakter, küçük harf,
 * büyük harf ve rakam (sembol zorunlu değil).
 */

export const PASSWORD_MIN_LENGTH = 8;

export interface AccountProfile {
  firstName: string;
  lastName: string;
  email: string;
}

/** Şifredeki eksikleri kullanıcıya gösterilecek cümleler olarak döner; boş dizi = geçerli. */
export function passwordProblems(password: string): string[] {
  const problems: string[] = [];
  if (password.length < PASSWORD_MIN_LENGTH) problems.push(`En az ${PASSWORD_MIN_LENGTH} karakter olmalı.`);
  if (!/[a-zğüşıöç]/.test(password)) problems.push('En az bir küçük harf içermeli.');
  if (!/[A-ZĞÜŞİÖÇ]/.test(password)) problems.push('En az bir büyük harf içermeli.');
  if (!/\d/.test(password)) problems.push('En az bir rakam içermeli.');
  return problems;
}

/** Ad/soyad doğrulaması (kayıt ve profil formu); hata mesajı ya da null. */
export function validateName(value: string, label: 'Ad' | 'Soyad'): string | null {
  const trimmed = value.trim();
  if (trimmed.length < 2) return `${label} en az 2 karakter olmalı.`;
  if (trimmed.length > 100) return `${label} en fazla 100 karakter olabilir.`;
  return null;
}

/** Dışa aktarma dosya adı: `chronic-export-YYYY-MM-DD.json` (yerel tarih). */
export function exportFileName(date: Date): string {
  const pad = (n: number) => String(n).padStart(2, '0');
  return `chronic-export-${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}.json`;
}
