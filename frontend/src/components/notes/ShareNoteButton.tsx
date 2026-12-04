"use client";

import React, { useEffect, useRef, useState } from 'react';
import { Check, Copy, Link2, Loader2, Share2 } from 'lucide-react';
import { toast } from 'sonner';
import api, { getApiErrorMessage } from '@/lib/api';
import { shareUrl } from '@/lib/notes';
import { cn } from '@/lib/utils';

interface ShareNoteButtonProps {
  noteId: string;
  shareToken: string | null;
  onChange: (shareToken: string | null) => void;
}

/** Not başlığındaki paylaş düğmesi: herkese açık salt okunur bağlantı oluşturur, kopyalar, kapatır. */
export function ShareNoteButton({ noteId, shareToken, onChange }: ShareNoteButtonProps) {
  const [open, setOpen] = useState(false);
  const [busy, setBusy] = useState(false);
  const [copied, setCopied] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!open) return;
    const onPointer = (e: PointerEvent) => {
      if (!containerRef.current?.contains(e.target as Node)) setOpen(false);
    };
    const onKey = (e: KeyboardEvent) => { if (e.key === 'Escape') setOpen(false); };
    document.addEventListener('pointerdown', onPointer);
    document.addEventListener('keydown', onKey);
    return () => {
      document.removeEventListener('pointerdown', onPointer);
      document.removeEventListener('keydown', onKey);
    };
  }, [open]);

  const url = shareToken ? shareUrl(window.location.origin, shareToken) : '';

  const setShared = async (shared: boolean) => {
    setBusy(true);
    try {
      const res = shared
        ? await api.post<{ shareToken: string | null }>(`/notes/${noteId}/share`)
        : await api.delete<{ shareToken: string | null }>(`/notes/${noteId}/share`);
      onChange(res.data.shareToken);
      toast.success(shared ? 'Paylaşım bağlantısı oluşturuldu.' : 'Paylaşım kapatıldı; eski bağlantı artık açılmaz.');
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Paylaşım güncellenemedi.'));
    } finally {
      setBusy(false);
    }
  };

  const copy = async () => {
    try {
      await navigator.clipboard.writeText(url);
      setCopied(true);
      setTimeout(() => setCopied(false), 1500);
    } catch {
      toast.error('Kopyalanamadı; bağlantıyı elle seçip kopyala.');
    }
  };

  return (
    <div ref={containerRef} className="relative">
      <button
        type="button"
        onClick={() => setOpen((o) => !o)}
        className={cn(
          'p-2 rounded-xl transition-colors',
          shareToken ? 'text-accent bg-accent/10' : 'text-muted-foreground hover:text-primary hover:bg-primary/10',
        )}
        title={shareToken ? 'Paylaşılıyor' : 'Paylaş'}
        aria-label="Paylaş"
        aria-expanded={open}
      >
        <Share2 className="w-4 h-4" />
      </button>

      {open && (
        <div className="absolute right-0 top-12 z-50 w-80 p-4 space-y-3 rounded-2xl border border-white/8 bg-[#100e1a]/95 backdrop-blur-xl shadow-2xl">
          <div className="flex items-center gap-2 text-sm font-semibold text-[#f5f3ff]">
            <Link2 className="w-4 h-4 text-[#a78bfa]" /> Herkese açık bağlantı
          </div>
          {shareToken ? (
            <>
              <p className="text-xs text-[#a1a1aa]">Bağlantıya sahip herkes notu salt okunur görebilir; giriş gerekmez.</p>
              <div className="flex gap-2">
                <input
                  readOnly
                  value={url}
                  onFocus={(e) => e.target.select()}
                  aria-label="Paylaşım bağlantısı"
                  className="flex-1 min-w-0 h-9 px-3 rounded-lg bg-white/4 border border-white/8 text-xs text-[#f5f3ff]"
                />
                <button type="button" onClick={copy} className="h-9 px-3 rounded-lg bg-[#7c5cff] hover:bg-[#6d4df0] text-white" aria-label="Kopyala">
                  {copied ? <Check className="w-4 h-4" /> : <Copy className="w-4 h-4" />}
                </button>
              </div>
              <button
                type="button"
                disabled={busy}
                onClick={() => setShared(false)}
                className="w-full h-9 rounded-lg text-sm text-red-400 hover:bg-red-500/10 border border-red-500/20 disabled:opacity-50"
              >
                {busy ? <Loader2 className="w-4 h-4 animate-spin mx-auto" /> : 'Paylaşımı kapat'}
              </button>
            </>
          ) : (
            <>
              <p className="text-xs text-[#a1a1aa]">
                Bu not için salt okunur bir bağlantı oluşturulur. İstediğin an kapatabilirsin; kapatınca bağlantı çalışmaz.
              </p>
              <button
                type="button"
                disabled={busy}
                onClick={() => setShared(true)}
                className="w-full h-9 rounded-lg text-sm font-semibold bg-[#7c5cff] hover:bg-[#6d4df0] text-white disabled:opacity-50"
              >
                {busy ? <Loader2 className="w-4 h-4 animate-spin mx-auto" /> : 'Bağlantı oluştur'}
              </button>
            </>
          )}
        </div>
      )}
    </div>
  );
}
