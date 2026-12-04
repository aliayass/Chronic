import { describe, expect, it } from 'vitest';
import { canSearch, groupSearchResults, opensListPage, searchResultHref, type SearchResult } from '@/lib/search';

const r = (type: SearchResult['type'], id: string): SearchResult => ({ type, id, title: id, snippet: '', updatedAt: '' });

describe('canSearch', () => {
  it('needs 2–100 non-blank characters', () => {
    expect(canSearch(' a ')).toBe(false);
    expect(canSearch('ab')).toBe(true);
    expect(canSearch('x'.repeat(101))).toBe(false);
  });
});

describe('searchResultHref', () => {
  it('links notes and journals to their page, the rest to list pages', () => {
    expect(searchResultHref({ type: 'note', id: 'n1' })).toBe('/dashboard/notes/n1');
    expect(searchResultHref({ type: 'journal', id: 'j1' })).toBe('/dashboard/journal/j1');
    expect(searchResultHref({ type: 'task', id: 't1' })).toBe('/dashboard/tasks');
    expect(searchResultHref({ type: 'term', id: 'd1' })).toBe('/dashboard/dictionary');
    expect(opensListPage('note')).toBe(false);
    expect(opensListPage('project')).toBe(true);
  });
});

describe('groupSearchResults', () => {
  it('groups in fixed type order and skips empty groups', () => {
    const { groups, ordered } = groupSearchResults([r('term', 'd1'), r('note', 'n1'), r('task', 't1'), r('note', 'n2')]);
    expect(groups.map((g) => g.label)).toEqual(['Notlar', 'Görevler', 'Sözlük']);
    expect(ordered.map((x) => x.id)).toEqual(['n1', 'n2', 't1', 'd1']);
  });
});
