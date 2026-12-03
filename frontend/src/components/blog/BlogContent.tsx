"use client";

import { useEditor, EditorContent, type JSONContent } from '@tiptap/react';
import StarterKit from '@tiptap/starter-kit';
import { cn } from '@/lib/utils';

/** TipTap JSON içeriğini salt-okunur olarak gösterir (herkese açık okuma sayfası ve önizleme). */
export function BlogContent({ content, className }: { content: JSONContent | null; className?: string }) {
  const editor = useEditor({
    extensions: [StarterKit],
    content: content ?? '',
    editable: false,
    immediatelyRender: false,
    editorProps: {
      attributes: {
        class: cn(
          'prose prose-invert max-w-none focus:outline-none',
          'prose-headings:font-black prose-headings:tracking-tight',
          'prose-a:text-primary prose-code:text-accent prose-pre:bg-black/50 prose-pre:border prose-pre:border-white/10',
          className,
        ),
      },
    },
  }, [content]);

  if (!editor) return null;
  return <EditorContent editor={editor} />;
}
