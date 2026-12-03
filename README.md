# Chronic

Düzenli çalışmak isteyen herkes için notlar, projeler, görevler ve günlük rutinleri tek platformda toplayan modern bir üretkenlik uygulaması.

> [!WARNING]
> **Proje Durumu:** Aktif geliştirme aşamasında (Work in Progress). Bazı modüller henüz tamamlanmadı, ayrıntılar için [Yol Haritası](#-yol-haritası)'na bakın.

## ✨ Özellikler

- **Dashboard:** Görev, not ve proje özetleri, 7/14/30 günlük aktivite grafikleri (Recharts).
- **Notlar:** TipTap tabanlı zengin metin editörü, kategori, etiket ve sabitleme (pin).
- **Görevler:** Sürükle bırak Kanban panosu (dnd-kit), öncelik ve son tarih.
- **Projeler:** Proje oluşturma ve projeye bağlı görev listeleri.
- **Günlük:** Ruh hali ile günlük kayıtları.
- **Yapay Zekâ:** Kod açıklama, özetleme, etiket önerisi ve günlük özet (OpenAI).
- **Kimlik Doğrulama:** JWT ile giriş/kayıt, e-posta ile şifre sıfırlama (Resend).

## 🚀 Teknoloji Yığını

### Backend
- **Framework:** .NET 8 (ASP.NET Core Web API)
- **Mimari:** Clean Architecture (Domain, Application, Infrastructure, Persistence, WebAPI)
- **CQRS:** MediatR
- **Veritabanı:** PostgreSQL (Neon) + Entity Framework Core 8 + ASP.NET Core Identity
- **Cache:** Redis (StackExchange.Redis)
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
│   │   ├── Infrastructure/Infrastructure/   # JWT, Redis, OpenAI, e-posta servisleri
│   │   ├── Infrastructure/Persistence/      # DbContext, repository'ler, migration'lar
│   │   └── Presentation/WebAPI/             # Controller'lar, middleware, Program.cs
│   └── tests/Chronic.Tests/                 # xUnit testleri
├── frontend/                                # Next.js uygulaması
├── docker-compose.yml                       # API + Redis
├── docs/                                    # Teknik doküman (DOCUMENTATION.md) ve tasarım prompt'ları
├── .github/                                 # CI, Dependabot
└── SECURITY.md                              # Güvenlik politikası ve sır yönetimi
```

## 🛠️ Kurulum

### Ön Gereksinimler
- Docker Desktop
- .NET 8 SDK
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

Docker olmadan çalıştırmak için Redis'i ayrıca başlatıp şunu kullanabilirsiniz:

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

> `Backend/Chronic.slnx` dosyası .NET 9.0.200 veya daha yeni bir SDK gerektirir. .NET 8 SDK ile projeleri doğrudan (`dotnet build Backend/src/Presentation/WebAPI`) derleyin.

## 📅 Yol Haritası
- [x] Dashboard ve aktivite grafikleri
- [x] JWT kimlik doğrulama ve şifre sıfırlama
- [x] Neon PostgreSQL entegrasyonu
- [x] Notlar, görevler (Kanban), projeler ve günlük modülleri
- [x] Backend birim testleri (temel kapsam)
- [ ] Blog sayfasının yayına alınması (backend hazır, arayüz "Yakında")
- [ ] Sözlük (Dictionary) modülü arayüzü
- [ ] Günlük ve projeler için düzenleme/silme
- [ ] Görev uç noktalarına sahiplik kontrolü
- [ ] Gerçek zamanlı bildirimler (SignalR)

---
*Bu proje üretkenliği ve paylaşımı merkezine alan herkese açık bir platform olarak geliştirilmektedir.*
