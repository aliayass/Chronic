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
- **RefreshTokens:** Oturumlar. Ham refresh token değil yalnızca SHA-256 özeti (`TokenHash`, benzersiz), rotation zinciri (`FamilyId`), istemci tipi (`web`/`mobile`), `ExpiresAt`, iptal bilgisi (`RevokedAt`, `RevokedReason`, `ReplacedByTokenHash`) ve `UserAgent`. Kullanıcı silinince cascade silinir.
- **Projects:** Kullanıcının yürüttüğü projeler.
- **TaskItems:** Görevler. Sahibi `UserId`; `ProjectId` opsiyonel — boşsa görev **Gelen kutusu**ndadır. Silinmiş (soft delete) projenin görevleri listelerde görünmez. Görev `PATCH /api/tasks/{id}/project` (`{ "projectId": "<guid>" | null }`) ile projeler ve Gelen kutusu arasında taşınır.
- **Notes:** Teknik notlar (TipTap JSON içerik, kategori, virgülle ayrılmış etiketler, sabitleme). Etiketler ayrı tablo değil, not üzerinde metin alanıdır.
- **Journals:** Günlük teknik ve kişisel kayıtlar.
- **DictionaryTerms:** Kullanıcı başına teknik terimler sözlüğü (`UserId`). `UserId` boş olan eski kayıtlar herkese salt okunur **ortak** terimdir.

---

## 4. Kimlik Doğrulama ve Güvenlik

- **Token modeli:** Kısa ömürlü **access token** (JWT, `Jwt:ExpiresInMinutes`, varsayılan 15 dk) + uzun ömürlü, döndürülen (rotating) **refresh token** (64 rastgele bayt, base64url; `Jwt:RefreshTokenDays`, varsayılan 30 gün). API hem web (Next.js) hem mobil (Expo/React Native) istemciye hizmet eder.
- **İstemci tipi:** `X-Client: mobile` başlığı (büyük/küçük harf duyarsız) → **mobil**; diğer her şey → **web**.

  | | Web | Mobil (`X-Client: mobile`) |
  | :--- | :--- | :--- |
  | Refresh token nerede? | `chronic_rt` çerezi — `HttpOnly`, `SameSite=Strict`, `Path=/api/auth`, `Max-Age` = refresh ömrü, `Secure` = `Auth:RefreshCookie:Secure` (varsayılan `true`, Development'ta `false`) | JSON gövdesinde `refreshToken` (cihazda SecureStore vb. ile saklanmalı) |
  | Yanıttaki `refreshToken` | `null` | token değeri |
  | refresh/logout'ta token kaynağı | çerez (gövde opsiyonel) | gövde: `{ "refreshToken": "..." }` |

- **Yanıt şekli** (login/register/refresh): `{ accessToken, accessTokenExpiresAt (ISO-8601 UTC, JWT exp), refreshToken | null, email, fullName }`.
- **Uçlar** (`/api/auth/...`):
  - `POST register` (201), `POST login` (200): oturum açar; hata davranışı aynı (genel "E-posta veya şifre hatalı." mesajı, hesap kilidi, mevcut e-postada 400).
  - `POST refresh`: token kaynağı gövdedeki `refreshToken` doluysa o, değilse `chronic_rt` çerezi. Geçerliyse token döndürülür (eskisi iptal, aynı ailede yenisi) → 200. Eksik/bilinmeyen/süresi dolmuş/iptal edilmiş token, kilitli veya silinmiş kullanıcı → 401 `{ "error": "Oturum süresi doldu. Lütfen tekrar giriş yapın." }` (web'de çerez silinir).
  - `POST logout` (anonim erişilebilir): aynı token kaynakları; token bulunursa iptal edilir, çerez her durumda silinir → 204.
  - `GET me` (`[Authorize]`): `{ email, fullName }`.
  - `POST change-password` (`[Authorize]`, `auth` politikası): `{ currentPassword, newPassword }`. Mevcut şifre yanlışsa 400 "Mevcut şifre hatalı.". Başarılıysa kullanıcının tüm refresh token'ları iptal edilir ve **bu istemci için yeni oturum** döner (login yanıtıyla aynı şekil; web'de yeni çerez).
- **Rotation ve yeniden kullanım tespiti:** Her refresh'te eski token `rotated` olarak iptal edilir. Döndürülmüş bir token `Jwt:RefreshReuseGraceSeconds` (varsayılan 30 sn) içinde tekrar gelirse (mobilde kaybolan yanıt sonrası yeniden deneme, web'de yarışan sekmeler) aynı ailede yeni token verilir — aile bu arada çıkış/şifre sıfırlama/yeniden kullanım tespitiyle kapatılmadıysa. Pencere dışında ya da başka sebeple iptal edilmiş bir token gelirse ailenin tüm aktif token'ları `reuse-detected` ile iptal edilir ve 401 döner.
- **Şifre sıfırlama** kullanıcının tüm aktif refresh token'larını (`password-reset`) iptal eder; tüm cihazlarda yeniden giriş gerekir.
- **Şifre kuralları:** en az 8 karakter, küçük harf, büyük harf ve rakam (sembol zorunlu değil). Identity hata mesajları Türkçedir (`Persistence/Identity/TurkishIdentityErrorDescriber.cs`); istemci aynı kuralları `src/lib/account.ts` → `passwordProblems()` ile önceden kontrol eder.
- **Rate limiting:** register/login/forgot/reset `auth` politikası (IP başına 10/dk); refresh/logout/me `session` politikası (IP başına 60/dk) — refresh `auth` kotasını tüketmez.
- **AuthContext (Frontend):** Giriş yapan kullanıcının durumu frontend tarafında bir Context provider ile tüm uygulamaya dağıtılır.
- **Validation:** 
  - *Frontend:* E-posta formatı, şifre uzunluğu ve zorunlu alanlar `useEffect` ve state bazlı doğrulanır.
  - *Backend:* Auth DTO'larında DataAnnotations (`[Required]`, `[EmailAddress]`, uzunluk sınırları); `[ApiController]` geçersiz isteği otomatik 400 ile reddeder.
- **Ek önlemler:** CORS allowlist, rate limiting, hesap kilitleme, güvenlik başlıkları. Ayrıntı ve sır yönetimi için bkz. [`SECURITY.md`](../SECURITY.md).

---

## 5. API Modülleri (Endpoints)

| Modül | Açıklama |
| :--- | :--- |
| `/api/Auth` | Kayıt, giriş, `refresh`, `logout`, `me`, şifre sıfırlama (bkz. bölüm 4). |
| `/api/Account` | Hesap: `GET` / `PUT` profil (`{ firstName, lastName }`; e-posta değiştirilemez), `GET export` (tüm silinmemiş içerik JSON), `DELETE` (`{ password }` gövdesiyle; kullanıcı ve sahip olduğu tüm satırlar — soft-delete edilmişler dahil — tek işlemde kalıcı silinir, çerez temizlenir → 204; yanlış şifre 400). |
| `/api/Dashboard` | İstatistikler ve genel bakış verileri. |
| `/api/Projects` | Proje CRUD işlemleri (listele, oluştur, `PUT` güncelle, `DELETE` sil). |
| `/api/Tasks` | Görev yönetimi ve durum güncellemeleri. |
| `/api/Notes` | Zengin içerikli not yönetimi; `GET {id}` tek not (yalnızca sahibi, yoksa 404). `POST {id}/share` herkese açık bağlantı açar (idempotent; nota `shareToken` yazılır), `DELETE {id}/share` kapatır (anahtar silinir, yeniden paylaşımda yeni anahtar). |
| `/api/Shared` | **Anonim**: `GET {token}` paylaşılan notun `{ title, content, category, updatedAt }` görünümü — yazar/ID içermez, `Cache-Control: no-store`, `session` rate limit'i; paylaşım kapalı/not silinmiş/anahtar yanlış → 404. Web sayfası: `/s/{token}` (`noindex`, `no-referrer`). |
| `/api/Search` | Global arama: `GET ?q=` (2–100 karakter) `&limit=` (tür başına 1–20, varsayılan 5). Notlar, görevler, günlük, projeler ve sözlükte (ortak terimler dahil) büyük/küçük harf duyarsız arar → `[{ type: note|task|journal|project|term, id, title, snippet, updatedAt, projectId? }]`. TipTap JSON içerik düz metne çevrilerek eşleştirilir (JSON anahtarları eşleşmez); `snippet` eşleşmenin çevresidir. |
| `/api/Journals` | Günlük girişleri (listele, oluştur, `PUT` güncelle, `DELETE` sil). |
| `/api/Dictionary` | Kullanıcının sözlüğü: listele (kendi + ortak terimler, `isShared`), oluştur, `PUT`/`DELETE {id}` (yalnızca sahibi; ortak veya başkasının terimi → 404). |
| `/api/AI` | OpenAI destekli özetleme (`summarize`), kod açıklama (`explain-code`), etiket önerisi (`suggest-tags`) ve günün özeti (`daily-recap`). |

### Hata yanıtları (web + mobil sözleşmesi)

Tüm hata yanıtları RFC 7807 **`ProblemDetails`** biçimindedir (`Content-Type: application/problem+json`):

```json
{ "type": "...", "title": "Bulunamadı", "status": 404, "detail": "Kullanıcıya gösterilecek mesaj", "instance": "/api/...", "traceId": "..." }
```

- `title` genel sınıftır (Geçersiz istek, Yetkisiz, Bulunamadı, Çok fazla istek, Dış servis hatası, Servis kullanılamıyor, Sunucu hatası, Doğrulama hatası); kullanıcıya **`detail`** gösterilir.
- Doğrulama hatalarında (`400`, `title: "Doğrulama hatası"`) alan bazlı **Türkçe** mesajlar `errors` içindedir; anahtarlar JSON gövdesiyle aynı **camelCase**: `{ "errors": { "email": ["Geçerli bir e-posta adresi girin."] } }`. Bozuk JSON'da yalnızca ilgili alan (`term`) ya da `body` anahtarı döner; iç tip adları sızmaz. Mesaj şablonları ve alan adlarının Türkçe karşılıkları: `WebAPI/Validation/TurkishValidation.cs` (yeni DTO alanı eklerken sözlüğe ekleyin).
- AI uçları: sağlayıcı/ağ hatasında `502` ("AI servisine şu an ulaşılamıyor..."), sunucuda API anahtarı yoksa `503` ("AI özelliği sunucuda yapılandırılmamış."). Başarılı yanıt her zaman `200 { "result": "..." }`; hata metni artık `result` içinde dönmez. `GET /api/ai/daily-recap` AI başarısız olsa da sayıları `200` ile döner, `summary` alanında mesaj olur.
- `429` (rate limit) ve `500` dahil her durumda aynı biçim; production'da 500 `detail`'i genel mesajdır, ayrıntı yalnızca loglarda. `traceId` log eşleştirmesi içindir.
- Web istemcisi mesajı `src/lib/problem.ts` → `problemMessage()` ile okur (mobil ile paylaşılacak).

---

## 6. Frontend Yapısı

Next.js 15+ **App Router** mimarisi kullanılmaktadır:

- **src/app/(auth):** Giriş ve Kayıt sayfaları.
- **src/app/dashboard:** Ana uygulama arayüzü ve modüller (notlar, görevler, projeler, günlük, sözlük).
- **src/components/search/GlobalSearch.tsx:** Üst çubuktaki arama — sayfayı filtreler ve `/api/search` sonuçlarını gruplu listeler (Ctrl/Cmd+K, ok tuşları, Enter, Esc). Saf mantık `src/lib/search.ts`.
- **src/app/dashboard/settings:** Hesap ayarları (profil, şifre, verileri indir, hesabı sil).
- **src/app/privacy:** Gizlilik sayfası (hangi veri saklanır, AI'a ne gider).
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

---
*Son Güncelleme: 3 Aralık 2026*
