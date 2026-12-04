"use client";

import { useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Sparkles, Loader2, RefreshCw, BookMarked, FileText, CheckCircle2 } from 'lucide-react';
import { format, subDays } from 'date-fns';
import { tr } from 'date-fns/locale';
import { toast } from 'sonner';
import api, { getApiErrorMessage } from '@/lib/api';
import { cn } from '@/lib/utils';

interface DailyRecapItem {
  type: 'Journal' | 'Note' | 'Task' | string;
  title: string;
  snippet: string;
}

interface DailyRecap {
  date: string;
  summary: string;
  noteCount: number;
  taskCount: number;
  journalCount: number;
  items: DailyRecapItem[];
}

const DAY_OPTIONS = [
  { label: 'Bugün', offset: 0 },
  { label: 'Dün', offset: 1 },
];

const ITEM_ICON: Record<string, React.ReactNode> = {
  Journal: <BookMarked className="w-3.5 h-3.5 text-[#a78bfa]" />,
  Note: <FileText className="w-3.5 h-3.5 text-[#7c5cff]" />,
  Task: <CheckCircle2 className="w-3.5 h-3.5 text-[#00d4a8]" />,
};

/** AI destekli günlük özet kartı. OpenAI maliyeti nedeniyle yalnızca kullanıcı isteyince çağrılır. */
export function DailyRecapCard() {
  const [offset, setOffset] = useState(0);
  const [recap, setRecap] = useState<DailyRecap | null>(null);
  const [loading, setLoading] = useState(false);

  const fetchRecap = async (dayOffset: number) => {
    setOffset(dayOffset);
    setLoading(true);
    try {
      const date = format(subDays(new Date(), dayOffset), 'yyyy-MM-dd');
      const res = await api.get('/ai/daily-recap', { params: { date } });
      setRecap(res.data);
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Günün özeti alınamadı.'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="glass border border-white/5 rounded-2xl p-5">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
        <div className="flex items-center gap-3">
          <div className="w-9 h-9 rounded-xl bg-[#7c5cff]/15 flex items-center justify-center">
            <Sparkles className="w-4 h-4 text-[#a78bfa]" />
          </div>
          <div>
            <h3 className="font-bold text-sm text-[#f5f3ff]">Günün Özeti</h3>
            <p className="text-xs text-[#52525b]">
              {recap
                ? format(new Date(recap.date), 'd MMMM yyyy, EEEE', { locale: tr })
                : 'Notların, görevlerin ve günlüğünden AI özeti'}
            </p>
          </div>
        </div>
        <div className="flex items-center gap-2">
          {DAY_OPTIONS.map(opt => (
            <button
              key={opt.offset}
              onClick={() => fetchRecap(opt.offset)}
              disabled={loading}
              className={cn(
                'h-9 px-3 rounded-xl text-xs font-semibold border transition-all flex items-center gap-1.5 disabled:opacity-60',
                recap && offset === opt.offset
                  ? 'bg-[#7c5cff] border-[#7c5cff] text-white'
                  : 'border-white/10 text-[#a1a1aa] hover:border-white/30 hover:text-[#f5f3ff]'
              )}
            >
              {loading && offset === opt.offset
                ? <Loader2 className="w-3.5 h-3.5 animate-spin" />
                : recap && offset === opt.offset ? <RefreshCw className="w-3.5 h-3.5" /> : null}
              {opt.label}
            </button>
          ))}
        </div>
      </div>

      <AnimatePresence>
        {recap && !loading && (
          <motion.div
            initial={{ opacity: 0, height: 0 }}
            animate={{ opacity: 1, height: 'auto' }}
            exit={{ opacity: 0, height: 0 }}
            className="overflow-hidden"
          >
            <div className="flex gap-2 flex-wrap mt-4">
              <span className="text-[11px] px-2 py-1 rounded-lg bg-white/5 text-[#a1a1aa]">{recap.journalCount} günlük</span>
              <span className="text-[11px] px-2 py-1 rounded-lg bg-white/5 text-[#a1a1aa]">{recap.noteCount} not</span>
              <span className="text-[11px] px-2 py-1 rounded-lg bg-white/5 text-[#a1a1aa]">{recap.taskCount} tamamlanan görev</span>
            </div>
            <p className="mt-3 text-sm leading-relaxed text-[#d4d4d8] whitespace-pre-line">{recap.summary}</p>
            {recap.items.length > 0 && (
              <ul className="mt-4 pt-4 border-t border-white/5 space-y-2">
                {recap.items.map((item, i) => (
                  <li key={`${item.type}-${i}`} className="flex items-start gap-2 text-xs">
                    <span className="mt-0.5 shrink-0">{ITEM_ICON[item.type] ?? <FileText className="w-3.5 h-3.5" />}</span>
                    <span className="font-medium text-[#f5f3ff] shrink-0">{item.title}</span>
                    <span className="text-[#52525b] truncate">{item.snippet}</span>
                  </li>
                ))}
              </ul>
            )}
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
