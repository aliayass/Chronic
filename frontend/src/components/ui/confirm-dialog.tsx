"use client";

import React, { createContext, useCallback, useContext, useRef, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { AlertTriangle } from 'lucide-react';

interface ConfirmOptions {
  title?: string;
  description: string;
  confirmLabel?: string;
  cancelLabel?: string;
  variant?: 'danger' | 'warning';
}

type ConfirmFn = (options: ConfirmOptions) => Promise<boolean>;

const ConfirmContext = createContext<ConfirmFn>(() => Promise.resolve(false));

export function useConfirm(): ConfirmFn {
  return useContext(ConfirmContext);
}

export function ConfirmProvider({ children }: { children: React.ReactNode }) {
  const [open, setOpen] = useState(false);
  const [options, setOptions] = useState<ConfirmOptions>({ description: '' });
  const resolveRef = useRef<(value: boolean) => void>(null!);

  const confirm: ConfirmFn = useCallback((opts) => {
    setOptions(opts);
    setOpen(true);
    return new Promise<boolean>((resolve) => {
      resolveRef.current = resolve;
    });
  }, []);

  const handleConfirm = () => {
    setOpen(false);
    resolveRef.current(true);
  };

  const handleCancel = () => {
    setOpen(false);
    resolveRef.current(false);
  };

  const isDanger = options.variant !== 'warning';

  return (
    <ConfirmContext.Provider value={confirm}>
      {children}
      <AnimatePresence>
        {open && (
          <>
            {/* Backdrop */}
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              transition={{ duration: 0.15 }}
              className="fixed inset-0 z-50 bg-black/50 backdrop-blur-sm"
              onClick={handleCancel}
            />

            {/* Dialog */}
            <motion.div
              initial={{ opacity: 0, y: 24, scale: 0.97 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              exit={{ opacity: 0, y: 16, scale: 0.97 }}
              transition={{ type: 'spring', stiffness: 400, damping: 30 }}
              className="fixed bottom-8 left-1/2 -translate-x-1/2 z-50 w-full max-w-sm px-4"
            >
              <div className="glass border border-white/10 rounded-2xl p-6 shadow-2xl shadow-black/40">
                <div className="flex items-start gap-4 mb-5">
                  <div className={`p-2 rounded-xl shrink-0 ${isDanger ? 'bg-destructive/15' : 'bg-yellow-500/15'}`}>
                    <AlertTriangle className={`w-5 h-5 ${isDanger ? 'text-destructive' : 'text-yellow-400'}`} />
                  </div>
                  <div>
                    {options.title && (
                      <p className="font-bold text-sm mb-1">{options.title}</p>
                    )}
                    <p className="text-sm text-muted-foreground leading-relaxed">{options.description}</p>
                  </div>
                </div>

                <div className="flex gap-3">
                  <button
                    onClick={handleCancel}
                    className="flex-1 h-10 rounded-xl border border-white/10 text-sm font-medium text-muted-foreground hover:bg-white/5 hover:text-foreground transition-all"
                  >
                    {options.cancelLabel ?? 'Vazgeç'}
                  </button>
                  <button
                    onClick={handleConfirm}
                    className={`flex-1 h-10 rounded-xl text-sm font-bold transition-all ${
                      isDanger
                        ? 'bg-destructive hover:bg-destructive/90 text-white'
                        : 'bg-yellow-500 hover:bg-yellow-400 text-black'
                    }`}
                  >
                    {options.confirmLabel ?? 'Evet, Sil'}
                  </button>
                </div>
              </div>
            </motion.div>
          </>
        )}
      </AnimatePresence>
    </ConfirmContext.Provider>
  );
}
