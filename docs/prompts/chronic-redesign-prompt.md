# Chronic — Premium Redesign Prompt for Claude Code

## 🎯 Görev
Sen kıdemli bir frontend tasarımcı ve geliştiricisin. Mevcut **Chronic** uygulamasını (AI destekli not/proje yönetim platformu) **dünya çapında bir SaaS ürünü** seviyesine taşıyacaksın. Tasarım ödülü kazanacak kadar etkileyici, ama aynı zamanda hızlı ve erişilebilir olmalı.

## 📦 Mevcut Stack (varsay / koru)
- **Framework**: Next.js 14+ (App Router) + TypeScript
- **Styling**: TailwindCSS
- **Mevcut renkler**: Koyu mor (#0a0a1a tarzı) + mavi-mor-yeşil gradient vurgular
- **Tema**: Dark-mode-first

İlk olarak `package.json` ve mevcut tasarım dosyalarını incele, ardından aşağıdaki kütüphaneleri kur:

```bash
npm install framer-motion lucide-react clsx tailwind-merge
npm install -D @tailwindcss/typography
```

---

## 🎨 Tasarım Dil ve Sistemi

### Renk Paleti (CSS Variables olarak `globals.css`'e ekle)

```css
:root {
  /* Backgrounds — derin, atmosferik */
  --bg-base: #07060d;
  --bg-elevated: #0d0c17;
  --bg-overlay: #15132099;
  --bg-glass: rgba(255, 255, 255, 0.03);
  
  /* Accent — markaya özgü, sadece 2 ana renk */
  --accent-primary: #7c5cff;      /* electric purple */
  --accent-secondary: #00d4a8;    /* mint */
  --accent-glow: #a78bfa;
  
  /* Text */
  --text-primary: #f5f3ff;
  --text-secondary: #a1a1aa;
  --text-tertiary: #52525b;
  
  /* Borders — incelikli */
  --border-subtle: rgba(255, 255, 255, 0.06);
  --border-default: rgba(255, 255, 255, 0.12);
  --border-strong: rgba(255, 255, 255, 0.2);
}
```

### Tipografi
- **Display font**: `Instrument Serif` (Google Fonts) — büyük başlıklar için italik kullan ("Geleceği *Not Edin*" gibi)
- **UI font**: `Geist` veya `Inter Tight` (variable font)
- **Mono**: `JetBrains Mono` — kod blokları ve teknik notlar için
- **Boyut hiyerarşisi**: 12, 14, 16, 20, 32, 48, 72, 96px — clamp() ile responsive

### Spacing & Radius
- Tüm radius: `8px`, `12px`, `16px`, `24px`. Mega-rounded (50px+) sadece pill butonlar için.
- Glassmorphism: `backdrop-blur(20px) + border 0.5px + bg-white/3`

---

## 🏠 LANDING PAGE (`/`) — Yeniden Tasarım

### 1. Navigasyon (Sticky, Floating)
- Sayfa kaydırıldığında **küçülen ve kenarlardan içe çekilen** glassmorphic nav bar (Framer Motion ile scrollY tabanlı)
- Logo: "Chronic" yanında animasyonlu nokta (yeşil-mor pulse animation)
- Nav linkler: hover'da underline-grow efekti (sol→sağ)
- CTA: gradient border + dolu mor buton, hover'da glow efekti

### 2. Hero Section — Asıl Etkileyici Kısım

**Arka plan katmanları (z-index sıralı):**

1. **Animated gradient mesh** — CSS `radial-gradient`'lerden 3 adet "orb" (mor, mint, derin mavi), her biri 30s loop'ta yavaşça hareket eder, `filter: blur(120px)`
2. **Animated grid** — SVG grid pattern, fareyle interaktif. Fare yaklaştığında o bölgedeki hücreler hafifçe parlar (radial mask + mouse position tracking)
3. **Floating particles** — Canvas üzerinde 30-50 partikül, yavaşça yukarı hareket eder, parallax efekti

**İçerik:**
- **Eyebrow badge**: `< Yeni Nesil Çalışma Defteri />` — kod-tarzı brackets, glassmorphic pill, içinde animasyonlu zar ⚡
- **Başlık** (clamp(48px, 8vw, 120px)):
  ```
  Geleceği
  Not Edin.
  ```
  - "Geleceği" → beyaz, sans-serif, geniş tracking
  - "Not Edin." → **Instrument Serif italic** + animated gradient text (mor→mint, 8s loop)
  - Harfler tek tek **stagger animation** ile yukarıdan aşağı düşer (Framer Motion `whileInView`)
- **Subtitle**: Mevcut metin, ama tek satıra sıkıştır ve `text-balance` kullan
- **CTA butonları**:
  - Primary: "Hemen Başla" → gradient border + iç dolgu, hover'da **magnetic effect** (fare butona yaklaştığında buton fareye doğru hafifçe kayar)
  - Secondary: "Nasıl Çalışır?" → ghost button, ok ikonu hover'da sağa kayar
- **Trust indicators** (CTA altında): "★★★★★ 4.9/5 · 12.000+ aktif kullanıcı · Türkçe destek"

### 3. Hero Görseli — UYGULAMA MOCK-UP
Mevcut drone fotoğrafını **çıkar**. Yerine:
- **3D-perspektif uygulama ekranı** — dashboard'unuzun ekran görüntüsünü `perspective(2000px) rotateX(15deg) rotateY(-5deg)` ile yatırılmış göster
- Etrafına: **floating UI cards** — ufak not kartları, görev kartları, AI öneri popup'ı havada yüzer (her biri farklı `animation-delay` ile yumuşak yukarı-aşağı float)
- Üst köşede: yapay "yazıyor..." imleci ile AI'nin not yazıp bittiği animasyonlu efekt
- Tüm sahnenin altında **reflective floor** efekti (`mask-image` ile fade-out)

### 4. "Features" Bölümü — Bento Grid
6 kart, asimetrik bento grid:

```
┌────────────────┬──────────┐
│  AI Asistan    │  Hızlı   │
│  (large)       │  Notlar  │
├────────┬───────┼──────────┤
│        │ Görev │          │
│ Blog   │ Yön.  │ Analitik │
│ Editör ├───────┤  (tall)  │
│ (wide) │ Proje │          │
└────────┴───────┴──────────┘
```

Her kart için:
- **Hover'da**: scale(1.02) + border parlaması + arka planda mini animasyon (her kartın kendine özgü mikro-animasyonu olmalı)
- Örneğin "AI Asistan" kartında **typing dots** animasyonu, "Analitik" kartında animasyonlu mini chart
- Her kartın sağ alt köşesinde "Keşfet →" linki

### 5. "How It Works" — Scroll Storytelling

- Sticky bölüm, 3 adım kaydırma ile değişir
- Sol tarafta açıklama metni, sağ tarafta **gerçek zamanlı değişen UI demo**
- Adım 1: Not oluşturma → kullanıcı yazıyormuş gibi animasyon
- Adım 2: AI analiz → notun yanında AI önerileri çıkar
- Adım 3: Blog'a dönüştürme → not güzel bir blog yazısına morph olur

### 6. Sosyal Kanıt — Testimonials
- Otomatik kayan 2 satır (zıt yönlerde)
- Her kart glassmorphic, kullanıcı avatar + isim + rol + alıntı + 5 yıldız
- Hover'da kayma durur

### 7. Pricing — 3 plan
- Orta kart "Popüler" rozeti + gradient border (animasyonlu, dönen conic-gradient)
- Her özellik için ✓ ikonu (mor)
- Yıllık/Aylık toggle — animasyonlu

### 8. CTA Section
- Tam genişlik, ortalanmış
- Arka plan: noise texture + büyük gradient orb
- Başlık + tek CTA buton + "Ücretsiz, kredi kartı gerekmez"

### 9. Footer
- 4 kolon link grubu + logo + sosyal medya
- En altta animasyonlu marka adı (büyük, kısmen kesilmiş — "CHRONIC" 200px height, mor gradient, scroll'da hafif paralax)

---

## 📊 DASHBOARD (`/dashboard`) — Premium Refresh

### Sol Sidebar Yenileme
- Genişlik: 240px, glassmorphic
- **Aktif item göstergesi**: solda 3px genişlikte mor bar, layout animation (Framer `layoutId`) ile fareli geçişler arasında **sıvı gibi kayar**
- Her ikon: outline → hover'da fill'e animasyonlu geçer (lucide-react ile)
- Alt kullanıcı kartı: avatar yanında **online status dot** (pulse animasyonu)

### Üst Bar (Search + Notifications)
- Search input: Cmd+K kısayolu + command palette aç (modal — fuzzy search ile notlar, görevler, projeler ara)
- Bildirim badge: rakam animasyonlu artar
- Avatar: hover'da dropdown menü (slide+fade)

### "Hoş Geldin!" Hero
- Başlık daha büyük ve seri font karışımı: "**Hoş Geldin**, *Ali*" (Ali italic)
- Saate göre dinamik selamlama: "Günaydın", "İyi öğlenler", "İyi akşamlar"
- Hava durumu/tarih widget'ı (küçük, sağda)

### Quick Action Kartları (Üst 3 kart)
- **Daha az dolu, daha şık** — büyük ikon + başlık + 1 satır açıklama
- Hover'da: kart **3D-tilt** efekti (fareyle eğilir, vanilla-tilt.js veya custom hook)
- Her kartın kendi gradient'i var ama çok subtle

### İstatistik Kartları (4'lü)
- **Animated counters** — sayılar 0'dan gerçek değere yumuşak sayar
- Mini sparkline grafik her kartın arka planında (subtle)
- Trend ikonu (↑ %12) — yeşil veya kırmızı

### Aktivite Grafiği
- Recharts veya Visx kullan, custom tooltip
- **Smooth gradient area** + glow line
- 7G/14G/30G toggle — segmented control, sliding indicator
- Veri noktaları hover'da büyür + tooltip slide-up ile çıkar
- Boş veri durumunda güzel bir empty state (animasyonlu illüstrasyon)

### "Son Notlar" Kartları
- Mini-kart grid (3 kolon)
- Her kart: kategori rozet + başlık + 2 satır preview + tarih
- Hover'da **lift + glow shadow** (subtle mor)
- Sol kenarda kategori rengine göre 2px bar

### "Görevlerim" Paneli
- Sağ tarafta, checklist
- Checkbox tıklandığında **satır çizilir + fade out + listenin altına kayar** (Framer Motion exit)
- Drag-to-reorder (dnd-kit ile)

---

## ✨ Mikro-Etkileşimler (Her Yerde)

1. **Page transitions**: route değişiminde fade + 5px slide (next-view-transitions ile)
2. **Buton tıklamaları**: ripple efekti (mor)
3. **Form input focus**: border `0.5px → 1px` gradient'e dönüşür
4. **Toast bildirimleri**: sağ üstten slide-in, glassmorphic, içinde lucide ikon
5. **Loading states**: skeleton screens (gerçek layout'a uygun, shimmer animation)
6. **Empty states**: her boş durum için custom illüstrasyon + esprili metin
7. **404 sayfası**: animasyonlu glitch efekti + "Geri dön" butonu
8. **Cursor**: özel cursor (büyük yumuşak daire, hover'da büyür) — sadece desktop'ta

---

## 🎬 Framer Motion Patterns Kullan

```tsx
// Stagger reveal — bölüm girişleri için
const container = {
  hidden: { opacity: 0 },
  show: {
    opacity: 1,
    transition: { staggerChildren: 0.08, delayChildren: 0.2 }
  }
};

const item = {
  hidden: { opacity: 0, y: 24 },
  show: { 
    opacity: 1, y: 0,
    transition: { type: "spring", stiffness: 100, damping: 20 }
  }
};

// Scroll-triggered: useScroll + useTransform
// Magnetic buttons: mouse position tracking
// Layout animations: layoutId for shared element transitions
```

---

## ⚡ Performans Kuralları

- Tüm görseller: Next.js `<Image>` + `priority` (sadece hero için)
- Heavy animasyonlar `transform` ve `opacity` üzerinden (composite-only)
- Framer Motion: `will-change` otomatik, ama animasyon bitince temizle
- `prefers-reduced-motion` desteği — bu kullanıcılar için tüm animasyonları devre dışı bırak
- Lighthouse hedefi: Performance ≥ 90, Accessibility = 100

---

## ♿ Erişilebilirlik

- Tüm interaktif elementlerde `focus-visible` ring (mor, 2px)
- Renk kontrastı: WCAG AA minimum
- Klavye navigasyonu: tüm sayfa Tab + Enter ile gezilebilir
- Screen reader: aria-labels her ikon-only butonda
- Form'lar: label + error message + aria-describedby

---

## 📁 Çıktı

Her dosya production-ready olmalı:
- `app/page.tsx` — landing
- `app/dashboard/page.tsx` — dashboard
- `components/ui/*` — buton, card, input vb.
- `components/landing/*` — Hero, Features, HowItWorks vb.
- `components/dashboard/*` — Sidebar, StatCard, ActivityChart vb.
- `lib/animations.ts` — paylaşılan Framer variants
- `tailwind.config.ts` — özel renkler, fontlar, keyframes

Tüm component'leri **mobile-first responsive** yap. Tablet ve mobile için ayrı breakpoint'ler.

---

## 🚀 Başlama Sırası

1. Önce `tailwind.config.ts` + `globals.css` + fontlar
2. Sonra ortak `ui/` componentleri (Button, Card, Input, Badge)
3. Landing — Hero (en görünür, en çok etki)
4. Landing — diğer bölümler
5. Dashboard — Sidebar + üst bar
6. Dashboard — content
7. En son: mikro-etkileşimler, polish, performans optimizasyonu

Her adımdan sonra çalıştığını doğrula. Tasarım kararlarını kısaca açıkla. **Generic AI estetiğinden kaçın** — bu uygulama bir karakter sergilemeli, jenerik bir SaaS şablonu gibi durmamalı.

Hadi başla. 🎨
