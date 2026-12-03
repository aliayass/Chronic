"use client";

import { useEffect, useMemo, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { toast } from 'sonner';
import { Loader2 } from 'lucide-react';
import { BlogEditor } from '@/components/blog/BlogEditor';
import api from '@/lib/api';
import { apiErrorMessage, parseBlogContent, type BlogPost, type BlogPostInput } from '@/lib/blog';

export default function EditBlogPostPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [post, setPost] = useState<BlogPost | null>(null);
  const [loading, setLoading] = useState(true);
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    api.get<BlogPost>(`/blog/mine/${id}`)
      .then(res => { if (!cancelled) setPost(res.data); })
      .catch(() => {
        if (cancelled) return;
        toast.error('Yazı bulunamadı.');
        router.push('/dashboard/blog');
      })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, [id, router]);

  // İçerik yalnızca ilk yüklemede editöre verilir; kayıtlar editörü sıfırlamaz.
  // eslint-disable-next-line react-hooks/exhaustive-deps
  const initialContent = useMemo(() => parseBlogContent(post?.content), [post?.id]);

  const handleSave = async (input: BlogPostInput, publish?: boolean): Promise<boolean> => {
    if (!post) return false;
    setIsSaving(true);
    setError(null);
    try {
      let saved = (await api.put<BlogPost>(`/blog/${post.id}`, input)).data;
      if (publish !== undefined && publish !== saved.isPublished) {
        saved = (await api.patch<BlogPost>(`/blog/${post.id}/publish`, { isPublished: publish })).data;
        toast.success(publish ? 'Yazı yayınlandı!' : 'Yazı taslağa alındı.');
      } else {
        toast.success('Kaydedildi.');
      }
      setPost(saved);
      return true;
    } catch (err) {
      setError(apiErrorMessage(err, 'Kaydedilemedi.'));
      return false;
    } finally {
      setIsSaving(false);
    }
  };

  if (loading || !post) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  return (
    <BlogEditor
      post={post}
      initialContent={initialContent}
      onSave={handleSave}
      onBack={() => router.push('/dashboard/blog')}
      isSaving={isSaving}
      error={error}
    />
  );
}
