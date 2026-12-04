/**
 * API hata sözleşmesi: tüm hata yanıtları RFC 7807 ProblemDetails (`application/problem+json`).
 * Saf TypeScript (DOM/Next yok) — mobil uygulamayla paylaşılacak `packages/shared` adayı.
 */
export interface ProblemDetails {
  type?: string;
  /** Genel hata sınıfı (ör. "Bulunamadı") — kullanıcıya `detail` gösterilir. */
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  /** Doğrulama hatalarında alan → mesajlar. */
  errors?: Record<string, string[]>;
  traceId?: string;
}

/**
 * Hata yanıtı gövdesinden kullanıcıya gösterilecek mesajı çıkarır.
 * Öncelik: ilk doğrulama hatası → `detail` → eski biçimler (`message`, `error`). Bulamazsa `undefined`.
 */
export function problemMessage(data: unknown): string | undefined {
  if (!data || typeof data !== 'object') return undefined;
  const d = data as Record<string, unknown>;

  if (d.errors && typeof d.errors === 'object') {
    for (const messages of Object.values(d.errors as Record<string, unknown>)) {
      if (Array.isArray(messages) && typeof messages[0] === 'string' && messages[0].trim()) {
        return messages[0];
      }
    }
  }

  for (const key of ['detail', 'message', 'error']) {
    const value = d[key];
    if (typeof value === 'string' && value.trim()) return value;
  }
  return undefined;
}
