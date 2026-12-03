# Chronic - Teknik Dökümantasyon 📚

Bu döküman, **Chronic** projesinin mimarisini, veritabanı yapısını, backend ve frontend işleyişini detaylı bir şekilde açıklar.

---

## 1. Proje Genel Bakış
Chronic, kullanıcıların bilgilerini, günlüklerini ve projelerini tek bir merkezden yönetebilmeleri için tasarlanmış bir platformdur. Clean Architecture prensipleriyle geliştirilmiş bir .NET backend ve modern bir Next.js frontend'den oluşur.

## 2. Sistem Mimarisi (Clean Architecture)

Backend projesi 4 ana katmandan oluşur:

### A. Core (Çekirdek)
- **Domain:** Veritabanı tablolarını temsil eden Entity'ler (`BaseEntity`'den türetilir) ve temel kurallar yer alır.
- **Application:** İş mantığının (Business Logic) yer aldığı katmandır. MediatR kütüphanesi kullanılarak **CQRS (Command Query Responsibility Segregation)** deseni uygulanmıştır.
  - *Commands:* Yazma/Güncelleme işlemleri (örn: `LoginCommand`, `RegisterCommand`).
  - *Queries:* Okuma işlemleri.
  - *DTOs:* Veri transfer nesneleri.

### B. Infrastructure (Altyapı)
- **Persistence:** Veritabanı erişim katmanıdır. `DbContext` (EF Core) ve Repository implementasyonları buradadır. Kimlik doğrulama (Identity) ve JWT servisleri de bu katmanda yer alır.
- **Infrastructure:** AI entegrasyonu (OpenAI) veya e-posta servisi gibi harici sistemlerle iletişim kuran servisleri barındırır.

### C. Presentation (Sunum)
- **WebAPI:** Dış dünyaya açılan REST API uç noktalarını (Endpoints) barındırır.
  - *Controllers:* Auth, Projects, Tasks, Notes, AI, Dashboard gibi modüllere ayrılmıştır.

---

## 3. Veritabanı Yapısı ve İlişkiler

Veritabanı olarak **Neon Serverless PostgreSQL** kullanılmaktadır. Ana tablolar ve görevleri:

- **Users (Identity):** Kullanıcı bilgileri ve şifreler.
- **Projects:** Kullanıcının yürüttüğü projeler.
- **TaskItems:** Projelere bağlı görevler (1 Proje -> N Görev).
- **Notes:** Hiyerarşik teknik notlar (Parent/Child desteği ile).
- **Journals:** Günlük teknik ve kişisel kayıtlar.
- **BlogPosts:** Teknik yazılar. Taslak/yayında durumu (`IsPublished`, `PublishedAt`), benzersiz `Slug`, özet, etiketler, kapak görseli ve okunma sayısı (`ViewCount`) tutar.
- **DictionaryTerms:** Teknik terimler sözlüğü.
- **Tags:** Notlara veya projelere atanabilen etiketler.

---

## 4. Kimlik Doğrulama ve Güvenlik

- **JWT (JSON Web Token):** Kullanıcı girişi sonrası backend tarafından bir `AccessToken` üretilir.
- **AuthContext (Frontend):** Giriş yapan kullanıcının durumu frontend tarafında bir Context provider ile tüm uygulamaya dağıtılır.
- **Validation:** 
  - *Frontend:* E-posta formatı, şifre uzunluğu ve zorunlu alanlar `useEffect` ve state bazlı doğrulanır.
  - *Backend:* Auth DTO'larında DataAnnotations (`[Required]`, `[EmailAddress]`, uzunluk sınırları); `[ApiController]` geçersiz isteği otomatik 400 ile reddeder.
- **Ek önlemler:** CORS allowlist, rate limiting, hesap kilitleme, güvenlik başlıkları. Ayrıntı ve sır yönetimi için bkz. [`SECURITY.md`](../SECURITY.md).

---

## 5. API Modülleri (Endpoints)

| Modül | Açıklama |
| :--- | :--- |
| `/api/Auth` | Giriş (Login), Kayıt (Register) ve Token işlemleri. |
| `/api/Dashboard` | İstatistikler ve genel bakış verileri. |
| `/api/Projects` | Proje CRUD işlemleri (listele, oluştur, `PUT` güncelle, `DELETE` sil). |
| `/api/Tasks` | Görev yönetimi ve durum güncellemeleri. |
| `/api/Notes` | Zengin içerikli not yönetimi. |
| `/api/Journals` | Günlük girişleri (listele, oluştur, `PUT` güncelle, `DELETE` sil). |
| `/api/Dictionary` | Ortak teknik terimler sözlüğü (listele, oluştur). |
| `/api/AI` | OpenAI destekli özetleme (`summarize`), kod açıklama (`explain-code`), etiket önerisi (`suggest-tags`) ve günün özeti (`daily-recap`). |
| `/api/Blog` | Blog yazıları (aşağıya bakın). |

### Blog uçları

| Metot | Yol | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| GET | `/api/blog` | Herkese açık | Yayınlanmış yazılar (içerik gövdesi olmadan). |
| GET | `/api/blog/slug/{slug}` | Herkese açık | Yayınlanmış yazı; her çağrı okunma sayısını 1 artırır. Yoksa 404. |
| GET | `/api/blog/mine` | Oturum | Kullanıcının tüm yazıları (taslaklar dahil). |
| GET | `/api/blog/mine/{id}` | Sahibi | Editör için tek yazı. |
| POST | `/api/blog` | Oturum | Yeni yazı. `slug` boşsa başlıktan üretilir; çakışırsa `-2`, `-3` eklenir. |
| PUT | `/api/blog/{id}` | Sahibi | Başlık/içerik/özet/etiket/kapak/slug günceller. Slug yalnızca açıkça değiştirilirse değişir. |
| PATCH | `/api/blog/{id}/publish` | Sahibi | `{ "isPublished": true/false }` — yayınla / taslağa al. İlk yayın tarihi korunur. |
| DELETE | `/api/blog/{id}` | Sahibi | Soft delete (yayından da kalkar). |

Doğrulama hataları 400 (`{ message }`), başkasına ait veya olmayan yazı 404 döner.

---

## 6. Frontend Yapısı

Next.js 15+ **App Router** mimarisi kullanılmaktadır:

- **src/app/(auth):** Giriş ve Kayıt sayfaları.
- **src/app/dashboard:** Ana uygulama arayüzü ve modüller (`dashboard/blog`: yazı listesi, `new` ve `[id]` editörleri).
- **src/app/blog:** Herkese açık blog listesi ve `blog/[slug]` okuma sayfası.
- **src/components/ui:** Shadcn/ui tabanlı tekrar kullanılabilir bileşenler.
- **src/context:** Global durum yönetimi (AuthContext).
- **src/lib:** Axios instance ve yardımcı araçlar (`api.ts`, `utils.ts`).

---

## 7. Geliştirme ve Çalıştırma Akışı

1. **Docker Altyapısı:** `docker-compose.yml` dosyası .NET API'yi paketler (veritabanı Neon üzerinde).
2. **Migrations:** Veritabanı değişiklikleri EF Core üzerinden yönetilir. Development'ta API açılışında bekleyen migration'lar otomatik uygulanır (`Database:AutoMigrate`); production'da elle uygulanır. Ayrıntılı akış: [MIGRATIONS.md](MIGRATIONS.md).
   `dotnet ef` sürümü repo kökündeki `dotnet-tools.json` ile sabittir. Bağlantı dizesi `dotnet user-secrets`'tan okunur (aşağıya bakın):
   ```powershell
   dotnet tool restore                      # repo kökünde, ilk seferde
   cd Backend
   $env:ASPNETCORE_ENVIRONMENT = "Development"   # user-secrets yalnızca Development'ta yüklenir
   dotnet ef database update -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
   ```
   Yeni migration: `dotnet ef migrations add <Ad> -p src/Infrastructure/Persistence -s src/Presentation/WebAPI` (yine `Backend` içinde).
3. **Environment Variables:**
   - `.env.local` (Frontend): yalnızca API adresi (`NEXT_PUBLIC_API_URL`). Tarayıcıya giden `NEXT_PUBLIC_*` değişkenlerine **asla** sır (API anahtarı) koyma.
   - Backend sırları repoya yazılmaz; `appsettings*.json` içinde sadece boş/örnek değerler durur.
     - Docker ile: kök dizindeki `.env.example`'ı `.env` olarak kopyala ve doldur (`docker-compose.yml` bunları okur).
     - Yerelde `dotnet run` ile: `dotnet user-secrets` kullan:
       ```bash
       cd Backend/src/Presentation/WebAPI
       dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Password=..."
       dotnet user-secrets set "Jwt:SecretKey" "<en az 32 karakterlik rastgele değer>"
       dotnet user-secrets set "AI:OpenAI:ApiKey" "sk-..."
       dotnet user-secrets set "Resend:ApiKey" "re_..."
       ```
   - API, `Jwt:SecretKey` boşsa veya 32 karakterden kısaysa açılmaz.
   - Not editöründeki AI sohbeti `POST /api/AI/chat` üzerinden backend'e gider; OpenAI anahtarı sadece sunucudadır.

---

## 8. Proje Durumu ve Gelecek Planları

Proje şu an **MVP (Minimum Viable Product)** aşamasındadır. Gelecekte eklenecek özellikler:
- AI destekli kod analizi.
- PDF formatında teknik dökümantasyon çıktısı alma.
- Gerçek zamanlı bildirimler (SignalR).

---
*Son Güncelleme: 3 Aralık 2026*
