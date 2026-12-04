/**
 * Global arama yardımcıları — saf TypeScript (DOM/Next yok), mobil ile paylaşılacak.
 * API: `GET /api/search?q=...` → `SearchResult[]` (tür başına en fazla 5, en yeni önce).
 */

export type SearchResultType = 'note' | 'task' | 'journal' | 'project' | 'term';

export interface SearchResult {
  type: SearchResultType;
  id: string;
  title: string;
  snippet: string;
  updatedAt: string;
  projectId?: string | null;
}

export const SEARCH_MIN_LENGTH = 2;
export const SEARCH_MAX_LENGTH = 100;

/** Gruplar bu sırayla gösterilir. */
export const SEARCH_TYPE_LABELS: Record<SearchResultType, string> = {
  note: 'Notlar',
  task: 'Görevler',
  journal: 'Günlük',
  project: 'Projeler',
  term: 'Sözlük',
};

const TYPE_ORDER = Object.keys(SEARCH_TYPE_LABELS) as SearchResultType[];

/** Sorgu API'ye gönderilecek kadar uzun mu (boşluklar hariç)? */
export function canSearch(query: string): boolean {
  const length = query.trim().length;
  return length >= SEARCH_MIN_LENGTH && length <= SEARCH_MAX_LENGTH;
}

/** Sonucun açılacağı sayfa. Notun ve günlüğün kendi sayfası var; diğerleri liste sayfasına gider. */
export function searchResultHref(result: Pick<SearchResult, 'type' | 'id'>): string {
  switch (result.type) {
    case 'note': return `/dashboard/notes/${result.id}`;
    case 'journal': return `/dashboard/journal/${result.id}`;
    case 'task': return '/dashboard/tasks';
    case 'project': return '/dashboard/projects';
    case 'term': return '/dashboard/dictionary';
  }
}

/** Liste sayfasına giden sonuçta sayfa filtresi başlıkla doldurulur (sözlük/notlar filtreyi kullanır). */
export function opensListPage(type: SearchResultType): boolean {
  return type !== 'note' && type !== 'journal';
}

/** Sonuçları sabit tür sırasıyla gruplar; boş gruplar atlanır. Klavye gezinmesi için düz sıra da döner. */
export function groupSearchResults(results: SearchResult[]): {
  groups: { type: SearchResultType; label: string; items: SearchResult[] }[];
  ordered: SearchResult[];
} {
  const groups = TYPE_ORDER
    .map((type) => ({ type, label: SEARCH_TYPE_LABELS[type], items: results.filter((r) => r.type === type) }))
    .filter((g) => g.items.length > 0);
  return { groups, ordered: groups.flatMap((g) => g.items) };
}
