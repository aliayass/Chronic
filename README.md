# Chronic

Mühendisler için kişisel çalışma defteri: teknik notlar, görevler, projeler ve günlük tek yerde; AI ile özetleme, kod açıklama, etiketleme ve günlük değerlendirmesi.

> [!WARNING]
> **Proje Durumu:** Aktif geliştirme aşamasında (Work in Progress). Bazı modüller henüz tamamlanmadı, ayrıntılar için [Yol Haritası](#-yol-haritası)'na bakın.

## ✨ Özellikler

- **Dashboard:** Görev, not ve proje özetleri, 7/14/30 günlük aktivite grafikleri (Recharts).
- **Notlar:** TipTap tabanlı zengin metin editörü, kategori, etiket ve sabitleme (pin).
- **Görevler:** Sürükle bırak Kanban panosu (dnd-kit), öncelik ve son tarih.
- **Projeler:** Proje oluşturma ve projeye bağlı görev listeleri.
- **Günlük:** Ruh hali ile günlük kayıtları; AI değerlendirmesi ve otomatik etiketler.
- **Sözlük:** Kişisel teknik terimler sözlüğü.
- **Yapay Zekâ:** Kod açıklama, özetleme, etiket önerisi ve günlük özet (OpenAI).
- **Kimlik Doğrulama:** JWT ile giriş/kayıt, e-posta ile şifre sıfırlama (Resend).

## 🚀 Teknoloji Yığını

### Backend
- **Framework:** .NET 10 LTS (ASP.NET Core Web API)
- **Mimari:** Clean Architecture (Domain, Application, Infrastructure, Persistence, WebAPI)
- **CQRS:** MediatR
- **Veritabanı:** PostgreSQL (Neon) + Entity Framework Core 10 + ASP.NET Core Identity
- **E-posta:** Resend
- **Test:** xUnit + EF Core InMemory

### Frontend
- **Framework:** Next.js 16 (App Router, Turbopack) + React 19
- **Dil:** TypeScript
- **Stil:** Tailwind CSS 4
- **Editör:** TipTap 3
- **Animasyon:** Framer Motion
- **Grafikler:** Recharts
- **Sürükle bırak:** dnd-kit
- **İkonlar:** Lucide React
- **Bildirimler:** Sonner

## 📁 Proje Yapısı

```
Chronic/
├── Backend/
│   ├── src/
│   │   ├── Core/Domain/                     # Entity'ler
│   │   ├── Core/Application/                # MediatR komut/sorguları, DTO'lar, arayüzler
│   │   ├── Infrastructure/Infrastructure/   # JWT, OpenAI, e-posta servisleri
│   │   ├── Infrastructure/Persistence/      # DbContext, repository'ler, migration'lar
│   │   └── Presentation/WebAPI/             # Controller'lar, middleware, Program.cs
│   └── tests/Chronic.Tests/                 # xUnit testleri
├── frontend/                                # Next.js uygulaması
├── docker-compose.yml                       # API
├── docs/                                    # Teknik doküman, yol haritası (ROADMAP.md), tasarım prompt'ları
├── .github/                                 # CI, Dependabot
└── SECURITY.md                              # Güvenlik politikası ve sır yönetimi
```

## 🛠️ Kurulum

### Ön Gereksinimler
- Docker Desktop
- .NET 10 SDK (sürüm `global.json` ile sabit)
- Node.js 20.9 veya üstü (Next.js 16 gereksinimi)
- Bir PostgreSQL veritabanı (ör. Neon)

### 1. Ortam değişkenleri
Kök dizindeki örnek dosyayı kopyalayıp kendi değerlerinizle doldurun:

```bash
cp .env.example .env
```

| Değişken | Açıklama |
| :--- | :--- |
| `POSTGRES_CONNECTION_STRING` | PostgreSQL bağlantı cümlesi |
| `JWT_SECRET_KEY` | En az 32 karakterlik gizli anahtar |
| `JWT_ISSUER`, `JWT_AUDIENCE` | JWT issuer/audience değerleri |
| `OPENAI_API_KEY` | Backend'in yapay zekâ özellikleri için |
| `RESEND_API_KEY`, `RESEND_FROM_ADDRESS` | Şifre sıfırlama e-postaları için |
| `APP_FRONTEND_URL` | Frontend adresi: e-posta bağlantıları ve CORS izni için |
| `CORS_ALLOWED_ORIGINS` | (Opsiyonel) API'ye erişebilecek ek origin'ler, virgülle ayrılmış |

> Gizli anahtarları asla `appsettings*.json` dosyalarına yazıp commit etmeyin. Yerelde `.env` veya `dotnet user-secrets` kullanın.

### 2. Backend'i Docker ile çalıştırma (önerilen)

```bash
docker-compose up -d --build
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

Docker olmadan çalıştırmak için (sırlar `dotnet user-secrets` ile, bkz. `SECURITY.md`):

```bash
dotnet run --project Backend/src/Presentation/WebAPI
```

Bu durumda API `http://localhost:5265` adresinde açılır.

### 3. Frontend'i çalıştırma

```bash
cd frontend
npm install
npm run dev
```

- Frontend: `http://localhost:3000`
- Frontend, `/api/*` isteklerini backend'e yönlendirir. Varsayılan hedef `http://localhost:5000`'dir. Backend'i Docker olmadan çalıştırıyorsanız `frontend/.env.local` dosyasına `BACKEND_URL=http://localhost:5265` ekleyin.

## ✅ Test ve Kod Kalitesi

```bash
# Backend testleri
dotnet test Backend/tests/Chronic.Tests

# Frontend lint, tip kontrolü ve build
cd frontend
npm run lint
npx tsc --noEmit
npm run build
```

> EF Core CLI (`dotnet ef`) repo içinde sabitlenmiştir: ilk kez kullanmadan önce kök dizinde `dotnet tool restore` çalıştırın.

## 📅 Yol Haritası
Güncel plan, tamamlananlar ve sıradaki işler: **[docs/ROADMAP.md](docs/ROADMAP.md)**.
Mobil uygulama (iOS/Android, Expo) stratejisi: **[docs/MOBILE.md](docs/MOBILE.md)**.

---
*Bu proje üretkenliği ve paylaşımı merkezine alan herkese açık bir platform olarak geliştirilmektedir.*
