"use client";

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { Loader2 } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';
import { JournalEditor, parseJournalContent, type JournalEditorInitial } from '@/components/journal/JournalEditor';

interface JournalEntry {
  id: string;
  title: string;
  content: string;
  mood: string;
  tags: string;
  createdAt: string;
}

export default function EditJournalPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [initial, setInitial] = useState<JournalEditorInitial | null>(null);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const res = await api.get<JournalEntry>(`/journals/${id}`);
        if (!cancelled) {
          setInitial({
            title: res.data.title,
            mood: res.data.mood,
            content: parseJournalContent(res.data.content),
          });
        }
      } catch {
        if (!cancelled) {
          toast.error('Günlük girişi bulunamadı.');
          router.push('/dashboard/journal');
        }
      }
    })();
    return () => { cancelled = true; };
  }, [id, router]);

  if (!initial) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  return <JournalEditor entryId={id} initial={initial} />;
}
