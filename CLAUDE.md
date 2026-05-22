# BMG - Claude Çalışma Kuralları

## Mobil Tasarım Zorunluluğu

**Her yeni UI bileşeni veya sayfa mobil-uyumlu olmak ZORUNDA.**

### Temel Kural
- Tailwind'de mobil-önce yaz: `px-4 sm:px-6 md:px-8` (mobil base, sonra büyüt)
- Sabit piksel genişlik YASAK: `w-96`, `w-64` → responsive alternatif kullan
- Her yeni bileşen iPhone SE (375px) ve iPhone 14 (390px)'de test edilmeli

### Zorunlu Pratikler

| Yapma | Yap |
|-------|-----|
| `px-8` (sabit) | `px-4 sm:px-6 md:px-8` |
| `w-96` (sabit) | `w-full max-w-sm sm:w-96` |
| `text-4xl` (sabit) | `text-2xl sm:text-3xl md:text-4xl` |
| `hidden md:flex` (sadece gizle) | Hamburger menü alternatifi ekle |
| `grid-cols-7` (sabit kolon) | Mobile'da alternatif göster |
| Absolute positioned element negatif offset | Ana kapsayıcıya `overflow-x-hidden` ekle |

### Navigation Kuralı
- Navbar'da link gizleme (`hidden md:flex`) varsa hamburger menü zorunlu
- Dashboard sidebar mobilde overlay davranışı göstermeli (içeriğin üstüne binmemeli)
- Sidebar açıkken arka plan overlay + dışarı tıklayınca kapan

### Breakpoint Rehberi
```
Base (0px+)   → Mobil telefon (375-430px)
sm (640px+)   → Büyük telefon / küçük tablet
md (768px+)   → Tablet
lg (1024px+)  → Laptop
xl (1280px+)  → Desktop
```

---

## Mobil Fix Planı (Devam Eden)

Aşağıdaki dosyalar mobil düzeltme bekliyor:

| Öncelik | Dosya | Sorun |
|---------|-------|-------|
| CRITICAL | `frontend/src/components/layout/Navbar.tsx` | Hamburger menü yok |
| CRITICAL | `frontend/src/app/dashboard/layout.tsx` | Sidebar mobile overlay değil, arama `w-96` |
| HIGH | `frontend/src/app/layout.tsx` | Viewport meta tag eksik |
| HIGH | `frontend/src/app/dashboard/tasks/page.tsx` | Kanban yatay, mobilde dikey olmalı |
| HIGH | `frontend/src/app/dashboard/journal/page.tsx` | `grid-cols-7` takvim sığmıyor |
| MEDIUM | `frontend/src/app/page.tsx` | `px-8`, tipografi küçülmüyor, floating elementler overflow |
| MEDIUM | `frontend/src/app/dashboard/notes/page.tsx` | `px-8` sabit padding |
| MEDIUM | `frontend/src/app/dashboard/projects/page.tsx` | `px-8` sabit padding |
| MEDIUM | `frontend/src/app/dashboard/page.tsx` | `p-8` sabit padding |

### Dokunulmayacak (Zaten İyi)
- `EditorCanvas.tsx` → responsive margin var
- Modal bileşenleri → `max-w-md` ile çalışıyor
- Dashboard stats grid → `grid-cols-2 lg:grid-cols-4` doğru
- Chart bileşeni → `ResponsiveContainer` kullanıyor

---

## Doğrulama Adımları
1. Chrome DevTools → iPhone SE (375px) ile test
2. Yatay scroll çubuğu = hata, düzeltilmeli
3. Navigasyon erişilebilir olmalı (hamburger veya bottom nav)
4. Tüm buton/link touch target min 44x44px olmalı
