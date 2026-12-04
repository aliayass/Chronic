# Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma

*Tarih: 4 Aralık 2026 · Kapsam: kişisel üretkenlik / "hepsi bir arada" uygulamalar (notlar, görevler, projeler, günlük, AI)*

> **Yöntem ve sınırlar.** Bu rapor masa başı araştırmadır: rakip fiyat sayfaları, uygulama mağazası listeleri, sektör raporları (Adapty *State of In-App Subscriptions 2026*), olumsuz kullanıcı yorumlarının analizi (Unstar, Mart 2026) ve teknoloji basını. Kaynakların bir kısmı rakip ürün satan şirketlerin bloglarıdır; rakamlar **yön gösterici** kabul edilmelidir. Kendi kullanıcılarımızla anket/görüşme yapılmamıştır (bkz. Bölüm 8).

---

## 1. Yönetici Özeti

1. **En sevilen özellikler** hız, güvenilir senkronizasyon, hızlı kayıt (doğal dil ile tarih girişi, sesli not), takvim/zaman bloklama ve tekrar eden görevler/hatırlatıcılardır. Kullanıcılar "çok özellik"ten çok "sürtünmesiz çalışan" uygulamayı ödüllendiriyor.
2. **Para ödenen özellikler:** (a) AI (en güçlü ödeme tetikleyicisi; Day One AI'ı ayrı ve daha pahalı bir pakete koydu), (b) takvim + zaman bloklama, (c) limitlerin kalkması, (d) yedekleme/geçmiş, (e) gelişmiş istatistik/içgörü, (f) özel hatırlatıcılar ve sesli kayıt.
3. **En çok şikâyet edilenler:** performans (%21), fiyat/abonelik değişiklikleri (%18), senkronizasyon ve veri kaybı (%15), istenmeyen arayüz değişiklikleri (%12).
4. **En çok istenip eksik kalanlar:** gerçekten çalışan çevrimdışı mod, çift yönlü takvim entegrasyonu, widget'lar, doğal dilde tarih girişi, tüm içerikte iyi arama, kolay dışa aktarım.
5. **Chronic'in fırsatı:** Pazarda *görev + günlük (ruh hali) + not* verisini **birlikte** anlamlandıran bir ürün yok. "Ne yaptım, nasıl hissettim, neyi öğrendim" verisini birleştiren **AI haftalık değerlendirme ve ruh hali × verimlilik içgörüleri** Chronic'i öne çıkarabilecek ana farklılaştırıcıdır. Buna **Türkçe öncelikli** deneyim (Türkçe doğal dil tarih ayrıştırma, TL bölgesel fiyat, KVKK) ve **hız/çevrimdışı öncelikli** mimari eklenmelidir.

---

## 2. Rakip Haritası

| Uygulama | Odak | Ücretli fiyat (yaklaşık) | Güçlü yanı | Zayıf yanı (kullanıcı yorumlarına göre) |
| :--- | :--- | :--- | :--- | :--- |
| **Notion** | Hepsi bir arada çalışma alanı | Plus ~10–12 $/ay; AI üst paketlerde | Esneklik, veritabanları | En çok performans şikâyeti; mobil uygulama "salt okunur görüntüleyici" gibi; çevrimdışı mod kısmi ve elle işaretleme gerektiriyor |
| **Todoist** | Görev yönetimi | Pro 7 $/ay veya 60 $/yıl (Aralık 2025 zammı) | Hızlı ekleme, doğal dil, sadelik | Zam sonrası fiyat tepkisi, ücretsiz katman kısıtları, arayüz yenilemesi |
| **TickTick** | Görev + takvim + alışkanlık + Pomodoro | ~36–50 $/yıl (kaynaklar çelişkili) | Tek uygulamada çok araç, ucuz | Fiyat değişikliği tepkileri |
| **Day One** | Günlük | Silver 49,99 $/yıl; **Gold (AI) 74,99 $/yıl** | Güvenilirlik, medya | AI ayrı pakette |
| **Journey / Jour** | Günlük | ~50–60 $/yıl | Platformlar arası | — |
| **Motion** | AI otomatik planlama | ~29–49 $/ay + AI kredileri | Tam otomatik takvim | Pahalı; onaysız yeniden planlama şikâyeti |
| **Akiflow** | Takvim odaklı görev | ~19–34 $/ay | Gelen kutusu + takvim | Pahalı |
| **Sunsama** | Rehberli günlük planlama | ~16–20 $/ay | "Günü planla / kapat" ritüeli | Ücretsiz plan yok |
| **Obsidian** | Yerel Markdown notlar | Sync ayrı ücretli | Veri sahipliği, dışa aktarım güveni | Senkron çakışmaları, eklenti uyumu |

**Çıkarım:** Pazar ikiye ayrılmış: ucuz ve dar (Todoist/TickTick, 3–7 $/ay) ile pahalı ve "AI planlayıcı" (Motion/Akiflow/Sunsama, 16–49 $/ay). Günlük uygulamaları ise ayrı bir kategori olarak yıllık 50–75 $ alabiliyor. **Görev + günlük + not'u birleştiren ve makul fiyatlı** bir oyuncu yok; Chronic tam olarak bu boşlukta.

---

## 3. En Sık Tercih Edilen / En Sevilen Özellikler

Rakiplerin incelemelerde öne çıkan ve kullanıcıların sadakat sebebi olarak andığı özellikler:

1. **Hızlı kayıt (quick capture):** Tek satırda "yarın 15:00 toplantı #iş" yazınca tarih, saat, etiket ve projenin ayrışması (Todoist'in imza özelliği). Sesli kayıt da yükselişte (Todoist "Ramble").
2. **Takvim görünümü ve zaman bloklama:** Görevleri takvime sürükleyip süre vermek. Todoist bunu Pro'ya taşıdı; Akiflow/Sunsama tüm ürününü bunun üzerine kurdu.
3. **Tekrar eden görevler ve güvenilir hatırlatıcılar.**
4. **Hız ve güvenilir senkronizasyon:** Şikâyetlerin %36'sı (performans + senkron/veri kaybı) bu ikisinden; demek ki iyi yapıldığında en büyük sadakat kaynağı.
5. **Alışkanlık takibi + Pomodoro/odak zamanlayıcı** (TickTick'i "her şeyi tek yerde" yapan özellikler).
6. **Günlük için:** yazma istemleri (prompts), "geçen yıl bugün" hatıraları, fotoğraf/medya, ruh hali takibi, şifreli/kilitli günlük.
7. **Esnek görünümler:** liste, Kanban, takvim — aynı verinin farklı görünümleri.

---

## 4. Kullanıcıların Para Ödemeye Hazır Olduğu Özellikler

| Özellik | Kanıt | Chronic için not |
| :--- | :--- | :--- |
| **AI (özet, içgörü, sohbet)** | Day One, AI'ı ayrı **Gold** paketine koydu: Silver'a göre +25 $/yıl. Journal.IO gibi uygulamalar "AI içgörüleri"ni premium satıyor. Rev anketi: kullanıcıların %30'u AI için %25'e kadar fazla ödemeye hazır. | Chronic'te AI zaten var (özet, etiket, günlük değerlendirme). Ana ücretli değer olmalı; maliyet (OpenAI) nedeniyle kotalı olmalı. |
| **Takvim + zaman bloklama** | Todoist Pro'da; Akiflow/Sunsama bunun için 16–34 $/ay alıyor. | Eksik. Yüksek değerli, Pro'ya konmalı. |
| **Limitlerin kalkması** | TickTick (9 liste/99 görev), Todoist ücretsiz katman sınırları. | Dikkat: çok sıkı ücretsiz katman **şikâyet** konusu (Todoist). Limit cömert olmalı. |
| **Yedekleme, geçmiş, sürüm geçmişi** | Todoist Pro: günlük otomatik yedek + tam aktivite geçmişi. | Ucuz maliyetli, güven veren Pro özelliği. |
| **Gelişmiş istatistik/içgörü** | TickTick Premium alışkanlık istatistikleri; Chronic'in "Gelişmiş analitik" planı. | Ruh hali × verimlilik içgörüsü ile benzersizleşebilir. |
| **Özel hatırlatıcılar, sesli kayıt, büyük dosya** | Todoist Pro (25 MB vs 5 MB, sınırsız sesli kayıt). | Mobil ile birlikte gelir. |
| **Tema/kişiselleştirme** | TickTick premium temalar, beyaz gürültü. | Düşük maliyetli "küçük tatlılar". |

### Abonelik ekonomisi (Adapty 2026, üretkenlik kategorisi)
- 12 aylık ortalama LTV **46,97 $** — tüm kategoriler içinde en yüksek. Üretkenlik kullanıcısı ödemeye istekli bir kitle.
- 1 yıllık tutundurma %14 ile kategoriler içinde en iyisi; **yıllık planlar** haftalık planlardan çok daha iyi tutunuyor (≈%20 vs %5,5, 380. gün).
- Deneme süresiyle gelenlerin LTV'si doğrudan satın alanlardan **%13,7 daha düşük** (diğer kategorilerde tersi). Uzun ücretsiz deneme yerine **cömert ücretsiz plan + net ücretli değer** daha iyi çalışıyor olabilir.
- Deneme başlangıçlarının ~%89'u **ilk gün** oluyor → onboarding'deki ilk "aha" anı kritik.
- **Türkiye**, en hızlı büyüyen üç pazardan biri olarak anılıyor. Avrupa fiyatları Kuzey Amerika'dan %29–39 yüksek; LATAM gibi pazarlarda LTV daha düşük → bölgesel fiyat şart.
- Medyan fiyatlar: 12,99 $/ay, 38,42 $/yıl.

---

## 5. En Sık İstenen Ama Olmayan (veya Kötü Yapılan) Özellikler

Olumsuz yorum analizine göre şikâyet dağılımı (Notion, Todoist, Trello, Obsidian, TickTick, Any.do, Microsoft To Do):

| Şikâyet kategorisi | Pay |
| :--- | :--- |
| Performans ve hız | %21 |
| Fiyat / abonelik değişiklikleri | %18 |
| Senkronizasyon ve veri kaybı | %15 |
| İstenmeyen arayüz değişiklikleri | %12 |
| Rakiplere göre eksik özellik | %10 |
| Mobil uygulama kalitesi | %8 |
| Karmaşıklık / öğrenme eğrisi | %6 |
| İşbirliği ve paylaşım | %5 |
| İçe/dışa aktarım sınırları | %3 |
| Bildirim/hatırlatıcı hataları | %2 |

**En çok istenen eksik özellikler:**
1. Gerçekten çalışan **çevrimdışı mod** (Notion ancak 2025'te ve kısmi olarak ekleyebildi).
2. **Çift yönlü takvim entegrasyonu** (Google/Outlook/Apple).
3. iOS/Android **widget'ları**.
4. **Doğal dilde tarih girişi.**
5. **Tüm içerikte güçlü arama** (not + görev + günlük birlikte).
6. Tekrar eden görevler, **açık API**, kişi başı makul takım fiyatlandırması.
7. Kolay **dışa aktarım / veri sahipliği** (Obsidian bu yüzden güven kazanıyor).

**Türkiye'ye özgü boşluk (çıkarım):** Rakiplerin doğal dil ayrıştırması Türkçede zayıf ("yarın akşam 7'de", "her salı", "haftaya cuma"); dolar bazlı fiyatlar Türk kullanıcı için pahalı; KVKK uyumu ve Türkçe AI çıktısı genelde ikinci sınıf.

---

## 6. Chronic'i Öne Çıkaracak Özellikler

### 6.1 Ana farklılaştırıcı: "Bağlantılı yaşam verisi" + AI içgörü
Chronic zaten **görev, proje, not ve ruh halli günlük** verisini aynı hesapta tutuyor. Rakiplerin hiçbiri bunları birlikte yorumlamıyor:
- **AI haftalık değerlendirme:** "Bu hafta 23 görev bitirdin, en verimli günün salıydı; günlüklerinde stres kelimeleri perşembe arttı; X projesi 2 haftadır ilerlemiyor."
- **Ruh hali × verimlilik korelasyonu:** Hangi gün/saatlerde, hangi tür işlerden sonra ruh halinin iyi/kötü olduğu.
- **Günlükten görev çıkarma:** Günlükte "yarın annemi aramalıyım" yazınca AI görev önerisi.
- **"Bugünü planla / günü kapat" ritüeli:** Sunsama'nın 16–20 $/ay aldığı rehberli planlamanın, günlük ile birleşmiş hali (sabah plan → akşam günlük + değerlendirme).

> Day One'ın AI'ı ayrı pakette 25 $/yıl ek ile sattığı düşünülürse, bu katman Chronic Pro'nun ana satış gerekçesi olabilir.

### 6.2 Türkçe öncelikli deneyim
- Türkçe doğal dil hızlı ekleme: `yarın 15:00 sunum hazırla #iş !yüksek` → tarih, öncelik, etiket.
- Türkçe AI çıktıları ve Türkçe doğrulama mesajları (yol haritasında zaten var).
- TL ile bölgesel fiyat, KVKK uyumlu veri politikası, Türk resmî tatilleri takvimde.

### 6.3 "Hızlı ve güvenilir" konumlandırması
Şikâyetlerin %36'sı hız ve senkronizasyon. Notion'un en zayıf noktası bu.
- Çevrimdışı öncelikli mobil (yol haritasındaki `updatedSince` senkronizasyonu bunun temeli).
- Sayfa açılış/ekleme süresi hedefleri (ör. hızlı ekleme < 1 sn).
- **Tek tıkla tam dışa aktarım** (Markdown + JSON) → "verin senindir" güveni.

### 6.4 Pazar tablosunu tamamlayan özellikler (beklenen, olmazsa kayıp)
- Takvim görünümü + zaman bloklama, Google Calendar çift yönlü senkron.
- Tekrar eden görevler, özel hatırlatıcılar, push bildirimleri.
- Global arama (not + görev + günlük + sözlük).
- Alışkanlık takibi + Pomodoro (TickTick'e karşı).
- Mobil widget'lar (Expo ile).

---

## 7. Fiyatlandırma Önerileri

Mevcut `Pricing.tsx`: Başlangıç ücretsiz (100 not, 3 proje), Pro 9,99 $/ay, Takım 24,99 $/ay (SSO, gerçek zamanlı işbirliği).

| Konu | Gözlem | Öneri |
| :--- | :--- | :--- |
| Pro fiyatı | Todoist 7 $, TickTick ~3–4 $/ay. 9,99 $ tek başına görev uygulaması olarak pahalı; günlük + AI ile birlikte savunulabilir. | Pro'yu "görev + günlük + AI" paketi olarak konumla. Yıllık planı öne çıkar (tutunma çok daha iyi). Türkiye için TL bölgesel fiyat. |
| Ücretsiz plan | Sıkı ücretsiz plan şikâyet konusu; deneme kullanıcılarının LTV'si düşük. | Not/proje limitini cömert tut; ücreti **AI, takvim/zaman bloklama, gelişmiş içgörü, yedek/geçmiş** üzerinden al. |
| AI maliyeti | OpenAI maliyeti kullanıcı başına değişken. | Pro'da aylık kota (mevcut "500 istek" yaklaşımı mantıklı); ileride Day One gibi ayrı "AI+" katmanı düşünülebilir. |
| Takım planı | SSO/SAML, gerçek zamanlı işbirliği henüz yok; kişisel üretkenlik kitlesi takım satın almıyor. | Ürün hazır olana kadar "Yakında" olarak göster veya kaldır; yanlış vaat güven kaybettirir. |
| Fiyat değişiklikleri | Şikâyetlerin %18'i zam/abonelik değişikliği. | Erken kullanıcılara fiyat kilidi ("founder" fiyatı) ver; zam yaparken mevcut aboneleri koru. |

### 7.1 Karar: Rakiplerden daha uygun fiyat — önerilen tablo

Hedef: **Her rakibin altında**, ama "ucuz = kalitesiz" algısı yaratmayacak ve AI maliyetini karşılayacak bir fiyat.

**Rakiplerin yıllık fiyatları (yaklaşık):**

| Uygulama | Yıllık | Aylık karşılığı |
| :--- | :--- | :--- |
| TickTick Premium | ~36–50 $ | ~3–4 $ |
| Todoist Pro | 60 $ | 5 $ (aylık ödemede 7 $) |
| Day One Silver / Gold (AI) | 49,99 $ / 74,99 $ | ~4,2 $ / ~6,2 $ |
| Notion Plus | ~96–120 $ | ~8–10 $ |
| Sunsama | ~192 $ | 16 $ |
| **Todoist Pro + Day One Silver birlikte** | **~110 $** | ~9,2 $ |

**Önerilen Chronic planları:**

| Plan | Aylık | Yıllık | İçerik |
| :--- | :--- | :--- | :--- |
| **Ücretsiz** | 0 | 0 | Sınırsız not ve görev, 5 aktif proje, günlük + ruh hali, temel Kanban, **ayda 20 AI isteği** (ilk "aha" anını yaşatmak için), blog |
| **Pro** | **3,99 $** | **29,99 $** (~2,50 $/ay, %37 indirim) | Sınırsız proje, AI (ayda 300 istek), AI haftalık değerlendirme ve ruh hali × verimlilik içgörüleri, takvim + zaman bloklama, gelişmiş istatistik, otomatik yedek + sürüm geçmişi, özel hatırlatıcılar, tam dışa aktarım |
| **Kurucu üye (sınırlı)** | — | **19,99 $/yıl, ömür boyu kilitli** | Pro'nun tamamı; ilk 1.000 kullanıcıya. Erken topluluk + ağızdan ağıza pazarlama |
| **Takım** | — | — | Ürün hazır olana kadar "Yakında" (bekleme listesi) |

**Konumlandırma mesajı:** *"Görev uygulaması + AI'lı günlük, ikisinin toplam fiyatının dörtte birine."* Yıllık 29,99 $, Todoist + Day One kombinasyonunun (~110 $) yaklaşık **%27'si**, TickTick'in de altında.

**Türkiye fiyatı:** Dolar kuru yerine yerel satın alma gücüne göre, kuruşlu psikolojik fiyat (ör. aylık ~**79,99 ₺**, yıllık ~**599,99 ₺** düzeyi). Lansmandan önce güncel kur ve yerel rakip fiyatlarına göre kontrol edilmeli. TL fiyatı her kur hareketinde değil, yılda en fazla bir kez güncellenmeli (zam şikâyeti riski).

**Kârlılık kontrolü (tahmini, doğrulanmalı):**
- Mobil mağaza komisyonu: küçük işletme programında %15 (web'de ödeme sağlayıcı ~%3–4). 29,99 $ → mağaza sonrası ~25,5 $.
- AI maliyeti: küçük/ucuz bir model ve kısa istemlerle kullanıcı başı ayda tahminen 1 $'ın altında. Ayda 300 istek kotası, en kötü durumda bile maliyeti sınırlar. **Kullanılan modelin güncel token fiyatıyla hesaplanmalı.**
- Barındırma (API + Neon): ilk binlerce kullanıcıda kullanıcı başı maliyet ihmal edilebilir düzeyde.
- Sonuç: Pro yıllık planda kullanıcı başı brüt marj pozitif kalır. Asıl risk AI'ı yoğun kullanan küçük bir grup; kota bunu yönetir.

**Riskler ve önlemler:**
- *Çok ucuz = kalitesiz algısı* → Fiyatı "uygun" değil "adil" diye anlatın; landing'de rakip karşılaştırma tablosu gösterin.
- *İleride zam gerekebilir* → Kurucu üye fiyat kilidi + "mevcut aboneler eski fiyatta kalır" taahhüdü.
- *Haftalık planlar* (sektörde gelirin büyük kısmı) → Önerilmez; tutunma çok düşük ve "uygun fiyatlı, dürüst" konumlandırmayla çelişir.

---

## 8. Önceliklendirilmiş Öneriler

Etki (kullanıcı değeri + gelir) ve çaba tahminine göre:

| Öncelik | Özellik | Neden | Çaba |
| :--- | :--- | :--- | :--- |
| **P0** | AI haftalık değerlendirme + ruh hali × verimlilik içgörüsü | Benzersiz, ödeme tetikleyicisi, mevcut veriyi kullanır | Orta |
| **P0** | Türkçe doğal dil hızlı ekleme | En sevilen özellik + yerel boşluk | Orta |
| **P0** | Tekrar eden görevler + hatırlatıcı + push | Masa bahsi; yoksa kullanıcı kaçar | Orta |
| **P1** | Takvim görünümü + zaman bloklama, Google Calendar senkron | Ödeme yapılan özellik | Yüksek |
| **P1** | Global arama | Sık istenen | Düşük–Orta |
| **P1** | Tam dışa aktarım (Markdown/JSON) + otomatik yedek | Güven, düşük maliyet | Düşük |
| **P1** | Sabah planla / akşam kapat ritüeli | Sunsama değerini günlük ile birleştirir | Orta |
| **P2** | Çevrimdışı öncelikli mobil + widget'lar | Rakiplerin en zayıf noktası | Yüksek (mobil faz ile) |
| **P2** | Alışkanlık takibi + Pomodoro | TickTick'e karşı denklik | Orta |
| **P3** | Takım/işbirliği, SSO | Hedef kitlenin dışında, şimdilik ertelenmeli | Yüksek |

### Doğrulama için sonraki adımlar
1. 10–15 hedef kullanıcıyla (öğrenci, yazılımcı, serbest çalışan) görüşme: mevcut araçları, ödedikleri ücret, en büyük sürtünme.
2. Kısa anket: **MaxDiff** ile özellik önceliği, **Van Westendorp** ile fiyat algısı (beyan edilen ödeme istekliliği gerçek davranıştan yüksek çıkar; sonuçlar buna göre iskontolanmalı).
3. Landing sayfasında "AI haftalık değerlendirme" için bekleme listesi / sahte kapı testi ile talep ölçümü.

---

## Kaynaklar
- Adapty — Productivity app subscription benchmarks (2026): https://adapty.io/blog/productivity-app-subscription-benchmarks/
- Unstar — Productivity app reviews: what power users complain about (2026): https://unstar.app/blog/productivity-app-reviews-what-power-users-complain-about-2026
- Phiture — Paywall özellikleri ve fiyatı için kullanıcı anketleri: https://phiture.com/mobilegrowthstack/how-to-determine-paywall-features-and-pricing-with-user-surveys/
- Rev — Consumers value AI…: https://www.rev.com/blog/how-much-is-ai-worth
- Day One fiyat rehberi: https://dayoneapp.com/guides/premium-subscription/day-one-pricing-features-guide/
- 9to5Mac — Day One Gold planı (Nisan 2026): https://9to5mac.com/2026/04/08/day-one-journaling-app-introduces-gold-plan-with-ai-summaries-and-daily-chat/
- Todoist plan ve fiyatları: https://www.todoist.com/help/articles/todoist-plans-pricing
- Todoist 2025 fiyat güncellemesi: https://www.todoist.com/help/articles/todoist-pro-pricing-update-in-2025
- TickTick fiyatlandırma (Activepieces): https://www.activepieces.com/blog/ticktick-pricing-in-2026-for-free-and-premium-plans.md
- TickTick (Larksuite): https://www.larksuite.com/en_us/blog/ticktick-pricing
- Motion / Akiflow / Sunsama karşılaştırması: https://dev.to/pickuma/motion-vs-akiflow-vs-sunsama-ai-calendar-planners-compared-in-2026-525h
- Sunsama vs Motion (Morgen): https://www.morgen.so/blog-posts/sunsama-vs-motion
- Notion çevrimdışı modu (TechCrunch): https://techcrunch.com/2025/08/20/finally-notion-now-works-without-an-internet-connection/
- Notion offline vs Obsidian (Android Authority): https://www.androidauthority.com/notion-offline-mode-vs-obsidian-3590238
- Journey (App Store): https://apps.apple.com/app/id1300202543
- Jour Premium: https://medium.com/jour/meet-jour-premium-a57ec7c06caf
