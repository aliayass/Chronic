/**
 * Görev yardımcıları — saf TypeScript (DOM/Next yok), mobil ile paylaşılacak.
 * Projesiz görevler (`projectId === null`) "Gelen kutusu"ndadır.
 */

export const INBOX_LABEL = 'Gelen kutusu';

/** `'all'` tüm görevler, `'inbox'` projesizler, diğer değerler proje id'si. */
export type TaskProjectFilter = 'all' | 'inbox' | string;

export interface ProjectScoped {
  projectId: string | null;
}

export function filterTasksByProject<T extends ProjectScoped>(tasks: T[], filter: TaskProjectFilter): T[] {
  if (filter === 'all') return tasks;
  if (filter === 'inbox') return tasks.filter((t) => t.projectId === null);
  return tasks.filter((t) => t.projectId === filter);
}

/** Filtre seçenekleri: Tümü, Gelen kutusu (varsa), sonra projeler — her biri görev sayısıyla. */
export function projectFilterOptions(
  tasks: ProjectScoped[],
  projects: { id: string; name: string }[],
): { value: TaskProjectFilter; label: string; count: number }[] {
  const inboxCount = tasks.filter((t) => t.projectId === null).length;
  return [
    { value: 'all', label: 'Tümü', count: tasks.length },
    ...(inboxCount > 0 ? [{ value: 'inbox', label: INBOX_LABEL, count: inboxCount }] : []),
    ...projects.map((p) => ({
      value: p.id,
      label: p.name,
      count: tasks.filter((t) => t.projectId === p.id).length,
    })),
  ];
}
