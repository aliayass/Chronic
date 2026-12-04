"use client";

import React, { useEffect, useState } from 'react';
import { Download, KeyRound, Loader2, Trash2, UserRound } from 'lucide-react';
import { toast } from 'sonner';
import api, { getApiErrorMessage } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';
import { useConfirm } from '@/components/ui/confirm-dialog';
import { type AccountProfile, exportFileName, passwordProblems, validateName } from '@/lib/account';
import { setSession, type AuthResponse } from '@/lib/session';

const inputClass =
  'w-full h-11 px-4 bg-white/4 border border-white/8 rounded-xl focus:outline-none focus:border-[#7c5cff]/50 focus:bg-white/6 transition-all text-sm text-[#f5f3ff] placeholder:text-[#52525b] disabled:opacity-60';
const buttonClass =
  'inline-flex items-center justify-center gap-2 h-10 px-4 rounded-xl text-sm font-semibold transition-all disabled:opacity-50 disabled:cursor-not-allowed';

function Section({ icon: Icon, title, description, children, danger }: {
  icon: React.ElementType;
  title: string;
  description: string;
  children: React.ReactNode;
  danger?: boolean;
}) {
  return (
    <section className={`glass rounded-2xl p-6 space-y-5 border ${danger ? 'border-red-500/20' : 'border-white/5'}`}>
      <div className="flex items-start gap-3">
        <div className={`p-2 rounded-xl ${danger ? 'bg-red-500/10 text-red-400' : 'bg-[#7c5cff]/10 text-[#a78bfa]'}`}>
          <Icon className="w-4 h-4" />
        </div>
        <div>
          <h2 className="font-bold text-[#f5f3ff]">{title}</h2>
          <p className="text-sm text-[#a1a1aa]">{description}</p>
        </div>
      </div>
      {children}
    </section>
  );
}

export default function SettingsPage() {
  const { updateUser, endSession } = useAuth();
  const confirm = useConfirm();

  const [profile, setProfile] = useState<AccountProfile | null>(null);
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [savingProfile, setSavingProfile] = useState(false);

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [changingPassword, setChangingPassword] = useState(false);

  const [exporting, setExporting] = useState(false);

  const [deletePassword, setDeletePassword] = useState('');
  const [deleting, setDeleting] = useState(false);

  useEffect(() => {
    api.get<AccountProfile>('/account')
      .then((res) => {
        setProfile(res.data);
        setFirstName(res.data.firstName);
        setLastName(res.data.lastName);
      })
      .catch(() => toast.error('Hesap bilgileri yüklenemedi.'));
  }, []);

  const handleProfile = async (e: React.FormEvent) => {
    e.preventDefault();
    const error = validateName(firstName, 'Ad') ?? validateName(lastName, 'Soyad');
    if (error) { toast.error(error); return; }
    setSavingProfile(true);
    try {
      const res = await api.put<AccountProfile>('/account', { firstName: firstName.trim(), lastName: lastName.trim() });
      setProfile(res.data);
      updateUser({ email: res.data.email, fullName: `${res.data.firstName} ${res.data.lastName}` });
      toast.success('Profil güncellendi.');
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Profil güncellenemedi.'));
    } finally {
      setSavingProfile(false);
    }
  };

  const handlePassword = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!currentPassword) { toast.error('Mevcut şifreni gir.'); return; }
    const problems = passwordProblems(newPassword);
    if (problems.length > 0) { toast.error(`Yeni şifre: ${problems.join(' ')}`); return; }
    if (newPassword === currentPassword) { toast.error('Yeni şifre mevcut şifreyle aynı olamaz.'); return; }
    setChangingPassword(true);
    try {
      const res = await api.post<AuthResponse>('/auth/change-password', { currentPassword, newPassword });
      setSession(res.data); // diğer oturumlar kapandı; bu sekme yeni token'la devam eder
      setCurrentPassword('');
      setNewPassword('');
      toast.success('Şifre değişti. Diğer cihazlardaki oturumlar kapatıldı.');
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Şifre değiştirilemedi.'));
    } finally {
      setChangingPassword(false);
    }
  };

  const handleExport = async () => {
    setExporting(true);
    try {
      const res = await api.get('/account/export');
      const blob = new Blob([JSON.stringify(res.data, null, 2)], { type: 'application/json' });
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = exportFileName(new Date());
      link.click();
      URL.revokeObjectURL(url);
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Veriler indirilemedi.'));
    } finally {
      setExporting(false);
    }
  };

  const handleDelete = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!deletePassword) { toast.error('Onay için şifreni gir.'); return; }
    const ok = await confirm({
      title: 'Hesabı kalıcı olarak sil',
      description: 'Hesabın ve tüm notların, görevlerin, projelerin, günlük kayıtların ve sözlük terimlerin kalıcı olarak silinecek. Bu işlem geri alınamaz.',
      confirmLabel: 'Evet, hesabımı sil',
    });
    if (!ok) return;
    setDeleting(true);
    try {
      await api.delete('/account', { data: { password: deletePassword } });
      toast.success('Hesabın silindi.');
      endSession();
    } catch (err) {
      toast.error(getApiErrorMessage(err, 'Hesap silinemedi.'));
      setDeleting(false);
    }
  };

  if (!profile) {
    return (
      <div className="min-h-[50vh] flex items-center justify-center">
        <Loader2 className="w-8 h-8 animate-spin text-primary" />
      </div>
    );
  }

  return (
    <div className="max-w-2xl space-y-6 pb-12">
      <div>
        <h1 className="text-3xl font-black tracking-tight">Ayarlar</h1>
        <p className="text-muted-foreground">{profile.email}</p>
      </div>

      <Section icon={UserRound} title="Profil" description="Panelde görünen adın.">
        <form method="post" onSubmit={handleProfile} className="space-y-4">
          <div className="grid sm:grid-cols-2 gap-3">
            <input className={inputClass} value={firstName} onChange={(e) => setFirstName(e.target.value)} placeholder="Ad" maxLength={100} aria-label="Ad" />
            <input className={inputClass} value={lastName} onChange={(e) => setLastName(e.target.value)} placeholder="Soyad" maxLength={100} aria-label="Soyad" />
          </div>
          <button type="submit" disabled={savingProfile} className={`${buttonClass} bg-[#7c5cff] hover:bg-[#6d4df0] text-white`}>
            {savingProfile && <Loader2 className="w-4 h-4 animate-spin" />} Kaydet
          </button>
        </form>
      </Section>

      <Section icon={KeyRound} title="Şifre" description="Değiştirince diğer cihazlardaki oturumların kapanır.">
        <form method="post" onSubmit={handlePassword} className="space-y-3">
          <input type="password" autoComplete="current-password" className={inputClass} value={currentPassword} onChange={(e) => setCurrentPassword(e.target.value)} placeholder="Mevcut şifre" aria-label="Mevcut şifre" />
          <input type="password" autoComplete="new-password" className={inputClass} value={newPassword} onChange={(e) => setNewPassword(e.target.value)} placeholder="Yeni şifre" aria-label="Yeni şifre" />
          <p className="text-xs text-[#52525b]">En az 8 karakter; küçük harf, büyük harf ve rakam içermeli.</p>
          <button type="submit" disabled={changingPassword} className={`${buttonClass} bg-[#7c5cff] hover:bg-[#6d4df0] text-white`}>
            {changingPassword && <Loader2 className="w-4 h-4 animate-spin" />} Şifreyi değiştir
          </button>
        </form>
      </Section>

      <Section icon={Download} title="Verilerini indir" description="Notların, görevlerin, projelerin, günlük kayıtların ve sözlük terimlerin tek bir JSON dosyasında.">
        <button type="button" onClick={handleExport} disabled={exporting} className={`${buttonClass} bg-white/6 hover:bg-white/10 text-[#f5f3ff] border border-white/8`}>
          {exporting ? <Loader2 className="w-4 h-4 animate-spin" /> : <Download className="w-4 h-4" />} JSON indir
        </button>
      </Section>

      <Section icon={Trash2} title="Hesabı sil" description="Hesabın ve tüm verilerin kalıcı olarak silinir. Geri alınamaz; önce verilerini indirmek isteyebilirsin." danger>
        <form method="post" onSubmit={handleDelete} className="space-y-3">
          <input type="password" autoComplete="current-password" className={inputClass} value={deletePassword} onChange={(e) => setDeletePassword(e.target.value)} placeholder="Onay için şifren" aria-label="Onay için şifren" />
          <button type="submit" disabled={deleting} className={`${buttonClass} bg-red-500/15 hover:bg-red-500/25 text-red-400 border border-red-500/30`}>
            {deleting ? <Loader2 className="w-4 h-4 animate-spin" /> : <Trash2 className="w-4 h-4" />} Hesabımı sil
          </button>
        </form>
      </Section>
    </div>
  );
}
