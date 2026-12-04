import type { Metadata } from 'next';
import Link from 'next/link';
import { ArrowLeft } from 'lucide-react';

export const metadata: Metadata = {
  title: 'Gizlilik — Chronic',
  description: 'Chronic hangi verileri saklar, nerede saklar ve nasıl silinir.',
};

const sections: { title: string; items: string[] }[] = [
  {
    title: 'Saklanan veriler',
    items: [
      'Hesap: ad, soyad, e-posta ve şifrenin geri döndürülemez özeti (hash). Şifrenin kendisi saklanmaz.',
      'İçerik: notların, görevlerin, projelerin, günlük kayıtların ve sözlük terimlerin.',
      'Oturum: oturum anahtarlarının geri döndürülemez özeti ve hangi tarayıcı/cihazdan açıldığı bilgisi (oturumu yenilemek ve çalınmış anahtarı tespit etmek için).',
    ],
  },
  {
    title: 'Yapay zekâ özellikleri',
    items: [
      'Özetleme, kod açıklama, etiket önerisi, not sohbeti, günlük değerlendirmesi ve günün özeti kullanıldığında ilgili içerik yanıt üretilmesi için OpenAI API\'sine gönderilir.',
      'Bu özellikleri kullanmadığın sürece içeriğin OpenAI\'a gönderilmez.',
    ],
  },
  {
    title: 'Paylaşılan notlar',
    items: [
      'Bir notu paylaştığında, bağlantıyı bilen herkes o notun başlığını, kategorisini ve içeriğini giriş yapmadan görebilir. Adın ve e-postan gösterilmez.',
      'Paylaşımı istediğin an notun sayfasından kapatabilirsin; kapatınca bağlantı çalışmaz. Paylaşılan sayfalar arama motorlarına kapalıdır.',
    ],
  },
  {
    title: 'E-posta',
    items: ['Şifre sıfırlama e-postaları Resend üzerinden gönderilir; bunun için yalnızca e-posta adresin kullanılır.'],
  },
  {
    title: 'Çerezler',
    items: [
      'Yalnızca oturumu açık tutmak için tek bir güvenli çerez (httpOnly) kullanılır.',
      'Reklam, analitik veya takip çerezi yoktur.',
    ],
  },
  {
    title: 'Saklama yeri ve güvenlik',
    items: [
      'Veriler PostgreSQL veritabanında (Neon, AB bölgesi) saklanır.',
      'Bağlantılar şifrelidir (TLS); her kullanıcı yalnızca kendi verisine erişebilir.',
    ],
  },
  {
    title: 'Hesap ve verilerin silinmesi',
    items: [
      'Panelde Ayarlar sayfasından tüm verilerinin bir kopyasını (JSON) indirebilirsin.',
      'Aynı sayfadan hesabını silebilirsin: hesabın ve tüm içeriğin, oturum kayıtlarıyla birlikte veritabanından kalıcı olarak silinir.',
    ],
  },
];

export default function PrivacyPage() {
  return (
    <main className="min-h-screen bg-[#07060d] px-4 py-16">
      <div className="max-w-2xl mx-auto">
        <Link href="/" className="inline-flex items-center gap-2 text-sm text-[#a1a1aa] hover:text-[#f5f3ff] transition-colors mb-10">
          <ArrowLeft className="w-4 h-4" /> Ana sayfa
        </Link>

        <h1 className="text-4xl font-black text-[#f5f3ff] tracking-tight mb-3">Gizlilik</h1>
        <p className="text-[#a1a1aa] mb-12">
          Chronic kişisel bir çalışma defteridir. Bu sayfa hangi verilerin neden saklandığını sade bir dille anlatır.
        </p>

        <div className="space-y-10">
          {sections.map((section) => (
            <section key={section.title}>
              <h2 className="text-lg font-bold text-[#f5f3ff] mb-3">{section.title}</h2>
              <ul className="space-y-2 list-disc pl-5 text-[#a1a1aa] text-sm leading-relaxed marker:text-[#7c5cff]">
                {section.items.map((item) => (
                  <li key={item}>{item}</li>
                ))}
              </ul>
            </section>
          ))}
        </div>

        <p className="text-xs text-[#52525b] mt-16">
          Sorular için:{' '}
          <a href="https://github.com/aliayass/Chronic/issues" target="_blank" rel="noopener noreferrer" className="text-[#a78bfa] hover:underline">
            GitHub
          </a>
        </p>
      </div>
    </main>
  );
}
