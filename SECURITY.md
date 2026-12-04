# Güvenlik

## Sır (secret) yönetimi

**Hiçbir anahtar, şifre veya bağlantı dizesi repoya girmez.** `appsettings*.json` dosyalarında
yalnızca boş değer veya `YOUR_...` placeholder'ı bulunur.

| Ortam | Sırlar nereden gelir |
|---|---|
| Docker (`docker compose up`) | Kök dizindeki `.env` (git'e girmez, `.env.example`'dan kopyalayın) |
| `dotnet run` (yerel) | `dotnet user-secrets` (WebAPI projesinde `UserSecretsId` tanımlı) |
| Frontend | `frontend/.env.local` — yalnızca `NEXT_PUBLIC_API_URL` / `BACKEND_URL`. API anahtarı **asla** `NEXT_PUBLIC_` ile başlamaz; tarayıcıya gider. |
| Production | Barındırma platformunun ortam değişkenleri / secret store'u |

`dotnet user-secrets` örneği:

```powershell
cd Backend/src/Presentation/WebAPI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Password=..."
dotnet user-secrets set "Jwt:SecretKey" "<en az 32 karakter rastgele>"
dotnet user-secrets set "AI:OpenAI:ApiKey" "sk-..."
dotnet user-secrets set "Resend:ApiKey" "re_..."
```

Güçlü JWT anahtarı üretmek için:

```powershell
[Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }) -as [byte[]])
```

API, `Jwt:SecretKey` boşsa, placeholder ise veya 32 karakterden kısaysa **açılmaz**.

## Otomatik korumalar

- **CI secret taraması:** her push/PR'da `gitleaks` tüm git geçmişini tarar (`.gitleaks.toml`).
- **Dependabot:** NuGet, npm ve GitHub Actions bağımlılıkları için haftalık güncelleme PR'ları.
- GitHub repo ayarlarından **Secret scanning** ve **Push protection** da açık tutulmalı
  (Settings → Code security).

## API güvenlik önlemleri

- JWT kimlik doğrulama; tüm veri uçları `[Authorize]`, her sorgu kullanıcı kimliğiyle filtrelenir (IDOR koruması).
- CORS yalnızca `App:FrontendUrl` ve `Cors:AllowedOrigins` origin'lerine açık.
- Rate limiting: giriş/kayıt/şifre sıfırlama IP başına 10 istek/dk; oturum uçları (`refresh`, `logout`, `me`) IP başına 60 istek/dk; `/api/AI/*` kullanıcı başına 20 istek/dk.
- Giriş: 5 hatalı denemede 15 dk hesap kilidi; hata mesajı e-postanın kayıtlı olup olmadığını açık etmez.
- Şifre politikası: en az 8 karakter, büyük/küçük harf ve rakam.
- Production'da 500 hatalarında iç ayrıntı döndürülmez; HSTS ve güvenlik başlıkları açık.
- OpenAI anahtarı yalnızca backend'de; frontend AI'a `/api/AI/*` üzerinden erişir.
- Docker: API portu yalnızca `127.0.0.1`'e bağlı, API container'ı root olmayan kullanıcıyla çalışır.

## Oturumlar ve refresh token'lar

- **Kısa ömürlü access token** (varsayılan 15 dk) + **döndürülen refresh token** (varsayılan 30 gün).
- Refresh token 64 kriptografik rastgele bayttır (base64url) ve istemciye yalnızca bir kez verilir.
  Veritabanında (`RefreshTokens`) **yalnızca SHA-256 özeti** saklanır; DB sızıntısı geçerli token vermez.
- **Web:** token `chronic_rt` çerezindedir — `HttpOnly` (JS/XSS okuyamaz), `SameSite=Strict` (CSRF),
  `Path=/api/auth` (yalnızca auth uçlarına gider), production'da `Secure`. Yanıt gövdesinde `refreshToken` null'dır.
- **Mobil** (`X-Client: mobile`): token gövdede döner; cihazda güvenli depoda (Keychain/Keystore, ör. Expo SecureStore)
  saklanmalı, AsyncStorage gibi şifresiz depolarda tutulmamalıdır.
- **Rotation:** her refresh'te eski token iptal edilir (`rotated`) ve aynı ailede (`FamilyId`) yenisi verilir.
- **Yeniden kullanım tespiti:** iptal edilmiş bir token tekrar sunulursa (çalıntı varsayılır) ailedeki tüm aktif
  token'lar `reuse-detected` ile iptal edilir ve kullanıcı yeniden giriş yapmak zorunda kalır. Yalnızca `rotated`
  token'lar için kısa bir tolerans (`Jwt:RefreshReuseGraceSeconds`, varsayılan 30 sn) vardır: kaybolan yanıt sonrası
  yeniden deneme veya yarışan sekmeler oturumu düşürmesin diye. Aile çıkış, şifre sıfırlama veya yeniden kullanım
  tespitiyle kapatıldıysa tolerans uygulanmaz.
- **Şifre sıfırlama** ve **çıkış** ilgili token'ları iptal eder; kilitli veya silinmiş kullanıcı refresh yapamaz.
  Kullanıcı silinince token'ları cascade ile silinir; süresi 7 günden uzun süre önce dolmuş token'lar yeni token
  verilirken temizlenir.
- Refresh hatalarında neden ayrımı yapılmaz (tek, genel 401 mesajı).

## Bir sır sızarsa

1. **Önce anahtarı iptal edip yenisini üretin** (Neon, Resend, OpenAI paneli; JWT için yeni rastgele değer).
2. Koddan kaldırın, commit'leyin.
3. Gerekirse geçmişi `git filter-repo --replace-text` ile temizleyip force-push edin ve
   GitHub Support'tan önbelleğe alınmış commit'lerin silinmesini isteyin.

## Açık bildirimi

Bir güvenlik açığı bulursanız lütfen public issue açmayın; repo sahibine doğrudan ulaşın.
