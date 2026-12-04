import { describe, expect, it } from 'vitest';
import { filterTasksByProject, INBOX_LABEL, projectFilterOptions } from '@/lib/tasks';

const tasks = [
  { id: '1', projectId: null },
  { id: '2', projectId: 'p1' },
  { id: '3', projectId: 'p1' },
  { id: '4', projectId: 'p2' },
];

describe('filterTasksByProject', () => {
  it('returns everything for "all"', () => {
    expect(filterTasksByProject(tasks, 'all')).toHaveLength(4);
  });

  it('returns only project-less tasks for "inbox"', () => {
    expect(filterTasksByProject(tasks, 'inbox').map((t) => t.id)).toEqual(['1']);
  });

  it('filters by project id', () => {
    expect(filterTasksByProject(tasks, 'p1').map((t) => t.id)).toEqual(['2', '3']);
    expect(filterTasksByProject(tasks, 'missing')).toEqual([]);
  });
});

describe('projectFilterOptions', () => {
  it('lists all, inbox and projects with counts', () => {
    const options = projectFilterOptions(tasks, [
      { id: 'p1', name: 'Bir' },
      { id: 'p2', name: 'İki' },
      { id: 'p3', name: 'Boş' },
    ]);
    expect(options).toEqual([
      { value: 'all', label: 'Tümü', count: 4 },
      { value: 'inbox', label: INBOX_LABEL, count: 1 },
      { value: 'p1', label: 'Bir', count: 2 },
      { value: 'p2', label: 'İki', count: 1 },
      { value: 'p3', label: 'Boş', count: 0 },
    ]);
  });

  it('omits inbox when every task has a project', () => {
    const options = projectFilterOptions([{ projectId: 'p1' }], [{ id: 'p1', name: 'Bir' }]);
    expect(options.map((o) => o.value)).toEqual(['all', 'p1']);
  });
});
