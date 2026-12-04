# Chronic — Yol Haritası

Durum işaretleri: `[x]` tamamlandı · `[ ]` yapılacak. Her madde ayrı PR olarak ilerler; PR'lar CI (Backend, Frontend, gitleaks) yeşil olmadan merge edilmez.

## Faz 0 — Düzen

- [x] Sızan secret'lar geçmişten temizlendi, anahtarlar yenilendi
- [x] Güvenlik sertleştirmesi (#9): CORS allowlist, rate limiting, hesap kilidi, güvenlik başlıkları, gitleaks CI, Dependabot
- [x] ~~Blog: yayınlama, slug, public okuma sayfaları (#6)~~ — Faz 2.5'te kaldırıldı
- [x] Eksik ekranlar: proje düzenleme, sözlük, günün özeti, günlük güncelleme API'si (#4)
- [x] Günlük: tam ekran editör + düzenleme + AI değerlendirme/etiket (#10)
- [x] Kullanılmayan Redis ve FluentValidation kaldırıldı
- [x] GitHub: ölü branch'ler silindi, `main` koruması (PR + 3 CI kontrolü zorunlu), secret scanning + push protection + Dependabot security updates
- [x] Yerel ortam: eski `bmg_*` container'ları ve imajı kaldırıldı, eski checkout arşivlendi (push kapalı)
- [ ] Yerel ortam: sırlar `dotnet user-secrets`'ta, Neon'a migration'lar uygulandı, uçtan uca test

## Faz 1 — Teknik temel

- [x] **npm güvenlik açıkları** (#17) — next 16.4.6, axios, TipTap 3.35 ve dolaylı paketler güncellendi; `npm audit` 57 → 0.
- [x] **.NET 8 → .NET 10 (LTS)** — .NET 8 desteği Kasım 2026'da bitti. `*.csproj`, NuGet paketleri, `Backend/Dockerfile` imajları, CI `setup-dotnet`.
- [x] **Migration akışı** (#15) — runbook (`docs/MIGRATIONS.md`), Development'ta açılışta otomatik `Migrate()`; production'da elle/CI adımıyla.
- [x] **Entegrasyon testleri** (#16) — `WebApplicationFactory` ile: auth (kilit, genel hata mesajı), her controller için sahiplik (Notes/Projects/Tasks/Journals/Blog), rate limit (429).
- [x] **Frontend testleri** (#18) — Vitest + Testing Library: `lib/ai.ts`, `parseJournalContent`, onay diyaloğu; CI'da `npm test`.

## Faz 2 — Kimlik doğrulama

- [x] **Refresh token (web + mobil)** (#37, #21) — refresh token DB'de hash'li ve rotasyonlu (yeniden kullanımda aile iptali, 30 sn tolerans); `POST /api/auth/refresh`, `logout`, `GET /api/auth/me`. Web: httpOnly cookie, access token bellekte, `localStorage` kaldırılır, axios 401'de sessiz refresh. Mobil: `X-Client: mobile` → refresh token gövdede ([MOBILE.md](MOBILE.md)).
- [x] **Sözlük sahipliği** (#39) — karar: **kullanıcı başına sözlük** (`UserId` + migration). Sahipsiz mevcut terimler herkese salt okunur "ortak" terim olarak kalır.

## Faz 2.5 — Ürün odağı (web'i tamamlama)

Karar: Chronic **kişisel bir mühendislik çalışma defteri**dir — teknik notlar, görevler/projeler, günlük ve AI yardımı. Bu amaca hizmet etmeyen ya da çalışmayan her şey çıkarılır, eksik temel özellikler eklenir.

- [x] **Blog kaldırıldı** — herkese açık çok yazarlı blog, kişisel defter amacından sapıyordu (moderasyon/spam/hukuki sorumluluk, not editörünün kopyası, mobil için ek yük). Mevcut yazılar yazarlarının notlarına `Blog` kategorisiyle taşındı (migration `RemoveBlogAndTags`). Paylaşım ihtiyacı aşağıdaki "notu paylaş" ile karşılanır.
- [x] Kullanılmayan `Tags` tablosu, çalışmayan SignalR hub'ı ve sahte bildirim zili kaldırıldı; kullanılmayan paketler (`react-syntax-highlighter`, `@dnd-kit/sortable`, `@dnd-kit/utilities`) çıkarıldı.
- [x] Ana sayfa dürüstleştirildi — sahte kullanıcı sayısı/puan, fiyatlandırma planları, olmayan özellikler ve ölü linkler kaldırıldı; gizlilik sayfası eklendi.
- [x] **Projesiz görevler** ("Gelen kutusu") — `TaskItem.UserId` ile doğrudan sahiplik, `ProjectId` opsiyonel; `PATCH /api/tasks/{id}/project` ile taşıma; Kanban'da proje filtresi.
- [x] **Hesap ayarları** — ad/soyad, şifre değiştirme (diğer oturumlar kapanır), verilerimi indir (JSON), hesabı ve tüm verileri kalıcı sil; kayıttan sonra otomatik giriş; Türkçe şifre kuralı hataları; şifre içeren formlar JS yüklenmeden gönderilirse şifre URL'ye düşmesin diye `method="post"`.
- [x] **Global arama** — `GET /api/search`: notlar, görevler, günlük, projeler, sözlük; üst çubukta gruplu sonuç listesi (Ctrl+K, klavyeyle gezinme). `GET /api/notes/{id}` — not sayfası artık tüm notları çekmiyor. Not editörü açılır açılmaz notu kaydediyordu (StrictMode'da ilk-render bayrağı); düzeltildi.
- [x] **Notu paylaş** — not başlığındaki paylaş düğmesi: 24 bayt rastgele anahtarlı salt okunur `/s/{token}` bağlantısı; istenince kapatılır (eski bağlantı 404), arama motorlarına kapalı (migration `AddNoteSharing`).

## Faz 3 — Ürün ve yayın

- [ ] Deploy hedefi (API ve frontend barındırma) + production yapılandırması (HSTS, CORS origin'leri, ortam değişkenleri)
- [ ] **Proxy arkasında gerçek istemci IP'si** — web istekleri Next `/api` rewrite'ı üzerinden geldiği için API herkesi proxy'nin IP'si olarak görüyor; IP başına rate limit'ler (auth 10/dk, session 60/dk) production'da fiilen global olur. `ForwardedHeaders` + `KnownProxies`/`KnownNetworks` ile `X-Forwarded-For` güvenle okunmalı.
- [ ] **Web arayüzü yeniden tasarımı** (yakında) — yeni tasarım netleşene kadar UI cilası ertelenir; iş mantığı `src/lib`'te saf TS kalır ki tasarım değişse de korunsun.
- [x] Neon'da production / development branch ayrımı (`development` yerel geliştirme, `production` yalnızca deploy)
- [ ] Özellik backlog'u:
  - Görevler sayfası `/api/tasks` ve `/api/projects`'i art arda 4 kez çağırıyor — gereksiz yeniden yükleme
  - Modal açıkken arka plan karartması kenar çubuğunu kapsamıyor (z-index)
  - Oturumsuz ziyaretlerde açılış `POST /auth/refresh` → 401 tarayıcı konsolunda hata olarak görünüyor (zararsız; istenirse oturum yokken 204 dönülebilir)
  - Sözlük: terim düzenleme arayüzü (API'de `PUT` hazır)

## Faz 4 — Mobil uygulama

Kararlar ve gerekçeler: [MOBILE.md](MOBILE.md) (Expo + TypeScript, tek API, monorepo + `packages/shared`).

API hazırlığı (mobil yazılmadan önce):
- [x] Tutarlı hata formatı (#46) — tüm uçlar RFC 7807 `ProblemDetails`
- [x] Türkçe doğrulama mesajları — `errors` anahtarları camelCase; AI hataları 502/503 ProblemDetails
- [ ] Liste uçlarında sayfalama
- [ ] `updatedSince` ile değişiklik tabanlı senkronizasyon (çevrimdışı mod temeli)
- [ ] OpenAPI şemasından TS tip üretimi (CI)
- [ ] API sürümleme kuralı (`/api/v2` yalnızca kırıcı değişiklikte)

Uygulama:
- [ ] Repo'yu npm workspaces monorepo'ya çevir: `frontend/`, `mobile/`, `packages/shared`
- [ ] Expo iskeleti: giriş/kayıt (SecureStore), dashboard, notlar, görevler, günlük
- [ ] Push bildirimleri (`DeviceTokens`, Expo Push)
- [ ] EAS Build + mağaza yayını
