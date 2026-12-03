# Mobil Uygulama Stratejisi

Chronic yalnızca web değil, ileride iOS/Android uygulaması olarak da sunulacak. Bu doküman, mobil uygulamaya hazırlık için alınan kararları ve backend/web tarafında şimdiden uyulan kuralları toplar. Durum: **karar kaydı + hazırlık** — mobil uygulamanın kendisi henüz yazılmadı (bkz. [ROADMAP.md](ROADMAP.md) Faz 4).

## 1. Kararlar

| Konu | Karar | Neden |
|---|---|---|
| Mobil teknoloji | **Expo (React Native) + TypeScript**, Expo Router | Web ile aynı dil (TS) ve React bilgisi; tek kod tabanından iOS + Android; OTA güncelleme; EAS Build ile mağaza derlemesi. |
| Backend | **Tek API** (.NET 10, `/api/...`) web ve mobil için ortak | İş kuralları tek yerde; mobil için ayrı backend yok. |
| Kimlik doğrulama | Kısa ömürlü JWT access token + **rotasyonlu refresh token** | Web: refresh token httpOnly cookie'de. Mobil: `X-Client: mobile` header'ı ile refresh token JSON gövdesinde döner, cihazda **SecureStore**'da (Keychain/Keystore) saklanır. |
| Kod paylaşımı | Mobil başladığında repo **npm workspaces** ile monorepo'ya dönüşür: `frontend/` (web), `mobile/` (Expo), `packages/shared` (API tipleri, API istemcisi, doğrulama kuralları, saf yardımcılar) | Web'deki `lib/ai.ts`, `lib/blog.ts`, `parseJournalContent` gibi saf fonksiyonlar zaten DOM'dan bağımsız ve testli; doğrudan taşınabilir. |
| API sözleşmesi | OpenAPI (Swagger) şeması tek doğruluk kaynağı; TS tipleri şemadan üretilir | Web ve mobil aynı tipleri kullanır, sözleşme kayması CI'da yakalanır. |
| İçerik formatı | Not/günlük/blog içeriği **TipTap/ProseMirror JSON** olarak saklanmaya devam eder | Mobilde `@10play/tentap-editor` (TipTap tabanlı) ile aynı JSON düzenlenebilir; salt okuma için JSON → native render. |

## 2. Backend'in şimdiden uyduğu kurallar

- **Durumsuz kimlik doğrulama:** Her uç `Authorization: Bearer` ile çalışır; cookie yalnızca web'in refresh token taşıyıcısıdır. Mobil hiçbir uçta cookie'ye ihtiyaç duymaz.
- **İstemci tipi:** `X-Client: mobile` header'ı → refresh token gövdede döner, cookie yazılmaz. Diğer her şey web kabul edilir.
- **Oturum kayıtları:** Refresh token kayıtları `ClientType` ve `UserAgent` tutar → ileride mobilde "aktif oturumlar / bu cihazdan çıkış" ekranı yapılabilir.
- **Ağ kopmasına dayanıklılık:** Refresh rotasyonunda 30 sn tolerans var; yanıtı kaybolan mobil istek aynı token'la tekrar denediğinde oturum düşmez.
- **CORS** yalnızca tarayıcıyı ilgilendirir; native istemci etkilenmez.
- **Zaman damgaları** UTC (`CreatedAt`, `UpdatedAt` — `BaseEntity`), ISO-8601 olarak döner; mobil yerel saate kendisi çevirir.

## 3. Mobil öncesi yapılacak backend işleri

ROADMAP Faz 4'te takip edilir; kısaca:

1. **Tutarlı hata formatı** — Şu an üç farklı biçim var: controller'larda `{ error }`, `ExceptionMiddleware`'de `{ statusCode, message, detail }`, model doğrulamasında ASP.NET `ProblemDetails`. Hepsi RFC 7807 `ProblemDetails`'e (`title`, `status`, `detail`, `errors`) birleştirilecek; web istemcisindeki `getApiErrorMessage` buna göre güncellenecek.
2. **Sayfalama** — Liste uçları (notlar, görevler, günlükler, blog) tüm kayıtları döndürüyor. Mobil veri tüketimi için `?page=&pageSize=` (veya cursor) + toplam sayı.
3. **Değişiklik tabanlı senkronizasyon** — `?updatedSince=<ISO>` ile yalnızca değişenleri çekme; silmeler için soft-delete ya da tombstone. Çevrimdışı mod bunun üzerine kurulur.
4. **OpenAPI'den tip üretimi** — CI'da `swagger.json` üretilip `openapi-typescript` ile `packages/shared`'a tip çıkarılır.
5. **Push bildirimleri** — `DeviceTokens` tablosu (UserId, Expo push token, platform), `POST /api/devices` kayıt/silme; SignalR hub'ının mobil karşılığı olarak Expo Push API.
6. **Dosya/medya** — Not/blog görselleri ileride gelirse doğrudan nesne depolamaya (imzalı URL) yüklenir; API üzerinden büyük dosya geçirilmez.
7. **API sürümleme** — Mağazadaki eski uygulama sürümleri yıllarca yaşayabilir. İlk mobil sürümden itibaren kırıcı değişiklikler yeni sürüm yolu (`/api/v2/...`) ile yapılır; mevcut yollar v1 kabul edilir.

## 4. Web tarafında uyulan kurallar (paylaşıma hazırlık)

- İş mantığı ve veri dönüşümleri `src/lib/*` altında **saf TypeScript** fonksiyonları olarak yazılır (DOM, `window`, Next API'si kullanmaz) ve Vitest ile test edilir → `packages/shared`'a taşınabilir.
- API çağrıları bileşenlerin içine dağıtılmaz; `src/lib/api.ts` ve alan bazlı yardımcılar üzerinden yapılır.
- Token/oturum yönetimi tek modülde (`session`) toplanır; mobil aynı arayüzü SecureStore ile uygular.

## 5. Mobil uygulama kapsamı (ilk sürüm taslağı)

Giriş/kayıt, dashboard özeti, notlar (okuma + düzenleme), görevler, günlük (tam ekran editör, AI değerlendirme), push bildirim. Blog yazma ve sözlük yönetimi web'de kalır; blog okuma mobilde salt okunur.
