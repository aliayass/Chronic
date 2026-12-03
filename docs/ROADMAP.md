# Chronic — Yol Haritası

Durum işaretleri: `[x]` tamamlandı · `[ ]` yapılacak. Her madde ayrı PR olarak ilerler; PR'lar CI (Backend, Frontend, gitleaks) yeşil olmadan merge edilmez.

## Faz 0 — Düzen

- [x] Sızan secret'lar geçmişten temizlendi, anahtarlar yenilendi
- [x] Güvenlik sertleştirmesi (#9): CORS allowlist, rate limiting, hesap kilidi, güvenlik başlıkları, gitleaks CI, Dependabot
- [x] Blog: yayınlama, slug, public okuma sayfaları (#6)
- [x] Eksik ekranlar: proje düzenleme, sözlük, günün özeti, günlük güncelleme API'si (#4)
- [x] Günlük: tam ekran editör + düzenleme + AI değerlendirme/etiket (#10)
- [x] Kullanılmayan Redis ve FluentValidation kaldırıldı
- [x] GitHub: ölü branch'ler silindi, `main` koruması (PR + 3 CI kontrolü zorunlu), secret scanning + push protection + Dependabot security updates
- [x] Yerel ortam: eski `bmg_*` container'ları ve imajı kaldırıldı, eski checkout arşivlendi (push kapalı)
- [ ] Yerel ortam: sırlar `dotnet user-secrets`'ta, Neon'a migration'lar uygulandı, uçtan uca test

## Faz 1 — Teknik temel

- [ ] **npm güvenlik açıkları** — Dependabot'ta yüksek önemli uyarılar (next, axios, postcss, sharp, js-yaml, brace-expansion). Dependabot security PR'ları gözden geçirilip merge edilecek.
- [x] **.NET 8 → .NET 10 (LTS)** — .NET 8 desteği Kasım 2026'da bitti. `*.csproj`, NuGet paketleri, `Backend/Dockerfile` imajları, CI `setup-dotnet`.
- [x] **Migration akışı** — runbook (`docs/MIGRATIONS.md`), Development'ta açılışta otomatik `Migrate()`; production'da elle/CI adımıyla.
- [ ] **Entegrasyon testleri** — `WebApplicationFactory` ile: auth (kilit, genel hata mesajı), her controller için sahiplik (Notes/Projects/Tasks/Journals/Blog), rate limit (429).
- [ ] **Frontend testleri** — Vitest + Testing Library: `lib/ai.ts` (`parseProposal`), `lib/blog.ts`; CI'a ekle.

## Faz 2 — Kimlik doğrulama

- [ ] **Refresh token + httpOnly cookie** — refresh token DB'de hash'li ve rotasyonlu; `POST /api/Auth/refresh`, `logout` iptali; access token bellekte, `localStorage` kaldırılır; axios 401'de refresh dener.
- [ ] **Sözlük sahipliği** — kullanıcı başına sözlük ya da Admin rolü (karar verilecek). Şu an giriş yapan herkes ortak sözlüğe terim ekleyebiliyor.

## Faz 3 — Ürün ve yayın

- [ ] Deploy hedefi (API ve frontend barındırma) + production yapılandırması (HSTS, CORS origin'leri, ortam değişkenleri)
- [ ] Neon'da production / development branch ayrımı
- [ ] Gerçek zamanlı bildirimler (SignalR hub hazır, sunucu tarafı gönderim ve arayüz yok)
- [ ] Özellik backlog'u (bu dosyada toplanır)
