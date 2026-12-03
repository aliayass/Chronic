# Veritabanı Migration Runbook'u

Chronic, şemayı EF Core migration'larıyla yönetir (`Backend/src/Infrastructure/Persistence/Migrations`). Veritabanı Neon üzerindeki PostgreSQL'dir. Şema değişikliği **yalnızca** migration ile yapılır; veritabanında elle `ALTER TABLE` yapılmaz.

Tüm `dotnet ef` komutları **`Backend` klasöründen** çalıştırılır (repo kökünden çalıştırılırsa "Unable to retrieve project metadata" hatası alınır). `dotnet ef` sürümü repo kökündeki `dotnet-tools.json` ile sabittir:

```powershell
dotnet tool restore        # repo kökünde, bir kez
cd Backend
$env:ASPNETCORE_ENVIRONMENT = "Development"   # user-secrets yalnızca Development'ta yüklenir
```

Bağlantı dizesi `dotnet user-secrets` içindeki `ConnectionStrings:DefaultConnection` değeridir (bkz. [DOCUMENTATION.md](DOCUMENTATION.md) §7). Docker ile çalışırken `.env` içindeki `POSTGRES_CONNECTION_STRING` kullanılır.

## 1. Development: otomatik uygulama

`ASPNETCORE_ENVIRONMENT=Development` iken ve `Database:AutoMigrate` `true` ise (`appsettings.Development.json`'da varsayılan olarak açık), API açılışta bekleyen migration'ları uygular ve log'a hangilerini uyguladığını yazar. `docker-compose.yml` de varsayılan olarak `Development` ortamıyla çalışır.

Kapatmak için:

```powershell
$env:Database__AutoMigrate = "false"      # dotnet run öncesi
# Docker: .env içinde  DB_AUTO_MIGRATE=false
```

Uygulama sırasında bir migration hata verirse API açılmaz; hata log'dadır. Aşağıdaki "Sorun giderme" bölümüne bakın.

> Otomatik uygulama production'da **asla** çalışmaz (ortam kontrolü kodda sabittir).

## 2. Yeni migration oluşturma

1. Entity / `ApplicationDbContext` değişikliğini yap.
2. Migration üret (anlamlı, PascalCase bir ad ver):
   ```powershell
   dotnet ef migrations add <Ad> -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
   ```
3. Üretilen `Up`/`Down` kodunu oku: veri kaybı (kolon silme, tip daraltma) var mı?
4. Model ile migration'lar senkron mu:
   ```powershell
   dotnet ef migrations has-pending-model-changes -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
   ```
   Çıktı "No changes have been made to the model since the last migration." olmalı.
5. Migration dosyaları (`*.cs`, `*.Designer.cs`, `ApplicationDbContextModelSnapshot.cs`) aynı PR'da commit edilir.

Not: `dotnet ef` yalnızca derleme için yapılandırma okur; bağlantı gerektirmeyen komutlar (`migrations add`, `has-pending-model-changes`) user-secrets yoksa geçici değerlerle çalıştırılabilir:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Database=dummy;Username=x;Password=x"
$env:Jwt__SecretKey = "dummy-key-only-for-design-time-0123456789abcdef"
```

## 3. Durumu görme

```powershell
dotnet ef migrations list -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
```

Veritabanına bağlanabiliyorsa uygulanmamış olanları `(Pending)` olarak işaretler. Veritabanı tarafında kayıtlar `"__EFMigrationsHistory"` tablosundadır.

## 4. Elle uygulama (Development dışı / production)

1. **Önce yedek:** Neon konsolunda hedef veritabanından bir branch oluştur (ör. `backup-YYYYMMDD`). Geri dönüş en hızlı bu branch'ten olur.
2. Uygulanacak SQL'i gözden geçir (idempotent script, zaten uygulanmış migration'ları atlar):
   ```powershell
   dotnet ef migrations script --idempotent -p src/Infrastructure/Persistence -s src/Presentation/WebAPI -o migrate.sql
   ```
   `migrate.sql` dosyasını commit etme.
3. Uygula — ya doğrudan:
   ```powershell
   dotnet ef database update -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
   ```
   ya da `migrate.sql`'i Neon SQL Editor / `psql` ile çalıştır.
4. `dotnet ef migrations list` ile `(Pending)` kalmadığını doğrula, ardından API'yi başlat.

Production için bağlantı dizesi ortam değişkeniyle verilir (`ConnectionStrings__DefaultConnection`); production sırları repoya veya user-secrets'a yazılmaz.

## 5. Geri alma

Son migration'ı geri almak için bir önceki migration'a dön:

```powershell
dotnet ef database update <ÖncekiMigrationAdı> -p src/Infrastructure/Persistence -s src/Presentation/WebAPI
```

Henüz hiçbir yerde uygulanmamış bir migration'ı koddan kaldırmak için `dotnet ef migrations remove`. **Uygulanmış ve main'e girmiş** bir migration silinmez; düzeltme yeni bir migration ile yapılır. `Down` veri geri getirmez — veri kaybı varsa Neon yedek branch'inden dönülür.

## 6. Sorun giderme

| Belirti | Neden / Çözüm |
|---|---|
| `Unable to retrieve project metadata` | Komut repo kökünden çalıştırıldı. `cd Backend`. |
| `relation "..." already exists` | Tablo var ama `"__EFMigrationsHistory"` kaydı yok (şema elle veya başka yoldan kuruldu). Şemanın ilgili migration ile aynı olduğunu doğruladıktan sonra o migration'ı geçmişe elle işaretle: `INSERT INTO "__EFMigrationsHistory" ("MigrationId","ProductVersion") VALUES ('<id>','10.0.15');` — emin değilsen önce Neon branch'inde dene. |
| Bağlantı / kimlik doğrulama hatası | `ConnectionStrings:DefaultConnection` user-secrets'ta yok veya yanlış; Development ortamı ayarlı mı (`$env:ASPNETCORE_ENVIRONMENT`)? |
| API açılışta migration hatasıyla düşüyor | Önce yukarıdaki satırlar. Geçici olarak `Database__AutoMigrate=false` ile açıp `dotnet ef database update` çıktısını incele. |

## Notlar

- `20260519210148_AddJournalTags` migration'ı, onu daha önce uygulamış veritabanlarıyla uyum için orijinal ID'siyle tutulur; ID'si değiştirilmez.
- Migration'lar sıralı uygulanır (ID'deki zaman damgasına göre). Paralel branch'lerde migration üretilirse merge sonrası `has-pending-model-changes` tekrar kontrol edilir; snapshot çakışırsa sonraki migration silinip main üzerinde yeniden üretilir.
