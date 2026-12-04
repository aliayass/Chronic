"use client";

import React, { useEffect, useMemo, useRef, useState } from 'react';
import { useRouter } from 'next/navigation';
import { BookA, BookMarked, BookOpen, CheckSquare, Cpu, Loader2, Search, X } from 'lucide-react';
import api from '@/lib/api';
import { useSearch } from '@/context/SearchContext';
import {
  type SearchResult,
  type SearchResultType,
  SEARCH_MAX_LENGTH,
  canSearch,
  groupSearchResults,
  opensListPage,
  searchResultHref,
} from '@/lib/search';

const TYPE_ICONS: Record<SearchResultType, React.ElementType> = {
  note: BookOpen,
  task: CheckSquare,
  journal: BookMarked,
  project: Cpu,
  term: BookA,
};

const DEBOUNCE_MS = 250;

/**
 * Üst çubuktaki arama: yazılan metin bulunulan sayfayı filtreler (SearchContext) ve aynı anda
 * tüm içerikte arar (`GET /api/search`). Ctrl/Cmd+K odaklar, ok tuşları + Enter sonucu açar, Esc kapatır.
 */
export function GlobalSearch() {
  const router = useRouter();
  const { searchQuery, setSearchQuery } = useSearch();
  const inputRef = useRef<HTMLInputElement>(null);
  const containerRef = useRef<HTMLDivElement>(null);

  const [open, setOpen] = useState(false);
  const [results, setResults] = useState<SearchResult[]>([]);
  const [searchedFor, setSearchedFor] = useState('');
  const [failed, setFailed] = useState(false);
  const [active, setActive] = useState(0);

  const query = searchQuery.trim();
  const searchable = canSearch(query);
  const loading = searchable && searchedFor !== query && !failed;
  const { groups, ordered } = useMemo(() => groupSearchResults(results), [results]);

  // Ctrl/Cmd+K: arama kutusuna odaklan.
  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        inputRef.current?.focus();
        inputRef.current?.select();
        setOpen(true);
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  // Dışarı tıklayınca kapat.
  useEffect(() => {
    const onPointer = (e: PointerEvent) => {
      if (!containerRef.current?.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener('pointerdown', onPointer);
    return () => document.removeEventListener('pointerdown', onPointer);
  }, []);

  // Debounce'lu arama; eski yanıt yenisini ezmesin diye iptal edilir.
  useEffect(() => {
    if (!searchable) return;
    const controller = new AbortController();
    const timer = setTimeout(() => {
      api.get<SearchResult[]>('/search', { params: { q: query }, signal: controller.signal })
        .then((res) => {
          setResults(res.data);
          setFailed(false);
          setActive(0);
          setSearchedFor(query);
        })
        .catch(() => {
          if (!controller.signal.aborted) setFailed(true);
        });
    }, DEBOUNCE_MS);
    return () => {
      clearTimeout(timer);
      controller.abort();
    };
  }, [query, searchable]);

  const select = (result: SearchResult) => {
    setOpen(false);
    inputRef.current?.blur();
    // Liste sayfasına gidiliyorsa sayfa filtresi sonucun başlığıyla dolar; detay sayfasında filtre temizlenir.
    setSearchQuery(opensListPage(result.type) ? result.title : '');
    router.push(searchResultHref(result));
  };

  const onKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Escape') {
      setOpen(false);
      inputRef.current?.blur();
      return;
    }
    if (!open || ordered.length === 0) return;
    if (e.key === 'ArrowDown') {
      e.preventDefault();
      setActive((i) => (i + 1) % ordered.length);
    } else if (e.key === 'ArrowUp') {
      e.preventDefault();
      setActive((i) => (i - 1 + ordered.length) % ordered.length);
    } else if (e.key === 'Enter') {
      e.preventDefault();
      select(ordered[Math.min(active, ordered.length - 1)]);
    }
  };

  const showPanel = open && searchable;
  const upToDate = searchedFor === query;

  return (
    <div ref={containerRef} className="relative w-full sm:w-96 group">
      <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-[#52525b] group-focus-within:text-[#7c5cff] transition-colors" />
      <input
        ref={inputRef}
        type="text"
        role="combobox"
        aria-expanded={showPanel}
        aria-controls="global-search-results"
        aria-label="Her yerde ara"
        value={searchQuery}
        maxLength={SEARCH_MAX_LENGTH}
        onChange={(e) => { setSearchQuery(e.target.value); setOpen(true); setFailed(false); }}
        onFocus={() => setOpen(true)}
        onKeyDown={onKeyDown}
        placeholder="Her yerde ara... (Ctrl+K)"
        className="w-full h-10 pl-10 pr-9 bg-white/4 border border-white/8 rounded-xl focus:outline-none focus:border-[#7c5cff]/50 focus:bg-white/6 transition-all text-sm text-[#f5f3ff] placeholder:text-[#52525b]"
      />
      {searchQuery && (
        <button
          type="button"
          aria-label="Aramayı temizle"
          onClick={() => { setSearchQuery(''); inputRef.current?.focus(); }}
          className="absolute right-3 top-1/2 -translate-y-1/2 text-[#52525b] hover:text-[#a1a1aa] transition-colors"
        >
          <X className="w-3.5 h-3.5" />
        </button>
      )}

      {showPanel && (
        <div
          id="global-search-results"
          role="listbox"
          className="absolute left-0 right-0 sm:right-auto sm:w-[28rem] top-12 z-50 bg-[#100e1a]/95 backdrop-blur-xl rounded-2xl border border-white/8 shadow-2xl overflow-hidden"
        >
          {loading && !upToDate && (
            <div className="flex items-center gap-2 px-4 py-3 text-sm text-[#a1a1aa]">
              <Loader2 className="w-4 h-4 animate-spin" /> Aranıyor…
            </div>
          )}
          {failed && <p className="px-4 py-3 text-sm text-red-400">Arama yapılamadı.</p>}
          {upToDate && !failed && ordered.length === 0 && (
            <p className="px-4 py-3 text-sm text-[#a1a1aa]">&quot;{query}&quot; için sonuç yok.</p>
          )}
          {upToDate && !failed && groups.length > 0 && (
            <div className="max-h-[60vh] overflow-y-auto custom-scrollbar py-2">
              {groups.map((group) => (
                <div key={group.type} className="py-1">
                  <p className="px-4 py-1 text-[10px] font-bold uppercase tracking-wider text-[#52525b]">{group.label}</p>
                  {group.items.map((item) => {
                    const index = ordered.indexOf(item);
                    const Icon = TYPE_ICONS[item.type];
                    return (
                      <button
                        key={`${item.type}-${item.id}`}
                        type="button"
                        role="option"
                        aria-selected={index === active}
                        onMouseEnter={() => setActive(index)}
                        onClick={() => select(item)}
                        className={`w-full flex items-start gap-3 px-4 py-2 text-left transition-colors ${index === active ? 'bg-[#7c5cff]/15' : ''}`}
                      >
                        <Icon className="w-4 h-4 mt-0.5 shrink-0 text-[#a78bfa]" />
                        <span className="min-w-0">
                          <span className="block text-sm font-medium text-[#f5f3ff] truncate">{item.title || 'Başlıksız'}</span>
                          {item.snippet && <span className="block text-xs text-[#a1a1aa] line-clamp-2">{item.snippet}</span>}
                        </span>
                      </button>
                    );
                  })}
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  );
}
