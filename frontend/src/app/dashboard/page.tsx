"use client";

import React, { useEffect, useState, useCallback, useRef } from 'react';
import { useRouter } from 'next/navigation';
import { motion, AnimatePresence } from 'framer-motion';
import {
  FileText,
  CheckCircle2,
  Clock,
  Plus,
  Loader2,
  X,
  BookOpen,
  ListTodo,
  NotebookPen,
  FolderPlus,
  BarChart3,
  Target,
  Zap,
} from 'lucide-react';
import {
  AreaChart,
  Area,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Legend,
} from 'recharts';
import { cn } from '@/lib/utils';
import api from '@/lib/api';
import { DailyRecapCard } from '@/components/dashboard/DailyRecapCard';
import { formatDistanceToNow, format } from 'date-fns';
import { tr } from 'date-fns/locale';
import Link from 'next/link';
import { toast } from 'sonner';
import { useSearch } from '@/context/SearchContext';
import { staggerContainer, staggerItem } from '@/lib/animations';

// ─── Types ───────────────────────────────────────────────────────────────────

interface DashboardData {
  totalNotes: number;
  completedTasks: number;
  activeProjects: number;
  blogReadCount: number;
  recentNotes: Array<{ id: string; title: string; createdAt: string }>;
  pendingTasks: Array<{ id: string; title: string; status: string }>;
  tasksPending: number;
  notesThisWeek: number;
  completionRate: number;
  tasksDoneToday: number;
}

interface ChartPoint { date: string; count: number }
interface ChartsData {
  notesByDay: ChartPoint[];
  tasksCreatedByDay: ChartPoint[];
  tasksCompletedByDay: ChartPoint[];
  days: number;
}

interface Project { id: string; name: string }

const MOODS = ['Harika', 'İyi', 'Nötr', 'Yorgun', 'Zor'];
const CHART_DAYS = [7, 14, 30] as const;

function useCountUp(target: number, duration = 1200) {
  const [count, setCount] = useState(0);
  useEffect(() => {
    const startTime = performance.now();
    const tick = (now: number) => {
      const p = Math.min((now - startTime) / duration, 1);
      setCount(Math.floor((1 - Math.pow(1 - p, 3)) * target));
      if (p < 1) id = requestAnimationFrame(tick);
    };
    let id = requestAnimationFrame(tick);
    return () => cancelAnimationFrame(id);
  }, [target, duration]);
  return count;
}

function getGreeting() {
  const h = new Date().getHours();
  if (h < 12) return 'Günaydın';
  if (h < 17) return 'İyi öğlenler';
  return 'İyi akşamlar';
}

// ─── Page ────────────────────────────────────────────────────────────────────

export default function DashboardPage() {
  const [data, setData] = useState<DashboardData | null>(null);
  const [charts, setCharts] = useState<ChartsData | null>(null);
  const [chartDays, setChartDays] = useState<7 | 14 | 30>(7);
  const [chartsLoading, setChartsLoading] = useState(true);
  const [loading, setLoading] = useState(true);

  const [isProjectModalOpen, setProjectModalOpen] = useState(false);
  const [isNoteModalOpen, setNoteModalOpen] = useState(false);
  const [isTaskModalOpen, setTaskModalOpen] = useState(false);
  const [isJournalModalOpen, setJournalModalOpen] = useState(false);

  const [newProjectName, setNewProjectName] = useState('');
  const [newProjectDesc, setNewProjectDesc] = useState('');
  const [newNoteTitle, setNewNoteTitle] = useState('');
  const [newNoteContent, setNewNoteContent] = useState('');
  const [newTaskTitle, setNewTaskTitle] = useState('');
  const [newTaskProjectId, setNewTaskProjectId] = useState('');
  const [projects, setProjects] = useState<Project[]>([]);
  const [projectsLoading, setProjectsLoading] = useState(false);
  const [journalTitle, setJournalTitle] = useState('');
  const [journalContent, setJournalContent] = useState('');
  const [journalMood, setJournalMood] = useState('Nötr');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const router = useRouter();
  const { searchQuery } = useSearch();
  const greeting = getGreeting();

  const fetchDashboardData = useCallback(() =>
    api.get('/dashboard/summary')
      .then((response) => setData(response.data))
      .catch(() => { toast.error('Dashboard verileri yüklenemedi.'); })
      .finally(() => setLoading(false)), []);

  useEffect(() => { fetchDashboardData(); }, [fetchDashboardData]);

  // chartsLoading is raised by the range buttons (and initially), so the effect only resolves it.
  useEffect(() => {
    let cancelled = false;
    api.get(`/dashboard/charts?days=${chartDays}`)
      .then((response) => { if (!cancelled) setCharts(response.data); })
      .catch(() => { if (!cancelled) toast.error('Grafik verileri yüklenemedi.'); })
      .finally(() => { if (!cancelled) setChartsLoading(false); });
    return () => { cancelled = true; };
  }, [chartDays]);

  const selectChartDays = (days: 7 | 14 | 30) => {
    if (days === chartDays) return;
    setChartsLoading(true);
    setChartDays(days);
  };

  const fetchProjects = async () => {
    setProjectsLoading(true);
    try {
      const response = await api.get('/projects');
      setProjects(response.data);
      if (response.data.length > 0) setNewTaskProjectId(response.data[0].id);
    } catch {
      toast.error('Projeler yüklenemedi.');
    } finally {
      setProjectsLoading(false);
    }
  };

  const openTaskModal = () => { setTaskModalOpen(true); fetchProjects(); };

  const toggleTask = async (taskId: string, currentStatus: string) => {
    const newStatus = currentStatus === 'Done' ? 'Todo' : 'Done';
    if (data) {
      setData({
        ...data,
        pendingTasks: data.pendingTasks.map(t => t.id === taskId ? { ...t, status: newStatus } : t),
        completedTasks: newStatus === 'Done' ? data.completedTasks + 1 : data.completedTasks - 1,
      });
    }
    try {
      await api.patch(`/tasks/${taskId}/toggle`);
    } catch {
      toast.error('Görev durumu güncellenemedi.');
      fetchDashboardData();
    }
  };

  const handleCreateProject = async (e: React.FormEvent) => {
    e.preventDefault();
    const name = newProjectName.trim();
    if (!name) return;
    setIsSubmitting(true);
    try {
      await api.post('/projects', { name, description: newProjectDesc.trim() });
      toast.success('Proje oluşturuldu!');
      setProjectModalOpen(false);
      setNewProjectName(''); setNewProjectDesc('');
      await fetchDashboardData();
    } catch { toast.error('Proje oluşturulamadı.'); }
    finally { setIsSubmitting(false); }
  };

  const handleCreateNote = async (e: React.FormEvent) => {
    e.preventDefault();
    const title = newNoteTitle.trim();
    const content = newNoteContent.trim();
    if (!title || !content) return;
    setIsSubmitting(true);
    try {
      await api.post('/notes', { title, content, parentId: null });
      toast.success('Not kaydedildi!');
      setNoteModalOpen(false);
      setNewNoteTitle(''); setNewNoteContent('');
      await fetchDashboardData();
    } catch { toast.error('Not kaydedilemedi.'); }
    finally { setIsSubmitting(false); }
  };

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    const title = newTaskTitle.trim();
    if (!title || !newTaskProjectId) return;
    setIsSubmitting(true);
    try {
      await api.post('/tasks', { title, projectId: newTaskProjectId, description: '' });
      toast.success('Görev eklendi!');
      setTaskModalOpen(false);
      setNewTaskTitle('');
      await fetchDashboardData();
    } catch { toast.error('Görev eklenemedi.'); }
    finally { setIsSubmitting(false); }
  };

  const handleCreateJournal = async (e: React.FormEvent) => {
    e.preventDefault();
    const title = journalTitle.trim();
    const content = journalContent.trim();
    if (!title || !content) return;
    setIsSubmitting(true);
    try {
      await api.post('/journals', { title, content, mood: journalMood });
      toast.success('Günlük yazısı kaydedildi!');
      setJournalModalOpen(false);
      setJournalTitle(''); setJournalContent(''); setJournalMood('Nötr');
    } catch { toast.error('Günlük kaydedilemedi.'); }
    finally { setIsSubmitting(false); }
  };

  const chartData = charts?.notesByDay.map((point, i) => ({
    date: format(new Date(point.date), 'd MMM', { locale: tr }),
    'Not': point.count,
    'Görev Oluşturma': charts.tasksCreatedByDay[i]?.count ?? 0,
    'Görev Tamamlama': charts.tasksCompletedByDay[i]?.count ?? 0,
  })) ?? [];

  const q = searchQuery.toLowerCase();
  const filteredNotes = q ? data?.recentNotes.filter(n => n.title.toLowerCase().includes(q)) : data?.recentNotes;
  const filteredTasks = q ? data?.pendingTasks.filter(t => t.title.toLowerCase().includes(q)) : data?.pendingTasks;

  if (loading) {
    return (
      <div className="min-h-[50vh] flex items-center justify-center">
        <div className="flex flex-col items-center gap-3">
          <div className="w-8 h-8 rounded-xl bg-gradient-to-br from-[#7c5cff] to-[#00d4a8] flex items-center justify-center animate-pulse">
            <Zap className="w-4 h-4 text-white" />
          </div>
          <p className="text-sm text-[#52525b]">Yükleniyor...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6 pb-12 relative">
      {/* Header */}
      <motion.div
        variants={staggerContainer}
        initial="hidden"
        animate="show"
        className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between"
      >
        <motion.div variants={staggerItem}>
          <p className="text-xs font-medium text-[#52525b] uppercase tracking-widest mb-1">{greeting}</p>
          <h1 className="text-2xl md:text-3xl font-black tracking-tight text-[#f5f3ff]">
            {searchQuery ? `"${searchQuery}" arama sonuçları` : 'Genel Bakış'}
          </h1>
        </motion.div>
        <motion.div variants={staggerItem}>
          <motion.button
            whileHover={{ scale: 1.03, boxShadow: '0 0 20px rgba(124,92,255,0.4)' }}
            whileTap={{ scale: 0.97 }}
            onClick={() => setProjectModalOpen(true)}
            className="flex items-center gap-2 h-11 px-5 rounded-xl bg-gradient-to-r from-[#7c5cff] to-[#a78bfa] text-white text-sm font-semibold shadow-lg shadow-[#7c5cff]/20"
          >
            <FolderPlus className="w-4 h-4" /> Yeni Proje
          </motion.button>
        </motion.div>
      </motion.div>

      {/* Quick Actions */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
        <TiltCard
          icon={<BookOpen className="w-5 h-5" />}
          label="Yeni Not"
          description="Teknik not ekle"
          accentColor="#7c5cff"
          onClick={() => router.push('/dashboard/notes/new')}
        />
        <TiltCard
          icon={<ListTodo className="w-5 h-5" />}
          label="Yeni Görev"
          description="Projeye görev ekle"
          accentColor="#00d4a8"
          onClick={() => router.push('/dashboard/tasks')}
        />
        <TiltCard
          icon={<NotebookPen className="w-5 h-5" />}
          label="Günlük Yaz"
          description="Günü kaydet"
          accentColor="#a78bfa"
          onClick={() => router.push('/dashboard/journal')}
        />
      </div>

      {/* AI Daily Recap */}
      {!searchQuery && <DailyRecapCard />}

      {/* Stats Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <StatCard
          icon={<FileText className="w-4 h-4" />}
          label="Toplam Not"
          value={data?.totalNotes ?? 0}
          sub={`Bu hafta: ${data?.notesThisWeek ?? 0}`}
          color="#7c5cff"
        />
        <StatCard
          icon={<CheckCircle2 className="w-4 h-4" />}
          label="Biten Görevler"
          value={data?.completedTasks ?? 0}
          sub={`Bugün: ${data?.tasksDoneToday ?? 0}`}
          color="#00d4a8"
        />
        <StatCard
          icon={<Target className="w-4 h-4" />}
          label="Tamamlanma"
          value={`%${data?.completionRate ?? 0}`}
          sub={`${data?.tasksPending ?? 0} görev bekliyor`}
          color="#a78bfa"
          isText
        />
        <StatCard
          icon={<Clock className="w-4 h-4" />}
          label="Aktif Projeler"
          value={data?.activeProjects ?? 0}
          sub={`${data?.tasksPending ?? 0} açık görev`}
          color="#f59e0b"
        />
      </div>

      {/* Chart */}
      <div className="glass-dark rounded-2xl p-6 border border-white/6 space-y-4">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <BarChart3 className="w-4 h-4 text-[#7c5cff]" />
            <h2 className="text-base font-bold text-[#f5f3ff]">Aktivite Grafiği</h2>
          </div>
          <div className="flex gap-1.5">
            {CHART_DAYS.map(d => (
              <button
                key={d}
                onClick={() => selectChartDays(d)}
                className={cn(
                  'px-3 py-1 text-xs font-bold rounded-lg transition-all',
                  chartDays === d
                    ? 'bg-[#7c5cff] text-white'
                    : 'bg-white/5 text-[#52525b] hover:bg-white/8 hover:text-[#a1a1aa]'
                )}
              >
                {d}G
              </button>
            ))}
          </div>
        </div>
        {chartsLoading ? (
          <div className="h-48 flex items-center justify-center">
            <Loader2 className="w-5 h-5 animate-spin text-[#7c5cff]" />
          </div>
        ) : (
          <ResponsiveContainer width="100%" height={200}>
            <AreaChart data={chartData} margin={{ top: 5, right: 5, left: -20, bottom: 5 }}>
              <defs>
                <linearGradient id="colorNot" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#7c5cff" stopOpacity={0.3} />
                  <stop offset="95%" stopColor="#7c5cff" stopOpacity={0} />
                </linearGradient>
                <linearGradient id="colorGorev" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#00d4a8" stopOpacity={0.3} />
                  <stop offset="95%" stopColor="#00d4a8" stopOpacity={0} />
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,255,255,0.04)" />
              <XAxis dataKey="date" tick={{ fontSize: 10, fill: '#52525b' }} axisLine={false} tickLine={false} />
              <YAxis tick={{ fontSize: 10, fill: '#52525b' }} axisLine={false} tickLine={false} allowDecimals={false} />
              <Tooltip
                contentStyle={{
                  background: 'rgba(13,12,23,0.95)',
                  border: '1px solid rgba(255,255,255,0.1)',
                  borderRadius: 12,
                  fontSize: 12,
                  backdropFilter: 'blur(20px)',
                }}
                labelStyle={{ color: '#f5f3ff', fontWeight: 700 }}
              />
              <Legend wrapperStyle={{ fontSize: 11, paddingTop: 12 }} />
              <Area type="monotone" dataKey="Not" stroke="#7c5cff" fill="url(#colorNot)" strokeWidth={2} dot={false} activeDot={{ r: 4, fill: '#7c5cff' }} />
              <Area type="monotone" dataKey="Görev Tamamlama" stroke="#00d4a8" fill="url(#colorGorev)" strokeWidth={2} dot={false} activeDot={{ r: 4, fill: '#00d4a8' }} />
            </AreaChart>
          </ResponsiveContainer>
        )}
      </div>

      {/* Notes + Tasks */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-[#f5f3ff]">Son Notların</h2>
            <Link href="/dashboard/notes" className="text-xs text-[#7c5cff] hover:text-[#a78bfa] transition-colors">
              Tümünü gör →
            </Link>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            {filteredNotes && filteredNotes.length > 0 ? (
              filteredNotes.map((note) => (
                <RecentNoteCard
                  key={note.id}
                  title={note.title}
                  date={formatDistanceToNow(new Date(note.createdAt), { addSuffix: true, locale: tr })}
                  searchQuery={q}
                />
              ))
            ) : (
              <div className="col-span-2 flex flex-col items-center py-12 text-center">
                <div className="w-12 h-12 rounded-xl bg-[#7c5cff]/10 flex items-center justify-center mb-3">
                  <FileText className="w-5 h-5 text-[#7c5cff]/50" />
                </div>
                <p className="text-sm text-[#52525b]">
                  {q ? 'Aramayla eşleşen not bulunamadı.' : 'Henüz not eklemedin.'}
                </p>
              </div>
            )}
          </div>
        </div>

        <div className="glass-dark p-5 rounded-2xl border border-white/6 h-fit space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-base font-bold text-[#f5f3ff]">Görevlerim</h2>
            <button
              onClick={openTaskModal}
              className="p-1.5 rounded-lg hover:bg-white/8 transition-colors text-[#7c5cff]"
              title="Yeni görev ekle"
            >
              <Plus className="w-4 h-4" />
            </button>
          </div>
          <div className="space-y-3">
            {filteredTasks && filteredTasks.length > 0 ? (
              filteredTasks.map((task) => (
                <TaskItem
                  key={task.id}
                  label={task.title}
                  done={task.status === 'Done'}
                  onClick={() => toggleTask(task.id, task.status)}
                  searchQuery={q}
                />
              ))
            ) : (
              <p className="text-[#52525b] text-sm py-2">
                {q ? 'Eşleşen görev bulunamadı.' : 'Bekleyen görev yok. 🎉'}
              </p>
            )}
          </div>
          <Link href="/dashboard/projects" className="block">
            <button className="w-full h-10 rounded-xl border border-white/8 hover:border-white/15 glass text-sm text-[#a1a1aa] hover:text-[#f5f3ff] transition-all">
              Tüm Görevleri Gör
            </button>
          </Link>
        </div>
      </div>

      {/* Modals */}
      <Modal isOpen={isProjectModalOpen} onClose={() => setProjectModalOpen(false)} title="Yeni Proje Oluştur">
        <form onSubmit={handleCreateProject} className="space-y-4">
          <Field label="Proje Adı" required>
            <input type="text" required maxLength={100} value={newProjectName} onChange={e => setNewProjectName(e.target.value)} className={inputCls} placeholder="Örn: Portfolyo V2" />
          </Field>
          <Field label="Açıklama">
            <textarea value={newProjectDesc} onChange={e => setNewProjectDesc(e.target.value)} className={`${inputCls} min-h-[100px] resize-none`} placeholder="Proje detayları..." maxLength={500} />
          </Field>
          <SubmitButton loading={isSubmitting} disabled={!newProjectName.trim()} label="Oluştur" />
        </form>
      </Modal>

      <Modal isOpen={isNoteModalOpen} onClose={() => setNoteModalOpen(false)} title="Yeni Not Ekle">
        <form onSubmit={handleCreateNote} className="space-y-4">
          <Field label="Başlık" required>
            <input type="text" required maxLength={200} value={newNoteTitle} onChange={e => setNewNoteTitle(e.target.value)} className={inputCls} placeholder="Not başlığı..." />
          </Field>
          <Field label="İçerik" required>
            <textarea required value={newNoteContent} onChange={e => setNewNoteContent(e.target.value)} className={`${inputCls} min-h-[140px] resize-none`} placeholder="Notunuzu buraya yazın..." />
          </Field>
          <SubmitButton loading={isSubmitting} disabled={!newNoteTitle.trim() || !newNoteContent.trim()} label="Kaydet" />
        </form>
      </Modal>

      <Modal isOpen={isTaskModalOpen} onClose={() => setTaskModalOpen(false)} title="Yeni Görev Ekle">
        <form onSubmit={handleCreateTask} className="space-y-4">
          <Field label="Görev Başlığı" required>
            <input type="text" required maxLength={200} value={newTaskTitle} onChange={e => setNewTaskTitle(e.target.value)} className={inputCls} placeholder="Görev başlığı..." />
          </Field>
          <Field label="Proje" required>
            {projectsLoading ? (
              <div className="flex items-center gap-2 text-[#52525b] text-sm py-2">
                <Loader2 className="w-4 h-4 animate-spin" /> Projeler yükleniyor...
              </div>
            ) : projects.length === 0 ? (
              <p className="text-sm text-[#52525b] py-2">
                Henüz proje yok.{' '}
                <button type="button" className="text-[#7c5cff] hover:underline" onClick={() => { setTaskModalOpen(false); setProjectModalOpen(true); }}>
                  Önce proje oluştur.
                </button>
              </p>
            ) : (
              <select value={newTaskProjectId} onChange={e => setNewTaskProjectId(e.target.value)} className={`${inputCls} cursor-pointer`}>
                {projects.map(p => <option key={p.id} value={p.id} className="bg-[#0d0c17]">{p.name}</option>)}
              </select>
            )}
          </Field>
          <SubmitButton loading={isSubmitting} disabled={!newTaskTitle.trim() || !newTaskProjectId || projects.length === 0} label="Ekle" />
        </form>
      </Modal>

      <Modal isOpen={isJournalModalOpen} onClose={() => setJournalModalOpen(false)} title="Günlük Yaz">
        <form onSubmit={handleCreateJournal} className="space-y-4">
          <Field label="Başlık" required>
            <input type="text" required maxLength={200} value={journalTitle} onChange={e => setJournalTitle(e.target.value)} className={inputCls} placeholder="Bugün nasıldı?" />
          </Field>
          <Field label="Ruh Hali">
            <div className="flex flex-wrap gap-2">
              {MOODS.map(mood => (
                <button key={mood} type="button" onClick={() => setJournalMood(mood)}
                  className={cn("px-3 py-1.5 rounded-lg text-sm font-medium border transition-all",
                    journalMood === mood
                      ? "bg-[#7c5cff] border-[#7c5cff] text-white"
                      : "border-white/10 hover:border-white/20 text-[#52525b] hover:text-[#a1a1aa]"
                  )}>
                  {mood}
                </button>
              ))}
            </div>
          </Field>
          <Field label="Günlük" required>
            <textarea required value={journalContent} onChange={e => setJournalContent(e.target.value)} className={`${inputCls} min-h-[160px] resize-none`} placeholder="Bugün ne yaptın? Neler öğrendin?" />
          </Field>
          <SubmitButton loading={isSubmitting} disabled={!journalTitle.trim() || !journalContent.trim()} label="Kaydet" />
        </form>
      </Modal>
    </div>
  );
}

// ─── Shared styles ────────────────────────────────────────────────────────────

const inputCls = "w-full bg-white/4 border border-white/8 rounded-xl px-4 py-3 outline-none focus:border-[#7c5cff]/50 transition-colors text-sm text-[#f5f3ff] placeholder:text-[#52525b]";

// ─── Sub-components ──────────────────────────────────────────────────────────

function TiltCard({ icon, label, description, accentColor, onClick }: {
  icon: React.ReactNode; label: string; description: string; accentColor: string; onClick: () => void;
}) {
  const ref = useRef<HTMLButtonElement>(null);

  const handleMouseMove = (e: React.MouseEvent<HTMLButtonElement>) => {
    const el = ref.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    const x = ((e.clientX - rect.left) / rect.width - 0.5) * 12;
    const y = ((e.clientY - rect.top) / rect.height - 0.5) * -12;
    el.style.transform = `perspective(600px) rotateX(${y}deg) rotateY(${x}deg) scale(1.02)`;
  };

  const handleMouseLeave = () => {
    if (ref.current) ref.current.style.transform = '';
  };

  return (
    <motion.button
      ref={ref}
      onClick={onClick}
      onMouseMove={handleMouseMove}
      onMouseLeave={handleMouseLeave}
      whileTap={{ scale: 0.97 }}
      className="flex items-center gap-4 p-5 rounded-2xl glass-dark border border-white/6 hover:border-white/12 transition-all text-left w-full group"
      style={{ transition: 'transform 0.1s ease, box-shadow 0.2s ease' }}
    >
      <div
        className="p-2.5 rounded-xl shrink-0 transition-all group-hover:scale-110"
        style={{ background: `${accentColor}18`, border: `1px solid ${accentColor}25` }}
      >
        <span style={{ color: accentColor }}>{icon}</span>
      </div>
      <div>
        <p className="font-bold text-sm text-[#f5f3ff]">{label}</p>
        <p className="text-xs text-[#52525b]">{description}</p>
      </div>
    </motion.button>
  );
}

function StatCard({ icon, label, value, sub, color, isText }: {
  icon: React.ReactNode; label: string; value: number | string; sub: string; color: string; isText?: boolean;
}) {
  const numericVal = typeof value === 'number' ? value : 0;
  const counted = useCountUp(isText ? 0 : numericVal);

  return (
    <motion.div
      whileHover={{ y: -3, boxShadow: `0 8px 32px ${color}15` }}
      transition={{ type: 'spring', stiffness: 300, damping: 20 }}
      className="glass-dark p-5 rounded-2xl border border-white/6 space-y-3"
    >
      <div className="p-2 rounded-xl w-fit" style={{ background: `${color}18`, border: `1px solid ${color}25` }}>
        <span style={{ color }}>{icon}</span>
      </div>
      <div>
        <p className="text-xs text-[#52525b] mb-1">{label}</p>
        <h3 className="text-2xl font-black text-[#f5f3ff]">
          {isText ? value : counted}
        </h3>
        <p className="text-xs text-[#52525b] mt-1">{sub}</p>
      </div>
    </motion.div>
  );
}

function highlight(text: string, query: string) {
  if (!query) return <>{text}</>;
  const idx = text.toLowerCase().indexOf(query);
  if (idx === -1) return <>{text}</>;
  return (
    <>
      {text.slice(0, idx)}
      <mark className="bg-[#7c5cff]/30 text-[#f5f3ff] rounded px-0.5">{text.slice(idx, idx + query.length)}</mark>
      {text.slice(idx + query.length)}
    </>
  );
}

function RecentNoteCard({ title, date, searchQuery }: { title: string; date: string; searchQuery: string }) {
  return (
    <motion.div
      whileHover={{ y: -2, boxShadow: '0 4px 20px rgba(124,92,255,0.1)' }}
      className="p-4 rounded-xl glass-dark border border-white/6 hover:border-[#7c5cff]/20 transition-all cursor-pointer group"
    >
      <div className="flex items-start gap-2 mb-2">
        <div className="w-1 h-full min-h-[32px] rounded-full bg-[#7c5cff]/40 shrink-0" />
        <div className="flex-1 min-w-0">
          <h4 className="font-semibold text-sm text-[#f5f3ff] group-hover:text-[#a78bfa] transition-colors truncate">
            {highlight(title, searchQuery)}
          </h4>
          <p className="text-xs text-[#52525b] mt-0.5">{date}</p>
        </div>
      </div>
    </motion.div>
  );
}

function TaskItem({ label, done, onClick, searchQuery }: { label: string; done: boolean; onClick?: () => void; searchQuery: string }) {
  return (
    <motion.div
      animate={done ? { opacity: 0.5 } : { opacity: 1 }}
      className="flex items-center gap-3 cursor-pointer group py-0.5"
      onClick={onClick}
    >
      <div className={cn(
        "w-4.5 h-4.5 rounded-md border flex items-center justify-center transition-all shrink-0",
        done ? "bg-[#00d4a8] border-[#00d4a8]" : "border-white/15 group-hover:border-[#7c5cff]/50"
      )}>
        {done && <CheckCircle2 className="w-3 h-3 text-[#07060d]" />}
      </div>
      <span className={cn("text-sm transition-all", done && "line-through text-[#52525b]")}>
        {highlight(label, searchQuery)}
      </span>
    </motion.div>
  );
}

function Modal({ isOpen, onClose, title, children }: { isOpen: boolean; onClose: () => void; title: string; children: React.ReactNode }) {
  return (
    <AnimatePresence>
      {isOpen && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/70 backdrop-blur-sm"
          onClick={e => { if (e.target === e.currentTarget) onClose(); }}
        >
          <motion.div
            initial={{ scale: 0.95, opacity: 0, y: 16 }}
            animate={{ scale: 1, opacity: 1, y: 0 }}
            exit={{ scale: 0.95, opacity: 0, y: 8 }}
            transition={{ type: 'spring', stiffness: 280, damping: 28 }}
            className="glass-elevated border border-white/10 rounded-2xl p-6 w-full max-w-md relative shadow-2xl max-h-[90vh] overflow-y-auto"
          >
            <button
              onClick={onClose}
              className="absolute top-4 right-4 p-2 rounded-lg hover:bg-white/8 transition-colors text-[#52525b] hover:text-[#a1a1aa]"
            >
              <X className="w-4 h-4" />
            </button>
            <h2 className="text-xl font-bold text-[#f5f3ff] mb-6">{title}</h2>
            {children}
          </motion.div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}

function Field({ label, required, children }: { label: string; required?: boolean; children: React.ReactNode }) {
  return (
    <div className="space-y-2">
      <label className="text-xs font-medium text-[#52525b] uppercase tracking-wide">
        {label}{required && <span className="text-[#7c5cff] ml-1">*</span>}
      </label>
      {children}
    </div>
  );
}

function SubmitButton({ loading, disabled, label }: { loading: boolean; disabled: boolean; label: string }) {
  return (
    <motion.button
      type="submit"
      disabled={loading || disabled}
      whileHover={!disabled ? { scale: 1.02 } : {}}
      whileTap={!disabled ? { scale: 0.98 } : {}}
      className={cn(
        "w-full h-11 rounded-xl text-sm font-semibold text-white transition-all mt-4",
        disabled
          ? "bg-white/8 text-[#52525b] cursor-not-allowed"
          : "bg-gradient-to-r from-[#7c5cff] to-[#a78bfa] hover:shadow-lg hover:shadow-[#7c5cff]/25"
      )}
    >
      {loading ? <Loader2 className="w-4 h-4 animate-spin mx-auto" /> : label}
    </motion.button>
  );
}
