"use client";

import React, { useEffect, useMemo, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { BookA, Plus, Loader2, X, Search, Tag, Trash2, Users } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { cn } from '@/lib/utils';
import api from '@/lib/api';
import { toast } from 'sonner';
import { useSearch } from '@/context/SearchContext';
import { useConfirm } from '@/components/ui/confirm-dialog';

interface DictionaryTerm {
  id: string;
  term: string;
  definition: string;
  category: string;
  createdAt: string;
  /** Sahipsiz ortak terim: herkes görür, kimse değiştiremez/silemez. */
  isShared: boolean;
}

const ALL = 'Tümü';
const UNCATEGORIZED = 'Genel';

const categoryOf = (t: DictionaryTerm) => t.category?.trim() || UNCATEGORIZED;

export default function DictionaryPage() {
  const [terms, setTerms] = useState<DictionaryTerm[]>([]);
  const [loading, setLoading] = useState(true);
  const [localQuery, setLocalQuery] = useState('');
  const [activeCategory, setActiveCategory] = useState<string>(ALL);
  const { searchQuery } = useSearch();
  const confirm = useConfirm();

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [newTerm, setNewTerm] = useState('');
  const [newDefinition, setNewDefinition] = useState('');
  const [newCategory, setNewCategory] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    let cancelled = false;
    api.get<DictionaryTerm[]>('/dictionary')
      .then(res => { if (!cancelled) setTerms(res.data); })
      .catch(() => { if (!cancelled) toast.error('Sözlük yüklenemedi.'); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, []);

  const categories = useMemo(() => {
    const counts = new Map<string, number>();
    terms.forEach(t => counts.set(categoryOf(t), (counts.get(categoryOf(t)) ?? 0) + 1));
    return Array.from(counts.entries()).sort((a, b) => a[0].localeCompare(b[0], 'tr'));
  }, [terms]);

  const query = (localQuery || searchQuery).trim().toLocaleLowerCase('tr');

  const filtered = useMemo(() => terms.filter(t => {
    if (activeCategory !== ALL && categoryOf(t) !== activeCategory) return false;
    if (!query) return true;
    return t.term.toLocaleLowerCase('tr').includes(query)
      || t.definition.toLocaleLowerCase('tr').includes(query);
  }), [terms, activeCategory, query]);

  // Baş harfe göre grupla (A, B, Ç ...)
  const grouped = useMemo(() => {
    const map = new Map<string, DictionaryTerm[]>();
    [...filtered]
      .sort((a, b) => a.term.localeCompare(b.term, 'tr'))
      .forEach(t => {
        const letter = t.term.trim().charAt(0).toLocaleUpperCase('tr') || '#';
        if (!map.has(letter)) map.set(letter, []);
        map.get(letter)!.push(t);
      });
    return Array.from(map.entries());
  }, [filtered]);

  const closeModal = () => {
    setIsModalOpen(false);
    setNewTerm(''); setNewDefinition(''); setNewCategory('');
  };

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    const term = newTerm.trim();
    const definition = newDefinition.trim();
    const category = newCategory.trim();
    if (!term || !definition) return;
    if (term.length > 100) { toast.error('Terim en fazla 100 karakter olabilir.'); return; }
    if (terms.some(t => t.term.toLocaleLowerCase('tr') === term.toLocaleLowerCase('tr'))) {
      toast.error('Bu terim sözlükte zaten var.');
      return;
    }
    setIsSubmitting(true);
    try {
      const res = await api.post('/dictionary', { term, definition, category });
      setTerms(prev => [...prev, res.data]);
      toast.success('Terim sözlüğe eklendi!');
      closeModal();
    } catch {
      toast.error('Terim eklenemedi.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleDelete = async (t: DictionaryTerm) => {
    const ok = await confirm({
      title: 'Terimi Sil',
      description: `"${t.term}" terimi sözlükten silinsin mi?`,
      confirmLabel: 'Evet, Sil',
    });
    if (!ok) return;
    try {
      await api.delete(`/dictionary/${t.id}`);
      setTerms(prev => prev.filter(x => x.id !== t.id));
      toast.success('Terim silindi.');
    } catch {
      toast.error('Terim silinemedi.');
    }
  };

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
          <h1 className="text-3xl font-black tracking-tight">Sözlük</h1>
          <p className="text-muted-foreground">
            {terms.length} terim · Teknik kavramları kendi cümlelerinle kaydet.
          </p>
        </div>
        <Button
          onClick={() => setIsModalOpen(true)}
          className="h-12 px-6 rounded-xl bg-primary hover:bg-primary-dark gap-2 shadow-lg shadow-primary/20"
        >
          <Plus className="w-5 h-5" /> Yeni Terim
        </Button>
      </div>

      {/* Search + categories */}
      <div className="space-y-3">
        <div className="relative max-w-md">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
          <input
            type="text"
            value={localQuery}
            onChange={e => setLocalQuery(e.target.value)}
            placeholder="Terim veya tanımda ara..."
            className="w-full h-11 pl-10 pr-4 bg-black/30 border border-white/10 rounded-xl outline-none focus:border-primary transition-colors text-sm"
          />
        </div>
        {categories.length > 0 && (
          <div className="flex gap-1.5 flex-wrap">
            {[[ALL, terms.length] as [string, number], ...categories].map(([cat, count]) => (
              <button
                key={cat}
                onClick={() => setActiveCategory(cat)}
                className={cn(
                  "px-3 py-1 text-xs font-medium rounded-lg border transition-all",
                  activeCategory === cat
                    ? "bg-primary border-primary text-white"
                    : "border-white/10 text-muted-foreground hover:border-white/30 hover:text-foreground"
                )}
              >
                {cat} <span className="opacity-70">({count})</span>
              </button>
            ))}
          </div>
        )}
      </div>

      {/* Terms */}
      {grouped.length === 0 ? (
        <div className="text-center py-16 glass rounded-3xl border border-white/5">
          <BookA className="w-12 h-12 text-muted-foreground mx-auto mb-4 opacity-50" />
          <p className="text-muted-foreground">
            {terms.length === 0 ? 'Sözlükte henüz terim yok.' : 'Aramanla eşleşen terim bulunamadı.'}
          </p>
        </div>
      ) : (
        <div className="space-y-8">
          {grouped.map(([letter, items]) => (
            <motion.div
              key={letter}
              initial={{ opacity: 0, y: 12 }}
              animate={{ opacity: 1, y: 0 }}
              className="space-y-3"
            >
              <div className="flex items-center gap-3">
                <span className="text-lg font-black text-primary w-6">{letter}</span>
                <div className="flex-1 h-px bg-white/5" />
              </div>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                {items.map(t => (
                  <div key={t.id} className="group glass border border-white/5 rounded-2xl p-5 hover:border-white/10 transition-all">
                    <div className="flex items-start justify-between gap-3 mb-2">
                      <h3 className="font-bold leading-tight break-words">{t.term}</h3>
                      <div className="flex items-center gap-1.5 shrink-0">
                        {t.isShared && (
                          <span
                            title="Ortak terim: herkes görür, düzenlenemez."
                            className="flex items-center gap-1 text-[11px] text-accent bg-accent/10 px-2 py-0.5 rounded-md"
                          >
                            <Users className="w-3 h-3" /> Ortak
                          </span>
                        )}
                        <span className="flex items-center gap-1 text-[11px] text-muted-foreground bg-white/5 px-2 py-0.5 rounded-md">
                          <Tag className="w-3 h-3" /> {categoryOf(t)}
                        </span>
                        {!t.isShared && (
                          <button
                            onClick={() => handleDelete(t)}
                            aria-label={`${t.term} terimini sil`}
                            className="p-1 rounded-md text-muted-foreground opacity-0 group-hover:opacity-100 focus:opacity-100 hover:text-red-400 hover:bg-red-500/10 transition-all"
                          >
                            <Trash2 className="w-3.5 h-3.5" />
                          </button>
                        )}
                      </div>
                    </div>
                    <p className="text-sm text-muted-foreground leading-relaxed whitespace-pre-line">{t.definition}</p>
                  </div>
                ))}
              </div>
            </motion.div>
          ))}
        </div>
      )}

      {/* Create Term Modal */}
      <AnimatePresence>
        {isModalOpen && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm"
            onClick={e => { if (e.target === e.currentTarget) closeModal(); }}
          >
            <motion.div
              initial={{ scale: 0.95, opacity: 0 }}
              animate={{ scale: 1, opacity: 1 }}
              exit={{ scale: 0.95, opacity: 0 }}
              className="glass border border-white/10 rounded-3xl p-6 w-full max-w-md mx-4 sm:mx-0 relative shadow-2xl max-h-[90vh] overflow-y-auto"
            >
              <button
                onClick={closeModal}
                className="absolute top-4 right-4 p-2 rounded-full hover:bg-white/10 transition-colors"
              >
                <X className="w-5 h-5" />
              </button>

              <h2 className="text-2xl font-bold mb-6">Yeni Terim</h2>

              <form onSubmit={handleCreate} className="space-y-4">
                <div className="space-y-2">
                  <label className="text-sm font-medium text-muted-foreground">
                    Terim <span className="text-primary">*</span>
                  </label>
                  <input
                    type="text"
                    required
                    autoFocus
                    maxLength={100}
                    value={newTerm}
                    onChange={e => setNewTerm(e.target.value)}
                    className="w-full bg-black/40 border border-white/10 rounded-xl px-4 py-3 outline-none focus:border-primary transition-colors text-sm"
                    placeholder="Örn: Idempotency"
                  />
                </div>
                <div className="space-y-2">
                  <label className="text-sm font-medium text-muted-foreground">Kategori</label>
                  <input
                    type="text"
                    maxLength={50}
                    list="dictionary-categories"
                    value={newCategory}
                    onChange={e => setNewCategory(e.target.value)}
                    className="w-full bg-black/40 border border-white/10 rounded-xl px-4 py-3 outline-none focus:border-primary transition-colors text-sm"
                    placeholder="Örn: Backend, Veritabanı, DevOps"
                  />
                  <datalist id="dictionary-categories">
                    {categories.map(([cat]) => <option key={cat} value={cat} />)}
                  </datalist>
                </div>
                <div className="space-y-2">
                  <label className="text-sm font-medium text-muted-foreground">
                    Tanım <span className="text-primary">*</span>
                  </label>
                  <textarea
                    required
                    rows={5}
                    maxLength={2000}
                    value={newDefinition}
                    onChange={e => setNewDefinition(e.target.value)}
                    className="w-full bg-black/40 border border-white/10 rounded-xl px-4 py-3 outline-none focus:border-primary transition-colors text-sm resize-none leading-relaxed"
                    placeholder="Aynı isteğin birden fazla kez gönderilmesinin sonucu değiştirmemesi..."
                  />
                </div>

                <Button
                  type="submit"
                  disabled={isSubmitting || !newTerm.trim() || !newDefinition.trim()}
                  className="w-full h-12 rounded-xl bg-primary hover:bg-primary-dark mt-4"
                >
                  {isSubmitting ? <Loader2 className="w-5 h-5 animate-spin" /> : 'Ekle'}
                </Button>
              </form>
            </motion.div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
