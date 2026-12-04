/**
 * Not yardımcıları — saf TypeScript (DOM/Next yok), mobil ile paylaşılacak.
 * Not içeriği sunucuda TipTap JSON belgesi (string) olarak saklanır; eski notlar düz metin olabilir.
 */

/** TipTap JSONContent'in burada gereken alt kümesi (TipTap'e bağımlılık olmasın diye). */
export interface DocNode {
  type?: string;
  text?: string;
  content?: DocNode[];
  [key: string]: unknown;
}

/** Saklanan içeriği TipTap belgesine çevirir; boşsa null, JSON değilse tek paragraf düz metin. */
export function parseNoteContent(raw: string | null | undefined): DocNode | null {
  if (!raw?.trim()) return null;
  try {
    const parsed = JSON.parse(raw);
    if (parsed?.type === 'doc') return parsed as DocNode;
  } catch {
    // JSON değil — eski düz metin / markdown.
  }
  return { type: 'doc', content: [{ type: 'paragraph', content: [{ type: 'text', text: raw }] }] };
}

/** Paylaşılan notun herkese açık adresi. */
export function shareUrl(origin: string, token: string): string {
  return `${origin.replace(/\/+$/, '')}/s/${encodeURIComponent(token)}`;
}
