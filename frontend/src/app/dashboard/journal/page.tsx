"use client";

import React, { useEffect, useState, useCallback } from 'react';
import { motion } from 'framer-motion';
import { useRouter } from 'next/navigation';
import {
  BookMarked,
  Plus,
  Loader2,
  X,
  ChevronLeft,
  ChevronRight,
  Calendar,
  Trash2,
  Pencil,
} from 'lucide-react';
import { Button } from '@/components/ui/button';
import { cn } from '@/lib/utils';
import api from '@/lib/api';
import {
  format,
  startOfMonth,
  endOfMonth,
  eachDayOfInterval,
  isToday,
  isSameDay,
  addMonths,
  subMonths,
  parseISO,
} from 'date-fns';
import { tr } from 'date-fns/locale';
import { toast } from 'sonner';
import { JSONContent } from '@tiptap/react';
import { jsonToText } from '@/lib/ai';

function getPreviewText(raw: string): string {
  if (!raw?.trim()) return '';
  try {
    const parsed = JSON.parse(raw);
    if (parsed?.type === 'doc') return jsonToText(parsed as JSONContent);
  } catch { /* plain text */ }
  return raw;
}
import { useConfirm } from '@/components/ui/confirm-dialog';

interface JournalEntry {
  id: string;
  title: string;
  content: string;
  mood: string;
  tags: string;
  createdAt: string;
}

const MOODS = [
  { key: 'harika', emoji: '🚀', label: 'Harika' },
  { key: 'iyi', emoji: '😊', label: 'İyi' },
  { key: 'normal', emoji: '😐', label: 'Normal' },
  { key: 'kötü', emoji: '😞', label: 'Kötü' },
  { key: 'stresli', emoji: '😤', label: 'Stresli' },
];

function getMoodEmoji(mood: string): string {
  return MOODS.find(m => m.key === mood)?.emoji ?? '📝';
}

function getMoodLabel(mood: string): string {
  return MOODS.find(m => m.key === mood)?.label ?? mood;
}


export default function JournalPage() {
  const router = useRouter();
  const [entries, setEntries] = useState<JournalEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [currentMonth, setCurrentMonth] = useState(new Date());
  const [selectedDate, setSelectedDate] = useState<Date | null>(null);
  const [activeTag, setActiveTag] = useState<string | null>(null);

  const confirm = useConfirm();

  const fetchEntries = useCallback(() =>
    api.get('/journals')
      .then((res) => setEntries(res.data))
      .catch(() => { toast.error('Günlük girişleri yüklenemedi.'); })
      .finally(() => setLoading(false)), []);

  useEffect(() => { fetchEntries(); }, [fetchEntries]);

  const handleDelete = async (id: string) => {
    const ok = await confirm({
      title: 'Girişi Sil',
      description: 'Bu günlük girişini silmek istediğinize emin misiniz? Bu işlem geri alınamaz.',
      confirmLabel: 'Evet, Sil',
    });
    if (!ok) return;
    try {
      await api.delete(`/journals/${id}`);
      setEntries(prev => prev.filter(e => e.id !== id));
      toast.success('Günlük girişi silindi.');
    } catch {
      toast.error('Silinemedi.');
    }
  };

  // Calendar
  const monthStart = startOfMonth(currentMonth);
  const monthEnd = endOfMonth(currentMonth);
  const daysInMonth = eachDayOfInterval({ start: monthStart, end: monthEnd });
  const startDow = monthStart.getDay(); // 0=Sun
  const calendarPad = (startDow + 6) % 7; // Monday-first grid

  const hasEntry = (date: Date) => entries.some(e => isSameDay(parseISO(e.createdAt), date));
  const entriesForDate = (date: Date) => entries.filter(e => isSameDay(parseISO(e.createdAt), date));

  // All tags across entries
  const allTags = Array.from(new Set(
    entries.flatMap(e => e.tags ? e.tags.split(',').map(t => t.trim()).filter(Boolean) : [])
  )).sort();

  // Timeline: filter by date + tag
  let timelineEntries = selectedDate ? entriesForDate(selectedDate) : entries;
  if (activeTag) timelineEntries = timelineEntries.filter(e =>
    e.tags?.split(',').map(t => t.trim()).includes(activeTag)
  );

  const groupedByDate = timelineEntries.reduce<Record<string, JournalEntry[]>>((acc, entry) => {
    const key = format(parseISO(entry.createdAt), 'yyyy-MM-dd');
    if (!acc[key]) acc[key] = [];
    acc[key].push(entry);
    return acc;
  }, {});

  const sortedDates = Object.keys(groupedByDate).sort((a, b) => b.localeCompare(a));

  if (loading) {
    return (
      <div className="min-h-[50vh] flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  return (
    <div className="space-y-8 pb-12">
      {/* Header */}
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-black tracking-tight">Günlük</h1>
          <p className="text-muted-foreground">
            {entries.length} giriş
            {selectedDate && <span className="ml-2 text-primary">· {format(selectedDate, 'd MMMM yyyy', { locale: tr })} seçili</span>}
          </p>
        </div>
        <div className="flex items-center gap-3">
          {(selectedDate || activeTag) && (
            <Button variant="ghost" onClick={() => { setSelectedDate(null); setActiveTag(null); }} className="h-10 px-4 rounded-xl gap-2 text-muted-foreground">
              <X className="w-4 h-4" /> Filtreyi kaldır
            </Button>
          )}
          <Button
            onClick={() => router.push('/dashboard/journal/new')}
            className="h-12 px-6 rounded-xl bg-primary hover:bg-primary-dark gap-2 shadow-lg shadow-primary/20"
          >
            <Plus className="w-5 h-5" /> Yeni Giriş
          </Button>
        </div>
      </div>

      {/* Tag filter */}
      {allTags.length > 0 && (
        <div className="flex gap-2 flex-wrap">
          {allTags.map(tag => (
            <button
              key={tag}
              onClick={() => setActiveTag(activeTag === tag ? null : tag)}
              className={cn(
                'px-3 py-1 text-xs font-medium rounded-lg border transition-all',
                activeTag === tag
                  ? 'bg-primary/20 border-primary text-primary'
                  : 'border-white/10 text-muted-foreground hover:border-white/30 hover:text-foreground'
              )}
            >
              #{tag}
            </button>
          ))}
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        {/* Calendar */}
        <div className="lg:col-span-1 order-2 lg:order-1">
          <div className="glass border border-white/5 rounded-2xl p-5 lg:sticky top-4">
            {/* Month navigation */}
            <div className="flex items-center justify-between mb-4">
              <button
                onClick={() => setCurrentMonth(m => subMonths(m, 1))}
                className="p-2 rounded-lg hover:bg-white/10 transition-colors text-muted-foreground hover:text-foreground"
              >
                <ChevronLeft className="w-4 h-4" />
              </button>
              <h3 className="font-bold text-sm">
                {format(currentMonth, 'MMMM yyyy', { locale: tr })}
              </h3>
              <button
                onClick={() => setCurrentMonth(m => addMonths(m, 1))}
                className="p-2 rounded-lg hover:bg-white/10 transition-colors text-muted-foreground hover:text-foreground"
              >
                <ChevronRight className="w-4 h-4" />
              </button>
            </div>

            {/* Day names */}
            <div className="grid grid-cols-7 mb-2">
              {['Pt', 'Sa', 'Ça', 'Pe', 'Cu', 'Ct', 'Pz'].map(d => (
                <div key={d} className="text-center text-xs text-muted-foreground font-medium py-1">{d}</div>
              ))}
            </div>

            {/* Days */}
            <div className="grid grid-cols-7 gap-y-1">
              {Array.from({ length: calendarPad }).map((_, i) => <div key={`pad-${i}`} />)}
              {daysInMonth.map(day => {
                const active = hasEntry(day);
                const selected = selectedDate && isSameDay(day, selectedDate);
                const today = isToday(day);
                return (
                  <button
                    key={day.toISOString()}
                    onClick={() => setSelectedDate(selected ? null : day)}
                    className={cn(
                      "w-8 h-8 mx-auto flex items-center justify-center rounded-lg text-sm transition-all relative",
                      selected && "bg-primary text-white",
                      !selected && today && "border border-primary text-primary",
                      !selected && !today && active && "bg-primary/10 text-primary",
                      !selected && !today && !active && "text-muted-foreground hover:bg-white/5 hover:text-foreground",
                    )}
                  >
                    {format(day, 'd')}
                    {active && !selected && (
                      <span className="absolute bottom-0.5 left-1/2 -translate-x-1/2 w-1 h-1 rounded-full bg-primary" />
                    )}
                  </button>
                );
              })}
            </div>

            {/* Mood summary */}
            {entries.length > 0 && (
              <div className="mt-5 pt-5 border-t border-white/5">
                <p className="text-xs text-muted-foreground font-semibold uppercase tracking-wider mb-3">Ruh Hali Özeti</p>
                <div className="space-y-2">
                  {MOODS.map(mood => {
                    const count = entries.filter(e => e.mood === mood.key).length;
                    if (!count) return null;
                    return (
                      <div key={mood.key} className="flex items-center gap-2 text-sm">
                        <span>{mood.emoji}</span>
                        <span className="text-muted-foreground flex-1">{mood.label}</span>
                        <span className="text-xs font-medium">{count}</span>
                      </div>
                    );
                  })}
                </div>
              </div>
            )}
          </div>
        </div>

        {/* Timeline */}
        <div className="lg:col-span-2 space-y-6 order-1 lg:order-2">
          {sortedDates.length === 0 ? (
            <div className="text-center py-16 glass rounded-3xl border border-white/5">
              <BookMarked className="w-12 h-12 text-muted-foreground mx-auto mb-4 opacity-50" />
              <p className="text-muted-foreground">
                {selectedDate ? 'Bu tarihte giriş bulunamadı.' : 'Henüz günlük girişi yok.'}
              </p>
            </div>
          ) : (
            sortedDates.map(dateKey => (
              <motion.div
                key={dateKey}
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                className="space-y-3"
              >
                <div className="flex items-center gap-3">
                  <div className="flex items-center gap-2 text-sm font-bold text-primary">
                    <Calendar className="w-4 h-4" />
                    {format(parseISO(dateKey), 'd MMMM yyyy, EEEE', { locale: tr })}
                  </div>
                  <div className="flex-1 h-px bg-white/5" />
                </div>

                {groupedByDate[dateKey].map(entry => (
                  <div key={entry.id} className="glass border border-white/5 rounded-2xl p-5 hover:border-white/10 transition-all group">
                    <div className="flex items-start justify-between gap-3 mb-3">
                      <div className="flex items-center gap-3">
                        <span className="text-2xl" title={getMoodLabel(entry.mood)}>
                          {getMoodEmoji(entry.mood)}
                        </span>
                        <div>
                          <h3 className="font-bold leading-tight">{entry.title}</h3>
                          <span className="text-xs text-muted-foreground">{getMoodLabel(entry.mood)}</span>
                        </div>
                      </div>
                      <div className="flex items-center gap-2 shrink-0">
                        <span className="text-xs text-muted-foreground">
                          {format(parseISO(entry.createdAt), 'HH:mm')}
                        </span>
                        <button
                          onClick={() => router.push(`/dashboard/journal/${entry.id}`)}
                          className="opacity-0 group-hover:opacity-100 focus:opacity-100 p-1.5 rounded-lg text-muted-foreground hover:text-primary hover:bg-primary/10 transition-all"
                          title="Düzenle"
                        >
                          <Pencil className="w-3.5 h-3.5" />
                        </button>
                        <button
                          onClick={() => handleDelete(entry.id)}
                          className="opacity-0 group-hover:opacity-100 p-1.5 rounded-lg text-destructive hover:bg-destructive/10 transition-all"
                          title="Sil"
                        >
                          <Trash2 className="w-3.5 h-3.5" />
                        </button>
                      </div>
                    </div>
                    <p className="text-sm text-muted-foreground leading-relaxed whitespace-pre-wrap break-words mb-3">{getPreviewText(entry.content)}</p>
                    {entry.tags && (
                      <div className="flex gap-1.5 flex-wrap">
                        {entry.tags.split(',').map(t => t.trim()).filter(Boolean).map(tag => (
                          <button
                            key={tag}
                            onClick={() => setActiveTag(activeTag === tag ? null : tag)}
                            className={cn(
                              'px-2 py-0.5 text-xs rounded-md border transition-all',
                              activeTag === tag
                                ? 'bg-primary/20 border-primary text-primary'
                                : 'border-white/10 text-muted-foreground hover:border-primary/40 hover:text-primary'
                            )}
                          >
                            #{tag}
                          </button>
                        ))}
                      </div>
                    )}
                  </div>
                ))}
              </motion.div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}
