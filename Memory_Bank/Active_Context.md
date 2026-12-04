# Active Context (Sistem Durumu ve Teknik Kararlar)

> ## 🛠️ SON OTURUM: 12.24e kalıntılar + ileri tarihli kampanya başlarken bildirim (4 Aralık 2026, ikinci oturum)
>
> **İstek:** ayağa kaldır → `CLAUDE.md` + `Active_Context.md` üstü + panodaki `⏭️ SONRAKİ OTURUMUN PLANI` → adımları sırayla (testli +
> bozma turlu) → doküman + commit + push. **İki adım da kapandı.**
>
> - **12.24e:** API kökü (`Hello KadirliApp .NET 8 API!`) silindi; `/v1` dışındaki uçlar artık **sayılı** (uç tablosundan türeyen kilit,
>   panelin 12.20a kilidinin API karşılığı) · üç ölü betik silindi (`gen_cqrs_phase4.py` · `generate_domain.py` · plan dışı
>   `test_panel.sh`) + depo kökünde betik yasağı · `CS0114` (`HomeController.StatusCode` → `StatusCodePage` + `[ActionName]`) + API ve
>   panelin **bütün** controller'larını yansımayla tarayan gizleme kilidi · panel doğrulama mesajları Türkçe (`PanelValidationMessages`,
>   tek sahip). 🐛 Tarama planın bildiğinden fazlasını buldu: istemci tarafı `data-val-required` (değer tipleri) ve **konum kayıtları**
>   (`record CreatePharmacyDto(...)` → meta veri `Parameter` türünde) — eczane · işletme · vefat formlarında dört İngilizce mesaj daha.
> - **Kampanya başlarken:** `PublicationNotifier.NotifyStartedCampaignsAsync` (tek sahip genişledi) + `NotifyStartedCampaignsJob` (yalnız API,
>   5 dk). 🔬 Ölçüm: panel başlangıcı **TR 03:00**'e yazıyor → **sessiz saatler** (21–09) · 24 sa pencere (ilk dağıtımda eski kampanyalar
>   topluca gitmesin) · aday sorgusu "zaten duyuruldu"yu eler (aç kalma — bozma turu bu testi eksik buldu).
> - 🐛🔴 **Canlı doğrulama gerçek bir hata buldu:** `PublicationNotifier` `tr-TR` arıyordu, API `InvariantGlobalization` ile koşuyor → sınıf API'de
>   hiç başlatılamıyordu (iş her koşuda çöktü; testler kültürlü süreçte koştuğu için görmedi). Metin kültürden ayrıldı (`DayMonth` · `Number`),
>   `CultureIndependenceTests` + `PublicationTextTests` ile kilitli, bozma 4/4; yeniden canlıda iş kampanyayı duyurdu.
> - 🆕 **Bulgu (düzeltilmedi):** aynı sebeple kampanya **bitişi** de TR 03:00 → mobilin "Son gün!" rozeti pratikte görünmüyor → plan Adım 1.
> - 🐛 Mobilde **yükte kararsız** bir test (`error_reporter_test.dart`, sabit 50 ms bekleme) tam .NET süitiyle eşzamanlı koşuda kırmızıya
>   düştü → beklenen istek sayısına kadar bekleyen yardımcıya çevrildi (bozma 6/7 kırmızı, yedincisi ayrı yol).
> - Bozma turu: 12.24e **8/8** · kampanya **8/8** (biri test eklendikten sonra).
>
> **Sıradaki → `Progress.md` panosunun EN ÜSTÜNDEKİ `⏭️ SONRAKİ OTURUMUN PLANI`:** 1) kampanya bitiş günü · 2) Y17a .NET 10.
> Ayrıntı: `Progress.md` → `# ✅ 4 ARA (2. OTURUM) TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: 12.24c push kuyruğu + openapi kilidi (4 Aralık 2026)
>
> **İstek:** `CLAUDE.md` + `Active_Context.md` üstü + panodaki `⏭️ SONRAKİ OTURUMUN PLANI` → adımları sırayla (testli + bozma
> turlu) → doküman + commit + push. **İki adım da kapandı.**
>
> - **12.24c:** kesinti bildirimi sıranın önünde (öncelik kampanya **kaynağından**, kolon yok) · koşu kuyruğu parti parti boşaltır
>   (her parti yeniden sorgulanır ve ayrı kaydedilir; en az bir parti; 40 parti / 45 sn tavan → dakikada en fazla 20.000) · panoda
>   kuyruk kartı (jetonlu bekleyen · acil · en eski yaş · tahmin · "ilerlemiyor"). Tek sahip `PushQueuePolicy` (iş + pano).
>   🔬 Kısmi indeks ölçüldü, **eklenmedi** (17,5 → 9,4 ms, 1 M + 20 k satır). Canlı: 2001 satır, gerçek FCM, 5 parti / 6,5 sn, kesinti
>   ilk partide; tahmin "en iyi durum" (ölçülen gerçek hız dakikada ~17.000).
> - **openapi:** iki `auth/email/*` ucu + iki şema eksikti → yenilendi; **`OpenApiDocTests`** artık canlı Swagger üretecine karşı
>   kilitli (bozma 2/2 kırmızı, yalnız girinti farkı yeşil).
> - 🐛 Bozma turunun düzeneği **bayat ikili** kullandı (geri yüklenen dosyanın damgası eski) → "imkânsız" kırmızılardan yakalandı,
>   düzeltilip baştan koşuldu **11/11**. Panelde bir metin kusuru ("10 dk**dır**") canlıda görülüp düzeltildi.
> - Görünmez sözleşme **100 → 101**.
>
> **Sıradaki → `Progress.md` panosunun EN ÜSTÜNDEKİ `⏭️ SONRAKİ OTURUMUN PLANI`:** 1) 12.24e kalıntılar · 2) ileri tarihli kampanya
> başlarken bildirim. Ayrıntı: `Progress.md` → `# ✅ 4 ARA TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: karşılama ekranları + açıklamalı bildirim izni (3 Aralık 2026, dördüncü oturum)
>
> **İstek:** ayağa kaldır → dokümanları + panodaki `⏭️ SONRAKİ OTURUMUN PLANI`'nı oku → adımları sırayla (testli + bozma turlu)
> → doküman + commit + push. **Adım 1 ve 2 kapandı; Adım 3 (12.24c) sığmadı** → yeni planın ilk adımı.
>
> - **Tanıtım** `/tanitim` (`features/onboarding/`): oturumsuz + görülmemiş → ilk ekran; hukuki metinler istisna; işaret
>   `onboarding.seen` önce bellek içinde (bozuk depoda döngü yok). `pumpApp` varsayılanı: görülmüş.
> - **İzin istemek ≠ jeton okumak:** girişte izin istenmez; tek yol `PushCoordinator.enableNotifications` (tanıtım · giriş sonrası
>   bir kez `NotificationSoftAskGate` · Bildirimler şeridi); jeton yalnız oturum varken (`FcmTokenService`).
> - 🐛 Şeritten izin verenin jetonu hiç gitmiyordu · tanıtımda açılış yarışı · **canlıda** oturumsuz `fcm-token` → 401.
> - Bozma turu **12/12** (ikisi eksik test eklendikten sonra). Görünmez sözleşme **99 → 100**. Mobil **969** test.
>
> **Sıradaki → `Progress.md` panosunun EN ÜSTÜNDEKİ `⏭️ SONRAKİ OTURUMUN PLANI`:** 1) 12.24c push kuyruğu · 2) openapi yenileme.
> Ayrıntı: `Progress.md` → `# ✅ 3 ARA (4. OTURUM) TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: KARAR 3 (misafir yok) · bildirim tercihleri · e-posta ile giriş (3 Aralık 2026, üçüncü oturum)
>
> **İstek:** ayağa kaldır → dokümanları oku → *"insan işleri dışında prod öncesi ne kaldı?"* (karşılama ekranı, bildirim
> tercihi seçimi, e-postayla kayıt). Analizden sonra kullanıcı kararları: **misafir yok** · bildirim **eczane/ilan hayır,
> vefat/etkinlik/kampanya evet** · e-posta **kodlu** giriş (ulaşım ayarı alan adından sonra, kod şimdi hazır) → planla, yap,
> dokümanla, commit + push.
>
> - **KARAR 3:** router oturumsuz kullanıcıya yalnız giriş akışını + hukuki metinleri açar (izin listesi, §7 madde 99).
>   Gerekçe ölçüldü: misafir hiç push alamıyordu. Y9 ibaresi + yasal bağlantı giriş ekranında da. Testler `signedIn: true`.
> - **Bildirim:** 7 anahtarın 5'i boştu → Eczane/İlan ekrandan kalktı; Vefat/Etkinlik/Kampanya yayına çıkınca **bir kez**
>   (`PublicationNotifier`, kısmi unique indeks, §7 madde 97) + gelen kutusu süzgecine dallar.
> - **E-posta + kod:** `/v1/auth/email/*`, `IdentitySignIn` (Google ile ortak oturum yolu), `RedisOneTimeCodeStore` (telefonla
>   ortak çekirdek), bayrak sunucuda + mobilde **kapalı** (§7 madde 98). Açma adımları: `Progress.md` → `0c` madde 11.
> - Görünmez sözleşme **96 → 99**. Bozma turu: 2/2 · 4/4 · 1/1 · 3/3 · 1/1.
>
> **Sıradaki → `Progress.md` panosunun EN ÜSTÜNDEKİ `⏭️ SONRAKİ OTURUMUN PLANI`** (adım adım, dosya adlarıyla):
> 1) karşılama ekranları · 2) açıklamalı bildirim izni (izin istemek ≠ jeton okumak) · 3) 12.24c push kuyruğu.
> Ayrıntı: `Progress.md` → `# ✅ 3 ARA (3. OTURUM) TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: PLAY GÜN 4 — yedek + tatbikat · 12.24b · Y8 (3 Aralık 2026, ikinci oturum)
>
> **İstek:** ayağa kaldır → dokümanları oku → panonun kod kalemlerini öncelikle bir oturuma sığacak kadar yap → doküman +
> commit + push. Plan: 🔴 yedek → 🔴 12.24b → 🟠 Y8. **Üçü de kapandı → kod tarafında Play iç testine kadar açık 🔴/🟠 yok.**
>
> - **Yedek** (`deploy/backup/` + compose `backup` servisi): her yedek karalama bir veritabanına **geri yüklenerek** doğrulanır;
>   geri yüklemenin tek sahibi `restore.sh`. 🐛 İlk taslak `if run_once` → bash `set -e`'yi kapatıyor → bozuk yedek
>   **başarılı** sayılıyordu (ölçüldü). Canlı tatbikat: boş Postgres'e geri yükleme, API onun üstünde, **61 tablo aynı**
>   (ilk karşılaştırmanın iki "eşleşmesi" boş listeydi — vakum yakalandı, karşı yön koşuldu).
> - **12.24b**: defter `IgnoreQueryFilters` + `UserDeleted`; okunabilirlik testi (eski test bozmalarda yeşil kaldı). 🔬 EF
>   bağımlı başına **tek** uyarı yazıyor → 15 değil **19** riskli ilişki; tasnif **modelden** türeyen testte.
> - **Y8**: `/gizlilik` + `/hesap-silme` **API'de** (panel değil), betiksiz CSP, destek adresi guard'da zorunlu, Caddy kök alan
>   adında yalnız iki yol, adres dört dosyada kilitli. Canlı: `/gizlilik` 404 — gizlilik + KVKK metninin **hiç sürümü yok**.
> - Görünmez sözleşme **93 → 96**. Bozma turu **12/12** (biri ikinci denemede).
>
> **Sıradaki:** insan işleri (`Progress.md` → `0c` madde 10: `SITE_DOMAIN` DNS · `SUPPORT_EMAIL` · yedeğin sunucu dışı kopyası ·
> metinlerin yayını) + Y1 · Y20 · sunucu · Y6. Kod (⚪): 12.24c · 12.24e · 12.25 · Y17. Ayrıntı: `# ✅ PLAY GÜN 4 TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: PLAY GÜN 3 — Y19 + yığının kodu (Y3 · Y4 · Y14 · DataProtection · TLS) + Y9 (3 Aralık 2026)
>
> **İstek:** ayağa kaldır → dokümanları oku → panodaki işleri öncelikle bir oturuma sığacak kadar yap. Plan: **Y19** (Gün 2'nin
> kalanı) → Gün 3'ün **kod** kısmı → Y9. Yedek **bilerek** alınmadı (canlı geri yükleme denemesi ister).
>
> - **Y19:** `LoginScreen` Google öncelikli; telefon+OTP **yalnız dev'de** (prod'da bağlantı yok **ve** router kapalı).
>   SDK `SocialSignInGateway` arkasında; **vazgeçme hata değil**; kayıt gövdesi tek jeton; prod AAB **client id'siz
>   derlenmez** (üç yönlü gerçek derleme). Canlı Google girişi **Y20**'yi bekliyor.
> - 🐛 **Gerçek hata (iki katmanlı):** Hangfire **iki süreçte** koşuyordu; panelde `Email:Provider=Dev` olduğu için şüpheli
>   giriş uyarısı panelde koştuğunda **kalıcı olarak kayboluyordu** (`AlertedAt` işaretleniyordu). → işler **yalnız API**'de
>   (`runsBackgroundJobs` parametresi). 🐛 Düzeltme panelin sağlığını **503**'e düşürdü (statik `JobStorage.Current`) —
>   bunu testler değil **canlı yığın** yakaladı (aynı süreçteki API fabrikası statiği kurduğu için test yeşildi).
> - **Yığın:** Caddy (TLS) · sabit alt ağ = güvenilen vekil ağı (Y4) · FCM dizini salt-okunur (Y3) · e-posta tek çapadan
>   iki servise (Y14) · panel anahtarları `dpkeys` (12.24d, prod'da yol boşsa panel açılmaz) · yönetim yüzeyleri loopback.
>   **Yerelde gerçekten ayağa kaldırılıp karşı yönleriyle ölçüldü** (ölçüm düzeneğinin üç hatası sonuç kabul edilmeden
>   yakalandı).
> - **Y9** "resmî değildir" ibaresi (Ayarlar → Hakkında). Görünmez sözleşme **90 → 93**. Bozma turu **20/20**.
>
> **Sıradaki:** 🔴 yedek (+ geri yükleme denemesi) · Y8 · 12.24b. İnsan: Y1 · Y20 · sunucu · Y6. Ayrıntı:
> `Progress.md` → `# ✅ PLAY GÜN 3 TESLİM`.
>
> ---
>
> ## 🛠️ SON OTURUM: PLAY GÜN 2 — Y21 · Y12 · Y18 (1 Aralık 2026, üçüncü oturum)
>
> **İstek:** "daha hakkımız var — öncelik sırasıyla bir oturuma sığacak kadar daha geliştir, planla, yap,
> dokümanları güncelle, commit + push". Plan onaylandı: Y21 → Y12 → Y18 (küçükten büyüğe; Y19 bilerek
> alınmadı — canlı doğrulaması Y20'yi, yani kullanıcının açacağı OAuth istemcilerini bekliyor).
>
> - **Y21** (KARAR 2): `POST /v1/deaths` silindi; mobilde form/rota/FAB yok. Approve/Reject **bilerek** kaldı
>   (eski `pending` kayıtlar). Commit `dd44f79` (Y12 ile birlikte).
> - **Y12**: auth uçları üç kovada, politika aksiyon düzeyinde (yansımayla kilitli). 🐛 yeni test paylaşılan
>   fabrikada komşu testin kovasını dolduruyordu → kendi fabrikası.
> - **Y18** (KARAR 1): telefon girişi bayrağı (üretimde kapalı, fail-closed — kayıt arka kapısı dahil),
>   telefonsuz sosyal kayıt, `users.phone` nullable (migration SQL okundu), guard'ın SMS engeli koşullu +
>   "hiç giriş yolu yok" engelleyicisi → 🔑 **API artık Production'da açılabiliyor.** §7 madde 70 tersine döndü.
>   Mobilde yalnız ön adım: `CurrentUser.phone` nullable + `contactLine`.
>
> 🐛 **Plan dışı, gerçek:** (1) telefonsuz hesabın son Google bağı çözülebiliyordu → **kalıcı kilit** (12.7'nin
> "telefon çıpa" gerekçesi çökmüştü; eski test yorumunu okurken bulundu) → tek sahipte 409. (2) Panelde
> telefonsuz kullanıcı formu kaydedilemezdi (MVC'nin örtük `[Required]`'ı), kaydedilse `""` ikinci kullanıcıda
> benzersiz indeksi patlatırdı → boş = NULL.
> 🧪 Bozma turu: Y21+Y12 **3/3**, Y18 **5/5** kırmızı.
>
> **Sıradaki:** **Y19** mobil Google girişi (+ Y20 SHA-1'leri) · Y3 FCM · Y4 vekil ağı · TLS · yedek · Y6 içerik.
>
> ---
>
> ## 🛠️ SON OTURUM: PLAY GÜN 1 — 12.24a + B5 + Y2 + Y10 + Y11 + Y15 + Y16 (1 Aralık 2026, ikinci oturum)
>
> **İstek:** projeyi ayağa kaldır, `ARCHITECTURE.md` + `CODE_REVIEW_CHECKLIST.md` + `Memory_Bank/`'i oku,
> panodaki işleri öncelik sırasıyla bir oturuma sığacak kadar yap, sonunda dokümanları güncelle + commit + push.
> Kullanıcı 1–2 gün içinde **alan adı, sunucu ve Play geliştirici hesabını** açacak.
>
> **Yapılan (`0e` → Gün 1 tamamen):**
> - 🔴 **12.24a KAPANDI** — kritik dosya yükleme açığı. Kapı çağırandan **diske yazmanın tek sahibine**
>   (`LocalFileStorageService` + saf `UploadPolicy`) indi; panel ret filtresi; `/uploads` ikinci hattı
>   (`UploadsStaticFiles`, API+panel tek tanım); konteynerde yayın ağacı **root'un** (ölçüldü).
> - 🟠 **B5** API güvenlik başlıkları · 🔴 **Y2** flavorsuz AAB derlenmez (iki yönlü gerçek derleme) ·
>   🟠 **Y11** geçici hata oturumu düşürmez · 🟠 **Y10** zorunlu güncelleme kapısı (`GET /v1/app/version`,
>   anonim, fail-open) · 🟡 **Y15** Seq port çakışması · 🟡 **Y16** §9 düzeltmesi.
> - Görünmez sözleşmeler **86 → 90**. Bozma turu **13/13 kırmızı**.
>
> 🔬 **Ölçülen ve not edilen:** ad temizliği bozulduğunda panelin *kötü dosya* testi yeşil kaldı — HTML
> zaten tür kapısında düşüyor (iki bağımsız sebep); ad ayağını *iyi görsel* testi tutuyor (kırmızıya döndü).
> ➕ **Plan dışı:** GIF additive olarak kabul edildi (haber aynası için) · haber aynası da kapıdan geçiyor
> (kaynağın `image/*` beyanı SVG'yi kapsıyordu → ikinci bir XSS yolu kapandı).
>
> **Sıradaki:** Gün 2 — Y18 · Y19 · Y12 · Y21 (Y19'un canlı doğrulaması Y20'yi bekler). Ayrıntı:
> `Progress.md` → `# ✅ 12.24a + PLAY GÜN 1 TESLİM`.
>
> ---
>
> ## 🚀 SON OTURUM: GOOGLE PLAY TEST YAYINI — MASTER ANALİZ (1 Aralık 2026) — *kod değişikliği YOK*
>
> **Bağlam:** ~3 aydır geliştirme yok; Apple Developer hesabı hâlâ yok → kullanıcı 4–5 gün içinde
> **yalnız Google Play**'den teste çıkmak istiyor. İstek: dokümanları + kodu + mimariyi incele,
> teste çıkmak için gerekenleri `Progress.md`'nin başındaki panoya yaz. **Çıktı:** pano →
> **`🚀 0`** bölümü (Y1–Y21 + mevcut maddelerin önceliği + insan işleri + Play Console taslağı +
> gün gün sıra).
>
> **Önce ölçüldü:** `flutter analyze` 0 · `flutter test` **904/904** · prod flavor yayın APK'sı
> temiz derlendi → hedef SDK **36** ✅ · hassas izin **yok** · yerel kütüphaneler **16 KB** hizalı ✅ ·
> `.NET CI` HEAD'de yeşil (`dotnet test` koşulmadı — Docker kapalıydı, kod değişmedi).
>
> 🔴 **En kritik yeni bulgular:** **Y1** uygulamaya gömülü `kadirli.app` alan adı **kayıtlı değil**
> (RDAP 404 — boşta kaldıkça başkası alıp yayınlanmış sürümün trafiğini alabilir) · **Y2** yayın
> derlemesi `FLAVOR=prod` verilmezse sessizce `10.0.2.2`'ye bağlanıyor · **Y3** üretim yığınında
> push **hiç bağlı değil** (FCM env + mount yok) · **Y4** `TRUSTED_PROXY_NETWORK` şablonu Docker
> ağlarıyla eşleşmiyor → bütün kullanıcılar **tek IP** (auth 5/dk/IP, `refresh` dahil) · **Y5** sunucu
> telefon numarasını doğrulamıyor → SMS bağlandığı an para harcayan uç · **Y6** üretim sözlükleri
> yer tutucu (10 mahalle). 🟠 **Y11** jeton yenileme 429/5xx'te kullanıcıyı **çıkış yaptırıyor** ·
> **Y10** zorunlu güncelleme kapısı yok (sonradan eklenemez) · **Y7** incelemeci için demo giriş yok ·
> **Y8** hesap silme web sayfası yok. ⚪ **.NET 8'in desteği 10 Kas 2026'da bitti** (Y17).
>
> 📌 Var olan 🔴'ler hâlâ açık ve kritik yolda: **12.24a** (dosya yükleme) · yedek · TLS.
> *(Önceki oturum — 31 Ağu 2026 — 12.25 "cihaz saatine güven" açılmıştı; yalnız Progress.md'ye
> yazılmıştı, bu dosyaya hiç girmemişti.)*
>
> 🔑 **Aynı oturumda iki ÜRÜN KARARI (kullanıcı) — liste buna göre güncellendi:**
>
> **KARAR 1 — SMS'li giriş KAPANIYOR, vatandaş girişi Google ile** (iOS'a geçerken + Apple ile giriş,
> App Store 4.8). Önce soru olarak soruldu, etkisi ölçülerek cevaplandı, sonra karar verildi.
> Gerekçe: SMS sağlayıcısı + gönderici başlığı onayı kritik yolun en uzun dış kuyruğuydu; Play'den
> kuran herkesin Google hesabı var; mağazada sürüm yokken auth kontratını değiştirmek bedava.
> 🔴 12.7'nin *"telefon çıpa olarak kalır"* kararını **bilerek** geri alıyor (§7 madde 70 tersine
> döner). Bedeli açıkça yazıldı: yasaklanan kişi yeni Google hesabıyla dönebilir — ilan `pending`
> başladığı ve vefat yönetimde kaldığı için hasar moderatör yükünde kalır. **Uygulama yolu:**
> mobilde telefon/OTP ekranları kalkar; backend OTP'si **silinmez, `Auth:Phone:Enabled` bayrağıyla
> kapanır** — 35 backend test dosyası test kullanıcısını OTP ile giriş yaptırıyor (`GetUserTokenAsync`
> 23 yerde). Ölçülen etki yüzeyi: `users.phone` zorunlu+benzersiz · `register` OTP jetonunu zorunlu
> tutuyor · mobil `CurrentUser.phone` `required` (sunucu boş gönderirse **ayrıştırma patlar**) ·
> guard'ın SMS engeli telefon kapalıyken de API'yi açtırmaz · Google girişi için **üç SHA-1** (debug ·
> yükleme · **Play uygulama imzalama** — sonuncusu eksikse giriş yalnız mağazadan inende bozulur).
> → **Y18** (backend) · **Y19** (mobil = 12.8'in Google ayağı) · **Y20** (OAuth + SHA-1 + compose
> `Auth__*`). Eski **Y5** (SMS pumping) D'deki SMS satırına *"yeniden açılırsa aynı commit'te"*
> koşuluyla taşındı; eski **Y7** (incelemeci demo girişi) düştü — incelemeci kendi Google hesabıyla
> girer. A'daki *"SMS — yayının TEK GERÇEK BLOKAJI"* satırı **D'ye** (kararla ertelenen) taşındı.
>
> **KARAR 2 — vefat ilanını YALNIZ yönetim yayınlar, vatandaş yalnız görür.** Vatandaş gönderimi
> (mobil `/vefat-bildir` formu 11.11'de eklenmişti → `POST /v1/deaths` → `pending`) ürünün istenen
> davranışı **değildi**; kullanıcının ifadesiyle *"geliştirme aşamasındaki kararsızlıklardan doğan
> yanlış planlama"*. Panel ve yönetim API'si zaten **ayrı yoldan** (`AutoApprove: true`) yayınlıyor —
> kalacak olan o. → **Y21**; eski **Y13** (vefatta "Bildir" yok) düştü — vefat artık vatandaş içeriği
> değil, Play UGC kapsamı yalnız ilan.
>
> 🔑 **Bu oturumun dersi (kullanıcının tespiti):** bir içerik akışını kurmadan önce *"bu içeriği
> KİM oluşturur — vatandaş mı, yönetim mi?"* sorusu kullanıcıya **açıkça** sorulmalı. Vefat gönderimi
> 11.11'de bu soru sorulmadan kuruldu ve ancak yayına çıkarken fark edildi.
>
> 🧹 Kod değişikliği **yok**. Değişen yalnız `Progress.md` · `Active_Context.md` · `CLAUDE.md`.

> ## 🚧 ÖNCEKİ OTURUM: BAĞIMSIZ DENETİM (20 Ağustos 2026) — *6 bulgu, biri KRİTİK* → **12.24 AÇILDI**
>
> **Yeşil taban ÖNCE ölçüldü, bulgular SONRA arandı:** proje uçtan uca ayağa kaldırıldı
> (Postgres/Redis/Seq · API `:5005` · panel `:5203` · **Android emülatöründe çalışan uygulama**),
> `dotnet test` **1325/1325** · `flutter analyze` **0** · `flutter test` **904/904**.
> **Bu sıra fazın tezidir:** *yeşil bir takım "hata yok" demez, "testlerin baktığı yerde hata
> yok" der.* Kod değişikliği **yapılmadı** — çıktı bir **plan**: `Progress.md` → `# 🚧 12.24`.
>
> 🔴 **B1 — YAYIN BLOKAJI, SMS'ten önce gelir.** Panelden dosya yüklerken istemcinin verdiği ad
> **hiç temizlenmiyor** ve hedef yolun `uploads/` altında kaldığı **doğrulanmıyor**. `moderator`
> (en düşük panel rolü) yükleme dizininin **dışına** yazabiliyor; konteynerde yayın ağacı
> `--chown=app:app` olduğu için panelin **kendi betiği** ezilebilir → `super_admin` yükselmesi.
> Görsel olmayan dosya da yüklenip **`text/html` + 200** ile servis ediliyor (depolanmış XSS),
> boyut tavanı **yok**. **Uçtan uca çalıştırılarak ölçüldü.** ⚠️ **CSP durdurmaz** — dosya kendi
> origin'imizden ve nonce'lu `<script src>` ile geliyor, yani CSP açısından **meşru**.
> 🔑 Kök neden bir *sınıf* değil bir *sahiplik* hatası: temizlik **çağıranda**
> (`FilesController`) yaşıyor, **diske yazmanın tek sahibinde** (`LocalFileStorageService`)
> değil — panel **ikinci çağıran** ve korumayı tekrarlamıyor (8 controller · 15 çağrı).
> 🔒 Ayrıntısı `Progress.md`'ye **bilinçli olarak tarifsiz** yazıldı: depo **herkese açık** ve
> `Memory_Bank/*.md` her oturum push ediliyor (11.18 sızıntısının ikinci yüzü).
>
> 🔴 **B2 — rıza defteri KVKK kanıtını gösteremiyor.** Hesap silinince rıza satırı DB'de
> **kalıyor** (12.16'nın bilinçli kararı) ama defter onu **göstermiyor** ve ekran
> *"Henüz hiç rıza kaydı yok"* yazıyor — yani **yanlış bilgi veriyor**. Kontrollü deneyle
> ölçüldü (3 satır → 0, satırlar DB'de duruyor). Mekanizma: `User`'da soft-delete sorgu
> süzgeci var, `UserConsent`'te yok; `Include(c => c.User!)` **zorunlu** gezinti kuruyor →
> iç birleşim → satır eleniyor. EF bunu açılışta **15 kez** uyarıyor; uyarılar bugüne kadar
> **hiç tasnif edilmemiş**.
> 🐛 **Mevcut test YEŞİL ve fazın en öğretici yeri burası:**
> `DeletingTheAccount_KeepsTheConsentRecord…` doğrudan `UserConsent`'i sorguluyor (gezinti yok
> → süzgeç devreye girmiyor), yani **saklanmayı** ölçüyor, **okunabilmeyi** değil. Sözleşme
> *"kanıt kaybolmaz"* diyor, test *"satır tabloda duruyor"* diyor — ve **aradaki boşlukta canlı
> bir hata yaşıyordu.**
> 🔬 Kod tabanı bu tuzağı **zaten biliyor**: `GetMyFavoritesQuery` aynı mekanizmayı yorumunda
> açıklıyor ve `f.Ad.DeletedAt == null`'ı bilinçle yazıyor. Bilgi vardı, **genellenmedi**.
>
> 🟠 **B3 — push kuyruğunun tavanı.** `SendPushNotificationsJob` koşu başına **tam 500** satır
> işliyor (döngü yok) + `Cron.Minutely` = **500 push/dk sert tavan** → 20.000 alıcıda son
> telefon **40 dakika** sonra çalıyor. 🔴 Sıra **global FIFO**, öncelik kolonu yok → **elektrik
> kesintisi** bildirimi rutin bir duyurunun **arkasına** düşüyor (12.3 kesintiyi bilinçle
> *"bir duyurudur"* yapmıştı; o karar bu kuyrukla birleşince **acil olan en yavaş gidiyor**).
> Panoda kuyruk derinliği **görünmüyor** — *"Kuyrukta"* der, *"40 dakika"* demez.
> 📌 **Yazma tarafı ölçüldü ve bugün sorun DEĞİL:** 20.012 alıcılık gerçek gönderim **1,37 sn**.
>
> 🟠 **B4/B5/B6 — dağıtım.** **DataProtection anahtarları hiç yapılandırılmamış** (ölçüldü) →
> `release.yml` etiketi commit SHA olduğu için **her dağıtım yeni konteyner** → **her dağıtımda
> bütün panel oturumları düşer** ve antiforgery kırılır; replika 2 olduğu gün belirti
> **rastgeleye** döner (*"form bazen gönderilmiyor"*) ve sebebi hiçbir logda yazmaz ·
> **API'de hiç güvenlik başlığı yok** — oysa kullanıcı yüklemelerini servis eden origin
> **odur** (panel 12.9'da CSP aldı, API atlandı) · yığında **yedekleme YOK** ve **TLS/ters
> vekil YOK** (yığın vekili **varsayıyor** ama **sağlamıyor**).
>
> ✅ **Denetimin doğruladığı OLUMLU şeyler (bunlar da ölçüm):** Değişmez Kural 3 dört modülde
> **canlı** tutuyor (onaysız kayıt public uçtan çıkmıyor) · `ProductionReadinessGuard` dokuz
> engelleyiciyi **gerçekten** zorluyor (Hangfire panosu dahil — belge *"olmalı"* demiyor, kapı
> **kapatıyor**) · hız sınırlayıcı `ForwardedHeaders`'tan **sonra** kurulu (sıra doğru) ·
> Seq üretimde kimlik doğrulamalı ve `uploads` volume'ü paylaşımlı (**12.21'de kapanmış**,
> panodan silindi) · panel **20.012 kullanıcıda** hızlı (Dashboard 40 ms) · mobilde **0 TODO,
> 0 `print()`** · `CS8604` uyarısı **incelendi ve gerçek hata DEĞİL**.
>
> 🔑 **Fazın dersi:** altı bulgunun **beşi** tek bir cümlenin tekrarı — **kilidin KAPSAMI,
> hatanın SINIFINDAN dar.** 12.9 · 12.11 · 12.19 · 12.20 hep bunu yazdı. İkinci ders daha
> sivri: **bir testin yeşil olması, ölçtüğü şeyin sözleşmenin kendisi olduğu anlamına gelmez.**


> ## ✅ SON OTURUM: FAZ 12.23 TAMAMLANDI (20 Ağustos 2026) — *SharedPreferences sertleştirmesi*
>
> **Yeşil taban:** `flutter analyze` **0** · `flutter test` **904/904** (865 → **+39**) ·
> `dotnet test` **1325/1325**. **Backend'e tek satır dokunulmadı**, DTO değişikliği **yok**,
> migration **yok**. Görünmez sözleşme **84 → 86**.
>
> **Nereden çıktı:** kullanıcının sorusu — *"`SharedPreferences` kullanımımız başarılı mı?
> Abim sorun yaşıyor, Flutter'dan vazgeçmeyi düşünüyor."* Önce **denetim** koşuldu (kod
> değişikliği yok), altı bulgu çıktı; beşi kapatıldı, altıncısı **tetikleyici koşuluyla**
> panoya yazıldı.
>
> 🔑 **Envanterin en önemli bulgusu bir YOKLUKTU ve olumluydu: jetonlar prefs'te DEĞİL**
> (`flutter_secure_storage`). Yedi anahtarın hepsi küçük yerel durum. Yani sınıfın en
> tehlikeli hasarı bu projede hiç yaşanmıyor. 📌 **Abinin iddiasına cevap:**
> `SharedPreferences` Flutter'ın icadı değil (Android'in kendi API'si / `NSUserDefaults`);
> native'e geçmek bu sorunları çözmez, aynı API'leri doğrudan kullanmak olur. **Ama iddia
> boş da değildi** — aşağıdaki KARAR 2, sahada en çok bildirilen *"oturum bozuldu"*
> vakasının birebir kendisiydi ve **bizde de açıktı**.
>
> 🔴 **KARAR 1 — tercih deposu AÇILIŞI ÖLDÜREMEZ.** `main()` çıplak bir `getInstance()`
> bekliyordu: patlarsa belirti **siyah ekran**, sebep **hiçbir yerde** (hata yakalayıcıları
> 20 satır sonra bağlanıyor). Artık `PreferencesBootstrap.open()` → bellek içine düşer,
> sebep **yakalayıcılar kurulduktan sonra** raporlanır. Kalıp yeni değil:
> `FirebasePushMessaging.tryInitialize`ın aynası — ve prefs push'tan **önce** koşuyor.
> 🔑 Düşmenin güvenli olduğu **ölçüldü**: yedi anahtarın yokluğu tek tek sayıldı, hiçbiri bir
> şeyi *yanlış* yapmıyor, yalnız *unutuyor* (özellikle `auth.cachedUser` boşalsa da **oturum
> düşmez** — jetonlar ayrı depoda). 🔴 **Ama sessiz olamaz:** bellek içi depoda yazma
> **başarılı GÖRÜNÜR** ve kapanınca kaybolur → Ayarlar ekranı bunu **yazıyor**
> (`preferencesDegradedProvider`). ⚠️ `setMockInitialValues` bu iş için **kullanılamaz**
> (`@visibleForTesting` → `flutter analyze` kırmızı); yol `InMemorySharedPreferencesStore`.
>
> 🔴 **KARAR 2 — Android yedeklemesi kapalı, İKİ YÖNDEN.** Manifest hiçbir şey demiyordu →
> Auto Backup **varsayılan AÇIK**: (a) `auth.cachedUser` **düz metin profil** buluta
> gidiyordu (KVKK bloğuyla çelişki), (b) `EncryptedSharedPreferences` yedekten dönen cihazda
> **çözülemez** (anahtar cihaza bağlı) → jeton okuması patlar. 🔴 **`allowBackup="false"`
> TEK BAŞINA YETMİYOR ve bu ÖLÇÜLDÜ:** Android belgesi API 31+ için *"bazı üreticilerde
> cihazdan cihaza aktarımı kapatmaz"* diyor → `dataExtractionRules` de yazıldı (iki bölüm de
> dışlıyor). Tek satırlık düzeltme korumayı **var görünürken yok** bırakırdı — **12.22'nin
> ölü trigram indeksiyle aynı hasar sınıfı**. ⚠️ Dışlama **dosya** seviyesinde: seçim
> hep-ya-hiç; feda edilen (cihaz değiştirince kaydedilenlerin gitmesi) zaten **yazılı** bir
> sınırdı (§7 madde 62) — karar sözleşmeyi bozmuyor, **teyit ediyor**.
>
> **Diğer üç:** `_writeCachedUser`/`_clearCachedUser` `Future`'ı yere düşürüyordu → açık
> `unawaited` · **`AdDraftStore`'un yorumu dört fazdır yanlıştı** (*"her değişiklikte"* diyor
> ama arka plan kancası **hiç yoktu** → yorumun saydığı senaryo tam olarak kapsanmayan
> senaryoydu; kanca eklendi, yorum hizalandı) · **üç deponun birim testi hiç yoktu** (28 test).
>
> 🔬 **S6 — `SharedPreferencesAsync` geçişi İNCELENDİ, YAPILMADI.** Legacy'nin tek gerçek
> zaafı isolate'ler arası tutarsızlık; arka plan isolate'i prefs'e **hiç dokunmuyor**
> (ölçüldü, `reload()` de hiç çağrılmıyor) → bugün gerekmiyor. 🔴 **Tetikleyici koşul ve
> nasıl yapılacağı** panoya yazıldı (`Progress.md` → 🚦 pano, bölüm B): resmî göç aracı var,
> Android'de depolar **ayrı** ve göç **tek yönlü**, `SharedPreferencesWithCache` seçilmeli
> (senkron okuma = *ilk kare doğru* tasarımı).
>
> 🧪 **Bozma turu: 14 kilit, 14 kırmızı.** İkisi bilinçli eklendi ve turun değerli yarısı
> onlar — *"her zaman bozuk de"* ve *"yedekleme kapısının tek yönünü sil"*: ikisi de
> **koruma var görünürken yok** sınıfını ölçüyor.
>
> 🔑 **Fazın dersi: bir yorum SIKLIK iddia ediyorsa (*"her değişiklikte"*), madde 80'in
> kapsamındadır ama `CommentReferenceTests` onu YAKALAYAMAZ** — sarkan işaretçi değil,
> **yanlış iddia**. Çağrı yerlerini saymaktan başka yolu yok.

---

> ## Önceki oturum — FAZ 12.22 (19 Ağustos 2026) — *performans / ölçek*
>
> **Yeşil taban:** `dotnet test` **1325/1325** (1290 → **+35**) · `flutter analyze` **0** ·
> `flutter test` **865/865**. **Mobilde tek satır değişiklik yok**, DTO değişikliği **yok**.
> Migration **1** (yalnız indeks — şema ve snapshot değişmedi). Görünmez sözleşme **82 → 84**.
>
> ## 🔑 Fazın başarı ölçütü bir hız değil bir CÜMLEYDİ. Cümle artık var:
> ## > *En sıcak altı public ucun **p95'i 14–19 ms**, hata oranı **%0,00** — 50 eşzamanlı kullanıcı, 2 dakika.*
> Bütün sayılar + ölçüm koşulları + **ölçümün nasıl yalan söyleyebileceği**:
> **`Memory_Bank/Performance_Baseline.md`** (yeni dosya).
>
> 🔑 **TESLİM EDİLEN — 12.22a:** `PerformanceBehavior<,>` (kapsam **tipten türer**) ·
> `RequestHistogram` (saf, sabit kovalı, **birleştirilebilir**) · `RedisRequestMetrics` +
> 15 sn'lik flush (mutlak, **fail-open**) · panelde **Performans** ekranı (yalnız-admin,
> sıfırlama denetim izli) · `perf/baseline.js` (k6) + `perf/README.md`.
> **12.22b:** iki **ölü** trigram indeksi düzeltildi · sıcak uçlar **ölçülmüş gerekçeyle**
> cache'siz bırakıldı · iki kontrat kararı panoya taşındı. **12.22c:** 4 bozma, 4 kırmızı.
>
> 🔴 **KARAR 1 — ölçüm halkası `CachingBehavior`'ı SARAR.** Sıra bir stil tercihi değil,
> **sayının doğruluğu**: ölçülen şey *"handler ne kadar sürdü"* değil **"çağıran ne kadar
> bekledi"**. Cache HIT'te handler hiç koşmaz ama bekleyen yine bekler — halka cache'in
> içine konsaydı sıcak uçların p95'i **sistematik olarak iyi** görünür ve bunu hiçbir şey
> söylemezdi. (§7 madde 83; sıranın birinci halkası hâlâ ortam kapısı — iki test bunu
> birlikte kilitliyor.)
>
> 🔴 **KARAR 2 — ham örnek değil, SABİT KOVALI HİSTOGRAM.** Sebep tek: **API ve panel ayrı
> süreçlerdir**, kovalar toplanarak birleşir. Süreç içi bir ölçüm panelde *doğru görünen
> yanlış* bir p95 basardı — ve yanlış sayı basan bir ölçüm ekranı, ölçüm olmamasından
> **kötüdür**. Bedeli bilinçli: yüzdelikler **yaklaşıktır ve gerçeğin ÜSTÜNÜ söyler**;
> yaklaşıklığın *yönü* sözleşmenin parçası (altını söyleyen bir ölçer yavaşlığı **gizler**).
>
> 🐛 **İKİ TRİGRAM İNDEKSİ ÖLÜYDÜ — Haziran 2026'dan beri.** `ix_ads_title_trgm` ve
> `ix_places_name_trgm` **ham kolon** üzerineydi, oysa projedeki **her** arama
> `ToLower().Contains(...)` yazıyor → `lower(kolon) LIKE`. İfade indeksinde ifade **birebir**
> eşleşmek zorunda. 🔬 20.005 satırda: `Seq Scan` **29,2 ms** → `BitmapOr` **0,75 ms (39×)**.
> 🔑 Hasarın ikinci katmanı daha sinsi: indeks **vardı**, yani *"indeks var mı?"* sorusunun
> cevabı **yanlış bir 'var'**dı. 🔑 Ve **tek indeks yetmezdi**: `title OR description` için
> Postgres `BitmapOr`'u ancak **her iki tarafta** indeks varsa kurar — yalnız başlığı
> düzeltseydik hiçbir şey değişmez, *"düzelttik"* deyip geçerdik. §7 madde **84**,
> `TrigramIndexTests` (kapsam **`pg_indexes`'ten türer**, migration taramasından değil).
>
> 🐛 **Yük testi ilk koşusunda uygulamayı değil HIZ LİMİTİNİ ölçtü** (300/60 sn, tek IP) ve
> 429 hızlı döndüğü için tablo **çok iyi** göründü: **p95 = 1,7 ms**. Ölçümün yalan
> söylemesinin en sinsi biçimi *iyi* bir sayıdır. Betik artık bunu kırmızıya düşürüyor.
> 🐛 **Betiğim 2 dk koştu, 5,4 milyon yineleme "tamamladı", tablo BOŞ çıktı ve koşu BAŞARILI
> göründü** (k6 metrikleri yalnız init bağlamında kabul ediyor). Ölçüm altyapısının **kendi
> sessiz hatası** — bu fazın konusunun başına geldi.
> 🐛 **Panel, API'nin ölçümlerini SESSİZCE düşürüyordu** (canlı doğrulama): iki süreç farklı
> kova sürümündeyken `TryParse` 9 kaydı reddetti. Reddetmek **doğruydu**, **sessizce**
> yapmak yanlıştı → sayılıyor, `Degraded` işaretleniyor, sebep loglanıyor, ekran yazıyor.
> 🐛 **`AuditAction "reset"` Türkçe etiketi unutuldu** → denetim izi *"Bilinmeyen işlem"*
> basıyordu. Yakalayan benim testim değil, **projenin kendi koruması** oldu
> (`PanelAuditLogTests`, kapsamını **kaynaktan türetiyor**).
>
> 🔬 **`/v1/power-outages` ÖLÇÜLDÜ, KARAR VERİLMEDİ — ve verilmemesi doğru.** Gövde doğrusal
> büyüyor: 10.000 satır → **3,7 MB**, 20.000 → **7,5 MB**. 🔑 **Planın beklentisi düzeldi:**
> darboğaz sorgu değil (20k'da sunucu **31 ms**), **gövde** → cache bunu **çözemez**, tarih
> penceresi çözer. Ama mobil listede **geçmiş kesintileri de gösteriyor** (*"Sona erdi"*),
> yani pencere eski sürümlerde **görünen** bir davranış değişikliğidir → **kontrat kararı**,
> panoya taşındı. 📌 `start_time` indeksi de **eklenmedi ve bu da ölçüldü** (tam sıralı
> okumada seq scan + quicksort zaten en iyi plan).
>
> 🔬 **Haber senkronunun maliyeti ölçüldü ve dokümandaki tahmin DÜZELDİ:** 102 haber =
> 3 liste isteği + 178 görsel + **32,5 MB**. Tam arşiv (27.284) → ~273 istek ✅ ama
> **~8,9 GB görsel**, dokümandaki ~1,6 GB **değil**. Fark bir tahmin hatası değil: 12.14b
> metin arası görselleri de aynalamaya başladı (~5,5×).
> 📌 **Tüm arşiv BİLEREK ÇEKİLMEDİ** (kullanıcı talimatı); yerelde 78 → **180** haber,
> ayar `News:Backfill:MaxPosts` **50'de bırakıldı**.
>
> ⚠️ **Yan gözlem (kapsam dışı, ama yazılmalı):** API ve panel **iki ayrı Hangfire sunucusu**
> çalıştırıyor, **aynı kuyruk** üzerinde. Bu oturumda somut belirti üretti: panelden
> tetiklenen arşiv koşusu **panel sürecinde** koştu ve orada ayar farklıydı → iş **hiçbir şey
> yapmadan** "tamamlandı" dedi. Hata yok, log temiz, sonuç yanlış. 12.21 süreçleri ayrı
> konteynerlere aldığı için yapılandırma artık **ayrışabilir**.
>
> ⏭️ **Sırada:** 12.8 sosyal giriş mobil (🔴 Apple bekliyor, **Google ayağı yazılabilir**) ·
> 12.18 adayı kategori bazlı bildirim aboneliği · 🔴 **SMS sağlayıcısı yayının tek gerçek
> blokajı** · 🆕 iki yeni **kontrat kararı** (kesinti tarih penceresi · arşiv derinliği).

---

> ## ✅ SON OTURUM: FAZ 12.21 TAMAMLANDI (16 Ağustos 2026) — *yayın hattı*
>
> **Yeşil taban:** `dotnet test` **1290/1290** (1284 → **+6**) · `flutter analyze` **0** ·
> `flutter test` **865/865**. Migration **yok**, DTO değişikliği **yok**, mobilde tek satır
> değişiklik **yok**. Görünmez sözleşme **81 → 82**.
>
> 🔴 **PLANIN ÖNCÜLÜ ÖLÇÜMLE ÇÜRÜDÜ.** Plan *"çalışma zamanı zaten üretim-bilinçli, eksik
> olan yalnız teslim"* diyordu. API `Production`'da başlatıldı ve **hiçbir `Sms:Provider`
> değeriyle açılmadığı** görüldü: `Dev` → `ProductionReadinessGuard` durduruyor (haklı — SMS
> gitmezse kimse giremez), başka bir ad → `AddInfrastructure` *"Bilinmeyen SMS sağlayıcısı"*
> fırlatıyor (haklı — gerçeklenmiş başka sağlayıcı yok). İki kapı ayrı ayrı doğru, **birlikte
> geçilemez**. Blokaj gerçek ve doğrudur; yanlış olan **hiçbir yerde yazmıyor** olmasıydı.
> 🐛 **Ve bunu hiçbir test söylemiyordu, çünkü test de aynı hatayı yapıyordu:**
> `ProductionReadinessGuardTests` *"sağlıklı üretim"* olarak **`Sms:Provider = "Netgsm"`**
> veriyordu — o sağlayıcı projede **hiç yoktu**. Kapı yıllarca **var olamayacak** bir
> yapılandırmayla doğrulandı. 🔑 **Ders: bir yapılandırmayı test ederken o değerin gerçekten
> SEÇİLEBİLİR olduğunu ölç** (12.17'nin "alana gerçekte ne geliyor" dersinin kardeşi).
> ✅ Kapatılan: `SmsProviders` (tek sahip, DI haritasından **türetiliyor**) · kapının mesajı
> artık ne yapılacağını **söylüyor** · `SmsProviderAgreementTests` uyumu **iki yönlü** kilitliyor.
> 📌 **Panel blokajın dışında** — `Production`'da bugün de açılıyor (canlı doğrulandı).
>
> 🔑 **TESLİM EDİLEN — 12.21a:** iki `Dockerfile` (çok aşamalı · **non-root** uid 1654 ·
> `HEALTHCHECK → /health/ready` · 393/399 MB) · `.dockerignore` (🔴 `secrets/` ve `uploads/`
> dışlandı, **`wwwroot` bilerek dışlanmadı**) · `docker-compose.prod.yml` (paylaşılan
> `uploads` volume'ü · Postgres portu kapalı · Seq **kimlik doğrulamalı**) · `.env.prod.example`.
> 🔴 **`.env` `.gitignore`'da DEĞİLDİ** — eklendi (11.18'de bir parola tam olarak böyle sızmıştı).
> **12.21b:** CI'dan gereksiz `services:`+`dotnet-ef`+migration adımı **kaldırıldı** (dosyanın
> kendi yorumu bunu söylüyordu), adı **`.NET CI`** oldu ve teslim ayrı bir dosyaya alındı
> (`release.yml` → `ghcr.io`, etiket **commit SHA**, `latest` **değil**).
>
> 🔴 **KARAR — migration yarışı: POSTGRES ADVISORY LOCK** (§7 madde 82). Plandaki üç
> seçenekten (c) seçildi: kilit **veritabanında** (§7 madde 60'ın kararının aynısı — Redis
> bilinçli olarak fail-open). 🔑 **Üstelik kurtarması yapısı gereği var:** oturuma bağlı
> olduğu için süreç ölünce Postgres kilidi kendiliğinden bırakır → 12.13'ün `ReapStuckRuns`
> borcu burada **doğmuyor**. ⚠️ Kapsam yalnız `Migrate()` değil **seed'in tamamı** (her blok
> "tablo boş mu?" diye sorup yazıyor) ve kilit **kendi bağlantısında** alınıyor (EF havuzdaki
> bağlantıyı bırakabilir → kilit sessizce düşerdi).
>
> 🐛 **PLAN DIŞI BULGU — `uploads/`'ın %92'si test çöpüydü.** Diskte **1208** dosya, `files`
> tablosunda **95** satır → **1113 yetim** (4,3 MB), kırık **0**. Ad kalıpları sebebi
> söylüyordu (`a.png`·`contract.png` 101'er kez, `govde-601.jpg` 53 kez). **Kök neden:** test
> fabrikaları bağlantı dizesini eziyor ama `FileStorage:UploadDirectory`'yi **ezmiyordu** —
> dosyalar depoya, satırları atılabilir Testcontainers veritabanına gidiyordu (tek test sınıfı
> **11 dosya**). 12.21'de kritik, çünkü o klasör artık **kalıcı bir üretim volume'ü**.
> Düzeltildi (⚠️ **ortam değişkeniyle** — klasör `builder.Build()`'den önce okunuyor, §8 tuzağı);
> tam süit artık **0** dosya bırakıyor. 🧹 1124 yetim **silinmedi, karantinaya alındı**;
> `uploads/` 20 MB → **15 MB**, DB'nin işaret ettiği 95 dosyanın hepsi yerinde.
>
> 🧪 **Bozma turu: 5 bozma, 5 kırmızı — biri ikinci denemede.** `.dockerignore`'a `wwwroot`
> (konteyner açılmadı) · yalnız `panel.css` (açılmadı, dosyayı **adıyla** söyledi) ·
> `uploads` volume'süz (dosya kayıp, volume'lü hâli duruyor — iki yönlü) · advisory kilit
> silindi (test kırmızı) · test yükleme yönlendirmesi kapatıldı (**11 dosya** sızdı).
> 🐛 Sonuncusu ilk denemede **0** verdi: `SetEnvironmentVariable` **süreç geneli** ve diğer
> fabrika hâlâ yönlendiriyordu — §7 madde 70'in *"iki bağımsız sebep"* dersinin tekrarı.
>
> ✅ **CANLI DOĞRULANDI (üretim yığını, api+web `healthy`):** `:8080/health/{live,ready}` ve
> `/v1/announcements` **200** · `:8090/account/login` **200** · oturumlu `/Dashboard/Index`
> **200**, `/Home/Index` **404**, `POST /Dashboard/Seed` **404** (§7 madde 78) · ortam rozeti
> **yok** (rozet canlı-olmayanı işaretler) · Seed butonu **hiç çizilmiyor**.
> 📌 Yan gözlem: taze bir üretim dağıtımı, seed'lenmiş varsayılan parola değişmeden **hiçbir
> ekranı açmıyor** (11.18'in akışı konteynerde de çalışıyor; `secrets/` imaja girmiyor).
>
> 🐛 **`aspnet:8.0` imajında `curl` YOK** → HEALTHCHECK hiç koşmaz ve konteyner, uygulama iyi
> çalışırken **"unhealthy"** damgası yer. Ölçülmeseydi ilk kez dağıtımda görünürdü; CI'a
> *"üretim imajları derleniyor mu"* kapısı bu yüzden eklendi.
> 🐛 **İki `compose` dosyası proje adı verilmezse aynı volume'ü paylaşır** — üretim yığını
> geliştirme veritabanını devraldı ve düştü. `name: kadirliapp-prod` eklendi. 🔴 Asıl tehlike
> hata değil, **hatanın çıkmadığı hâl**: parolalar tutsaydı sessizce üstüne açılırdı.
>
> 🔴 **12.21d — İLK PUSH'TA CI KIRMIZI ÇIKTI ve biri BENİM DEĞİLDİ** (13:31 koşusu, 12.21
> hiç yazılmamışken de kırmızıydı — ölçüldü). **En ciddi bulgu:** `.gitignore`'un
> `[Rr]elease/` deseni (Visual Studio çıktısı için konmuş) **`mobile/test/release/`** ile de
> eşleşiyordu → Faz 11.16'nın **yayın yapılandırması testleri (8 test)** depoya **hiç
> girmemiş**, yalnız bu makinede yaşıyordu. Hasarın ikinci katmanı sessizdi: o testler tam da
> *"hataları `flutter run` ile görünmeyen"* sınıfın bekçisi (AndroidManifest izinleri ·
> Info.plist açıklamaları · dev rotalarının yayına sızmaması) — yani **klonlayan hiç kimsede
> o koruma yoktu**. 🔑 *"Bayrakla kapalı yol = hiç test edilmemiş yol"* kuralının **sürüm
> kontrolü** biçimi: dosya geliştiricide **var** olduğu için her şey yeşil görünür.
> 🐛 İkinci hata benimdi: `release.yml` `github.repository`'yi ham kullanıyordu ve Docker
> depo adları **küçük harf olmak zorunda** (`atahanblcr/KadirliApp` → `invalid tag`);
> yerelde asla görünmez, çünkü `-t kadirliapp-api` yazarken adı biz seçiyoruz.
> 🔬 Üçüncü olarak bir varsayım daha çürüdü: *"mobil testler CI'da hiç koşmuyor"* diyerek bir
> iş eklendi, sonra ölçüldü — `mobile.yml` **zaten var ve yeşil**; yalnız `paths: mobile/**`
> ile tetiklendiği için son iki commit'te koşmamıştı (*"koşmadı" ≠ "yok"*). İş geri alındı.
> ✅ Üçü de yeşil; imajlar yayınlandı: `ghcr.io/atahanblcr/kadirliapp/{api,web}:45d01a4…`.
>
> ⏭️ **Sırada:** ⚡ **12.22 performans/ölçek** (*önce ÖLÇ*) · 12.8 sosyal giriş mobil
> (🔴 Apple bekliyor) · 🔴 **SMS sağlayıcısı yayının tek gerçek blokajı** (kod + anlaşma).

---

> ## ✅ Önceki oturum: FAZ 12.20 TAMAMLANDI (16 Ağustos 2026) — *"iskele kalıntıları + iki kilidin eksik yönü"*
>
> **Yeşil taban:** `dotnet test` **1284/1284** (1276 → **+8**) · `flutter analyze` **0** ·
> `flutter test` **865/865**. Migration **yok**, DTO değişikliği **yok**, **mobilde tek satır
> değişiklik yok**. Görünmez sözleşme **80 → 81**.
>
> 🔑 **TESLİM EDİLEN — 12.20a (B1):** `dotnet new mvc` iskelesinden kalan `/Home/Index` ve
> `/Home/Privacy` silindi (ikisi de **kimliksiz 200** dönüyordu; ikincisi *tahmin edilebilir bir
> gizlilik metni adresinde* İngilizce bir yer tutucuydu — KVKK bloğunun kapandığı hafta).
> `HomeController` artık `[Authorize]`, kalan iki hata aksiyonu `[AllowAnonymous]`, ve
> **muafiyet listesi controller granülaritesinden AKSİYON granülaritesine indi**.
> **12.20b (B2):** `wwwroot/lib/bootstrap` (**7,2 MB · 45 dosya · 0 referans**) silindi ve
> madde 51'in **ikinci yönü** yazıldı. **12.20c (B3):** doküman sayısı 81 → 82.
>
> 🔴 **KARAR 1 — PLAN DIŞI VE BU FAZIN ASIL KAZANCI: panel artık FAIL-CLOSED.**
> Plan `HomeController`'ı kapatıyordu; ama B1'in kök nedeni o sınıf değil, denetimin kendi
> cümlesiydi: *"`FallbackPolicy` yok — yani öznitelik yoksa aksiyon **anonimdir**."* O
> varsayılan durdukça aynı hata her yeni controller'da mümkün kalır ve onu tutan tek şey yine
> **elle tutulan bir muafiyet listesi** olurdu. `FallbackPolicy = RequireAuthenticatedUser()`
> eklendi: koruma bir **taramadan framework davranışına** taşındı (§7 madde 53'ün dersi).
> Yapısal test kalkmadı, **ikinci hat** oldu — fallback *"unutulan aksiyon kapalı doğsun"* der,
> test *"açıkça açılan aksiyon gerekçeli olsun"* der.
> ⚠️ **Ölçülmüş bedeli var ve kabul edildi:** fallback policy **hiçbir uca eşleşmeyen**
> isteklere de uygulanıyor → oturumsuz ziyaretçi var olmayan bir adreste markalı 404 yerine
> **302 → giriş** alıyor (oturumluda markalı 404 canlı doğrulandı).
> ⚠️ **`/health/*` unutulsaydı hasar sessiz olurdu:** probe 302 alır, konteyner "sağlıksız"
> damgası yer, **sebep hiçbir logda görünmez** (12.21'in üzerine kurulacağı zemin).
>
> 🔴 **KARAR 2 — `[Authorize]` ROL LİSTESİZ, ve bunu bir test söyletti.** İlk yazımda panelin
> alışılmış deseni (`Roles = "admin,super_admin,moderator"`) refleksle kopyalandı;
> `PanelModeratorPermissionTests` anında kırmızıya döndü ve **haklıydı**: o rol listesi
> *"bu bir modül ekranıdır ve moderatöre açıktır"* demektir → `[PanelPermission]` + menü satırı
> + matriste anahtar gerekir. Burası modül değil, panelin **hata yüzeyi**.
>
> ➕ **PLAN DIŞI 2 — ters kilit yazılır yazılmaz İKİ KALINTI DAHA düştü** ve denetimin bir
> hükmü **çürüdü**. Denetim üçüncü kalıntı için *"`site.js` kontrol edildi: yaşıyor ve
> kullanılıyor"* demişti; ölçüldü, **kullanılmıyordu**. Düşenler: `wwwroot/js/site.js`
> (yalnız bir yorum satırı), `wwwroot/css/site.css` ve `Views/Shared/_Layout.cshtml.css`
> (ikisi de ölü Bootstrap kuralları; ikincisi ancak `~/KadirliApp.Web.styles.css` bağlanmışsa
> yüklenirdi, **hiçbir görünüm bağlamıyor**). Kilit `wwwroot/lib` altındaki her **dizini** ve
> `wwwroot/{css,js}` altındaki her **dosyayı** kapsıyor; kapsam **dizinden türüyor**.
>
> 🧪 **Bozma turu: 4 bozma, 4 kırmızı — biri ikinci denemede.** 4 numaralı bozma ilk
> kurulumunda **yanlış şeyi ölçüyordu**: öznitelik**siz** aksiyon `HomeController`'a eklendi ve
> kapalı çıktı — ama **sınıftaki `[Authorize]` yüzünden**, fallback yüzünden değil (§7 madde
> 70'in dersi: *"iki bağımsız sebep koruyorsa testin hangisini tuttuğunu ölç"*). Ölçüm yeniden
> kuruldu: hiçbir öznitelik taşımayan **yeni bir controller** — fallback açıkken **302**,
> kapatıldığında **200**. Yani B1'in hâli birebir yeniden üretildi.
>
> 🐛 **Projenin kendi korumaları iki hatamı yakaladı.** İkincisi: `CommentReferenceTests`
> (madde 80), **kendi yazdığım yeni testin yorumunun** sildiğim iki dosyaya dosya yolu olarak
> atıf yaptığını gördü — yani madde 80, yazıldığı fazdan bir faz sonra **onu yazan kişiyi**
> yakaladı.
>
> ✅ **CANLI DOĞRULANDI (panel `:5203` + Android Pixel 9):** oturumsuz `/Home/Index` ·
> `/Home/Privacy` **302** (eskiden 200), `/Home/Error` · `/account/login` · `/health/live`
> **200**, `/lib/bootstrap/…` · `/js/site.js` · `/css/site.css` **302** (eskiden 200),
> `/css/panel.css` · `/lib/leaflet/leaflet.js` **200**; oturumlu (super_admin) `/Home/Index`
> **404** ve gövde markalı Türkçe (*"Hata 404 · Sayfa bulunamadı · İstenen adres: /Home/Index"*).
> Emülatörde uygulama açıldı, misafir girişiyle üç uç **200** (`power-outages` ·
> `pharmacies/on-duty` · `announcements`), 13 modül ızgarası yerinde.
>
> 🔴 **YENİ AÇILAN TEK MADDE (panoya yazıldı):** `/Home/Privacy` gitti ve panelde artık **hiç**
> gizlilik metni adresi yok — mağazalar yayında **herkese açık bir URL istiyor** ve metin bugün
> yalnız mobil uygulamanın içinde okunabiliyor. Altyapı hazır (12.16'nın anonim
> `GET /v1/legal/documents/{type}`'ı); eksik olan **karar**, çünkü panelde anonim bir sayfa
> açmak 12.20a'nın az önce kapattığı yüzeyi yeniden açmak demek.
>
> ⏭️ **Sırada:** 🚢 **12.21 yayın hattı** (Apple gerektirmiyor; fail-closed panel + anonim
> `/health/*` artık onun zeminini kuruyor) · ⚡ 12.22 performans/ölçek · 12.8 sosyal giriş
> mobil (🔴 Apple aboneliği bekliyor, Google ayağı yazılabilir).

---

> ## 🔬 Önceki oturum — DENETİM (16 Ağustos 2026, 12.19'dan sonra) — **KOD DEĞİŞİKLİĞİ YOK**
>
> Ortam uçtan uca ayağa kaldırıldı (Postgres/Redis/Seq · API `:5005` · panel `:5203` ·
> **iOS simülatörü** · **Android Pixel 9 / API 37**) ve üç soru ölçüldü.
>
> **Yeşil taban:** `dotnet test` **1276/1276** · `flutter analyze` **0** · `flutter test` **865/865**.
>
> 1️⃣ **Panel canlı buton testi — 210 sayfa, SIFIR ölü buton.** Ölü link 0 · sahipsiz buton 0 ·
> satır içi `on*=` 0 · 4xx/5xx 0. İki yanlış alarm elendi: `_BulkToolbar`'ın **bilerek boş**
> formu ve `Reject`/`Ban`'ın **gerekçe soran** `<details>` popover'ı (onay penceresinden güçlü).
> 12.16'nın *"`data-confirm` butona yazılırsa sessizce açılmaz"* hatası **tekrarlamamış**.
>
> 2️⃣ **Bozma turu — 11 değişmez bozuldu, 11'i de KIRMIZI.** Her bozmadan sonra suite'in
> **tamamı** koşuldu. Backend 7 (madde 21 · 16 · 32 · 34 · 67 · 59 · 44), mobil 4 (madde 75 · 49×3).
> En ince kilit **madde 16** (tek test — kusur değil, `PushDataKeys` düz metin iddia ediliyor);
> en kalın **madde 49'un gün kayması** (12 test). **İddiasız test yok** (118 dosya tarandı).
> 🟢 Yani bu projede *"testi var"* ile *"kilitli"* arasındaki fark **kapatılmış** — ölçüldü.
>
> 3️⃣ **Üç bulgu → `Progress.md` → `# 🔬 DENETİM OTURUMU` + panoda 12.20a/b/c.**
> **B1 🟠** `HomeController`: `/Home/Index` + `/Home/Privacy` **kimliksiz 200** ve İngilizce
> (kural #6'yı ihlal eden **tek** yer). 🔑 Asıl bulgu **testte**: `PanelAuthenticationTests`
> kapsamı assembly'den türetiyor (doğru) ama muafiyeti **controller granülaritesinde** —
> gerekçe yalnız `Error`/`StatusCode`'u karşılarken muafiyet dört aksiyonu birden örtüyor,
> yani yarın eklenecek bir aksiyon **sessizce anonim doğar**. Faz A'nın sorusuna bir soru
> daha eklendi: *"muafiyet hangi granülaritede?"*
> **B2 🟡** `wwwroot/lib/bootstrap` — **7,2 MB, 0 referans**, git'te takipli, anonim servis
> ediliyor. B1 ile **aynı kökten** (`dotnet new mvc`). 🔑 Asıl iş silmek değil: madde 51'in
> kilidi **tek yönlü** (*"referans verilen varlık diskte var mı?"*), tersi hiç sorulmuyor.
> **B3 ⚪** `ARCHITECTURE.md` mobil test dosyası **81 → 82**.
>
> 4️⃣ **İki yeni başlık daha açıldı — ikisi de APPLE GEREKTİRMİYOR, bugün başlanabilir.**
> Gerekçe: puanlamada en düşük iki eksen bunlardı ve ikisi de *kod kalitesi* değil
> **kanıt** eksikliğiydi.
> **🚢 12.21 — Yayın hattı.** Ölçüm sürprizliydi: eksik olan `Dockerfile` **değil**,
> eksik olan **teslim**. Çalışma zamanı zaten üretim-bilinçli — `/health/live`·`/ready`,
> `ProductionReadinessGuard` (birim testli), `PanelAssetGuard` **hepsi var**. Yazılacak
> olan: iki `Dockerfile` · `.dockerignore` · `compose.prod` · CD adımı.
> 🔴 İki ön uyarı: (a) `uploads/` **kalıcı volume** olmazsa ilk yeniden dağıtımda 983
> girişlik görsel gider ve istemci onları *zarifçe gizlediği* için **hiçbir belirti
> olmaz** (madde 61'in aynı sınıfı); (b) iki uygulama da açılışta `Migrate()` çağırıyor →
> çok replikada **yarış**, karar gerekiyor. 🐛 Ayrıca `dotnet.yml` **kendi yorumunda**
> *"artık gereksiz"* dediği iki konteyneri + migration adımını hâlâ koşuyor, ve adı
> "CI/CD" olduğu hâlde deploy adımı **yok** (madde 37'nin CI karşılığı).
> **⚡ 12.22 — Performans/ölçek.** Duruş: **yapı doğru, ölçüm sıfır.** 94 `HasIndex` ·
> GIN/trigram · sayfalama tavanı (public 50 / admin 200) · sorgu yolunda **0** N+1
> (15 şüphelinin hepsi yazma yolunda ve N sınırlı) · cache **6 grup, 85 handler'ın 10'u**
> (sıcak liste uçları bilerek cache'siz). Ama **yük testi yok, p95 verisi yok**.
> 🔑 Bu yüzden puan düşük — kötü olduğu için değil, **bilinmediği** için. Başlığın birinci
> kuralı *önce ölç*, başarı ölçütü bir hız değil bir **cümle**.
>
> ⚠️ **12.20'ye girerken:** `Views/Home/Index.cshtml` silinince
> `PanelExternalOriginTests`'in ~75. satırındaki yorum **sarkan dosya yolu** olur ve
> `CommentReferenceTests` (madde 80) **kırmızıya döner** — bu doğru davranıştır, önce yorum
> düzeltilmeli.

> Önceki güncelleme: 16 Ağustos 2026 — **FAZ 12.19 TAMAMLANDI: üçüncü dış analiz denetiminin
> bulduğu üç delik kapatıldı.** Backend 1251 → **1276** (+25), mobil **865** (12.19 mobile
> dokunmadı). Görünmez sözleşme **77 → 80**. Migration **yok**, DTO değişikliği **yok**.
>
> 🔑 **TESLİM EDİLEN — 12.19a:** `/Dashboard/Seed` artık `[HttpPost]`, Production'da **404**,
> butonu `data-confirm` taşıyan bir **form** ve iş `SeedMockDataCommand` üzerinden geçiyor
> (yani **denetim izi düşüyor** — 12.19a'ya kadar hiç düşmüyordu).
> **12.19b:** `User.cs`'in ölçümün tersini söyleyen yorumu düzeltildi + `CommentReferenceTests`.
> **12.19c:** dört **ölü** durum enum'u silindi, geçişler `AdStatuses.Approved` gibi
> `const string` sabitlerine bağlandı.
>
> 🔴 **KARAR 1 — ortam kapısı CONTROLLER'DA DEĞİL, BORU HATTINDA.** Plan
> `if (!env.IsDevelopment())` diyordu; o `if` aynı hatayı **bir kez daha** mümkün kılar —
> yarın yazılacak ikinci bir bakım aksiyonunda unutulabilir ve unutulduğunu hiçbir şey
> söylemez. Kapı `DevelopmentOnlyBehavior` + `IDevelopmentOnlyCommand`'e taşındı: kapsam
> **tipten türüyor**. Controller'daki 404 **ikinci hat** ve işi güvenlik değil dürüstlük.
> ⚠️ Boru hattındaki **sırası da kuralın parçası**: `AuditBehavior` izi handler döndükten
> *sonra* yazar, kapı ondan sonra dursaydı reddedilen komut çoktan koşmuş olurdu.
>
> 🔴 **KARAR 2 — kapının yönü "izin ver", "reddet" DEĞİL.** `IAppEnvironment` bilinçli olarak
> `IsProduction` taşımıyor: `!IsProduction()` yazan bir kapı, `Staging`/`Test` gibi bugün var
> olmayan bir ortam adı eklendiği gün **sessizce açılır**; `IsDevelopment()` sessizce
> *kapanır*. Sessizce kapanan bir kapı fark edilir, sessizce açılan fark edilmez.
>
> 🔴 **KARAR 3 — 12.19c'de `enum` DEĞİL `const string`.** Denetimin *"enum kullanılmalı"*
> önerisi doğru sorunu görmüş, **kırıcı çözümü** yazmıştı: değer DB'de `varchar` ve **DTO'da
> metin olarak mobile çıkıyor** → tip değişimi §5'i kırar. Kolon değeri **birebir aynı**,
> migration **yok**.
>
> ➕ **PLAN DIŞI EKLER (dördü de gerçek bir boşluğu kapattı):**
> (1) **Mesaj artık yalan söylemiyor** — aksiyon *her* koşuda "başarıyla eklendi" diyordu,
> hiçbir satır yazmadığı koşularda bile. (2) **Panelde ortam rozeti** — panel şehir ölçekli
> ve geri alınamaz işlerin yeri (push · hukuki metin yayını) ama *"burası hangi kurulum?"*
> sorusuna cevap veren hiçbir şey yoktu. 🔴 Rozetin yönü kuralın kendisi: "CANLI" yazan bir
> rozet, unutulduğunda **canlıyı güvenli gösterirdi**. (3) `CommentReferenceTests`'in
> **dosya yolu** ayağı — bu projede bir kuralın "tek sahibi" çoğunlukla bir dosya olarak
> yazılıyor ve o yolların çoğu **mobil tarafta**, derleyicinin göremeyeceği yerde.
> (4) `MockDataSeeder`'a host'tan doğrudan erişimi yasaklayan yapısal test.
>
> 🔬 **BİR VARSAYIM ÖLÇÜMLE ÇÜRÜDÜ:** `<see cref="…"/>` atıflarının derleyici tarafından
> denetlendiği sanılıyordu. Ölçüldü: `cref` yalnız XML belge üretimi açıkken çözülür ve
> **hiçbir projede açık değil** → `<see cref="OlmayanTip"/>` **uyarı bile üretmiyor**.
>
> 🐛 **TESTLER İKİ GERÇEK ÇÜRÜK BULDU (ikisi de ilk koşuda):** (1) `PanelAssetGuard.cs` →
> `PanelExternalOriginTests.EveryLocalAssetReference_Exists` (gerçek ad `…_ExistsOnDisk`).
> (2) Dashboard'ın boş durum metni **ekranda olmayabilen** bir butonu tarif ediyordu —
> 12.19a'da Production'da somutlaştı ama tutarsızlık **11.15b'den beri** vardı (aynı cümle
> moderatöre de gösteriliyordu).
>
> 🐛 **MEVCUT BİR TEST KIRILDI VE KIRILMASI DOĞRUYDU:** `Moderator_CannotSeedMockData`
> GET → 302 bekliyordu, artık **405** geliyor (GET rol kapısına *hiç ulaşmıyor*). Beklenti
> gevşetilmedi, iddia **gerçek kapıya taşındı**.
>
> 🐛 **Bozma turu: 15 kilit, 15 kırmızı — ama biri ikinci denemede.** İlk turda jenerik bir
> kırık cref (`Foo{T,U}.OlmayanUye`) **yeşil kaldı**: testin deseni `{…}` bloğuna uymuyordu
> *ve* jenerik tiplerin `Type.Name`'i arite soneki taşıdığı için sözlükte de bulunamıyordu.
> Yani jenerik atıflar **hiç denetlenmiyordu**. 🔑 **Ders: kapsam doğru olabilir ama DESEN
> dar olabilir** (Faz A'nın kapsam sorusunun üçüncü biçimi).
>
> ✅ **CANLI DOĞRULANDI (panel + Android emülatörü, uçtan uca):** ortam rozeti "Development"
> çizildi → seed butonu form + `data-confirm` (eski `<a href>` yok) → `GET /Dashboard/Seed`
> **405** → `POST` 302 ve *"Hiçbir tabloya dokunulmadı — … hepsi zaten dolu."* (dev DB dolu,
> **mesaj doğruyu söyledi**) → `audit_logs`'a `system`/`seed` düştü ve panelde
> **"Sistem" / "Örnek veri bastı"** göründü → emülatörde (Pixel 9, API 37) uygulama açıldı,
> 6 uç 200 (`/v1/users/me/consents` dâhil).
>
> ⏭️ **Sırada:** 12.8 sosyal giriş mobil (🔴 Apple aboneliği bekliyor, **Google ayağı bugün
> yazılabilir**) · 12.18 adayı kategori bazlı bildirim aboneliği (⚠️ ikinci bir dispatcher
> **yazılmaz**).
> 📌 **Açık kalan tek KVKK maddesi hâlâ kod işi değil:** hukuki metinlerin **gerçek içeriği**
> bir hukukçu tarafından yazılmalı.

---

## Önceki oturum — FAZ 12.17

> Son güncelleme: 15 Ağustos 2026 — **FAZ 12.17 TAMAMLANDI: KVKK mobil. KVKK bloğu (12.16–12.17) KAPANDI.**
> Backend 1244 → **1251** (+7), mobil 824 → **865** (+41). Görünmez sözleşme **74 → 77**.
>
> 🔑 **TESLİM EDİLEN:** yeni mobil modül `features/legal/` — dört ekran (`/yasal` ·
> `/yasal/:type` · `/yasal-surum/:id` · `/yasal-onay`) · kayıt akışında **ön işaretsiz** rıza
> adımı · ayarlarda *"Onayınız: v2 · 15 Ağustos 2026"* + isteğe bağlı izni verme/geri alma ·
> sekme kabuğunu saran **yeniden onay kapısı**.
>
> 🔴 **KARAR 1 — metin gösterilemiyorken KAYIT AÇILMAZ** (§7 madde 76). Bu, projedeki
> varsayılan yönün (§5 *"şüphede kalınca göster"*, §7 madde 49) **bilinçli tersi** ve tersliği
> yazılmak zorundaydı: diğer bütün ekranlarda "veri gelmediyse yine de göster" doğru yön,
> burada aynı davranış **hiç okunmamış bir metne verilmiş onay** üretir — o da hiç alınmamış
> rızayla aynı kapıya çıkar. ⚠️ `AsyncLoading` dalı da kapalı.
>
> 🔴 **KARAR 2 — kararın tek sahibi `ConsentSelection`** (saf sınıf, `initial` **boş** kümeyle
> başlar). Ön işaretli kutu KVKK'da rıza sayılmaz ve kural **tek karakterle** bozulabiliyor;
> bozulduğunda uygulama çalışır, log temizdir, kayıt **hızlanır** — yalnız toplanan bütün
> rızalar **geçersiz** olur. Kilit bu yüzden hem saf hem davranış ayaklı.
>
> 🔴 **KARAR 3 — hukuki metin ekranları YÖNLENDİRME İSTİSNASI** (`AppRoutes.isLegalReading`):
> *"kayıt yarım kaldıysa tek çıkış kayıt ekranıdır"* kuralı bu ekranları da kapatıyordu →
> "oku" bağlantısı kullanıcıyı geri fırlatır ve geriye **okumadan onaylamaktan başka seçenek
> kalmazdı**; yani KVKK bloğunun tamamı boşa giderdi.
>
> ➕ **PLAN DIŞI EK — `GET /v1/legal/versions/{id}`** (§7 madde 77). 12.16 rızayı sürüme
> bağladı ve `consentedVersionId`'yi **söylüyordu** — ama o kimlikten **metne** giden bir yol
> **yoktu**: yeni sürüm yayınlandığı an vatandaş kabul ettiği metni bir daha **hiç
> göremiyordu**. Kanıt bizdeydi, **sahibinde** değildi. 🔴 Taslak **404**; yürürlükten kalkmış
> sürüm **döner** (`isLive:false`); belgenin `IsActive`'ine **bakılmaz** (kanıt tek bir panel
> anahtarıyla kaybolamaz).
>
> ➕ **PLAN DIŞI EK — `core/widgets/rich_html_body.dart`:** HTML gövde çiziminin ortak
> çekirdeği. `NewsBody` **sahipliğini korur**, çizimi ona delege eder — ikinci bir kopya iki
> dosyayı zamanla ayrıştırırdı (birinde `onLinkTap` bağlı, diğerinde değil) ve hiçbiri hata
> vermezdi.
>
> 🐛 **CANLI DOĞRULAMA GERÇEK BİR HATA BULDU — ve hata 12.16'daydı: panelden yeni sürüm açmak
> HİÇ ÇALIŞMIYORDU.** `<input type="date">` MVC'de `Kind=Unspecified` üretiyor, Npgsql
> `timestamptz`'e yalnız UTC yazıyor → "Taslak oluştur" **500**. Yani 12.16'nın bir numaralı
> kuralının (*"metni değiştirmenin tek yolu yeni sürümdür"*) **tek yolu kapalıydı** ve hiçbir
> test bunu söylemiyordu — çünkü 12.16'nın bütün testleri `DateTime.UtcNow` (yani `Kind=Utc`)
> veriyordu. ✅ Çözüm `LegalDates.FromPanel` (tek sahip; saat **kaydırılmaz, etiketlenir**).
> 🔑 **Ders: bir alanı test ederken, o alana GERÇEKTE ne geldiğini ölç.**
>
> 🐛 **Widget testi ilk koşuşunda gerçek bir taşma buldu** (`ConsentCheckTile`, 65 px) —
> projenin yedi kez tekrarlamış `RenderFlex overflow` sınıfının sekizincisi. Golden 360 dp +
> 1.4 ölçekte kilitledi.
>
> 🐛 **Bozma turu: 9 kilit, 9 kırmızı.**
>
> ✅ **CANLI DOĞRULANDI (Android emülatörü + panel, uçtan uca):** panelden metin yayınlandı →
> kayıt ekranında ön işaretsiz kutular + kapalı buton + sebep → metin biçimli çizildi →
> kayıt tamamlandı ve `granted=false` **de** kaydedildi (`source` ve IP sunucuda) → ayarlarda
> onaylanan sürüm göründü → izin verildi (`source=settings`) → **v2 (yeniden onay istiyor)**
> yayınlandı → açılışta yeniden onay ekranı geldi, kapatılamadı ama çıkışı vardı →
> onaylandı (`source=reconsent`, **v1 kaydı silinmedi**) → **v3 (yeniden onay istemiyor)**
> yayınlandı → ekran **açılmadı** ve *"Onayladığınız metni oku (v2)"* butonu belirdi → o metin
> *"artık yürürlükte değil"* uyarısıyla açıldı.
>
> ⏭️ **Sırada:** 12.8 sosyal giriş mobil (🔴 Apple aboneliği bekliyor, **Google ayağı bugün
> yazılabilir**) · **12.19** (dış analiz denetiminin üç deliği; 12.19a acil) · 12.18 adayı
> kategori bazlı bildirim aboneliği.
> 📌 **Açık kalan tek KVKK maddesi kod işi değil:** hukuki metinlerin **gerçek içeriği** bir
> **insan/hukukçu** tarafından yazılmalı. Bugün yerelde yayında olanlar **test metnidir**;
> kod metni seed etmiyor ve etmeyecek (12.16 kararı 1).

---

## Önceki oturum — FAZ 12.16

> Son güncelleme: 14 Ağustos 2026 — **FAZ 12.16 TAMAMLANDI: KVKK belge yönetimi + rıza kaydı.**
> Backend 1182 → **1244** (+62), mobil 824 (değişmedi — 12.16 mobile dokunmadı).
> Görünmez sözleşme **70 → 74**.
>
> 🔑 **TESLİM EDİLEN:** üç tablo (`legal_documents` · `legal_document_versions` ·
> `user_consents`) · iki **anonim** uç (`/v1/legal/documents`, `.../{type}`) ·
> `register` gövdesinde **additive** `consents` · `GET/POST /v1/users/me/consents` ·
> panelde **Hukuki Metinler** (matriste) ve **Rıza Defteri** (yalnız admin).
>
> 🔑 **Modelin merkezinde SÜRÜM var, "onaylandı" bayrağı değil.** Metin panelden
> değiştirilebildiği için rıza, metnin **hangi hâline** verildiğini bilmek zorunda.
>
> 🔴 **KARAR 1 — metin SEED EDİLMİYOR, yalnız belgenin kabuğu açılıyor.** Seed edilmiş bir
> "örnek KVKK metni" er ya da geç yayına çıkar ve vatandaş, hiçbir hukukçunun okumadığı bir
> metne rıza vermiş olur (12.5'in "tahmini koordinat yazma" kuralının hukuki hâli). Sonucu
> ayrıca güzel: taze kurulumda zorunlu belge **yok**, yani kayıt akışı **birebir eskisi gibi**
> çalışıyor ve `consents` gerçekten additive kalıyor.
>
> 🔴 **KARAR 2 — planda olmayan bir eksen bulundu: YAYINDA SÜRÜMÜ OLMAYAN BELGE ZORUNLU
> OLAMAZ.** Sayılmasaydı `IsMandatory` işaretli ama metni yayınlanmamış bir belge **kaydı
> tamamen kilitlerdi**: istemci gösterecek metin bulamaz, sunucu onaysız kaydı reddeder ve
> uygulama **hiç yeni kullanıcı alamaz** hâle gelirdi. Belirti *"kayıt olmuyor"*, sebep
> hiçbir ekranda yazmaz — 12.15'in *"görünmezliğin KAÇ ekseni var?"* dersinin tekrarı.
> Panel tutarsızlığı **uyarı olarak gösteriyor**, kural onu **yutmuyor**.
>
> 🔴 **KARAR 3 — public uçlar ÖNBELLEKLENMİYOR** (bilinçli sapma): önbellek burada
> §7 madde 22'nin hasarını en kötü biçimde üretirdi — vatandaş 15 dk **yürürlükten kalkmış
> metni** okur ve **ona** rıza verir. Uç kayıt akışında bir kez çağrılıyor.
>
> 🔴 **`Publish` öneki ELLE eklendi → `approve`** (§7 madde 19'un **YEDİNCİ** tekrarı).
> Eklenmeseydi: *yalnız başlık düzeltme yetkisi olan moderatör, şehrin tamamının onayladığı
> hukuki metni değiştirebilirdi.*
>
> 🐛 **BOZMA TURU KOŞULDU VE PLANDA OLMAYAN GERÇEK BİR HATA BULDU — fazın en değerli anı.**
> `Publish` komutu "eskiyi yürürlükten kaldır + yeniyi yayınla"yı **tek `SaveChanges`**'te
> yapıyordu ve testler üst üste **üç kez yeşil** koştu. Ölçüldüğünde: **8 koşudan 5'i**
> `23505` ile düşüyordu (`ix_legal_document_versions_one_live_per_document`).
> Sebep — kısmi unique indeks Postgres'te **deyim başına** denetlenir ve **ertelenemez**
> (`DEFERRABLE` yalnız kısıtlarda; kısmi unique indeks kısıt olamaz), EF ise aynı tablonun
> UPDATE'lerini **birincil anahtar sırasına** göre gönderir ve anahtarlar
> `gen_random_uuid()` — sıra **rastgele**. Yani hata, yayınlanan sürümün GUID'i eskisinden
> küçük geldiğinde çıkıyordu: *"bende çalışıyor"* diyen geliştirici **haklı**.
> ✅ Çözüm: iki `SaveChanges`, **tek işlemde** → `IUnitOfWork.ExecuteInTransactionAsync`.
> 🐛 Yan bulgu: var olan `BeginTransactionAsync` **hiç çağrılmamış** ve çağrıldığı an
> patlıyor (`EnableRetryOnFailure` elle açılan işlemleri reddediyor) — arayüzde
> **çalışmayan bir kapı** duruyordu.
> 🔑 **Ders: rastgeleliğe bağlı bir hata, tek koşuluk bir testle kilitlenemez.**
> `LegalPublishTests` geçişi **10 kez** tekrarlıyor (tek tur bu hatayı **%37** kaçırırdı).
>
> 🐛 **Projenin kendi korumaları iki hata daha yakaladı** (ikisi de benim kodumda):
> `data-confirm` **butona** yazılmıştı → `panel.js` dinleyicisi **formun** özniteliğine
> baktığı için onay penceresi **sessizce hiç açılmayacaktı** (geri alınamaz bir aksiyon,
> uyarısız); ve bir **Razor yorumunda** geçen açı parantezli betik etiketi
> `PanelExternalOriginTests`'i kırdı — koruma gevşetilmedi, **yorum** düzeltildi.
> ➕ Ayrıca iç içe `<form>` yazılmıştı: tarayıcı içtekini sessizce atar (buton çizilir,
> tıklanır, hiçbir şey olmaz) → `form=` bağıyla çözüldü.
>
> 🔬 **Bir bozma bilinçli olarak YEŞİL kaldı ve bu bir delik değil, bir ölçüm:** rızayı
> *belgeye* bağlamak davranışı değiştirmiyor, çünkü kabul edilen küme zaten yalnız yayındaki
> sürümleri içeriyor. Kilidin **taşıyıcısı `Validate` değil `LiveVersionsAsync`** — 12.7'nin
> *"iki bağımsız sebep koruyorsa hangisini tuttuğunu ölç"* dersi, `Contract_Audit.md`'ye
> o hâliyle yazıldı.
>
> ⚠️ **Reçeteden tek bilinçli sapma:** admin API controller'ı (`/v1/admin/legal`) **yazılmadı**
> — modül panel-only (12.12/12.1/12.2/12.2b'de verilmiş aynı karar: hiçbir istemcinin
> çağırmadığı uç kümesi, bakımı yapılmayan ikinci bir yüzeydir).
>
> ⏭️ **Sırada 12.17 (KVKK mobil).** ⚠️ **12.17 yazılana kadar zorunlu bir belge
> YAYINLANMAMALI**: yayınlandığı an mobil kayıt akışı `MISSING_CONSENT` alır — geçici çıkış
> `Legal:RequireConsentAtRegistration=false`. 📌 Metin yazımı bir **insan** işi; belgeler
> panelde kabuk hâlinde bekliyor.

---

## Önceki oturum — FAZ 12.7

> Son güncelleme: 13 Ağustos 2026 — **FAZ 12.7 TAMAMLANDI
> Son güncelleme: 13 Ağustos 2026 — **FAZ 12.7 TAMAMLANDI: Sosyal giriş (backend).**
> Backend 1114 → **1182** (+68), mobil 824 (değişmedi — 12.7 mobile dokunmadı).
> Görünmez sözleşme **67 → 70**.
>
> 🔑 **TESLİM EDİLEN:** `POST /v1/auth/social` (Google + Apple) · `user_identities` tablosu ·
> bağla/çöz uçları (`/v1/users/me/identities`) · `GET /v1/users/me` → `linkedIdentities[]` ·
> panelde **"Bağlı hesaplar"** kutusu + denetim izli kaldırma. Apple ayağı **yazıldı ve
> testlendi**, yalnız yapılandırmayla kapalı duruyor (abonelik bekleniyor).
>
> 🔴 **KARAR 1 — plandan bilinçli sapma.** Plan Google için `GoogleJsonWebSignature.ValidateAsync`
> diyordu; o metot **statik ve gerçek Google anahtarlarına bağlı**, yani fazın *"bir numaralı
> gerçek zafiyet"* dediği **`aud` kuralını hiçbir testle kilitleyemezdik** (10.11'in
> `FcmPushService` tuzağı). Yerine iki sağlayıcı için **tek** `JwksSocialTokenVerifier`:
> ikisi de OIDC/RS256, fark yalnız `iss`/`aud`/JWKS adresi — yani **veri**, kod değil.
> İki ayrı sınıf aynı güvenlik kuralına **iki sahip** vermek olurdu (§7 madde 23/38/55).
>
> 🔴 **KARAR 2 — `aud` kilidi İKİ YÖNLÜ.** Tek yönlü iddia (*"yanlış `aud` reddedilir"*),
> **hiçbir jetonu kabul etmeyen** bir gerçeklemede de yeşil kalırdı.
> `TheSameToken_IsAccepted_OnceItsAudienceIsOneOfOurs` birebir aynı jetonun yalnız `aud`
> listesine eklenince **kabul edildiğini** gösteriyor → reddin sebebi **gerçekten o kontrol**.
> (§7 madde 50'nin ve B4'ün dersinin ikinci uygulanışı.)
>
> 🔴 **KARAR 3 — sosyal giriş OTP'yi ATLAMIYOR.** Sosyal kayıt taşıyıcısı **telefon taşımaz**
> ve telefonlu kayıt jetonunun yerine **geçemez** (`token_type` ayrı); `register` **iki jetonu
> birden** ister. Tek jetona indirgenseydi Google hesabı olan herkes OTP'siz hesap açar ve
> *"her hesabın doğrulanmış bir telefonu vardır"* varsayımı **sessizce** çökerdi (§7 madde 70).
>
> 🔴 **KARAR 4 — hesap silinince kimlik satırları FİZİKSEL silinir** (plan bunu saymıyordu):
> kişisel veri **ve** benzersizlik yüzünden kalan satır o kişiyi aynı Google hesabıyla
> **bir daha asla** kayıt olamaz hâle getirirdi.
>
> 🔴 **E-POSTA EŞLEŞMESİYLE OTOMATİK BAĞLAMA YOK** (§7 madde 69): `User.Email` panelden elle
> giriliyor ve **hiç doğrulanmıyor** → otomatik bağlamak, kurbanın adresiyle Google hesabı
> açan saldırgana **doğrudan hesabı** verirdi. Eşleştirmenin tek ölçütü `(provider, sub)`.
>
> 🐛 **BULUNAN GERÇEK HATA: yapılandırma DI KAYDINDA okunuyordu.** Entegrasyon süiti
> "sağlayıcı kapalı" diye 400 döndü — `AddInfrastructure` `builder.Build()`'den önce koşuyor,
> yani kayıt anında okunan değer `ConfigureAppConfiguration` ile **ezilemez**
> (`ARCHITECTURE.md` §8'in kendi yazdığı tuzak). Kod doğruydu ama **kendi testinden
> erişilemiyordu**. → `AddSingleton(sp => …)`. 🔑 Bayrakla kapalı bir yolun *test edilemez*
> hâli, hiç test edilmemiş yoldan farksızdır.
>
> 🐛 İki küçük bulgu daha: `EndpointAuthorizationSweepTests` yeni anonim ucu **yakaladı**
> (bilinçli olarak listeye eklendi) · panel CSS'inde iki sınıf eksikti (`npm run build` —
> 12.10'un "beyaz üstüne beyaz" bulgusu, bu sefer **yazmadan önce ölçüldü**).
>
> ✅ **BOZMA TURU KOŞULDU (14 Ağu) VE BİR DELİK BULDU.** `aud` kapatıldı → 🔴 **4 test**
> (saf + uç); kimlik çalma kapısı devre dışı → 🔴 1 test; **`token_type` kontrolü silindi →
> 🟢 YEŞİL KALDI.**
> 🐛 **Madde 70'in kilidi sahteydi:** test doğru davranışı ölçüyordu ama **yanlış sebepten**
> geçiyordu — sosyal jetonun `phone` claim'i **zaten yok**, yani tür kontrolü silinse de
> `null` dönüyor. Sözleşme *"türler ayrıdır"* diyordu, test *"sosyal jetonda telefon yok"*u
> ölçüyordu. 🔴 İki bağımsız sebep koruyor ama biri **tesadüfi**: jetona yarın bir `phone`
> claim'i eklenirse ayakta kalan tek koruma `token_type` olur ve onu silen değişikliği
> hiçbir test yakalamazdı → **OTP'siz kayıt**. ✅ Jeton **elle** üretilerek (sosyal türde ama
> telefon taşıyan) iddia gerçek değişmeze çevrildi + ters yön eklendi; bozma tekrarlandı →
> **kırmızı**. 📌 *"İddiası zayıf test"* sınıfının **altıncı** tekrarı — ve **ilk kez bozma
> turu tarafından** yakalanan hâli. 🔑 Ders: *iki bağımsız sebep koruyorsa, testin
> HANGİSİNİ tuttuğunu ölç.*
>
> ➕ **PLAN DIŞI İKİ EK:** profile `linkedIdentities[]` (12.8'in ekranının durumu okuyacak
> **hiçbir yolu yoktu**) · sosyal giriş için ayrı `LoginChannels.Social` + `bad_social_token`
> (yanlış `aud`'lu denemelerin **birikmesi** asıl saldırı sinyalidir; kaydedilmeseydi o
> saldırı tamamen görünmez olurdu).
>
> ⚖️ **AYRICA: KVKK RIZA YÖNETİMİ PLANLANDI (12.16 – 12.17), kod yazılmadı.** Kullanıcı isteği.
> Ölçüldü: projede KVKK/rıza adına **hiçbir şey yok** (kaynak taraması, 0 işlevsel eşleşme).
> 🔑 Planın merkezinde **sürüm** var, "onaylandı" bayrağı değil: metin panelden
> değiştirilebiliyorsa, rıza kaydı metnin **hangi hâline** verildiğini bilmek zorundadır —
> yoksa *"5.000 kişi onayladı"* diyen bir kayıt kalır ve **o metin artık ortada olmaz**.
> 🔴 Aciliyet bir yasal görüşten değil **zamanlamadan**: uygulama henüz mağazada değil, yani
> rızayı bugün zorunlu yapmanın bedeli **sıfır**; yayından sonra aynı şey §5 kırıcı-değişikliği
> olur (`register` yeni zorunlu alan istediği gün **her eski sürümde kayıt 400 döner**).
> ⚠️ *Kategori bazlı bildirim aboneliği* 12.16'dan **12.18'e** kaydı.
> ✅ **Planın 8 kararı KULLANICI TARAFINDAN ONAYLANDI (14 Ağu)** — kısıtıyla birlikte:
> *"yeter ki projenin yapısını, mimarisini bozmayalım."* Bu kısıt 12.16'nın bitti-kriterine
> **üç madde** olarak yazıldı: 18 adımlı reçete eksiksiz · var olan hiçbir kural **ikinci bir
> sahiple** çoğaltılmaz (rıza geri alma → mevcut `DELETE /v1/users/me`, izin → `PanelMenu`'den
> türeyen anahtar, iz → `IAuditableCommand`) · `consents` alanı **additive** ve zorunluluğu
> bir **yapılandırma kapısıyla** açılır. ⚠️ **Kod yazılmadı** — kullanıcı kararı: sonraki
> oturum (`Progress.md` → 12.16).

---

## Önceki oturum — FAZ 12.15 / 12.15b

> Son güncelleme: 13 Ağustos 2026 — **FAZ 12.15 + 12.15b TAMAMLANDI: Haber bildirimi.**
> Haberler bloğu (12.12–12.15) **kapandı**. Backend 1053 → **1106** (+53), mobil 821 → **822**.
> Görünmez sözleşme **63 → 67**.
>
> 🔑 **TESLİM EDİLEN:** Yönetici bir haberi panelden **tek tıkla** şehre duyurabiliyor.
> `relatedType="news"` → mobilde `/haberler/:id` (eşleme 12.14'te yazılmıştı, **mobilde tek
> satır değişmedi**). Hedefleme yine tek sahipte (`INotificationDispatcher`).
>
> 🔴 **KARAR 1 — kolon `announcement_id` DEĞİL, ve o kolon DÜŞÜRÜLDÜ.** 12.12 onu
> *"haberin bildirimi bir duyuru olarak açılır"* varsayımıyla açmıştı; 12.15 o yolu
> **reddetti** (her push bir `Announcement` satırı açar → haber **Duyurular listesinde de**
> görünür, iki modül karışır). Kolon hiç yazılmamıştı (canlıda 56/56 `NULL` ölçüldü) ve adı
> reddedilmiş bir tasarımı anlatıyordu. 🐛 EF göçü **RENAME** olarak üretmek istedi
> (ikisi de nullable `uuid`) — migration elle `DropColumn` + `AddColumn`'a çevrildi:
> *çalışan ama niyeti gizleyen* bir göç, bir sonraki okuyanı yanıltır.
>
> 🔴 **KARAR 2 — gönderim TERMİNAL ve kural ÜÇ katmanda:** buton (görünüm) · komut (sunucu) ·
> **kısmi unique indeks** (`source='news' AND source_id IS NOT NULL`). Üçüncüsü şart çünkü
> ilk ikisi **yarışı yakalayamaz**: gönderim ile işaretleme aynı `SaveChanges`'te değil
> (kampanya kimliği dispatcher yazdıktan sonra doğuyor) → iki eşzamanlı istek **şehre iki
> push** atabilirdi. ⚠️ İndeks **dar** kapsamlı: duyuru/kesintide ikinci gönderim meşru.
> ⚠️ 12.13'ün "kurtarma da yaz" dersi burada **gerekmiyor** — terminal satırın yarıda kalmış
> hâli yok.
>
> 🔴 **KARAR 3 — PLANIN KOŞULU EKSİKTİ.** Plan *"arşivlenmemiş + kaynağı yayında"* diyordu;
> görünmezliğin **üçüncü** ekseni (dışlanmış kategori, §7 madde 59) atlanmıştı. O kayıt
> panelde **"Yayında"** görünür ama uygulamada **yoktur** → bildirimi gönderilseydi vatandaş
> dokunur ve **boş sayfaya** düşerdi (11.15c'nin 9 ölü bildirimi, §7 madde 24). Ölçüt
> `NewsVisibility` **sorgusunun kendisi**; bellek kopyası yazılmadı.
>
> 🔴 **KARAR 4 — gövde KENDİ KENDİNE YETERLİ.** §7 madde 18'in kabul edilmiş bedelinin tek
> hafifletmesi: eski sürümler `news` türünü tanımaz, dokununca hiçbir yere gitmez. Gövde her
> koşulda haberin **ilk cümlesini** taşır (özet → düz metin → **son çare başlık**) ve **asla
> boş olamaz** (boş gövdeyi kimi cihaz hiç göstermez → bildirim sessizce buharlaşır).
>
> 🔴 **İZİN: "SendNotification" öneki ELLE eklendi — §7 madde 19'un DÖRDÜNCÜ tekrarı**
> (BulkApprove 11.18 · Archive 12.10 · Unarchive 12.13 · SendNotification 12.15). Eklenmeseydi
> POST olduğu için `update`'e düşerdi ve haber ekranı matrisin **içinde** olduğu için sonuç
> listedeki en ağırı olurdu: *yalnız başlık düzeltme yetkisi olan moderatör tüm şehre push
> atabilirdi.*
>
> ➕ **PLAN DIŞI ÜÇ EK:** **gönderim önizlemesi** (gidecek metnin **kendisi** + alıcı sayısı,
> ikisi de gönderimin kendi kaynağından) · **"bildirimi gönderilmemiş" süzgeci** (asıl işe
> yarayan taraf: *"hangi haberi duyurmayı atladım?"*) · **panodan habere geri bağlantı**
> (pano bir çıkmaz sokaktı).
>
> 🐛 **EF, YENİ İNDEKSİ ESKİSİNİN ÜSTÜNE YAZDI.** Aynı kolon kümesine ikinci `HasIndex`
> çağrısı EF'te **aynı indeks** sayılıyor: üretilen migration duyuru idempotency'sinin
> dayandığı lookup indeksini **DROP** ediyordu — ne derleyici ne test söylerdi, yalnız bir
> sorgu sessizce tam taramaya düşerdi. Çözüm adlı aşırı yükleme **+ `HasDatabaseName`**.
> 🔑 Bunu yakalayan bir test değil, **üretilen SQL'i okuma** kuralıydı.
>
> 🐛 **Mobil süitte 12.15 ile ilgisiz bir test kırmızıydı ve haklıydı** (düzeltildi):
> `transport_screen_test`'in "sıradaki kalkış" iddiası duvar saatine bağımlıydı ve daha önce
> **iki kez** yamanmıştı. Kalan hata `soonTimes()`'ın gün taşmasını **sabit 23:30**'a
> kırpmasıydı → 23:30'dan sonra fixture geçmiş saat üretiyor. 🔑 Hata yamanın kendisi değil
> **yeri**: ekran testi `now` enjekte edemez, iddia günün son yarım saatinde tanım gereği
> doğru olamaz. İddia kart testine taşındı.
>
> ➕ **12.15b (aynı oturum): 12.15'in bıraktığı tercih deliği kapatıldı.** Dispatcher **her
> kaynağı** `Announcements`'a bağlıyordu ve `news` ekseni yoktu → (a) "Duyurular"ı kapatan
> **haberleri de** kaybediyordu, (b) daha kötüsü tersi: haber istemeyenin **tek çıkışı**
> "Duyurular"ı kapatmaktı, o da **kesinti bildirimini** öldürüyordu (§7 madde 41) — yani
> 12.15'in "elle gönderim" gerekçesinin korktuğu senaryo **tek anahtarla** ulaşılabilirdi.
> Tercih artık **kaynağa göre** (`PushPreferenceTopics`, tek sahip; önizleme de aynı
> metottan). Kesinti bilerek duyuru ekseninde **kaldı**.
>
> 🔬 **12.15b'nin en değerli anı: bir varsayım ölçümle çürüdü.** `= true` yazılmasına rağmen
> **EF'in JSON materyalizasyonu varsayılan başlatıcıyı ÇALIŞTIRMIYOR** — anahtarsız JSON
> `false` okunuyor (canlıda 13/13 satırda anahtar yoktu). Varsayıma güvenilseydi **mevcut
> bütün kullanıcılar** haber bildiriminden sessizce çıkardı; uçlar 200, panel normal, tek
> belirti "kimse almıyor". Çözüm `BackfillNewsNotificationPreference` migration'ı; test
> silinmedi, **ölçüm belgeye çevrildi**.
> 🐛 Üç ek bulgu: geri doldurma testi bozma turunda **yeşil kaldı** (migration bir kez koşar,
> test DB'si yeniden kullanılır → dosyada dürüstçe yazılı, "kilitli" sayılmıyor) ·
> **kurulum SQL'i** bir testi iddiasız bıraktı (onarım bütün tabloyu kapsıyordu) · yeni test
> kullanıcıları **ilgisiz** bir testi kırdı (süper admin listenin ilk sayfasından düştü).
> **Backend 1099 → 1106, mobil 822. Görünmez sözleşme 66 → 67.**
>
> 📋 **Görünmez sözleşme denetimi — FAZ 0 KOŞULDU (13 Ağustos 2026, ikinci oturum).**
> 67 maddenin **67'sinin de** testi var; bu projede beş fazda beş kez patlayan şey **iddiası
> zayıf test** (12.11 tarama kapsamı · 12.6 golden toleransı · 12.13 yanlış nesneye bakan test
> · 12.14 taşma testi · 12.15b migration). Tasnif tamamlandı, çıktısı **kalıcı**:
> **`Memory_Bank/Contract_Audit.md`** (67 satır: *madde · kilit cinsi · risk · dosya*).
> **Dağılım:** 🟢🟢 6 · 🟢 45 · 🟠 9 · 🔴 7 → **Faz A'nın alt kümesi 16 madde**, kalan 51'de
> kör bozma turu yok. Ön hipotezlerden **51 ve 52 doğrulandı** (52: modül kümesi türetiliyor
> ama taranan **dosya adı deseni hâlâ elle** — 12.11'in dersi aynı testte ayakta), **50
> çürüdü** (iddia iki yönlü, golden bağımlılığı yok).
> 🔑 **Faz 0 plandan bağımsız YEDİ delik buldu (B1–B7)** ve hata sınıfının **altıncı biçimini**
> adlandırdı: *sözleşme bir modülün adını taşıyor, kilit başka bir modülde duruyor.* En ağırı
> **B1 (madde 16)**: push `data` anahtarlarından yalnız `notificationId`'nin **varlığı**
> iddia ediliyor — `relatedType` yeniden adlandırılsa **deep-link ölür ve iki süit de yeşil
> kalır**. **B2 (madde 26)**: kural vefatta ölçülü, **ilanda değil** — oysa 10.5'te telefonla
> sızan ilandı. Hiçbiri bozma turu gerektirmiyor (varlıkları kod okunarak kanıtlandı).
> ✅ **VE B1–B7 AYNI OTURUMDA KAPATILDI (Faz B).** Yedisinin de **bozma turu koşuldu**:
> B1 anahtar adının tek sahibi **`PushDataKeys`** (test anahtarları **düz metin** iddia ediyor
> — sabiti yeniden adlandırmak testi kurtarmaz) · B2 ilan ucunda `?status=` sızıntısı ·
> B3 kategori tam-eşleşme · B4 `unreadCount` · B5 slug tek sahipliği · B6 izin öneki ·
> B7 `funeralDate`. **Backend 1106 → 1110**, mobil 822.
> 🔑 **B4'te bir tuzağa düşülüp çıkıldı:** ilk iddia (*"süzgeçli ve süzgeçsiz aynı sayaç"*)
> bu uçta **totolojiydi** — hiçbir bozma kıramazdı; yani denetlediğimiz sınıfın bir yenisi
> üretiliyordu. İddia **sayfalamaya** bağlandı (`?limit=1` → sayaç yine 2) ve kırılabilir oldu.
> 🔑 **B6 hem düzeltme hem ölçüm:** yeni yapısal test **ilk koşusunda iki gerçek vaka buldu**
> (`ResetOverrides` · `Feature`) — madde 19'un tuzağı dört tekrardan sonra sessizce **beşinci
> ve altıncı** kez tekrarlamış. İzinler bilinçli olarak **değiştirilmedi** ama artık gerekçeli
> yazılı; ⚠️ `Feature` sınırda bir karar. Asıl kazanç: adı bir şey söylemeyen yazma aksiyonu
> artık sessizce `update`'e değil **kırmızıya** düşüyor.
> ✅ **VE T1/T2 (Faz A'nın ön koşulu) DA KAPANDI.** **T1:** dört sınıf artık kendi `users`
> satırlarını siliyor (biri hiç temizlik yapmıyordu). 🐛 İlk yazım dört testi kırdı — kullanıcı
> silme, `InitializeAsync`'in sonunda da çağrılan temizliğin içine konmuştu, yani kurulum kendi
> kurduğunu siliyordu → 🔑 *temizliğin **kapsamı** kadar **çağrıldığı yer** de sözleşmenin
> parçasıdır.* **T2:** SQL paylaşılan bir sabite çıkarıldı (`NotificationPreferenceBackfill`),
> test eski biçimli satırı **kendi eliyle** üretip aynı metni koşturuyor.
> 🔬 **Planın gerekçesi ölçümle çürüdü:** test DB'si koşular arasında *yeniden kullanılmıyor*
> (Testcontainers her koşuda yeni konteyner). Gerçek sebep: migration **boş** bir `users`
> tablosunda koşar, satırları EF yazar ve EF **tam** JSON yazar → anahtarsız satır test
> ortamında hiç doğmaz. Ayrım pahalıydı: yanlış sebep, planın "tek kullanımlık veritabanı"
> seçeneğine götürüyordu ve **o çözüm işe yaramazdı**.
> ✅ **VE FAZ A KOŞULDU — DENETİM BİTTİ.** 10 maddelik kırılgan alt kümenin **altısı kilitli
> çıktı**, **beş delik** bulundu ve kapatıldı: **27** (kesintinin başlangıç sınırı yalnız
> panelde kilitliydi, mobil ayna hiç iddia etmiyordu) · **30** (süpürme 8 sıralama
> haritasından yalnız birini geziyordu) · **51** (tarama yalnız `Views/**`; aynı bağımlılığı
> `panel.css`'e bir `@import` olarak yazmak **üç ayağı da** yeşil bırakıyordu) · **52**
> (🔴 **12.11'in dersi bu dosyada hâlâ ayaktaydı** — modül kümesi türetiliyordu ama dosyalar
> `Update*.cs` **deseniyle** bulunuyordu; `ReviseAdCommand.cs` hiç taranmadı) · **61**
> (*"istemci kırpmaz"* iddiası **metnin** kaldığına bakıyordu, etiket silinince metin duruyor).
> Dördü **kapsamı türeterek** kapatıldı (dizinden/tipten/yansımayla), biri iddianın şeklini
> düzelterek. 🔑 *Bir taramanın kapsamı da elle tutulan bir listedir* dersi **üçüncü kez**
> doğrulandı. 📌 Beş deliğin **dördü kapsam**, biri iddia şekli.
> **Sonuç: 67 maddenin tamamı 🟢/🟢🟢.** Tablo: `Memory_Bank/Contract_Audit.md`.
> **Backend 1114, mobil 824.**
>
> 🧹 **VE DOKÜMAN BAKIM BORÇLARI + iki küçük açık KAPATILDI (aynı oturum).**
> `docs/openapi.json` yenilendi — ama önce bir iddia **çürüdü**: "üç alt-faz geride" dediğim
> `featured`/`locationScope` şemada **zaten vardı** (büyük harfle; grep harf duyarlılığından
> yanılmıştı); canlı Swagger'la derin karşılaştırmada **143 uç birebir aynı**, tek gerçek fark
> `UpdateNotificationPreferencesCommand.news` (4 satır). · `ARCHITECTURE.md` §4 adım 8
> **düzeltildi**: `permissions`/`role_permissions` çalışma anında **hiç okunmuyor** (kaynak
> taramasıyla doğrulandı), gerçek yol `PanelMenu.Items` → izin matrisi → `admin_permissions`.
> · **22 bayat kutu** hizalandı (21'i yapılmıştı, işaretlenmemişti; tek açık `uploads/`
> volume'ü ve o **deploy fazına ait**). · `Class1.cs` silindi.
> 🔑 **`Feature` izni `approve`'a taşındı** — yalnız başlık düzeltme yetkisi olan moderatör
> mobil **manşet şeridini** belirleyebiliyordu (§7 madde 19'un **5. tekrarı**); kilit teori +
> **davranış** testiyle iki ayaklı, bozma turunda 3 test kırmızı. · Madde 67'nin duman testi
> **dürüst adlandırıldı** (`SmokeCheck_…_VacuousOnAFreshDatabase`).
> ⏭️ **Sırada: 12.7/12.8 sosyal giriş — Apple Developer aboneliği ONAYLANMADI, bekliyor.**
> (12.7 backend ayağı Apple'dan **bağımsız**, istenirse bugün yazılabilir.)
> 🚦 **Ne kaldığını tek bakışta görmek için:** `Progress.md`'nin **en üstündeki AÇIK MADDELER
> PANOSU** (13 Ağu'da eklendi). Sebep ölçüldü: durum bilgisi **beş ayrı yere** dağılmıştı,
> 5000+ satırlık dosyada tepede hiçbir indeks yoktu ve alt-faz durum işaretleri **yalnız Faz
> 11–12'de** vardı. Pano yalnız **açık** maddeleri tutar; kapanan satır **silinir** — büyüyen
> liste çürür, küçülen liste çürümez.
>
> ⏭️ **Sırada:** 12.7/12.8 sosyal giriş (Faz 12'nin açık kalan tek maddesi) · **12.16 adayı**
> kategori bazlı bildirim aboneliği (12.15'in elle gönderimi canlıda doğrulandıktan sonra;
> ⚠️ ikinci bir dispatcher **yazılmaz**, var olan tek sahip genişletilir).
> 📌 Kalan borç: gövde override'ı (12.13'ten) ve arşiv derinliğinin 50'den büyütülmesi.

---

## Önceki oturum — FAZ 12.14

> Son güncelleme: 12 Ağustos 2026 — **FAZ 12.14 TAMAMLANDI: Haberler mobil (13. modül).**
> Kod tümüyle mobilde: `lib/features/news/` (2 model + repo + yerel depo + 2 provider dosyası
> + 3 ekran + 3 widget) + `app_modules`/`app_routes`/`app_router` satırları + bildirim
> eşlemesi. **Backend 1034 (değişmedi — 12.14 sunucuya dokunmadı), mobil 751 → 821 (+70). Backend 1034 → 1053 (+19, 12.14b).**
> Görünmez sözleşme **60 → 63**.
>
> 🔑 **TESLİM EDİLEN:** Haberler artık uygulamada. Izgarada 13. kart, kategori şeridi
> (sunucuda süzülüyor), `flutter_html` ile biçimli gövde, "Kaynakta oku", paylaş.
>
> ➕ **PLAN DIŞI ÜÇ EK (kullanıcı sözleşmesi: serbest ama raporla):**
> 1. **Manşet şeridi** — panelin "öne çıkar" anahtarı 12.13'te yazılmıştı, uç onu süzüyordu,
>    ama **mobil karşılığı yoktu**: yönetici anahtarı çeviriyor, **hiçbir şey olmuyordu**
>    (§7 madde 37'nin *"panelin en sinsi yalan biçimi"*). Şerit yalnız süzgeçsiz listede
>    çizilir, alınamazsa **sessizce hiç çizilmez**.
> 2. **"Bu kategoriden"** (ilgili haberler) — **yeni uç gerektirmedi**, var olan `?categoryId=`
>    kullanıldı; okunan haber elenir, boşsa bölüm hiç çizilmez.
> 3. **"Kaydedilenler"** — çevrimdışı çalışan yerel yer imi listesi. Sunucuda tutmak
>    `[Authorize]` demek olurdu; oysa bu uygulamada **misafir gezinme birinci sınıf** (11.3).
>
> 🔴 **EN ÖNEMLİ KARAR: kaydedilen haberin ANLIK GÖRÜNTÜSÜ saklanıyor, yalnız kimliği değil.**
> Id saklansaydı ekran her açılışta N istek atardı **ve** kaynakta yayından kalkan bir haber
> (12.12'nin `gone` durumu) listede *"bulunamadı"* satırına dönüşürdü — kullanıcı **neyi
> kaydettiğini bile göremezdi**. Anlık görüntüyle başlık ve "Kaynakta oku" elde kalıyor.
> Gövde saklanmıyor (tek haber 11 KB, `SharedPreferences` **bütün dosyayı belleğe alır**),
> liste tavanlı, bozuk tek satır listeyi düşürmüyor. → §7 madde 62.
>
> 🔴 **İKİNCİ KARAR: gövde istemcide İKİNCİ KEZ temizlenmiyor.** Temizliğin tek sahibi
> sunucu (12.12, `NewsHtmlPolicy`). İstemci yalnız stil veriyor; ikinci bir beyaz liste,
> ayrıştıkları anda gazetenin yarın kullanacağı bir etiketi **sessizce yutardı**. → §7 madde 61.
>
> 🐛 **BOZMA TURUNDA BİR TEST YEŞİL KALDI (dürüst not).** `NewsCard`'ın meta satırından
> `Flexible` kaldırıldı → **taşma testi kırılmadı**: gerçek veride o metinler (`"3 saat önce"`,
> `"4 dk okuma"`) hiçbir zaman satırı taşırmıyor. Kartın asıl riski taşma değil **sınırsız
> büyüme**ymiş → `maxLines`/`overflow` doğrudan iddia edildi ve o bozma kırmızıya döndü.
> (`NewsFeaturedCard`'ın taşma testi gerçekten kilitliyor.) Ders: *taşma testi yazmak yetmez,
> bozup kırmızıya döndüğünü gör.*
>
> 🐛 **`app_modules_test.dart` KIRILDI VE HAKLIYDI:** faz deseni `^11\.\d+$` yazıyordu, yani
> iddia "alt-faz dolu ve biçimli" olması gerekirken **faz numarasını çiviliyordu**. 13. modül
> (12.14) onu kırdı; kuralın kendisi değil **elle tutulan deseni** eskimişti — 12.11'in
> *"bir taramanın kapsamı da elle tutulan bir listedir"* dersinin küçük tekrarı.
>
> ✅ **CANLI DOĞRULAMA (emülatör + panel birlikte):** ızgaradan Haberler açılıyor · 54 haber,
> görseller ve göreli tarihler doğru · detayda gövde biçimli, **metin arası görsel** çiziliyor,
> "Kaynakta oku" + "Bu kategoriden" çalışıyor · **panelden "Öne çıkar" → `/v1/news?featured=true`
> → mobilde manşet şeridi** (uçtan uca zincir kanıtlandı) · senkron canlı akıyor.
>
> ⏭️ **Sırada 12.15** (haber bildirimi). `news → /haberler/:id` deep-link eşlemesi **bu
> sürümde** yazıldı — 12.15'e bırakılsaydı §7 madde 18'in kabul edilen sınırı bir sürüm
> daha uzardı.
>
> ✅ **Oturum sonunda kapatılan üç kendi eksiğim:** planın istediği **gövde golden'ı** yazıldı
> (ve bir riski gerçekten kilitlediği görüldü: `body` stilinden `color` düşerse koyu temada
> metin **siyah üstüne siyah** oluyor — bozma turunda kırmızı), haber kartı + gövde
> **erişilebilirlik** testine girdi (360 dp × 1.4) ve "Kaydedildi" rozetinin **metinle de**
> söylendiği kilitlendi.
>
> ✅ **12.14b — İKİ BORÇ DA KAPATILDI (aynı oturum, kullanıcı isteği):**
> **(1) Metin arası görseller aynalanıyor.** Borcun bir **son kullanma tarihi** vardı: %9'u
> imzalı/süreli `fbcdn` linki → mutlaka 403 olacaklardı ve istemci onları zarifçe gizlediği
> için **hiç kimse hata almayacaktı**. 🔴 En önemli sıra kararı: sağlama **aynalamadan ÖNCE**,
> kaynağın gövdesiyle hesaplanıyor — sonrasıyla hesaplansaydı her koşu haberi "değişmiş" sayıp
> **sonsuza kadar** yeniden yazardı. 🔴 Yeniden deneme **yok**: imzalı adresin hatası kalıcı,
> denemek günde 96 boşuna istek demekti. 12.14 öncesi kayıtlar `MirrorNewsBodyImagesJob` ile
> (saatlik, turlu, idempotent) onarılıyor. 🐛 İki test kırıldı ve **kırılma doğruydu**: yeni
> tekilleştirme koşular arası çalıştığı için testler görsel adresi paylaşamaz.
> **(2) Okuma boyutu.** Denetim döngü değil **seçim listesi**; çarpım **tavanlı** (1.6 —
> tavansız 1.4 × 1.3 = 1.82). Ölçek yalnız **başlık ve gövdeye** uygulanıyor.
> **Backend 1034 → 1053, mobil 814 → 821. Görünmez sözleşme 62 → 63.**
>
> 📌 **Kalan borç:** gövde override'ı (12.13'ten) ve arşiv derinliğinin 50'den büyütülmesi
> (kod değişikliği gerektirmiyor, ayar kararı).

---

## Önceki oturum — FAZ 12.13

> Son güncelleme: 12 Ağustos 2026 — **FAZ 12.13 TAMAMLANDI: Haberler paneli
> (+ 12.12 sonrası denetimin kalan 8 bulgusu).**
> Kod 2 panel controller + 5 görünüm + `_NewsSyncStatusCard` (tek sahip) + `LookupsAdmin`
> bölümü + `Application/Features/News/` (`NewsStates` · `NewsSearch` · `NewsAdminProjection` +
> 4 panel sorgusu + `INewsSyncQueue`) + 2 Hangfire işi + 2 migration + 3 test dosyası.
> **Backend 995 → 1034 (+39), mobil 751 (değişmedi — mobilde tek satır yok, o 12.14).**
>
> 🔑 **TESLİM EDİLEN:** Haberler artık yönetilebiliyor — override, geri alınabilir gizleme,
> öne çıkarma, kategori görünürlüğü ve **senkronun sustuğunu gösteren bir yer**.
>
> 🔴 **EN ÖNEMLİ KARAR: kilit ile KURTARMA birlikte yazıldı.** Plan yalnız kısmi unique
> indeksi söylüyordu (`WHERE completed_at IS NULL`); o hâliyle **kalıcı bir kilit** olurdu:
> süreç öldürülürse satır sonsuza kadar "çalışıyor" kalır ve indeks **bütün gelecek koşuları**
> engellerdi — hata vermeden, yalnız haberler akmayı bırakarak. Yani arızayı önleyen koruma
> tam da o arızanın sebebi olurdu. → `ReapStuckRunsAsync` (30 dk; kaydı **silmez, kapatır**).
> Buton da koşuyu istek içinde çalıştırmıyor, **kuyruğa atıyor** — istek içinde koşsaydı
> zaman aşımı → F5 → **ikinci koşu**, yani engellemek istediğimiz şey.
>
> 🔬 **ÖLÇÜM BİR DENETİM BULGUSUNU ÇÜRÜTTÜ (dürüst not).** Bulgu 4 *"`Contains` → `strpos`,
> hiçbir indeks karşılayamaz"* diyordu; `ToQueryString()` gösterdi ki Npgsql `Contains`'i de
> **`lower(...) LIKE @p ESCAPE '\'`** yapıyor ve parametreyi kaçırıyor. **Sebep yanlıştı,
> sonuç doğruydu:** btree indeksi `LIKE '%x%'`'i karşılayamaz → asıl düzeltme **GIN/trigram
> ifade indeksleri** (`EXPLAIN`: `Bitmap Index Scan`). Yanlış bir sebep bu projede yanlış bir
> düzeltmeden pahalı, çünkü sonraki okuyan onu doğru kabul edip başka yerde uygular —
> yorumlar ve checklist buna göre düzeltildi.
>
> 🐛 **BOZMA TURUNDA BİR TEST YEŞİL KALDI:** sorguyu `Contains`'e geri çevirmek arama testini
> kırmadı, çünkü test **ham SQL** üzerinden plan ölçüyor, bizim sorgumuza bakmıyordu. İki
> ayağa çıkarıldı: handler'ın **ürettiği** SQL (`ToQueryString`) + o şeklin indekse ulaşması
> (`EXPLAIN`). 12.10'un dersi dördüncü kez.
>
> 🐛 **`PanelConfirmDialogTests` kırmızıya döndü ve haklıydı:** `data-confirm` beş yerde butona
> yazılmıştı. 🔑 Çözüm **muafiyet listesini büyütmek değildi** ("Edit.cshtml" yazmak projedeki
> bütün Düzenle formlarını muaf kılardı): ikinci aksiyonlar forma **kardeş** yapıldı, senkron
> butonları **üç ayrı forma** bölündü — iç içe `<form>` riski de yok oldu.
>
> 🔬 **ÖN KOŞULLARDAN BİRİ GEREKSİZ ÇIKTI:** "`news` iznini `permissions` tablosuna ekle"
> maddesi bugünün gerçeğini yansıtmıyor — o tablolar **çalışma anında hiç okunmuyor** (canlıda
> 0 satır); izin denetimi `admin_permissions` üzerinden ve modül listesi `PanelMenu.Items`'tan
> **türüyor**. Migration yazılsaydı ölü veri üretilirdi. (`ARCHITECTURE.md` §4 adım 8 açık madde.)
>
> ➕ **PLAN DIŞI:** `NewsStates` (`gone` > `archived` önceliği bir *sebebi* korur) ·
> `NewsAdminProjection` (liste + ayrıntı tek projeksiyon) · dışlama önizlemesinin **iki yönlü**
> okunuşu · `NewsSyncOutcome.Blocked` (kilit **hata değil**) · `PurgeNewsSyncRunsJob` ·
> Dashboard kutusu · `?featured=false` · indiricinin **SSRF kapısı** (her yönlendirme sıçraması
> denetleniyor) · `MaxPosts` → **`MaxTotalPosts`** (davranış aynı, ad yanlıştı).
>
> **Doğrulama (Chrome + gerçek Postgres + gerçek kaynak):** override senkrondan sonra yerinde ·
> "Spor" dışlandı → önizleme **"5 haber"** dedi, `/v1/news` **50 → 45**; geri alındı → **50**,
> ters önizleme **"5 haber geri gelir"** · gerekçeyle kaldırılan haber listeden düştü, detay
> **404**, geri alındı · ikinci "çalışıyor" satırı **veritabanı tarafından reddedildi** ve
> panel butonu **kapalı çizilip sebebini yazdı** · denetim izi Türkçe · **CSP ihlali yok**.
> **`dotnet test` 1034/1034.**
>
> **Kuralı bilerek boz:** 5 deneme → **4 kırmızı**, 1 yeşil (test güçlendirildi).
>
> ⏭️ **SIRADAKİ: 12.14** — Haberler mobil. Açık: 12.15 bildirim · 12.7/12.8 sosyal giriş.
>
> ---

> Son güncelleme: 11 Ağustos 2026 — **FAZ 12.12 TAMAMLANDI: Haberler modülünün ALIM ÇEKİRDEĞİ.**
> Kod 4 yeni varlık + `Features/News/` (12 saf sınıf/servis + 3 sorgu + 5 komut) +
> `Infrastructure/News/` (WP istemcisi · temizleyici · görsel indirici) + 2 Hangfire işi +
> migration + `NewsController` + 6 test dosyası. **Yeni paket: `HtmlSanitizer` (Ganss.Xss).**
> **Backend 913 → 991 (+78), mobil 751 (değişmedi — mobilde tek satır yok, o 12.14),
> analyze koşulmadı (mobil dokunulmadı).**
>
> 🔑 **TESLİM EDİLEN:** Haberler artık **bizim veritabanımızda** ve zincir tek yönlü:
> `WordPress → (Hangfire senkron, 15 dk) → Postgres → /v1/news → mobil`. Bu, projedeki
> **ilk dış İÇERİK entegrasyonu** (FCM/SMS dışında) ve üç yepyeni hasar sınıfı getiriyor —
> alt-fazın şekli tümüyle onlara göre kuruldu.
>
> 🔴 **HASAR SINIFI 1 — kaynak sessizce susabilir.** Senkron durursa uygulama **eski haberi
> göstermeye devam eder**: uçlar 200 döner, liste dolu görünür, log temizdir, kimse hata almaz.
> Diğer 26 modülde veriyi *biz* giriyoruz ve girilmediğini bilen bir insan var; burada yok.
> → `news_sync_state.last_successful_run_at` + `NewsSyncHealth` eşikleri (45 dk gecikmiş,
> 3 saat durmuş). Kısmi hatalı koşu **başarılıdır** (veri akıyor), tümden düşen koşu damgayı yazmaz.
>
> 🔴 **HASAR SINIFI 2 — kaynak panelin yaptığını ezer.** Çözüm iki kolon (`Source*` / `*Override`)
> ve ayrımı **DERLEYİCİ** koruyor: ikisi de `init`, yazma yolları varlığın metotlarında
> (`ApplySourceSnapshot` ↔ `SetOverrides`). Alternatif "kilit bayrağı" reddedildi — koruma
> *senkron kodunun kilidi kontrol etmesine güvenmek* olurdu; ayrıca kilitli kayıt kaynaktaki
> düzeltmeyi hiç almaz ve "geri alınca ne olur?" sorusu belirsiz kalır.
> **12.11'in dersi birebir uygulandı: korumayı taramanın erişemeyeceği yere taşı.**
>
> 🔑 **VE BU KEZ TARAMA DEĞİL YANSIMA.** `NewsSourceOwnershipTests` alan listesini **tipin
> kendisinden** türetiyor (`init` erişimcisi IL'de `modreq(IsExternalInit)` taşır) — 12.11'in
> asıl bulgusu *"bir taramanın KAPSAMI da elle tutulan bir listedir"* idi ve yansıma o sınıfa
> kapalı: yarın eklenen bir `Source*` kolonu kendiliğinden kapsama giriyor.
> 🐛 **İlk koşuşunda bir delik buldu:** `SourceImage` **gezinme özelliği** açık setter'lıydı;
> `article.SourceImage = başkaDosya` kaydedildiğinde FK'yı da değiştirir — yani ayrımın
> **üçüncü kapısı** açıktı ve bir kaynak taraması bunu asla göremezdi.
>
> 🔴 **HASAR SINIFI 3 — kaynakta silinen haber bizde sonsuza kadar yaşar.** `modified_after`
> **silmeyi hiç bildirmez**. `ReconcileNewsJob` (gecelik 03:00) kimlik taraması yapıyor; kayıt
> **silinmiyor**, `SourceState = "gone"` oluyor (silinseydi *"haber neden gitti?"* sorusunun
> cevabı hiçbir yerde olmazdı) ve kaynağa dönen haber `published`'a geri dönüyor.
> ⚠️ **En tehlikeli senaryo bir kapıyla kapatıldı:** kaynak **boş liste** döndürürse iş hiçbir
> şey işaretlemeden durur — yoksa tek bir 200 yanıtı **bütün arşivi** düşürürdü.
>
> 🔴 **ÖLÇÜLEN GERÇEK, VARSAYIM DEĞİL:** `modified_after` **site-yerel** saatle (UTC+3)
> karşılaştırılıyor. Canlı kanıt: `…T10:11:36` (yerel) → 0 sonuç, aynı anın UTC'si
> `…T07:11:36` → 4 sonuç. Bu, §7 madde 6'daki "TR günü 00:00 UTC" tuzağının **5. biçimi**.
> Yön kritik: pencereyi geniş tutmak zararsız (upsert idempotent), **daraltmak** her koşuda
> 3 saatlik haberi **sessizce atlar**. Tek sahip `WordPressTimeWindow`, gidiş-dönüş testli.
>
> 🔴 **PLANDAN İKİ BİLİNÇLİ SAPMA:**
> 1. **Arşiv imleci sayfa numarası değil TARİH** (`before=`). Plandaki `page=N` yaklaşımı,
>    koşular arasında yayınlanan **tek bir haber** yüzünden bütün sayfaları kaydırır ve tam
>    sınırdaki haber **hiçbir sayfada görünmez** — sonsuza kadar atlanır, hata da vermez.
>    "Derinlik büyüyünce kaldığı yerden devam" özelliği birebir korundu.
> 2. **Panel komutları 12.12'de yazıldı.** `CacheGroups.news` eklendiği an `CacheContractTests`
>    "invalidate eden komutu olmayan grup" diye kırılıyor (§7 madde 22) ve haklı. 12.13 artık
>    komut değil **ekran** yazacak.
>
> 🐛 **İKİ GERÇEK BULGU ("kuralı bilerek boz" turundan):** (1) kategori isteğinin hatası
> `Failed` sayacına **yazılmıyordu** — kategorileri hiç alamamış bir koşu panelde tertemiz
> görünürdü; (2) kolon tavanını aşan **tek bir başlık BÜTÜN partiyi düşürüyordu**: §7 madde
> 29'un "kayıt başına hata partiyi durdurmamalı" kuralı bu yolda çalışmıyor, çünkü hata kayıt
> başına değil **`SaveChanges` başına** doğuyor. → `NewsColumnLimits` + kırpma, ve koşu defteri
> zehirli bağlamda **`ExecuteUpdate`** ile yazılıyor (yoksa satır sonsuza kadar "çalışıyor" kalır).
>
> ⚠️ **DÜRÜST NOT:** bozma denemelerinden **biri kırmızıya dönmedi** — sayfa hatasında
> `cursorIsSafe = false` satırını kaldırmak hiçbir testi kırmadı, çünkü imleci bugün koruyan şey
> hemen ardındaki `break`. Satır (gelecekteki bir "devam edelim" değişikliğine karşı) duruyor
> ama koda dürüst bir yorum düşüldü; yerine gerçekten korumasız olan yol test edildi.
>
> 🔑 **MODERASYON YOK ve `Approve` kelimesi bilinçli olarak kullanılmadı:**
> `ModerationSingleOwnerTests` moderasyonlu modül kümesini `Features/<M>/Approve*.cs`
> varlığından türetiyor — o adla bir dosya, bu modülde karşılığı olmayan **beş kuralı** zorunlu
> kılardı. Geçişler `Archive`/`Unarchive`; tuzak ayrıca açıklamalı bir testle kilitlendi.
>
> ➕ **PLAN DIŞI:** `ReadingMinutes` (sunucuda türetilen okuma süresi) · `NewsSyncHealth` ·
> `NewsVisibility` (görünürlüğün tek sahibi — 12.13'ün panel sayacı da buradan geçecek) ·
> `SetNewsFeaturedCommand` + `FeaturedUntil` · `TriggerNewsSyncCommand` (checklist §11'in
> "kanalı elle dene" maddesi) · `NewsProjection.Select(includeContent)` — gövde listede
> taşınmıyor ama **iki ayrı projeksiyon yazılmadı** (§7 madde 43).
>
> **Doğrulama (CANLI kaynak, gerçek Postgres):** ilk koşu **50 haber + 15 kategori**, 50/50
> görsel aynalandı, 0 hata · ikinci koşu **0 mükerrer** (1 atlandı) · mutabakat 50 kimlik,
> 0 `gone` · `/v1/news` göreli `/uploads/…` döndürüyor, görsel 200 · DB'de tehlikeli etiket
> içeren **0** kayıt · `dotnet test` **991/991**.
>
> 🔎 **12.12 SONRASI GERİYE DÖNÜK DENETİM (aynı gün, kullanıcı isteği): 11 bulgu.**
> Üç **yüksek** bulgu aynı oturumda kapatıldı, kalanlar 12.13'e yazıldı (`Progress.md`).
> 1. `ResolveCategoriesAsync` **her postta** sözlüğü tazeliyordu — metodun kendi yorumu "bir kez"
>    diyordu, yani **yorum yalan söylüyordu**; tanınmayan tek bir kategori kimliği 500 haberde
>    500 fazladan HTTP isteği demekti. → koşuya ait `NewsCategoryCache` + bayrak + uyarı logu.
> 2. `NewsHtmlSanitizer` **Singleton**'dı; `Ganss.Xss` örneği iş parçacığı-güvenli sayılmaz ve
>    **12.13'ün "Senkronu başlat" butonu** zamanlanmış koşuyla çakışabilirdi → `AddScoped`.
> 3. `news_sync_state` "tek satır" idi ama **kısıtı yoktu**: 03:00'te senkron + mutabakat aynı
>    anda başlarsa iki satır doğar ve ileri imleç **zıplar**. → `Singleton` kolonu + unique
>    indeks. 🐛 **Migration'ın kendisi ikinci tuzağı taşıyordu:** EF varsayılanı `0` üretmişti
>    (eski satır 0, yeni satır 1 → çakışma yok, kısıt **sessizce etkisiz**); düzeltildi.
> 📌 Bozma denemesi: indeksi **EF modelinden** silmek testi kırmadı, **migration'dan** silmek
> kırdı — koruma veritabanında yaşıyor ve test doğru yere bakıyor.
> 🧪 Ayrıca süitte **flaky** bir test yakalandı (`PanelErrorLogTests`): koşullu bekleme doğru
> desendi ama tavanı (5 sn) süit büyüdükçe çürümüştü → 15 sn. **995/995 yeşil.**
>
> ⏭️ **SIRADAKİ: 12.13** — Haberler paneli (liste/ayrıntı/override · kategori görünürlüğü ·
> senkron panosu + bayatlık kutusu). ⚠️ `PanelMenu.Items`'a "news" satırı eklendiğinde
> `PanelDisplay.NonMatrixModules`'taki geçici `["news"] = "Haberler"` satırı **silinmeli**.
>
> ---

> Son güncelleme: 11 Ağustos 2026 — **FAZ 12.11 TAMAMLANDI: moderasyon geçişinin tek sahipliği
> bir TARAMADAN DERLEYİCİYE devredildi.**
> Kod `Domain/Entities/{Ad,Campaign,DeathNotice,Event}.cs` (moderasyon alanları `init` + geçiş
> metotları) + 4 `…Moderation.cs` **silindi** + 10 handler yeniden bağlandı +
> `ExtendMyAdCommand` (geçiş `Ad.Extend`'e taşındı) + `ModerationSingleOwnerTests` (2 yeni
> yapısal test, 1 eskisi kaldırıldı) + `ModerationTransitionTests` (+3 test).
> **Backend 909 → 913 (+4), mobil 751 (değişmedi — tek satır dokunulmadı), analyze 0.**
>
> 🔑 **BU ALT-FAZ PLANDA YOKTU — dış analizden doğdu ve analiz KISMEN haklıydı.**
> Kullanıcı Gemini CLI'ya analiz yaptırdı; çıkan `Domain_Analysis_Evidence.md` "anemik domain
> bir kodlama tercihi değil, canlıda hasar üretmiş yapısal zafiyet" diyordu. **Üç kanıtın
> ikisi bayattı**, biri geçerliydi ve doğrulama sırasında **somut delik bulundu**:
> 1. **Kanıt 1 (anemik domain):** alıntıladığı canlı hasar 12.10'da bulunup **düzeltilmiş**
>    bir hatanın kanıt notuydu. **Ama asıl iddiası ayaktaydı** → aşağıdaki bulgu.
> 2. **Kanıt 2 (domain events yokluğu → kod tekrarı):** **yanlış.** Alıntıladığı
>    `UpdateMyAdCommandHandler` tekrarı *aynı oturumda* `AdModeration.Resubmit`'e taşınmıştı.
>    Dahası "yan etkiler her handler'a kopyalanmış" iddiası da yanlış: önbellek
>    geçersizleştirme ve denetim izi handler'ların **içinde değil**, `ICacheInvalidator` /
>    `IAuditableCommand` işaretleyicileri + MediatR pipeline davranışlarında.
> 3. **Kanıt 3 (CD/IaC):** bayat (panel parolası artık `secrets/panel-admin.json`'da) ve
>    kapsam dışı — **var olmayan** bir production için Terraform yazmak olurdu.
>
> 🔴 **DENETİMİN BULDUĞU GERÇEK DELİK (analizin göremediği, ama iddiasını haklı çıkaran):**
> `ExtendMyAdCommand.cs:64` ham **`ad.Status = "approved"`** yazıyordu ve 12.10'un yapısal
> testi onu **hiç taramıyordu**. Sebep 12.9'un dersinin birebir tekrarı: test **modül
> listesini** türetiyordu (elle liste tutmuyordu) ama taradığı **dosya adı desenini**
> (`Update*`/`Approve*`/`Reject*`/`Archive*`) elle tutuyordu — `ExtendMyAd*` hiçbirine uymuyor.
> **Hasar yoktu** (ilan `expired`'a yalnız `approved` iken düştüğü için onay izi zaten doluydu),
> yani kayıt bozulmuyordu — **ama koruma tesadüfen çalışıyordu, kurala dayanarak değil.**
> 🔑 **Ders: bir taramanın KAPSAMI da elle tutulan bir listedir.**
>
> 🔴 **EN ÖNEMLİ KARAR: testi genişletmemek.** Kolay yol deseni `Extend*` ile büyütmekti;
> o da bir sonraki uymayan dosyada aynı şekilde delinirdi. Bunun yerine koruma **taramanın
> erişemeyeceği yere** taşındı: moderasyon alanları (`Status`/`ApprovedBy`/`ApprovedAt`/
> `RejectedReason`/`RejectedAt`) dört varlıkta **`init`** oldu ve geçişler varlığın metotlarına
> indi. Aynı satır artık **derlenmiyor** (`CS8852` — canlı olarak görüldü, bkz. doğrulama).
> **İkinci karar: `init`, `private set` DEĞİL.** `private set` nesne başlatıcıyı da kapatır ve
> `new Ad { Status = "pending" }` yazan **~40 çağrı yerini** (oluşturma, seed, ~25 test dosyası)
> fabrika metoduna çevirmeyi gerektirirdi; `init` **yüklenmiş varlığa** yazmayı kapatır ki
> hasarın tamamı zaten oradan geliyordu. Kazanç aynı, bedel yok — **tek test dosyası bile
> mutasyona uğramadı** (hiçbir test `Status`'ü kurulumdan *sonra* yazmıyormuş).
> **Üçüncü karar: kapsam DAR.** Bu **genel bir "zengin domain modeli" kararı değil.** Analizin
> istediği 50 varlığı `private set` + fabrikaya çevirmekti; projede canlı hasar üretmiş
> **tek** değişmez moderasyon durumu ve o kapatıldı. Gerisi kanıtsız risk olurdu.
> **Dördüncü karar: `…Moderation` sınıfları silindi, façade olarak bırakılmadı.** Alan `init`
> olduğu için Application katmanındaki bir sınıf ona zaten yazamaz; bırakılsalardı hiçbir şey
> yapmayan bir dolaylama katmanı olurlardı. Kurallar (30 günlük taze pencere · bayat gerekçe
> temizliği · onay izi simetrisi) **birebir korundu**, yalnız yer değiştirdi — `ModerationTransitionTests`'in
> iddiaları değişmeden geçmesi bunun kanıtı.
>
> 🔴 **YENİ TEHLİKE VE ONUN DA KİLİDİ (§7 madde 53).** `init`'i bozan biri `CS8852` alır ve o
> hatayı çözmenin **kolay** yolu geçişi varlığa taşımak değil, alanı **`set`'e geri açmaktır** —
> o an her şey derlenir, **bütün testler yeşil kalır** ve koruma sessizce kaybolur. Bu yüzden
> `init`'in kendisi yapısal testle kilitlendi: moderasyonlu varlık kümesi **türetiliyor**
> (`Domain/Entities/` altında `public void Approve(` bildiren dosyalar) ve alan listesi de
> türetiliyor (varlıkta hangi kolon *varsa* o denetleniyor — `Event`'te yalnız `Status` var,
> `Campaign`/`DeathNotice`'ta `RejectedAt` yok; elle liste bu farkları "eksik alan" sanıp
> haksız yere kırılırdı). İkinci test iki kümeyi bağlıyor: moderasyonlu **modül** sayısı ile
> geçiş metodu tanımlayan **varlık** sayısı ayrışırsa kırmızı.
>
> ➕ **PLAN DIŞI:** `Campaign.Reject` ve `DeathNotice.Reject`'ten **kullanılmayan `now`
> parametresi düştü** (o iki varlıkta `RejectedAt` kolonu yok; parametre 12.10'dan beri hiçbir
> yere yazmıyordu — `EventModeration`'ın "simetri için boş parametre taşıma, ilk okuyana yalan
> söyler" kararının geç uygulanması) · `Ad.PublishDays` sabiti varlığa taşındı ·
> `Ad.Extend`'e üç yeni birim testi (biri **ters yön**: uzatma **sahte onay izi yazmamalı** —
> "her uzatmada ApprovedBy'ı doldur" gerçeklemesi bu iddia olmadan yeşil kalırdı).
>
> ⚠️ **Bu korumanın DIŞINDA kalan yol (bilinçli ve belgeli):** `ExpireAdsJob` ve
> `ArchiveDeathsJob` durumu `ExecuteUpdateAsync` ile **SQL seviyesinde** yazar — set-tabanlı
> tek UPDATE atomik ve idempotent olsun diye. `init` onları etkilemez (ifade ağacı setter
> çağırmaz) ve etkilememeli.
>
> **Doğrulama:** `dotnet test` **913/913** · `flutter analyze` **0** · `flutter test` **751/751**.
> **Kuralı bilerek boz:** 4 deneme → **4 kırmızı** (`Ad.Status` `init`→`set` · `Event.Approve`
> yeniden adlandırıldı → kardinalite · `Ad.Extend` sahte onay izi yazdı · `Ad.Extend` her zaman
> bugünden uzattı). **5. "deneme" testle değil derleyiciyle doğrulandı:** `…Moderation` sınıfları
> silindiği anda `ExtendMyAdCommand.cs(64,13): error CS8852` — yani deliğin kendisi
> **derleme hatası olarak** ortaya çıktı, bulguyu kanıtlayan da bu oldu.
>
> ⏭️ **SIRADAKİ: 12.7** — sosyal giriş (backend). ⚠️ Apple aboneliği hâlâ bekliyor.
>
> ---

> Son güncelleme: 10 Ağustos 2026 — **FAZ 12.10 TAMAMLANDI: moderasyon geçişinin tek sahibi
> (Düzenle formunun açtığı ikinci yol kapatıldı).**
> Kod `Common/Moderation/ModerationStatusGuard.cs` (yeni) +
> `Features/{Ads/AdModeration,Campaigns/CampaignModeration,Deaths/DeathNoticeModeration,Events/EventModeration}.cs` (yeni) +
> `Deaths/Commands/{Reject,Archive}DeathNoticeCommand.cs` (**yeni komutlar**) +
> 6 Approve/Reject handler'ı delege + 4 Update handler'ı guard'a bağlandı +
> `Web/Models/ModerationStatusFieldViewModel.cs` + `Views/Shared/_ModerationStatusField.cshtml` (yeni) +
> 4 Düzenle görünümü + 2 Index görünümü + 4 panel controller (`RedisplayEditAsync`) +
> `PanelPermissionAttribute` (`Archive` öneki) + `panel.js` (`e.submitter`) +
> 3 yeni test dosyası. **Backend 863 → 909 (+46), mobil 751 (değişmedi — sunucuda tek DTO alanı
> silinmedi, mobilde tek satır yok), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** Bir kaydın moderasyon durumunu değiştirmenin **tek yolu** artık
> Onayla/Reddet(/Arşivle). 12.10 öncesinde panelin **Düzenle formundaki durum açılır menüsü**
> ikinci bir yoldu ve o yol **hiçbir kuralı uygulamıyordu**.
>
> 🔴 **ÜÇ SESSİZ HASAR BİRDEN (hiçbiri hata vermiyordu):**
> 1. **İş kuralı atlanıyordu.** Canlı Postgres'te doğrulandı: süresi dolmuş bir ilan bu yoldan
>    `approved` yapılınca `ExpiresAt` geçmişte kalıyor, `ApprovedBy` **NULL** oluyor ve
>    **vatandaş ilanı göremiyordu**; `ExpireAdsJob` bir saat içinde durumu geri alıyordu.
>    12.10 sonrası aynı ilan Düzenle formundaki **Onayla** ile onaylandı →
>    `expires_at = 2026-09-09` (taze 30 gün) + `approved_by` dolu + `GET /v1/ads` **döndürdü**.
> 2. **Yetki yükseliyordu.** İzin eylemi aksiyon adından türüyor (#19): `Edit` → `update`.
>    Yani **yalnız düzenleme yetkisi verilmiş moderatör moderasyon kararı verebiliyordu** —
>    #29'daki `BulkApprove` hatasının üçüncü biçimi, ama tersi: yetki *fazladan* çalışıyordu.
> 3. **Denetim izi yalan söylüyordu.** Dört `Update` komutundan üçünde `IAuditableCommand`
>    hiç yoktu. Artık vefat reddi `audit_logs`'a `reject/deaths/DeathNotice` olarak düşüyor.
>
> 🔴 **EN ÖNEMLİ KARAR: alanı silmemek ama sessizce de yutmamak.** `Status` dört DTO'da
> **duruyor** (§5 — silmek kırıcı olurdu, faz "hepsi additive"), ama farklı bir değer gelirse
> komut **reddedip sebebini söylüyor**: *"Durum değişikliği düzenleme formundan yapılamaz;
> listedeki Onayla / Reddet işlemlerini kullanın."* Canlıda forma elle `Status=rejected`
> enjekte edildi → Türkçe uyarı çıktı, **kayıt ezilmedi**.
> **İkinci karar:** guard handler'ın **ilk yazmasından ÖNCE** çağrılıyor — sonra çağrılsaydı
> reddedilen istek başlığı/fiyatı yine de ezerdi (#46'nın "reddetme kaydı ezmemeli" kuralı).
> **Üçüncü karar:** alanlar `string?` yapıldı. Sezgiye ters ama zorunlu: MVC'de non-nullable
> referans tipi **örtük olarak zorunludur**, yani alan formdan kaldırıldığı anda `ModelState`
> "Status gereklidir" diye kırılır ve **hiçbir düzenleme kaydedilemezdi**.
> **Dördüncü karar:** yapısal test moderasyonlu modül kümesini **türetiyor** (`Approve*.cs`
> var mı) — elle liste tutulsaydı beşinci modül eklendiğinde kural sessizce delinirdi (12.9'un dersi).
>
> ➕ **PLAN DIŞI ve ZORUNLU: vefatta iki yol AÇILDI.** O modülde durum menüsü aynı zamanda
> **reddetmenin ve arşivlemenin tek yoluydu** — karşılığı yazılmasaydı bir hatayı düzeltirken
> iki işlev silinmiş olurdu. `RejectDeathNoticeCommand` (+ sebep) ve `ArchiveDeathNoticeCommand`
> doğdu, `Archive` öneki `PanelPermissionFilter`'ın **moderasyon listesine eklendi** (yoksa POST
> olduğu için sessizce `update`'e düşerdi), toplu red açıldı (`includeReject` bayrağı **silindi** —
> tek kullanıcısı bu boşluktu) ve admin API'sine iki uç eklendi.
>
> ➕ **PLAN DIŞI (diğer):** kampanya reddine **sebep alanı** (komut 11.15b'den beri kabul
> ediyordu, panel hiç göndermiyordu → işletme sahibi *neden* reddedildiğini hiç göremiyordu) ·
> `CampaignModeration.Reject`'in **onay izlerini temizlemesi** (ilanlarda 10.14(1)'de çözülmüş,
> kampanyaya taşınmamıştı: reddedilmiş kampanyanın kaydında hâlâ "onaylayan" duruyordu) ·
> `AdModeration.Resubmit` · `_ModerationStatusField` ortak bileşeni · `RedisplayEditAsync`
> (hata sonrası durumu **DB'den tazeliyor**; yoksa onaylı bir ilanın formunda "—" rozeti ve
> **"Onayla" butonu** belirirdi) · `panel.js`'te iki onay dinleyicisinin **tek sahibe** birleşmesi.
>
> 🐛 **YAPISAL TESTİN BULDUĞU ŞEY (planda yoktu):** `UpdateMyAdCommandHandler` — yani
> **vatandaşın kendi ilanını düzenlemesi** — durumu `pending`'e çekip onay/red izlerini *elle*
> temizliyordu. Approve/Reject'teki aynı bilginin **üçüncü kopyası**: ilana yarın bir onay izi
> alanı eklendiğinde iki yer güncellenip üçüncüsü unutulur ve kayıt "pending ama onaylayanı
> dolu" hâline düşerdi. `AdModeration.Resubmit`'e taşındı.
>
> 🐛 **`PanelConfirmDialogTests` KIRMIZIYA DÖNDÜ VE HAKLIYDI:** yeni Reddet/Arşivle butonları
> `data-confirm` taşıyor ama dinleyici yalnız **formun** özniteliğine bakıyordu → onay penceresi
> **sessizce hiç açılmayacaktı** (testin var olma sebebinin birebir tekrarı). `e.submitter`
> eklendi; bu sırada toplu işlemin ayrı `click` dinleyicisi de aynı sahibe **birleştirildi**
> (kalsaydı aynı butonda üst üste binip onayı **iki kez** açardı, ilki ham `{count}` metniyle).
> ⚠️ İlk yazımda testin iddiası **zayıftı** (`"e.submitter"` arıyordu, oysa `var submitter =
> e.submitter;` satırı bozma denemesinde de duruyordu) → **bozma denemesi yeşil kaldı**, test
> `submitter.getAttribute('data-confirm')` arayacak biçimde güçlendirildi. 12.5/12.6'nın dersi
> **dördüncü kez** doğrulandı.
>
> 🐛 **CANLI CHROME DENETİMİNDE BULUNAN GÖRÜNMEZ BUTON:** yeni "Arşivle" butonu `bg-gray-600`
> kullanıyordu ve o sınıf derlenmiş `panel.css`'te **yoktu** → buton **beyaz üstüne beyaz**
> çizildi. DOM'da var, ölçüleri doğru (91×36), tıklanabilir — **insan gözüyle yok.** Erişilebilirlik
> ağacı onu buluyordu, ekran görüntüsü bulmuyordu; fark tam olarak buydu. `npm run build` ile
> çözüldü. 12.9'un "C#'ta üretilen rozet sınıfı" maddesinin kardeşi: derlenmiş Tailwind yalnız
> **gördüğünü** üretir. CI sürüklenme kapısı bunu zaten yakalardı, ama yönetici canlıda görürdü.
>
> **Doğrulama:** `dotnet test` **909/909** · `flutter analyze` **0** · `flutter test` **751/751**.
> **Kuralı bilerek boz:** 5 deneme → 4 kırmızı (4 · 5 · 2 · 1 test), **1 yeşil kaldı ve o test
> güçlendirilip tekrar denendi → kırmızı**.
> **Canlı (Chrome, panel + API + Postgres):** dört Düzenle formunda durum menüsü **yok**,
> salt-okunur rozet + Onayla/Reddet **var** · süresi dolmuş ilan formdaki Onayla ile onaylandı →
> taze pencere + onay izi + **vatandaş gördü** (`GET /v1/ads`) · vefat sebepli reddedildi →
> `rejected_reason` doldu, onay izi temizlendi, `audit_logs`'a `reject` düştü · elle enjekte
> edilen `Status` **reddedildi ve kayıt ezilmedi** · konsolda CSP ihlali **yok**.
>
> ⏭️ **SIRADAKİ: 12.7** — sosyal giriş (backend). ⚠️ Apple aboneliği hâlâ bekliyor.
>
> ---

> Son güncelleme: 10 Ağustos 2026 — **FAZ 12.9 TAMAMLANDI: panelin dış bağımlılıkları
> yerelleştirildi (CDN → self-host + nonce'lu CSP).**
> ⚠️ **Sıra bilinçli olarak değiştirildi** (kullanıcı isteği): 12.7/12.8 (sosyal giriş) atlandı,
> 12.9 öne alındı. Sakıncası yok, hatta yönü doğru — 12.9 şema/DTO/mobil içermiyor ve
> 12.7'nin `UsersAdmin`'e ekleyeceği "Bağlı hesaplar" bölümü artık doğduğu anda
> "dış origin yok + satır içi işleyici yok" kuralına uyacak. **Sırada hâlâ 12.7.**
> Kod `Web/{package.json,tailwind.config.js,Assets/,tools/copy-vendor.mjs}` (yeni) +
> `wwwroot/{css/panel.css,js/panel.js,lib/{leaflet,fontawesome,inter}}` (türetilmiş, **commit edilir**) +
> `Common/{ContentSecurityPolicyMiddleware,PanelAssetGuard}.cs` (yeni) +
> `_Layout` · `Login` · `_LocationPickerScripts` + **17 görünümde 47 satır içi işleyici** +
> 25 bloğa nonce + CI sürüklenme kapısı + 3 yeni test dosyası.
> **Backend 843 → 863 (+20), mobil 751 (değişmedi), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** Panelin çalışması için artık **internet gerekmiyor** ve `super_admin`
> oturumu açık bir tarayıcıda **üçüncü taraf kod koşmuyor**. Dört origin sıfırlandı; 37 panel
> sayfası canlıda tarandı → **dış origin 0**. En işlevsel kazanç harita seçici: `unpkg`
> erişilemediğinde **10 formda** `L.` çağrıları patlıyor, yönetici **boş bir kutu** görüyor ve
> **hiçbir hata mesajı çıkmıyordu.**
>
> 🔴 **EN ÖNEMLİ KARAR: CSP'nin bedelini ödemek.** `'unsafe-inline'` yazmak beş dakikalık işti
> ve korumayı **iptal ederdi** (panelde basılan metnin bir kısmı vatandaştan geliyor → §7 madde
> 33). Nonce yalnız **blokları** kapsadığı için bedel **47 satır içi işleyicinin taşınması**
> oldu; bu sırada 7 kopya fotoğraf önizlemesi de tekilleşti.
> **İkinci karar:** `style-src`'ta `'unsafe-inline'` **kaldı** — Leaflet elemanların `style`
> özniteliğine yazıyor ve `style-src-attr` Firefox/Safari'de yok sayılıp seçiciyi **o
> tarayıcılarda** kırardı: 12.9'un düzelttiği hasarın aynısı.
> **Üçüncü karar:** `img-src`'ta OpenStreetMap **açık** — "Leaflet gelmedi" seçiciyi *öldürür*,
> "kareler gelmedi" haritayı gri bırakır ama **koordinat seçimi çalışır**.
> **Dördüncü karar:** yapısal denetim **derleme zamanında**, kapı **çalışma anında.** Planın
> "Production'da görünümlerde dış origin varsa açılmasın" maddesi **yapılamaz ve yalan
> söylerdi** (Razor derleniyor → yayında `.cshtml` yok → kapı sıfır dosya bulup **yeşil geçer**).
>
> 🐛 **PLANIN YAZDIĞINDAN AĞIR ÇIKAN ŞEY:** Tailwind `content` listesi. Plan `Views/**` diyordu;
> rozet renkleri **üç `.cs` dosyasında** yaşıyor. Harfiyen uygulansaydı panelin **bütün durum
> rozetleri sessizce renksiz** kalırdı — CDN'in tarayıcı-içi JIT'i için sınıfın nerede yazıldığı
> hiç önemli değildi, derlenmiş Tailwind yalnız **gördüğünü** üretir.
>
> 🐛 **BİR TEST ZAYIF ÇIKTI:** rozet testi **elle seçilmiş** dört sınıfa bakıyordu; ikisi
> görünümlerde de geçiyordu, yani `content` bozulsa bile yeşil kalırlardı. Test artık listeyi
> **türetiyor** ve küme boşalırsa kendi anlamsızlığını bildiriyor. (12.5/12.6'nın dersi üçüncü kez.)
> 🐛 **`PanelConfirmDialogTests` kırmızıya döndü ve HAKLIYDI** (dinleyici `panel.js`'e taşındı):
> beklenti gevşetilmedi, **yeni tek sahibe** taşındı ve iddia iki parçalı yapıldı.
>
> 🐛 **CANLI CHROME DENETİMİNDE İKİ ŞEY:**
> 1. Nonce sayfaya **HTML-kaçırılmış** giriyordu (`+` → `&#x2B;`). Çalışıyordu ama başlık ile
>    sayfa **bayt bayt ayrışmıştı** ve fark hiçbir yerde görünmüyordu → **base64url**.
> 2. 🔴 **12.9 DIŞI, ÖNCEDEN VAR OLAN HATA: mekan 0,0'a kaydediliyordu.** `PlacesAdmin`
>    "Konum **\***" diyor, `required` var, JS kapısı var — ama `Latitude` **decimal** olduğu
>    için form `value="0"` ile doluyor ve `"0"` truthy. **Kapı var, kapı hiç çalışmıyordu**:
>    yeni mekan Gine Körfezi'ne düşüyor, mobilde "Konuma Git" vatandaşı oraya götürüyordu.
>    Düzeltildi, canlıda üç senaryoda doğrulandı.
>
> ➕ **PLAN DIŞI:** Leaflet yoksa panelin **susmaması** (Türkçe uyarı + elle girilebilir
> koordinat alanları) · CI **sürüklenme kapısı** (commit edilen türetilmiş CSS'in çürümesi) ·
> `asp-append-version` · 7 kopya önizlemenin tekilleştirilmesi · Inter'in **latin-ext**
> altkümesi (Türkçe **ğ ş İ ı** `latin`'de yok — ancak yerelleştirdikten *sonra* doğabilecek
> bir kayıp; aynı sınıf: Leaflet `images/` olmasa **işaretçi görünmezdi**) ·
> Inter'in genel `font-sans`'a **eklenmemesi** (panelin tamamının yazı tipini değiştirirdi).
>
> **Doğrulama:** `dotnet test` **863/863** · `flutter analyze` **0** · `flutter test` **751/751**.
> **Kuralı bilerek boz:** 5 deneme → **5 kırmızı**; biri ilk turda **testin kendisini** zayıf
> gösterdi, test güçlendirilip tekrar denendi.
> **Canlı (Chrome, 37 panel sayfası):** dış origin **0** · satır içi işleyici **0** · nonce'suz
> blok **0** · CSP **hepsinde** (404 dâhil) · konsolda **tek ihlal yok** · harita yerel Leaflet
> ile açıldı (8 kare), tıklamayla koordinat doldu ve **işaretçi görseli de yerelden** geldi ·
> önizleme/toplu işlem/onay/`{count}`/toggle/submit-on-change hepsi doğrulandı.
>
> ⏭️ **SIRADAKİ: 12.7** — sosyal giriş (backend). ⚠️ Apple aboneliği hâlâ bekliyor.
>
> ---
>
> Son güncelleme: 10 Ağustos 2026 — **FAZ 12.6 TAMAMLANDI: ulaşım mobil (ikili kalkış · gün
> rozetleri · "sıradaki sefer").**
> Kod `features/transport/application/{operating_days,transport_vehicle}.dart` (yeni) +
> `departure_times.dart` (`nextAmong` · `DepartureOption` · `NextDeparture.daysAhead/weekday`) +
> `data/models/intercity_route.dart` (5 hat + 2 sefer alanı, `departures`/`runsToday`/
> `departureMapQuery`) + `transport_repository.dart` (`?vehicleType`) +
> `transport_providers.dart` (`IntercityFilter`) + `transport_screen.dart` (araç şeridi) +
> `widgets/intercity_route_card.dart` (araç rozeti · `_DeparturePointSection` · gün rozetli
> `_TimePill`) + 1 yeni test dosyası + 3 dosyaya ek + 2 yeni golden.
> **Mobil 703 → 751 (+48), backend 843 (değişmedi — sunucuda tek satır yok), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** 12.5 sunucuya araç tipini, kalkış noktasını ve sefer günlerini yazmıştı;
> **mobil hiçbirini okumuyordu** — yani 12.5 vatandaş açısından hâlâ görünmezdi. Artık liste
> **Tümü / Otobüs / Minibüs** olarak süzülüyor, kartta kalkış noktası + **"Yol tarifi"** var,
> saatlerin altında **gün rozeti** duruyor ve "sıradaki sefer" **haftanın gününü** hesaba katıyor.
>
> 🔴 **EN ÖNEMLİ KARAR: "elemek ≠ bildirmek" kuralının İSTEMCİ tarafı.** Uç seferleri günlere
> göre elemiyor; **istemci de elemiyor**. Hafta içi seferi Pazar günü listede *duruyor*, yalnız
> soluklaşıyor ve "sıradaki sefer" onu atlıyor — süzseydik hafta içi çalışan bir hattın kartı
> Pazar günü **boş** görünürdü, yani sunucuda kaçındığımız hasarı istemcide üretirdik.
> **İkinci karar:** `days` **boş/eksikse anlamı "her gün"**; "hiçbir gün" saymak 12.5 öncesi
> kayıtları (alan yok) ekrandan **sessizce silerdi**. Additive bir alanın *yokluğu*, o alan
> eklenmeden önceki davranışı vermek zorunda.
> **Üçüncü karar:** araç şeridi **üç** seçenekli (plan ikili diyordu) ve süzme **sunucuda**:
> ikili olsaydı yarın eklenecek üçüncü bir tip eski sürümlerde **hiçbir süzgeçte görünmezdi**;
> istemcide süzmek de sayfalı listede `totalCount`'u ("N hat") yalancı yapardı.
>
> 🐛 **BİR TEST BOŞLUĞU BULUNDU (bozma denemesi sayesinde).** "Geçti" (üstü çizili saat)
> kuralından gün kontrolü kaldırıldı → **hiçbir test kırılmadı**, yani kural kilitli değildi.
> Hasar sessiz: Pazar günü bakan vatandaş o gün **hiç kalkmamış** bir 07:00 seferini "kalkmış"
> görürdü. İki sebep birleşmişti: golden'ın **%0.5 piksel toleransı** (anti-aliasing için
> bilinçli) tek bir hapı yutuyor, semantik etiket ise `isOffDay`'i `isPast`'ten **önce**
> kontrol ettiği için zaten doğruydu. Kural artık `Text.style.decoration`'a bakan **davranış**
> testiyle, **iki yönlü** kilitli.
> 🔑 **Ders:** yeşil kalan bozma denemesi "kural sağlam" değil **"test kuralı tutmuyor"** demek
> (12.5'in dersi doğrulandı) — ve **golden'ın sınırı** öğrenildi: tolerans düzen hatalarını
> (binlerce piksel) tutar, **tek öğelik stil kararlarını tutmaz**.
>
> 🐛 **CANLI EMÜLATÖR DENETİMİNDE BULUNAN HATA (düzeltildi):** giriş cümlesi `daysAhead`'e
> bakıyordu, oysa hattın **bugün çalışıp çalışmadığına** bakmalıydı → hafta sonu hattı
> Pazartesi *"Bugünkü seferler bitti"* diyordu, o gün hiç sefer olmamışken. Artık
> **"Bugün sefer yok · Cmt 06:30"**.
>
> ➕ **PLAN DIŞI:** `operating_days.dart` (mobilde gün ↔ bit dönüşümünün **tek sahibi**) ·
> `transport_vehicle.dart` + "Tümü" · `IntercityFilter` (arama + araç **tek nesnede**; ayrı
> olsalar şeride dokunmak aramayı düşürürdü) · araç tipine göre **farklı kart ikonu** ·
> tanınmayan tipte rozetin **hiç çizilmemesi** · boşalan listenin **sebebini söylemesi** ·
> `departureMapQuery`'nin **Kadirli ile sınırlanması** · paylaşım metnine araç + kalkış + gün.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #49, #50 EKLENDİ.** Toplam **50** — ikisi de §7'nin ilk **istemci
> tarafı** maddeleri (karşılıkları `mobile/test/features/transport/` altında, C# değil).
>
> **Doğrulama:** `dotnet test` **843/843** · `flutter analyze` **0** · `flutter test` **751/751**.
> **Kuralı bilerek boz:** 5 deneme → 4 kırmızı, **1 yeşil kaldı ve o boşluk kapatıldı**.
> **Golden:** yalnız 2 yeni PNG doğdu, mevcut referanslar **çürümedi**; ikisi de gözle incelendi.
> **Canlı (panel + API + Android emülatörü):** panelden gerçek koordinat girildi ve hatta
> bağlandı · araç şeridi çalıştı, **"Toplam 1 hat"** doğru · "Yol tarifi" **Google Haritalar'ı
> tam koordinatta açtı** · Kozan hafta sonuna alınınca kart **"Bugün sefer yok · Cmt 06:30"**
> dedi (bitti kriteri), sonra geri alındı · **çökme yok**.
> ⚠️ Emülatörün saati **değiştirilemedi** (`Operation not permitted`) → hafta sonu senaryosu
> saati değil **veriyi** değiştirerek doğrulandı; sabit tarihli birim testleri asıl kanıt.
> 📌 Kalkış noktası koordinatları seed'de hâlâ `null` ve bu **bilinçli** — "Yol tarifi"
> varsayılan kurulumda **adres aramasına** düşer, koordinatı yönetici girer.
>
> ⏭️ **SIRADAKİ: 12.7** — sosyal giriş (backend). ⚠️ Apple aboneliği gerekiyor; kod bayrakla
> kapalı yazılabilir ("bayrakla kapalı yol = hiç test edilmemiş yol" → her sağlayıcıya birim testi).
>
> ---
>
> Son güncelleme: 9 Ağustos 2026 — **FAZ 12.5 TAMAMLANDI: ulaşım alan modeli (araç tipi · kalkış noktası · sefer günleri).**
> Kod `Domain/Enums/{TransportVehicleType,OperatingDays}.cs` + `Domain/Entities/TransportDeparturePoint.cs` +
> `IntercityRoute.{VehicleType,DeparturePointId}` + `IntercitySchedule.OperatingDays` +
> migration `AddTransportFieldModel` + `Features/Transport/{IntercityRouteProjection,TransportDeparturePointResolver}` +
> `UpdateIntercityScheduleCommand` + `DbSeeder.EnsureDeparturePointsAsync` + kalkış noktası lookup CRUD'u +
> `Views/Shared/{_DeparturePointSelect,_OperatingDaysPicker,_OperatingDaysPickerScripts}.cshtml` +
> `TransportAdmin` şerit/form/sefer satırı + `LookupsAdmin` "Kalkış Noktaları" bölümü +
> `PanelDisplay.{VehicleType,OperatingDaysLabel,DayCheckboxes}` + 2 yeni test dosyası.
> **Backend 784 → 843 (+59), mobil 703 (değişmedi — 12.6'nın işi), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** `IntercityRoute` 10.8'den beri **her seferi her gün** varsayıyordu; araç tipi ve
> kalkış noktası **hiç yoktu**. Kadirli'de "Adana minibüsü" ile "Adana otobüsü" ayrı işlerdir — farklı
> yerden kalkar, farklı sıklıkta gider — ve bu ayrım uygulamada hiçbir yerde temsil edilmiyordu.
> Artık hat bir araç tipine + sözlükteki bir kalkış noktasına bağlı, sefer de hangi günler
> çalıştığını söylüyor. Hiçbir DTO alanı silinmedi, hiçbir tablo düşürülmedi.
>
> 🔴 **EN ÖNEMLİ KARAR: "elemek" ile "bildirmek" aynı şey değildir.** Uç seferleri günlere göre
> **elemiyor**, yalnız `days`/`runsDaily` ile bildiriyor. Elenseydi mağazadaki eski sürümler
> (`days`'i tanımıyorlar) için liste **sebepsiz boşalırdı** — bugünkü davranış "her sefer her gün"
> olduğu için elememek regresyon değil **uyumluluğun kendisi**. Migration da mevcut satırlara
> `127` + `bus` yazdı ve bu canlıda doğrulandı: davranış birebir korundu.
> **İkinci karar:** araç tipi DB'de **metin** (`bus`/`minibus`), enum sırası değil — araya üçüncü bir
> tip girseydi sayısal kolon bütün kayıtları sessizce kaydırırdı.
> **Üçüncü karar:** kalkış noktası **zorunlu değil ve geri doldurma YOK.** 12.4'te ilçe zorunluydu
> çünkü geri doldurmanın varsayımı ona dayanıyordu; burada 12.5 öncesi hatların kalkış noktası
> *gerçekten bilinmiyor* ve "hepsi otogardan kalkar" tahmini vatandaşı **yanlış yere** götürürdü.
> Panel o boşluğu **uyarı** olarak gösteriyor, doldurmuyor.
>
> 🐛 **BULUNAN ÜÇ ŞEY:** (1) **Ulaşımda da liste ve detay iki ayrı `Select` bloğuydu** — 12.4'te
> etkinlikte bulunan hatanın birebir aynısı, yani `EventProjection` dersinin **uygulanmamış ikinci
> örneği**; beş yeni alan yalnız birine eklenseydi panelin hat düzenleme ekranı sessizce araç tipsiz
> kalırdı → `IntercityRouteProjection`. 📌 Aynı sınıfın **başka modüllerde** de durup durmadığı
> taranmadı — ayrı bir denetim adımı. (2) **Sefer yalnız "ekle + sil" ile yönetiliyordu**; gün maskesi
> eklendiği anda bir *düzenleme* denetim izinde **silme** olarak görünürdü → `UpdateIntercityScheduleCommand`.
> (3) `OperatingDays` bir **`struct`** olduğu için lambda içinde `this` kullanılamıyor (CS1673) —
> değer nesnesi yazarken tekrar çıkacak bir tuzak.
>
> 🐛 **BU TURDA BİR TEST ZAYIF ÇIKTI (düzeltildi):** `UnknownVehicleTypeFilter_…` bozma denemesini
> **yakalamadı**, çünkü fikstürü yalnız otobüs hattıydı — "bilinmeyen değeri `bus`a düşüren" bozuk
> gerçekleme de testi geçiriyordu. Test iki tipi birden kapsayacak şekilde güçlendirildi, bozma
> tekrar denendi ve kırmızıya döndüğü görüldü.
> 🔑 **Ders:** *bozma denemesi yalnız kuralı değil, **testin kendisini** de sınar.* Yeşil kalan bir
> bozma denemesi "kural sağlam" demek değil, "test o kuralı tutmuyor" demektir.
>
> 🐛 **CANLI CHROME DENETİMİNDE BULUNAN İKİ HATA (ikisi de düzeltildi):**
> 1. **Gün seçicisinde panel yalan söylüyordu.** "Hafta içi" kısayoluna basıldığında **yedi rozetin
>    hepsi seçili görünüyordu**, oysa veride yalnız Pzt–Cum vardı. Sebep Tailwind'in
>    `peer-checked:` kuralının **genel kardeş seçicisi** (`~`) üretmesi: yedi kutu düz kardeş
>    olduğu için ilk kutu (Pzt) işaretlendiği anda kendisinden **sonraki bütün** etiketler seçili
>    stilini alıyordu. Yönetici Cumartesi/Pazar'ı da dâhil sanırdı; POST edilen veri doğru olduğu
>    için **hiçbir entegrasyon testi bunu yakalayamazdı** (testler gövdeye bakar, CSS'e değil).
>    İlginç olan: "Hafta sonu" kısayolu **tesadüfen doğru** görünüyordu (seçili günler listenin
>    sonundaydı) — yani hata yalnız bazı seçimlerde ortaya çıkıyordu. Her gün kendi
>    sarmalayıcısına alındı; regresyon **yapısal** testle kilitlendi
>    (`DayPicker_WrapsEachCheckboxSoPeerStylingCannotLeak`).
> 2. 🔴 **12.4'ün kodunda: ilçesi pasifleştirilen etkinlik HİÇ DÜZENLENEMİYORDU.** Yönetici formu
>    açıp yalnız başlıktaki bir yazım hatasını düzeltmek istese bile
>    *"Seçilen ilçe bulunamadı veya pasif durumda"* alıyordu — üstelik **hiç dokunmadığı bir alan**
>    için. Kaydedebilmesinin tek yolu etkinliği **başka bir ilçeye taşımak**tı: başlığı düzeltmek
>    için konumu değiştirmek. Tek tek **doğru** olan iki kural çarpışıyordu: form pasif ilçeyi
>    *seçili tutuyor* (12.4'ün bilinçli kararı — konum sessizce değişmesin) ve resolver pasif
>    ilçeyi *reddediyordu* (emekli ilçe yeniden seçilmesin). Kural artık **"pasif değer YENİ OLARAK
>    seçilemez"**; kayıtta zaten duran değer korunur. ⚠️ **Aynı şekilli kod 12.5'te kendi
>    yazdığım `TransportDeparturePointResolver`'da da vardı** — iki resolver aynı anda düzeltildi,
>    iki regresyon testi eklendi. 🔑 **Ders:** bir kuralı yeni bir modüle kopyalarken *kuralın
>    kendisi* kadar **çağrıldığı bağlam** da kopyalanıyor; 12.4'ün hatası 12.5'e sessizce miras kalmıştı.
>
> ➕ **PLAN DIŞI:** `IntercityRouteProjection` · `UpdateIntercityScheduleCommand` + panelde
> **düzenlenebilir sefer satırı** · hat Create/Update artık **`IAuditableCommand`** (11.17'de
> atlanmıştı — hattı kimin eklediği denetim izinde **hiç** görünmüyordu) · 4 yeni Türkçe denetim
> eylemi · kalkış noktası sözlüğünde **koordinat + slug benzersizliği** · liste sorgusuna
> **`ThenBy(Id)`** (görünmez sözleşme #30: `OrderBy(Destination)` tek başınaydı → eşit adlı hatlarda
> sayfalı listede **sessiz kayıt kaybı** riski) · araç şeridi **`PanelQuery.With`** ile (12.4'ün
> `sort` kaybı tekrarlanmasın) · arama ile araç süzgecinin **tek forma** alınması ·
> "kalkış noktası girilmemiş" ve "N sefer her gün değil" uyarıları · admin API'ye
> `PUT intercity/{id}` + `PUT intercity/schedules/{id}`.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #46, #47, #48 EKLENDİ.** Toplam **48**.
>
> **Doğrulama:** `dotnet test` **843/843** · `flutter analyze` **0** · `flutter test` **703/703**.
> **Kuralı bilerek boz:** 4 deneme → **11 test kırmızı**, geri alınınca yeşil.
> **Canlı (Chrome eklentisi + gerçek panel + curl):** migration gerçek dev veritabanına uygulandı;
> mevcut hatlar `vehicleType:"bus"` + `runsDaily:true` (davranış değişmedi) · panelden **minibüs
> hattı "Kozan" + "Minibüs Garajı" + yalnız hafta içi 06:30 seferi** eklendi ve uçta
> `days:[mon…fri]`, `runsDaily:false` olarak göründü · bilinmeyen araç süzgeci listeyi
> **boşaltmadı** · araç şeridi `?search=`'i **korudu** · gün seçilmeden kaydetme **reddedildi**
> ve **kayıt ezilmedi**.
> ⚠️ Panelin `admin` parolası bu makinede bilinmiyor (`secrets/panel-admin.json` yok, seed
> varsayılanı geçerli değil) → panel oturumunu **kullanıcı açtı**.
>
> **Canlı — 12.4'ün yapılamamış denetimi de bu oturumda tamamlandı** (kullanıcı isteğiyle):
> etiket kuralının üç dalı doğru · "Çevre iller" tıklaması `sort`'u **korudu** · CSV butonu
> `sort`+`LocationScope` taşıyor · ev ilçesi kilitli ve sebebi yazılı · pasif ilçe formda
> "(pasif)" olarak seçili kaldı. **Yukarıdaki 2 numaralı hata bu turda bulundu.**
>
> ⏭️ **SIRADAKİ: 12.6** — ulaşım mobil (ikili kalkış · gün rozetleri · "sıradaki sefer").
> 🔑 12.6 için hazır: `OperatingDays.DaysUntilNext(DayOfWeek)` **zaten yazılı ve testli** —
> "bugün 07:00 / yarın 06:30 / Pzt 07:00" hesabının çekirdeği.
>
> ---
>
> Son güncelleme: 9 Ağustos 2026 — **FAZ 12.4 TAMAMLANDI: etkinlik konumu (il / ilçe).**
> Kod `Domain/Entities/District.cs` + `Event.{DistrictId,District}` + migration `AddEventDistricts` +
> `Features/Lookups/DistrictLocation.cs` (`DistrictDefaults` + `DistrictLabel`) +
> `Features/Events/{EventDistrictResolver,EventLocationScope,EventProjection}` +
> `Infrastructure/Persistence/EventDistrictBackfill.cs` + `DbSeeder.EnsureDistrictsAsync` +
> Lookups admin sorgusu + 2 komut + `Views/Shared/_DistrictSelect.cshtml` +
> `EventsAdmin` form/filtre/sütun/CSV + `LookupsAdmin` "İl / İlçeler" bölümü +
> mobil `event.dart` / `events_providers.dart` (`EventPlace`) / `event_card.dart` / detay ekranı +
> 3 yeni test dosyası. **Backend 729 → 784 (+55), mobil 696 → 703 (+7), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** `Event.City` panelde **formu hiç olmadığı** için her kayıtta `null`'dı;
> `Event.IsLocal` panel tarafından hiç yazılmadığı için her kayıtta `false`'tu ve mobil onu
> ayrıştırıp **hiçbir yerde kullanmıyordu**. Yarım bir alan modelinin ölü yarısıydı. Artık
> etkinlik sözlükteki bir ilçeye bağlı, `IsLocal` o bağdan **türetiliyor** ve vatandaş
> "bu etkinlik nerede?" sorusunun cevabını **listede** görüyor. `City` kolonu düşürülmedi (§6)
> ama entity'de **ölü olduğu yazılı**.
>
> 🔴 **EN ÖNEMLİ KARAR:** **"çevre iller" bir SUNUCU tanımıdır.** Mobil `?locationScope=nearby`
> diyor, kümeyi kendisi hesaplamıyor — istemcide "Osmaniye dışı" diye hesaplansaydı sözlüğe
> **yarın eklenen bir Osmaniye ilçesini** mağazadaki eski sürümler çevre il sayardı: liste
> yanlış, hata yok (#23'ün sınıfı). Aynı sebeple `locationLabel` de sunucuda üretiliyor.
> **İkinci karar:** ev ilçesinin çıpası bir **DB bayrağı değil kod sabiti**
> (`DistrictDefaults.HomeSlug`) — bayrak olsaydı panelden yanlışlıkla taşınabilir ve o andan
> sonra yazılan **her** etkinlik sessizce "yerel değil" olurdu. Bu yüzden ev ilçesi satırı
> panelden **yeniden adlandırılamıyor ve pasifleştirilemiyor**.
>
> 🐛 **CANLI DENETİMDE BULUNAN HATA (düzeltildi):** konum şeridinin bağlantıları `asp-route-*`
> ile **elle sayılmış** ve `sort` unutulmuştu → başlığa göre sıralanmış bir listede "Çevre iller"e
> tıklamak sıralamayı **sessizce varsayılana döndürüyordu** (test kırılmaz, log düşmez). İlginç
> olan: aynı sayfadaki sıralama başlığı, CSV butonu, sayfalama ve toplu işlem **doğru** çalışıyordu,
> çünkü üçü de sorgu dizesini **jenerik** taşıyor — elle sayan tek bileşen yeni yazılandı.
> `_ExportCsvButton`'ın 11.16b'den beri yazılı uyarısı birebir gerçekleşti. Kural artık
> **`Common/PanelQuery.With`** içinde; regresyon `PanelEventDistrictTests.LocationChips_…` (2 test).
> 📌 Aynı kuralın hâlâ üç kopyası var (`_Pagination`, `_SortableHeader`, `_ExportCsvButton`) —
> üçü de testli ve çalışıyor; buraya çekilmeleri **ayrı bir temizlik adımı**.
>
> 🐛 **İKİNCİ CANLI BULGU (düzeltildi): `AdCard`'ın golden referansı kendiliğinden çürüyordu.**
> `--update-goldens` sonrası `ad_card_{light,dark}.png` de değişti, oysa `AdCard`'a dokunulmamıştı:
> kart `AppDate.relative(ad.createdAt)` çağırıp **`now` iletmiyordu**, yani sabit fixture'a rağmen
> **gerçek saate** bakıyordu → "2 gün önce" aylar sonra "1 Ağustos 2026" oldu. Checklist §5'teki
> **"⚠️ TEKRARLAYAN (4 kez)"** maddesinin aynısı; `AnnouncementTile`/`ComplaintCard`/`NotificationTile`
> düzeltilmiş, **`AdCard` atlanmıştı**. `AdCard.now` eklendi, golden'da sabitlendi, **PNG geri alındı**
> ve orijinal referans yeşile döndü — sapma regresyon değil çürümeydi.
> 🔑 **Ders:** `--update-goldens` sonrası **hangi dosyaların değiştiğine** bakmak PNG'ye bakmak kadar
> önemli: dokunmadığın bir kartın referansı değiştiyse ya gerçek regresyon vardır ya da o referans
> zamana bağlıdır — ikisi de sessizdir.
>
> 🔴 **BULUNAN ÜÇ ŞEY:** (1) **Slug yalnız ilçe adından üretilemez** — her ilin bir "Merkez"i var,
> ikinci il merkezi benzersiz indekse takılır ve sözlüğe **hiç eklenemezdi**; slug il+ilçeden
> türetiliyor. (2) **Liste ve detay iki ayrı `Select` bloğuydu**: dört yeni alan yalnız birine
> eklenseydi **detay sessizce konumsuz kalırdı** ve ne derleyici ne test yakalardı → `EventProjection`.
> (3) **Geri doldurma bir eşleştirme değil düz bir varsayım** ("hepsi Kadirli") ve her açılışta
> koştuğu için ilçesiz yeni bir kayıt doğabilseydi onu da ezerdi; varsayımı **iki kapı** tutuyor —
> alan zorunlu + sözlükte silme yok. `IgnoreQueryFilters` şart: çöp kutusundan geri gelen
> etkinlik aksi hâlde ilçesiz dönerdi.
>
> ➕ **PLAN DIŞI:** `Common/PanelQuery.cs` + `AdCard.now` (ikisi de yukarıdaki bulguların çözümü) ·
> `?locationScope` ekseni (bir `bool` "çevre iller"i ifade edemez; `onlyLocal`
> korundu ama aynı enum'a çevrilen bir **kısayol** olarak → "yerel"in tanımı tek yerde) ·
> `EventProjection` · Create/Update artık **`IAuditableCommand`** · panelde konum kapsamı şeridi +
> arama ile ilçe süzgecinin **tek forma** alınması · detayda "İlçe" satırı ·
> **`mapQuery`'ye ilçe/il eklendi** (koordinatsız Adana etkinliğinde "Kültür Merkezi" araması
> kullanıcıyı **Kadirli'ye** götürüyordu) · paylaşım metnine konum · **pasif ilçenin seçili
> kayıtta listede kalması** (düşseydi form kaydedildiğinde konum sessizce değişirdi).
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #43, #44, #45 EKLENDİ.** Toplam **45**.
>
> **Doğrulama:** `dotnet test` **784/784** · `flutter analyze` **0** · `flutter test` **703/703**.
> **Kuralı bilerek boz:** 4 deneme → hepsi kırmızı.
> ⚠️ **Chrome eklentisi bu oturumda bağlanamadı** (`list_connected_browsers` boş); panel canlı
> denetimi **oturum açmış curl + DOM ayrıştırma** ile yapıldı — `sort` kaybı bulgusu oradan çıktı.
> **Canlı (panel + gerçek Android emülatörü):** geri doldurma 3/3 · panelden "Osmaniye / Merkez"
> eklendi, form `IsLocal=true` gönderdi ama kayıt **`is_local=false`** düştü · uçta
> `locationLabel="Osmaniye / Merkez"` · ilçesiz gönderim **reddedildi** (0 kayıt) · ev ilçesini
> yeniden adlandırma denemesi **yok sayıldı** · form 5 `<optgroup>`, Kadirli önceden seçili ·
> panelde Konum sütunu + Türkçe şerit, ham `nearby` **yok** · CSV'de `Konum;` sütunu ·
> **emülatörde** rozet (Kadirli vurgulu), "Çevre iller" → yalnız Adana, "Kadirli" → çevre ilçeleri
> eledi, detayda "İlçe: Kadirli", **çökme yok** · golden'lar yenilendi, **PNG'ler gözle incelendi**.
>
> ⏭️ **SIRADAKİ: 12.5** — ulaşım alan modeli (araç tipi · kalkış noktası · sefer günleri).
>
> ---
>
> Son güncelleme: 7 Ağustos 2026 — **FAZ 12.3 TAMAMLANDI: kesinti mahalle referansı + mahalle bazlı bildirim.**
> Kod `Domain/Entities/PowerOutage.cs` (+`NeighborhoodId` FK, +`AreaDetail`) + migration `AddPowerOutageNeighborhood` +
> `Features/PowerOutages/{PowerOutageNeighborhoodMatcher,PowerOutageNeighborhoodResolver,PowerOutageAnnouncementText}` +
> `Common/Interfaces/IPowerOutageAnnouncementWriter.cs` + `Features/PowerOutages/Services/PowerOutageAnnouncementWriter.cs` +
> `Infrastructure/Persistence/PowerOutageNeighborhoodBackfill.cs` + `DbSeeder.EnsurePowerOutageAnnouncementTypeAsync` +
> üç komut yeniden yazıldı + `Web/Views/PowerOutagesAdmin/{_OutageForm,_OutageFormScripts}` +
> mobil `power_outage.dart` / `power_outages_providers.dart` / **`core/router/app_nav.dart`** +
> 3 yeni test dosyası. **Backend 689 → 729 (+40), mobil 685 → 696 (+11), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** `PowerOutage.AnnouncementId` 10.x'ten beri duran **boş bir çengeldi** —
> kesinti hiçbir bildirim üretmiyordu ve `Neighborhood` serbest metin olduğu için üretemezdi de.
> Artık kesinti sözlükteki mahalleye bağlı ve o mahallenin sakinlerine **kendiliğinden** bildirim
> gidiyor. `AuditLog` · `ErrorLog` · `LoginAttempt` · `PushCampaign` dörtlüsünden sonra ilk kez
> bir **modül** otomatik push üretiyor — 12.2b'nin teslim panosunun 12.3'ten *önce* yapılmış
> olmasının somut sebebi buydu.
>
> 🔴 **EN ÖNEMLİ KARAR:** kesinti bildirimi ayrı bir tür değil **bir DUYURU**. Var olan zincir
> (`Announcement` + `AnnouncementNotificationGenerator` + `SendPushNotificationsJob` + deep-link)
> aynen çalıştı → **mobilde tek satır bildirim kodu yazılmadı**, mağazadaki eski sürümler de
> alıyor. Yeni bir `relatedType` uydurulsaydı görünmez sözleşme #18 gereği eski sürümler
> bildirime dokunduğunda **sessizce hiçbir yere gitmezdi**. Tek eklenen şey kampanya *etiketi*
> (`PushCampaignSources.PowerOutage`) — pano olmadan kesinti gönderimleri süzülemezdi.
>
> 🔴 **BULUNAN DÖRT ŞEY:** (1) **`Repository.Query()` varsayılan olarak `AsNoTracking()`** —
> `SoftRemove` bağlantısız nesneye yazınca duyuru "silinmiş görünür, `deleted_at` boş kalır" ve
> **hiçbir hata oluşmaz**; `Update()`/`Remove()` çağıran yollarda görünmez, yalnız *alan yazan*
> işlemler sessizce kaybolur. (2) **Seed'in "tablo boşsa" bloğu yeni bir satırı garanti etmez** —
> "Elektrik Kesintisi" türü listedeydi ama blok koşulu yüzünden 12.3'ten önce ayağa kalkmış hiçbir
> veritabanına girmezdi; hata **yalnız eski kurulumlarda** çıkardı. (3) **Test kendi kullanıcılarını
> başka bir testin mahallesine yazdı** ve onun alıcı sayımını bozdu — paylaşılan veritabanında sayı
> iddia eden her test **kendi kitlesini kurmalı**. (4) **Mahalle eki kırpması olmadan geri doldurma
> sessizce sıfır sonuç verirdi** ("Cengiz Topel" ≠ "Cengiz Topel Mahallesi"); kırpma slug'ın *üstüne*
> yazıldı, Türkçe karakter kararı hâlâ tek yerde (`SlugHelper`).
>
> ➕ **PLAN DIŞI:** bildirimin **ek mahallelere** genişletilebilmesi (trafo komşuyu da karartır) ·
> panel Index'te **"Bildirim" sütunu** + teslim panosuna köprü · Create/Update artık
> **`IAuditableCommand`** · **bitiş ≤ başlangıç doğrulaması** (hiç yoktu) · silme onayının neyi
> sildiğini söylemesi.
>
> 🐛 **12.2'DEN DEVRALINAN MOBİL ÇÖKMENİN KÖK NEDENİ BULUNDU VE KİLİTLENDİ.** İki oturumdur
> "yeniden üretilemedi" diye açık duran `Navigator._debugCheckDuplicatedPageKeys` artık
> **deterministik**: `go_router` imperative sayfalara **rastgele**, kabuk (`StatefulShellRoute`)
> sayfalarına **`route.hashCode`** anahtarı verir; kabuk en üstte **değilken** bir kabuk rotası
> `push` edilirse birleştirme yapılamaz ve listeye **aynı anahtarla ikinci bir `ShellRouteMatch`**
> girer. 🔑 Tetikleyici tam da 12.3 ile yakınlaştı: `PushCoordinator.openNotification` hedefe
> `push` ediyordu ve hedef `/ilanlar/:id` gibi bir sekme **alt** rotasıysa, kullanıcı bir modül
> ekranındayken (kabuk dışı) bildirime dokunması **uygulamayı çökertiyordu**. Düzeltme tek
> sahipli: **`lib/core/router/app_nav.dart`** — karar **router'a sorulur**, elle rota listesi
> tutulmaz (`module_grid`'in `AppRoutes.tabs` kontrolü doğru sezgiye sahipti ama yalnız sekme
> *köklerini* tanıyordu). Regresyon: `test/core/navigation/shell_page_key_test.dart` (5 test).
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #40, #41, #42 EKLENDİ.** Toplam **42**. §7 kod-dışı listesine
> ayrıca "kabuk rotası `push` edilmez" maddesi girdi.
>
> **Doğrulama:** `dotnet test` **729/729** · `flutter analyze` **0** · `flutter test` **696/696**.
> **Kuralı bilerek boz:** 7 deneme → hepsi kırmızı.
> **Canlı (Chrome + gerçek Android emülatörü):** geri doldurma 2/2 · tahmini alıcı **5** =
> gerçek gönderim **5** · kampanya kaynağı `power_outage`, tamamlandı · bildirim yalnız Cengiz
> Topel'in 5 sakinine, başka mahallede **yok** · gövde **TR yerel saatle** "7 Ağustos 22:00 –
> 8 Ağustos 02:00" (gün aşımında bitiş tarihi de yazıldı) · **emülatörde push düştü** ·
> kartta "Mahalleniz" rozeti + bölge ayrıntısı · mahalle süzgeci "2 kesinti … gizli" ·
> **kabuk dışı ekrandayken bildirime dokunuldu → duyuru açıldı, ÇÖKME YOK**.
>
> ⏭️ **SIRADAKİ: 12.4** — etkinlik konumu (il / ilçe).
>
> ---
>
> Son güncelleme: 6 Ağustos 2026 (2. oturum) — **FAZ 12.2b TAMAMLANDI: bildirim teslim panosu + bağımsız push ekranı.**
> Kod `Domain/Entities/PushCampaign.cs` + `Notification.CampaignId` +
> `Common/Interfaces/INotificationDispatcher.cs` + `Features/Notifications/Services/NotificationDispatcher.cs` +
> `Features/PushCampaigns/` (durum · DTO · 2 komut · 4 sorgu) + migration `AddPushCampaigns` +
> `Jobs/PurgeNotificationsJob.cs` + `SendPushNotificationsJob` artımlı sayaçlar +
> `Web/Controllers/PushCampaignsAdminController.cs` + `Views/PushCampaignsAdmin/{Index,Details,Create}` +
> dashboard satırı + 3 yeni test dosyası. **Backend 663 → 689 (+26), mobil 685 (değişmedi), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** "duyuruyu yayınladım, gitti mi?" sorusunun cevabı artık panelde.
> FCM'in cevabı 10.11'den beri `notifications.fcm_*` alanlarında **saklanıyordu** — ama o
> satırlara bakan bir ekran yoktu. İkinci boşluk daha somuttu: bildirim satırı üreten tek şey
> duyuru üreticisiydi, yani tek seferlik bir push atmak için **vatandaşın duyurular listesine
> kalıcı bir kayıt düşürmek** gerekiyordu. `AuditLog` (ne yapıldı) + `ErrorLog` (ne bozuldu) +
> `LoginAttempt` (kim girmeye çalıştı) üçlüsüne **`PushCampaign` (ne gönderildi, kaçına ulaştı)** eklendi.
>
> 🔴 **BULUNAN ÜÇ ŞEY:** (1) **`Id` store-generated olduğu için FK aynı `SaveChanges` içinde
> skalerden kurulamıyor** — `gen_random_uuid()` varsayılanı yüzünden `campaign.Id` INSERT'ten
> önce `Guid.Empty`; bağ **gezinme özelliğinden** kurulmalı. (2) **"Tamamlandı" ile "geri
> çekilecek bir şey kalmadı" aynı şey değil** — kampanya *gönderilebilir* bekleyen kalmayınca
> tamamlanır, ama token'ı olmayan alıcıların satırları hâlâ durur; `CanCancel` ölçütü
> `PendingCount`. (3) 🐛 **Panelin onay penceresi hiç açılmıyordu ve bu 12.2'den kalan bir
> hataydı**: `data-confirm` dinleyicisi **form**a bakıyor, öznitelik butona yazılınca hiçbir
> şey olmaz — kod doğru görünür, test kırılmaz, **geri alınamaz aksiyon onaysız koşar.**
> Üç görünüm düzeltildi + `PanelConfirmDialogTests` ile kilitlendi.
>
> 🔑 **DİĞER KARARLAR:** hedefleme **tek sahipli** (`INotificationDispatcher`) ve panelin
> "tahmini alıcı" önizlemesi **aynı sorguyu** çağırıyor · `NeighborhoodIds` **`null` ≠ boş
> liste** (null "liste yok → herkes"; boş liste "kimse" — bozuk JSON tüm şehre gidemiyor) ·
> manuel gönderimde **deep-link yok** → **mobilde sıfır değişiklik** · sayaçlar **kolonda ve
> artımlı** · durum **türetilmiş** (ayrı kolon sayaçlarla ayrışabilirdi) · `RecipientCount`
> iptalde **düşürülmez** (tarihçe) · `PurgeNotificationsJob` yalnız **okunmuş** bildirimi siler,
> **kampanya satırına dokunmaz** · `AuditBehavior` `ApiResponse<Guid>` için düzeltildi.
>
> ➕ **PLAN DIŞI:** **gönderim iptali** (`CancelledAt`; iletilmiş mesaja dokunmaz ve dokunmayı
> teklif de etmez — `FcmSent=true` terminal) · **`PanelConfirmDialogTests`** · iptal sonrası
> "Bekleyen" etiketinin **"Geri çekilen"**e dönmesi (canlı doğrulamada yakalandı: sayı doğru,
> etiket yalan söylüyordu).
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #37, #38, #39 EKLENDİ** (`FcmSent` terminaldir · hedeflemenin tek
> sahibi vardır · sayaçlar artımlıdır ve tamamlanma ölçütü "gönderilebilir bekleyen kalmadı"dır).
> Toplam **39**.
>
> **Doğrulama:** `dotnet test` **689/689** · `flutter analyze` **0** · `flutter test` **685/685**.
> **Kuralı bilerek boz:** 5 deneme → hepsi kırmızı.
> **Canlı (Chrome + gerçek Android emülatörü):** tahmini alıcı 5 → gönderim de 5 satır ·
> job → 1 gönderildi / 4 bekliyor ve kampanya **tamamlandı** · **emülatörde push düştü**
> (`aysedmr`, ön plan bildirimi + rozet, genel "Bildirim" kimliği) · iptal → **yalnız 4
> gönderilmemiş satır** silindi, iletilmiş 1 satır durdu, `completed_at` tazelenmedi ·
> denetim izi Türkçe · dashboard "Son gönderim: 1 / 5 teslim" · CSV BOM + `;` + Türkçe ·
> alıcısız mahalle → "Alıcı yok" (sessizce "gönderildi" demedi).
>
> 🐛 **12.2'DEN DEVRALINAN MOBİL ÇÖKME — HÂLÂ AÇIK.** `_debugCheckDuplicatedPageKeys`
> assertion'ı **widget testinde yeniden üretilemedi** (yazılan test düzeltme geri alındığında
> da yeşil kaldı → **silindi**, çünkü hiçbir şey kilitlemiyordu). Yığın izinde uygulama karesi
> yok; zincirin tepesinde `_InheritedNotifierElement.update` var → çökme **router bildirimiyle
> gelen bir Navigator rebuild'inde** doğuyor. İki **savunma amaçlı** düzeltme yapıldı (kod
> ekranı yığındaysa `push` edilmiyor; `_changePhone` önce pop edip sonra durumu değiştiriyor)
> ama ikisi de **kanıtlanmış çözüm değil** ve kodda böyle yazılı.
>
> ⏭️ **SIRADAKİ: 12.3** — kesinti mahalle referansı + mahalle bazlı bildirim.
>
> ---
>
> Son güncelleme: 6 Ağustos 2026 — **FAZ 12.2 TAMAMLANDI: şüpheli giriş günlüğü + e-posta uyarısı + `StaffAdmin` izin düzeltmesi.**
> Kod `Domain/Entities/LoginAttempt.cs` + `Application/Common/Security/{LoginIdentifierMasker,SuspiciousLoginRules}` +
> `Common/Interfaces/ILoginAttemptRecorder.cs` + `Features/LoginAttempts/` + `Infrastructure/Security/LoginAttemptRecorder.cs` +
> `Infrastructure/Http/ForwardedHeadersSetup.cs` + `Notifications/SmtpEmailService.cs` +
> `Jobs/{SecurityAlertJob,PurgeLoginAttemptsJob}.cs` + migration `AddLoginAttempts` +
> `Web/Controllers/LoginAttemptsAdminController.cs` + `Views/LoginAttemptsAdmin/Index` +
> `Views/Shared/_RecentLoginAttempts` + 3 yeni test dosyası. **Backend 605 → 663 (+58), mobil 685 (değişmedi), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** "kim, nereden, ne zaman girmeye çalıştı?" sorusunun cevabı artık var. 11.18 hesap
> kilidini getirmişti ama yalnız iki **sayaç** tutuyordu; kimin ve nereden denediği hiçbir yerde yoktu,
> vatandaş tarafında (OTP) ise hiçbir iz yoktu. `AuditLog` (ne yapıldı) + `ErrorLog` (ne bozuldu) +
> `LoginAttempt` (kim girmeye çalıştı) üçlüsü tamamlandı.
>
> 🔴 **CANLI DOĞRULAMADA BULUNAN ÜÇ SESSİZ HASAR (üçü de kapatıldı):** (1) **Hız sınırı kayıt yolundan
> ÖNCE çalışıyordu** — kısılan denemeler `login_attempts`'e hiç düşmüyordu; saldırgan dakikada 500 deneme
> yaparken panel "5 deneme" gösteriyordu ve **kısma ne kadar iyi çalışırsa tablo o kadar çok yalan
> söylüyordu**. Çözüm: `OnRejected` içinde `rate_limited` kaydı. (2) **Maskeleme yanındaki sütundan
> deliniyordu** — `Identifier` maskeliydi ama "Kullanıcı" sütunu `Username ?? Phone` deseniyle
> **kullanıcı adı olmayan vatandaş hesabında ham telefonu CSV'ye** yazıyordu. ⚠️ İlk yazdığım test bunu
> kaçırdı (test kullanıcısının adı vardı → yedek dala hiç girilmiyordu); **maskeleme testi, maskelemenin
> devreye girdiği dalda kurulmalı.** (3) **Eşik sözleşmesi yalnız koddaki varsayılan için kilitliydi** —
> `appsettings` eşiği ezebiliyor; bilerek bozunca saf kural testi kırmızıya döndü ama uçtan uca test
> **yeşil kaldı**. Artık `appsettings` ↔ sabit eşitliği **iki dosyada birden** (Api + Web) test edilir.
>
> 🔑 **DİĞER KARARLAR:** kimlik **maskeli ve deterministik** (hatalı OTP dalında `UserId` bilerek boş —
> 10.2 kuralı; kayıt hesaba maskeli kimlikle bağlanır) · kural önceliği **R2 > R1** (kimlik doldurma
> altındaki hesapları R1 de yakalar; ters sırada yönetici "20 ayrı uyarı" görüp asıl olayı kaçırırdı) ve
> **R4 > R3** · **R3 yalnız panel kanalında** (mobilde IP her gün değişir) · IP'yi **yalnız
> `LoginAttemptRecorder` okur** · `UsersAdmin`'deki kutu **rol kapısıyla** korunuyor (ekran moderatöre
> açık, veri değil) · uyarı e-postası **kısılır** (kısmasız bir saldırı yöneticinin posta kutusuna
> kendi kendimize yaptığımız DoS'a döner ve gerçek uyarı filtreye düşer).
>
> ➕ **PLAN DIŞI:** "Uyarı kanalını dene" butonu (bayrakla kapalı e-posta yolunu **bugün** sınar, 10.11
> FCM dersi) · dashboard şüpheli giriş rozeti · `rate_limited` sebebi · **`secrets/panel-admin.json`**:
> panel süper admin parolasının git'e girmeyen tek kaynağı — parola 11.18'de değişmiş, kaynaktaki sabit
> o günden beri yalan söylüyordu ve doğrusu **hiçbir yere yazılamıyordu** (depo herkese açık). Seed
> parolayı ona hizalar (aynıysa yazmaz, yoksa `PasswordChangedAt` tazelenip yönetici kendi oturumundan
> atılırdı), kilidi temizler, **yalnız Development**, `MustChangePassword` işaretlemez.
> ⚠️ **Testler bu dosyayı bilinçli yok sayar** — okusalardı kimin makinesinde koştuklarına göre farklı davranırlardı.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #34, #35, #36 EKLENDİ** (kimlik maskeli + deterministik · R1 eşiği kilit
> eşiğiyle aynı · uyarı e-postası kısılır). Toplam **36**.
>
> **Doğrulama:** `dotnet test` **663/663** · `flutter analyze` **0** · `flutter test` **685/685**.
> **Kuralı bilerek boz:** 5 deneme → hepsi kırmızı; **ilk turda 2'si yeşil kaldı**, eksik testler yazılınca kırmızıya döndüler.
> **Canlı (curl + Chrome + gerçek Android emülatörü):** 5 hatalı giriş → 5 kayıt + kilit + **R1** ·
> 8 hızlı deneme → 5 `unknown_user` + **3 `rate_limited`** · **gerçek mobil uygulamadan** hatalı OTP →
> `+90532***0002` / `mobile_otp` / UA `Dart/3.12 (dart:io)` · admin'in ilk `::1` girişi → **R3 kendiliğinden yandı** ·
> `SecurityAlertJob` Türkçe uyarı üretti, kısma anahtarı ikinci `SETNX`'i **reddetti** ·
> güvenilen vekilden `X-Forwarded-For: 9.9.9.9` → **kaydedildi**, güvenilmeyen kaynaktan uydurma başlık → **yok sayıldı** ·
> Production kapısı güvenilen kaynak yokken uygulamayı **açmadı**.
>
> 🐛 **12.2 DIŞINDA BULUNAN MOBİL HATA (açık madde):** OTP ekranında hızlı gezinme
> `Navigator._debugCheckDuplicatedPageKeys` assertion'ını patlatıyor (`'!keyReservation.contains(key)'`) —
> `go_router`'ın "`context.push` redirect'in üstünde kalır" ailesinden. 🔑 **Çökme 12.1'in aynasına düştü**
> (`error_logs` → `mobile`/`android`/`1.0.0+1`): gözlem katmanı bir sonraki fazda ilk gerçek işini gördü.
>
> ⏭️ **SIRADAKİ: 12.2b** — bildirim teslim panosu + bağımsız push ekranı.
>
> ---
>
> Son güncelleme: 5 Ağustos 2026 (2. oturum) — **FAZ 12.1 TAMAMLANDI: hata günlüğü modülü.** Kod `Domain/Entities/ErrorLog.cs` + `Application/Common/Observability/{ErrorFingerprint,SensitiveDataMasker}` + `Common/Interfaces/IErrorLogSink.cs` + `Features/ErrorLogs/` + `Infrastructure/Observability/ChannelErrorLogSink.cs` + `Jobs/PurgeErrorLogsJob.cs` + migration `AddErrorLogs` + `Api/Controllers/ClientErrorsController.cs` + `Web/Controllers/ErrorLogsAdminController.cs` + `Views/ErrorLogsAdmin/{Index,Details}` + `Web/Common/PanelErrorLoggingMiddleware.cs` + `mobile/lib/core/observability/error_reporter.dart` + 3 yeni test dosyası. **Backend 567 → 605 (+38), mobil 678 → 685 (+7), analyze 0.**
>
> 🔑 **TESLİM EDİLEN:** panel artık "ne yapıldığını" değil **"ne olduğunu" da** gösteriyor. `AuditLog` yöneticinin *başarılı* yazma eylemlerini tutuyordu; vatandaşın aldığı hata yalnız Seq'e akıyordu (`localhost:5341` — panelden bakanın erişemediği yer), mobil hata ise **hiçbir yere**. Artık üç kaynak (`api`/`web`/`mobile`) tek ekranda.
>
> 🔴 **ÜÇ TASARIM KARARI, üçü de "sessiz hasar" sınıfını kapatıyor:** (1) **Yazma kuyruğa yapılır** (`Channel` + `BackgroundService`) — `ExceptionMiddleware`'in `catch` bloğunda senkron DB yazmak en tehlikeli tasarım: DB çöktüğünde hata yazma denemesi de patlar, istisna `catch`'in **içinde** doğar, yanıt zarfı hiç yazılmaz ve istemci **zarfsız ham 500** alır → görünmez sözleşme #10 tam da her şeyin kötü gittiği anda kırılır. (2) **`Fingerprint` tekilleştirmesi zorunlu** — tek bir 500 döngüsü tekilleştirme olmadan tabloyu dakikada on binlerce satırla doldurur; `Normalize` GUID/sayı/tarihi maskelemezse `"Ad {guid} bulunamadı"` her istekte ayrı parmak izi üretir ve tekilleştirme **hiç** çalışmaz. Benzersiz indeks **veritabanında** — Api ve Web ayrı süreçler, aynı yeni hatayı aynı anda görebilirler; yazıcı `DbUpdateException`'ı güncellemeye çevirir. (3) **Kendi kendini besleyen döngü yasağı** — yazıcının kendi hatası asla tabloya gitmez.
>
> 🔑 **DİĞER KARARLAR:** `Source` **sunucuda sabitlenir** (DTO'da `source` alanı yok — istemci kendi çökmesini sunucu hatası gibi gösteremesin) · `Path` **maskelenir** (`phone`/`otp`/`token`/`password`/`email`; OTP akışında telefon sorgu dizesine düşüyor, kayıtlar CSV'ye de çıkıyor ve 90 gün duruyor) · uç **anonim** (çökme oturum açılmadan önce olur; `[Authorize]` konsaydı raporlanamayan hatalar en kritik olanlar olurdu) + `public-write` limit + gövde tavanları · **çözme silme değildir** ve aynı hata tekrar ederse kayıt **kendiliğinden yeniden açılır** · saklama işi ölçütü **`LastSeenAt`** (`CreatedAt` olsaydı bir yıl önce açılıp hâlâ patlayan kayıt silinirdi) · mobil raporlayıcı **yeniden denemez** (`retry: apiRetry` yok) ve **kendi hatasını raporlamaz**.
>
> 🐛 **UYGULAMADA ÖĞRENİLEN ÜÇ ŞEY:** (1) 🔴 **Ara katman sırası sezgiye ters** — `PanelErrorLoggingMiddleware` ilk yazımda `UseExceptionHandler`'dan **önce** kaydedilmişti; önce kaydedilen ara katman **dışta** kalır, istisnayı ilk gören **içtekidir** → hata sayfası çalışır, kayıt **sessizce hiç oluşmazdı**. (2) **Testin kendi seed'i tekilleştirmeye takıldı**: "eşit kayıt 0/1/2/3" mesajları sayılar maskelendiği için **aynı parmak izine** düştü, benzersiz indeks patladı — hata testteydi, normalize edici tam tasarlandığı gibi çalışıyordu. (3) **BOM bayt düzeyinde denetlenmeli** (`ReadAsStringAsync` onu ön ek sayıp yutuyor).
>
> 📌 **BULUNAN AMA DÜZELTİLMEYEN TUTARSIZLIK (12.1 kapsamı dışı):** `ARCHITECTURE.md` §3 yalnız-admin ekranların `Module`'ünün **null** olmasını şart koşuyor, ama **`StaffAdmin` hem `AdminOnlyControllers`'ta hem de `Module = "staff"` taşıyor**. `StaffAdminController.Modules` menüden türediği için "staff" izin matrisinde görünüyor → yönetici moderatöre "staff okuma" verebilir, rol kapısı yüzünden o yetki **asla çalışmaz**. 11.15b'nin kapattığı "karşılığı olmayan yetki" hatasının hâlâ duran örneği; düzeltmesi izin matrisini ve seed'lenmiş izinleri etkiler, ayrı ele alınmalı.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #31, #32, #33 EKLENDİ** (yazma isteği düşüremez · tekilleştirme zorunlu · kaynak sunucuda sabit + yol maskeli). Toplam **33**.
>
> **Doğrulama:** `dotnet test` **605/605** · `flutter analyze` **0** · `flutter test` **685/685**. **Kuralı bilerek boz:** normalize edici maskelemeyi bıraktı · maskeleyiciden `phone`/`token` çıkarıldı · menü satırına modül anahtarı verildi · görünüm `@Html.Raw`'a çevrildi → **10 test kırmızı**, geri alınınca yeşil. **Canlı (Chrome + curl):** 3 farklı mesaj → **tek satır adet 3** · `phone=+90…` → **`phone=***&page=2`** · `source` gönderilmeden kayıt **`mobile`** düştü · Türkçe rozetler · çözüldü işaretlendi → **aynı hata tekrar → kendiliğinden yeniden açıldı (3→4, çözüm izi temizlendi)** · dashboard rozeti · denetim izinde **"Hata Kayıtları / Hatayı çözdü"**.
>
> ⏭️ **SIRADAKİ: 12.2** — şüpheli giriş günlüğü + e-posta raporlama **+ `StaffAdmin` izin tutarsızlığı** (kullanıcı isteğiyle 12.2'ye alındı; yapılacaklar ve migration adımı planda yazılı). 🔴 `ForwardedHeaders` **ön koşul** (bugün yalnız yorum satırı; proxy arkasında `LoginAttempt.IpAddress` herkeste aynı olur → R2 herkeste yanar, R3 hiç yanmaz). `IEmailService` + `Email:Smtp` 9.2'den beri hazır bekliyor, tek eksik `SmtpEmailService`.
>
> ---
>
> Son güncelleme: 5 Ağustos 2026 — **FAZ 12 PLANLANDI (kod yazılmadı) + doküman temizliği.** Oturumda proje ayağa kaldırıldı (API `:5005` · panel `:5203` · Android emülatörü `emulator-5554`), `ARCHITECTURE.md` + `CODE_REVIEW_CHECKLIST.md` + Memory Bank okundu, kullanıcının beş talebi **kod okunarak** doğrulandı. Plan `Progress.md` → **Faz 12** başlığında, **9 alt-faza** bölündü.
>
> 🔁 **İKİNCİ GEÇİŞ (aynı oturum) — devralınan "açık maddeler" listesi denetlendi, İKİSİ BAYAT ÇIKTI.** 🔑 **Kalıcı ders: devralınan açık madde listeleri sessizce çürür** — madde kapanır, listeden düşmez, bir sonraki plan onu "hâlâ açık" diye kopyalar (ben de dün tam bunu yaptım). ✅ **10.14/(2) ZATEN YAPILMIŞ:** `HangfireDashboardAuthorizationFilter` yazılmış ve `Api/Program.cs`'te bağlı (rol kapısı → Basic auth, **sabit süreli** karşılaştırma → yapılandırma yoksa yalnız yerel istek) + `ProductionReadinessGuard` kimlik bilgisi boşsa uyarıyor. ⚠️ **10.14/(3) riski YANLIŞ yazılmış:** `docker-compose.yml`'de **API servisi hiç yok** (yalnız postgres·redis·seq; API `dotnet run` ile koşuyor) → `uploads/` konteyner katmanında değil, repo yanında düz klasör; `docker compose down` **ona dokunmuyor.** Madde API konteynerleştirildiği gün doğacak; **bugün bağlanacak servis olmadığı için yapılacak bir şey yok** → deploy fazına ait.
>
> ➕ **FAZ 12'YE İKİ EKLEME:** (1) 🔴 **`ForwardedHeaders` → 12.2, "iyi olur" değil ÖN KOŞUL.** Bugün `Api/Program.cs`'te yalnız **yorum satırı**. Proxy arkasında `RemoteIpAddress` her istekte proxy'nin IP'si olur → `LoginAttempt.IpAddress` herkeste aynı → **R2 (aynı IP'den çok hesap) herkeste yanar, R3 (hiç görülmemiş IP) hiç yanmaz** → alt-fazın ürettiği veri gürültüden ibaret kalır ve e-posta uyarısı yanlış alarm makinesine döner. Aynı sebeple 10.7 hız sınırı tek partition'a düşüyor ve Hangfire filtresinin "yerel istek" dalı çöküyor (filtrenin kendi belgesi söylüyor). ⚠️ `KnownProxies`/`KnownNetworks` **boş bırakılmaz** — istemci kendi `X-Forwarded-For`'unu uydurup güvenlik kaydını **zehirler**. (2) **Bağımsız push ekranı → yeni 12.2b** (11.18'den kalan son madde), **12.3'ten ÖNCE**: 12.3 bir modülün push'u ilk kez **otomatik** göndermeye başladığı yer; sonucu göremeden otomatik göndermeye başlamak bu fazın kapatmaya çalıştığı sessiz hasar sınıfının ta kendisi olurdu. 12.3'ün içine sıkıştırılmadı (o oturumda zaten migration + geri doldurma + duyuru üretimi + panel + mobil var).
>
> 🐛 **DEVRALINAN MADDENİN TARİFİ DE YANLIŞTI:** 11.16b "bağımsız push ekranı = şema değişikliği, FCM yanıtının saklanması" diyordu. **FCM yanıtı mesaj düzeyinde ZATEN saklanıyor** — `Notification.FcmSent`/`FcmSentAt`/`FcmError` var ve `SendPushNotificationsJob` `TokenInvalid` gelince `User.FcmToken`'ı temizliyor (10.11). Gerçek boşluk: **(a)** bildirimlerin panelde **hiçbir ekranı yok**, **(b)** ada hoc gönderimi **gruplayacak anahtar yok** (duyurular `RelatedId` ile gruplanıyor), **(c)** bildirim satırı üreten tek şey `AnnouncementNotificationGenerator` → yönetici tek seferlik push için **duyuru açmak zorunda**. Çözüm `PushCampaign` + `Notification.CampaignId` (additive). 🔴 **`FcmSent=true` TERMİNAL** (job belgesi: mesaj bazlı hatalar kalıcı sayılır) → panelde "yeniden gönder" **hiçbir şey yapmaz ve kimse hata almaz**; yeniden gönderim **yeni kampanya** açar. 🔴 Sayaçlar job tarafından **artımlı** yazılır (her açılışta 5.000 satır `GROUP BY` edilmez). 🔴 Hedefleme mantığı **kopyalanmaz** — duyuru ve manuel gönderim aynı servisten geçer, yoksa aynı mahalleye farklı kişi kümesi gider (#23 sınıfı).
>
> 🍎 **Zamanlama uyarısı:** "Sign in with Apple" yalnız paket değil, developer portalında yapılandırılmış **App ID capability**'si ister → **12.8 Apple aboneliğine sert bağımlı**. Abonelik haftalar alabildiği ve 12.8 sekiz oturum sonra olduğu için **başvuru şimdi yapılmalı.**
>
> 🔎 **DENETİM BULGULARI (hepsi kaynak kodda doğrulandı, varsayım değil):**
> 1. 🔴 **Kesinti mahallesi serbest metin** (`PowerOutage.Neighborhood string?`, FK yok) → mahalle bazlı bildirim **imkânsız**. Üstelik kesinti **hiçbir bildirim üretmiyor**: `CreatePowerOutageCommandHandler` yalnız satır ekliyor, `PowerOutage.AnnouncementId` alanı **var ama hiç doldurulmuyor**. 🔑 Kullanıcı doğru hatırlıyor — hedefleme altyapısı **tamamen hazır** (`Neighborhood` sözlüğü + `User.PrimaryNeighborhoodId` + `UserNeighborhood` + `Announcement.TargetType="neighborhood"` + `AnnouncementNotificationGenerator`), yalnız **kesintiler modülü bu altyapıya hiç bağlanmamış** (modül Faz 4-5'te doğdu, hedefleme 10.10'da yazıldı, geri dönülmedi).
> 2. 🔴 **Etkinlik konum modeli yarım ve yarısı ölü kod:** `Event.City` entity'de **var**, panel formunda **yok**, DTO'da **yok** → her kayıtta `null`. `Event.IsLocal` DTO'da var, panel set etmiyor (hepsi `false`), mobil `parse ediyor ama hiçbir widget kullanmıyor`. İl/ilçe alanı ve filtresi yok.
> 3. 🔴 **Ulaşımda üç eksik:** `IntercityRoute`'ta **araç tipi yok** (otobüs/minibüs ayrımı imkânsız), **kalkış noktası yok**, `IntercitySchedule`'da **sefer günü yok** → her sefer *her gün* varsayılıyor.
> 4. 🔴 **Panel ne yapıldığını gösteriyor, ne olduğunu göstermiyor:** `AuditLog` yalnız yöneticinin **başarılı yazma** eylemlerini tutuyor. Vatandaşın aldığı hata **veritabanında yok** (yalnız 5xx, yalnız Seq'e), mobil hata/çökme **hiç yok**, **başarısız giriş denemesi kayıtlı değil** (11.18 yalnız `FailedLoginAttempts` sayacı tutuyor — kim/nereden/ne zaman bilgisi yok). ✅ **`IEmailService` + `Email:Smtp` config 9.2'den beri hazır bekliyor** — tek eksik `SmtpEmailService` gerçeklemesi.
> 5. 🔴 **Sosyal giriş yok** ve tek gerçek mimari karar burada: `User.Phone` **required + unique** ve **42 dosyanın** kimlik çıpası (JWT claim'i, OTP, ban, hesap silme, ilan iletişimi).
>
> ⚙️ **KULLANICI KARARLARI (5 Ağustos):** (1) **Sosyal girişte telefon ZORUNLU kalır** — `user_identities` yeni tablosu eklenir, `User`'a **dokunulmaz** (%100 additive); sosyal buton var olan kullanıcı için tek dokunuş, yeni kullanıcı için **kayıt formunu ön dolduran kısayol** (telefon+OTP yine istenir). Gerekçe: telefonsuz hesap doğrulanmamış kullanıcıya ilan verme/taksi çağırma açardı. (2) **Kesinti bildirimi = otomatik duyuru** — `PowerOutage.AnnouncementId` doldurulur, var olan üreteç+job+deep-link **aynen** çalışır → **mobilde sıfır değişiklik**, mağazadaki eski sürümler de bildirimi alır. Ayrı `relatedType` seçilseydi görünmez sözleşme #18 gereği eski sürümler bildirime dokununca **sessizce hiçbir yere gitmezdi**. (3) **Sıra: gözlem → alan modeli → sosyal giriş** (12.3-12.8'de altı migration var; onları izleyecek aynayı önce kuruyoruz).
>
> 🔑 **PLANIN OMURGASI — hepsi ADDITIVE:** hiçbir alt-fazda DTO alanı silinmiyor/yeniden adlandırılmıyor (§5 hiç devreye girmiyor), hiçbir tablo düşürülmüyor (§6). Üç modülde de **yarım kalmış tasarım tamamlanıyor**, sıfırdan yapı kurulmuyor: `PowerOutage.AnnouncementId` · `Event.City`/`IsLocal` · `IEmailService` — üçü de kodda **boş çengel** olarak duruyor.
>
> ⚠️ **`ARCHITECTURE.md` ve `CODE_REVIEW_CHECKLIST.md` BİLEREK GÜNCELLENMEDİ:** ikisi de testle gerçeğe çivili (`ArchitectureDocTests`, `CodeReviewChecklistDocTests`); henüz var olmayan modülü tabloya / var olmayan test sınıfını checklist'e yazmak `dotnet test`'i **bugün** kırardı. Her alt-faz kendi satırını **kendi oturumunda** ekler.
>
> 🧹 **DOKÜMAN TEMİZLİĞİ (`Progress.md` −128 satır):** silinen/sıkıştırılan şey **talimat artıkları**, korunan şey **kural ve karar**. (a) "Oturum Ortam Notları (3 Tem)" **silindi** — port 5002, PID, araç sürümü; bugünkü gerçekle (`:5005`/`:5203`) çelişiyordu, aktif yanıltıcıydı. (b) Faz 6'nın 70 satırlık "kaldığın yerden devam et" A–K checklist'i **12 satıra** indi; korunanlar: `EF.Functions.ILike` katman kuralı · `DbSeeder`/`SlugHelper` ilişkisi · "eski process yeni kodu yansıtmaz" · "ölçülmeyen metrik gösterilmez". (c) Faz 7'nin özellik listesi **kararlara** indirgendi (vefat'ta cami/mahalle opsiyonel + **Yaş kaldırıldı (PII)** · duyuruda boş zaman = anında yayın · serbest metin saat → seçici). (d) 10.14/(1) tamamlanmış maddenin "Yapılacak" bloğu atıldı, **kalıcı kural** bırakıldı (bir kayıt aynı anda onaylı+reddedilmiş olamaz).
>
> ⏭️ **SIRADAKİ: 12.1 — Hata günlüğü modülü.** Kritik tasarım noktaları planda yazılı: **`Fingerprint` tekilleştirmesi zorunlu** (tek 500 döngüsü tabloyu dakikada on binlerce satırla doldurur) · **yazma `Channel` + `BackgroundService` üzerinden** (`catch` içinde senkron DB yazmak, DB çökünce istemciye **zarfsız** ham 500 verdirir — #10 kırılır) · **kendi kendini besleyen döngü yasağı** · **PII maskeleme** · `POST /v1/client-errors` anonim + `public-write` limit + `Source` **sunucuda sabitlenir** · panel ekranı **yalnız-admin deseni** (`[PanelPermission]` YOK, menü `Module=null`, `AdminOnlyControllers`).
>
> ---
>
> Son güncelleme: 4 Ağustos 2026 (3. oturum, 2. bölüm) — **Faz 11.16b: CSV dışa aktarma + global arama (11.18'den kalanlar).** Kod `KadirliApp.Web/Common/PanelCsv.cs` + `Views/Shared/_ExportCsvButton.cshtml` + 5 controller'a `ExportCsv` + `KadirliApp.Application/Features/Search/` + `Web/Controllers/GlobalSearchController.cs` + `Views/GlobalSearch/Index.cshtml` + `_Layout` arama kutusu + 2 yeni test sınıfı. **Backend 545 → 567 (+22).**
>
> 🔑 **CSV — dört ayrıntının hepsi "sessiz hasar" sınıfı** (dosya indirilir, açılır ve *yanlış* görünür): **UTF-8 BOM** (yoksa Excel Türkçe Windows'ta "İstanbul" → "Ä°stanbul") · **noktalı virgül ayraç** (Türkçe yerelde Excel `;` bekler; virgülle yazılan dosya **tek sütuna** düşer) · **formül enjeksiyonu** (`=`/`+`/`-`/`@` ile başlayan hücreyi Excel **çalıştırır**; ilan başlıklarını *vatandaş* yazdığı için gerçek saldırı yüzeyi) · **tavan aşımında ret** (kırpma değil). 🐛 **Yazarken düşülen tuzak:** ilk hâli tek istekle `Limit = 5000` gönderiyordu, ama `Pagination.Clamp` (10.7 DoS koruması) panel sorgularını **`AdminMaxLimit = 200`'e sessizce kırpıyor** → 200 satırlık dosya "tüm liste" sanılırdı. Çözüm clamp'i gevşetmek DEĞİL; `PanelCsv.CollectAsync` sayfaları dolaşıyor. 🔑 Buton controller adını **model olarak almıyor**, `RouteData`'dan okuyor (kopyala-yapıştırla yanlış modülün listesi indirilirdi) ve mevcut sorgu dizesini aynen taşıyor → dosya **ekrandaki filtrenin** aynısı.
>
> 🔑 **YENİ KALICI DESEN — "sonucu süzen" panel controller'ı.** Global arama tek modüle ait olmadığı için `[PanelPermission]` **takamaz**. Yapısal testi gevşetmek yerine üçüncü desen tanımlandı: izin **ekranın kapısında değil sorgunun içinde** uygulanır (aranacak modüller `IPanelMenuProvider`'dan — menüyü çizen sağlayıcının aynısı, ikinci izin mantığı yok) ve controller adı `PanelMenu.PermissionFilteredControllers`'a **bildirilir**. ⚠️ **Listeye ad yazmak testi susturmuyor:** `GlobalSearchTests` süzmeyi kanıtlıyor (aynı terim hem duyuruda hem ilanda; moderatöre yalnız duyuru izni → ilan sonucu görünmemeli) + ikinci yapısal test listenin "muafiyet çöplüğü"ne dönmesini engelliyor.
>
> **KARARLAR:** arama menüye satır olarak konmadı (giriş noktası üst çubuktaki kutu, dar ekranda da görünür) · **silinen kayıt aramada görünmez** (`IgnoreQueryFilters` yok — yeri Çöp Kutusu; görünseydi düzenleme bağlantısı boş sayfaya götürürdü, boş sonuç ekranı bunu hatırlatıyor) · ⚠️ **`EF.Functions.ILike` KULLANILAMADI** (Npgsql'e özel, `Application` sağlayıcıyı tanımaz) → projenin her yerindeki `ToLower().Contains()` deseni; tek yerde farklı semantik, modül listesiyle global aramanın aynı terimde farklı sonuç vermesi olurdu · `ExportCsv` adı GET olarak **`read`** iznine düşer (#19) — dışa aktarma toplu okumadır.
>
> **Doğrulama:** `dotnet test` **567/567**. **Kuralı bilerek boz:** sayfa dolaşımı tek sayfaya indi · BOM kaldırıldı · arama izin süzgeci atlandı → **4 test kırmızı**, geri alınınca yeşil. `ARCHITECTURE.md` modül tablosuna `Search/` satırı **ArchitectureDocTests kırmızıya dönerek** hatırlattı.
>
> ⚠️ **Canlı panel denetimi YAPILAMADI:** panel admin parolası 11.18'de değiştirilmişti ve hiçbir dosyada yazılı değil (bilinçli) — tarayıcının kayıtlı `Admin123!`'ü reddedildi, parola girmek asistanın yapabileceği bir şey değil. Ekranlar yine de **gerçek panel + gerçek Postgres üzerinden** HTTP ile test ediliyor (`[Collection("panel")]`); eksik olan yalnız gözle bakış.
>
> ⏭️ **11.18'den kalan tek madde: bağımsız push ekranı** (şema değişikliği — "kaç cihaza gitti" için FCM yanıtının saklanması).
>
> ---
>
> Son güncelleme: 4 Ağustos 2026 (3. oturum) — **Faz 11.16'nın Apple GEREKTİRMEYEN kısmı TAMAMLANDI: yayına hazırlık.** Kod `mobile/tool/generate_branding.py` + `mobile/assets/branding/` + `mobile/android/app/{build.gradle.kts,proguard-rules.pro}` + `android/key.properties.example` + `Info.plist` izin açıklamaları + `AndroidManifest.xml` + `lib/core/config/env.dart` (`privacyPolicyUrl`) + `lib/core/router/app_router.dart` + `KadirliApp.Api/Services/ProductionReadinessGuard.cs` + 2 yeni test dosyası. **Backend 534 → 545 (+11), mobil 669 → 678 (+9).**
>
> 🔑 **KAPSAM:** Apple Developer aboneliği **henüz alınmadı** → iOS imzalama/TestFlight/App Store kaydı **yapılamadı** (kullanıcı bunu baştan söyledi). Apple gerektirmeyen her madde bitti; iOS'un *koda dokunan* kısmı da şimdiden kapatıldı çünkü abonelikle ilgisi yok ve bir **çökme** sebebiydi.
>
> 🔑 **İKİ GERÇEK YAYIN HATASI BULUNDU VE KAPATILDI:** (1) 🔴 **iOS'ta kamera çökmesi** — `image_picker` iki yerde `ImageSource.camera` kullanıyor (profil fotoğrafı 11.5, vefat bildirimi 11.11) ama `Info.plist`'te **`NSCameraUsageDescription` yoktu**; iOS'ta bu anahtar eksikse izin diyaloğu bile görünmeden uygulama **anında çöker** ve App Store da reddeder. (2) 🔴 **Dev tanılama ekranları yayına sızıyordu** — `/gelistirici/tasarim` ve `/gelistirici/ag` rotaları **koşulsuz** kayıtlıydı; menü girişleri `Env.showDevTools` ile gizlendiği için "yalnız debug" sanılıyordu, oysa rota tablosunda durdukları sürece yayın yapısında da açılabiliyorlardı (`/gelistirici/ag` yedi gerçek uca istek atıp `traceId` basıyor). Kayıt artık koşullu.
>
> 🔑 **KONTROL LİSTESİ → AÇILIŞ KAPISI:** `ProductionReadinessGuard` (Faz 11.16) Production'da güvensiz ayar bulursa uygulamayı **açmıyor**, hepsini tek seferde yazıyor. Bu ayarların ortak özelliği **sessiz** olmaları: uygulama açılır, log temiz, uçlar 200 döner. 🔴 En tehlikelisi **`Otp:DevMode`** — açık kalırsa `POST /v1/auth/login` OTP'yi **yanıtın içinde** döndürür, herkes istediği numarayla girer. Diğerleri: `Sms:Provider=Dev` (uç "OTP gönderildi" der, kimse kod almaz) · **commit edilmiş JWT sırları** (depo herkese açık → üçüncü kişi geçerli jeton üretir) · Hangfire panosu kimliksiz. ⚠️ `Fcm:Provider=None` **engelleyici değil** (push'suz yayın meşru), yalnız uyarı.
>
> 🐛 **KONTROL LİSTESİNİN KENDİSİNDE HATA:** madde "`FileStorage:BaseUrl` prod domain" diyordu — **yanlış.** Görünmez sözleşme #9 görsel URL'lerinin **göreli** dönmesini şart koşuyor (origin'i istemci ekler); doldurulursa mobil `http://…http://…` üretir ve **hiçbir görsel açılmaz.** Kapı artık BaseUrl *dolu* ise engelliyor, Progress maddesi düzeltildi.
>
> 🔑 **İMZALAMA — kapı nereye konuldu, neden:** `key.properties` tabanlı `signingConfig` + R8 küçültme. İlk denemede anahtar yoksa yalnız `logger.warn` yazılmıştı; **`flutter build` Gradle uyarılarını yutuyor ve uyarı hiç görünmedi** → "sessizce debug anahtarıyla imzalanmış yayın yapısı" riski duruyordu. Artık **`bundleRelease`** (mağazaya yüklenen tek artefakt) anahtarsız **derlenmiyor**; `assembleRelease` (APK) çalışmaya devam ediyor — yerel yayın denemesi ve CI'ın `--debug` derlemesi kırılmasın diye. Yüklenemeyecek bir APK zarar veremez.
>
> 🔑 **MARKA GÖRSELLERİ TÜRETİLİYOR** (`tool/generate_branding.py`): renkler `MOBILE_UX_PLAN` token'larından, harf uygulamanın kendi yazı tipinden (Nunito). 🐛 İki canlı hata: (1) açılış logosu ikonla **aynı beyaz mark**tı, açılış zemini ise açık tema rengi → **logo neredeyse görünmüyordu** (tema başına ayrı renk üretildi); (2) **Android 12+ splash logoyu dairesel maskeye oturtuyor** (1152 px tuvalde güvenli alan ortadaki 768 px çaplı daire) → filiz kesilip "K + havada duran turuncu sap" kalıyordu (daireye sığan ayrı görsel). ⚠️ Tasarım üç turda oturdu; kural: **yaprak açıkça ikincil** olmalı, 48 px'te kaybolması normal, silueti bozması değil.
>
> 📌 **INTERNET izni — düzeltme:** ana manifestte yoktu ama release'e `firebase_messaging`in manifestinden **birleşerek giriyor** (release APK'sı dökülerek doğrulandı) → bugün bir engel *değildi*. Yine de can damarı bir eklentinin iç detayına bağlı kalmasın diye açıkça bildirildi.
>
> **Doğrulama:** `dotnet test` **545/545** · `flutter analyze` **0** · `flutter test` **678/678**. **Kuralı bilerek boz:** `INTERNET` silindi · `NSCameraUsageDescription` silindi · `appsettings.json`'daki JWT sırrı değiştirildi → **3 test kırmızı**, geri alınınca yeşil. **Canlı:** ikon Android çekmecesinde **yeşil K** · açılış ekranı açık+koyu **ayrı ayrı** doğrulandı · release APK dökülüp `INTERNET` + **debug imzası** teyit edildi · anahtarsız `bundleRelease` **durdu** · Ayarlar'da **"Gizlilik Politikası"** göründü · uygulama açıldı, oturum korundu, gerçek duyuru API'den geldi.
>
> ⏭️ **SIRADAKİ — Apple bekleyenler:** iOS imzalama sertifikaları · TestFlight · App Store Connect kaydı · **APNs `.p8`** · mağaza görselleri/açıklama. **Play tarafında bekleyen:** anahtar üretimi (`keytool`) + Play Console hesabı → internal test yüklemesi. **11.18'den hâlâ kalan:** CSV dışa aktarma · global arama · bağımsız push ekranı (şema değişikliği). Devralınanlar: **yeni platform izni = iki dosya** (manifest + plist, iOS'ta eksikse çökme) · **yeni dev ekranı = rotası da koşullu olmalı** · **yeni production ayarı `ProductionReadinessGuard`'a yazılmalı** · **marka görseli elle düzenlenmez**, betik yeniden koşar · ⚠️ `mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de hâlâ bozuk.
>
> ---
>
> Son güncelleme: 4 Ağustos 2026 (2. oturum) — **Faz 11.18 (4 madde) TAMAMLANDI: panelin güvenlik kapanışı + toplu işlem + sütun sıralaması.** Kod `Application/Common/{Security,Sorting}/` + `Web/Common/{PanelPrincipalValidator,RequirePasswordChangeFilter,PanelBulk}` + `Web/Models/{BulkToolbarViewModel,SortableHeaderViewModel}` + `Views/Shared/{_BulkToolbar,_BulkSelectAll,_BulkRowCheckbox,_SortableHeader}` + migration `PanelPasswordSecurity` + 3 yeni test sınıfı. **Backend testleri 464 → 534 (+70).**
>
> 🔑 **TESLİM EDİLENLER:** (1) 🔴 **Oturum iptali** — çerez 8 saatlikti, `OnValidatePrincipal` yoktu: silinen/banlanan/pasife alınan/rolü düşürülen personelin oturumu **8 saat yaşamaya devam ediyordu** ("yetkiyi geri aldım" diyen yönetici aslında hiçbir şey geri almıyordu). Artık her istekte DB'den tazeleniyor. 🔑 **Rol değişimi oturumu düşürmez, TAZELER** (`ReplacePrincipal`) — atsaydık rol *yükseltmesi* de kullanıcıyı sebepsizce atardı. ⚠️ `IgnoreQueryFilters()` bilerek **YOK**: silinmiş kullanıcı bulunamayınca oturum düşer, eklenseydi tam tersi olurdu. 🐛 **Testin yakaladığı gerçek hata:** parola damgası ile çerezin `IssuedUtc`'si ham karşılaştırılınca **parolasını değiştiren kişi kendi oturumundan atılıyordu** — `IssuedUtc` bilete RFC1123 ile yazılıyor ve **saniye altını taşımıyor**; iki taraf da saniyeye yuvarlandı. (2) 🔴 **İlk girişte parola değişimi + politika + hesap kilidi** — `User.MustChangePassword`: parolayı **sahibi değil başkası** belirlediyse (seed/create/reset) panelin hiçbir sayfası açılmaz. 🔑 Seed'de ölçüt "super_admin" değil **"hâlâ varsayılan parolayı kullanıyor"** (zaten kurulmuş sistemler geriye dönük işaretlenir, parolasını değiştirmiş yönetici rahatsız edilmez). 🔑 Politikanın **tek sahibi** `PanelPasswordPolicy` (kural üç handler'da kopyalanmıştı; **10 karakter + harf + rakam**). 🔑 `PanelLockoutPolicy` (5 deneme → 15 dk) — 9.2'nin hız sınırı **IP**'yi kısıtlıyordu, hesabı değil; ⚠️ kilitliyken **doğru parola da reddedilir**. ⚠️ Kapı **yetkilendirme filtresi** olmalı (`Order = int.MinValue`): aksiyon filtresi olarak yazıldığında izin filtresinden sonra koşuyor ve izinsiz moderatör parola ekranı yerine "yetkiniz yok"a düşüyordu. (3) 🟡 **Toplu işlem** (5 liste) — 🔴 aksiyon adı `ApproveSelected`, **`BulkApprove` DEĞİL**: izin eylemi aksiyon adının **önekinden** türetilir, `BulkApprove` sessizce `update`'e düşer ve **yalnız düzenleme yetkisi olan moderatör toplu onay yapabilir hâle gelirdi**. 🔑 Toplu işlem **yeni iş mantığı yazmaz**, her kayıt için tek-kayıt komutunu çağırır (toplu SQL yazılsaydı denetim izi + önbellek + görünmez sözleşme #25'in onay penceresi hiç çalışmazdı). ⚠️ **İç içe form tuzağı**: satırlarda zaten form var → kutular HTML5 `form="…"` ile dışarıdaki boş hedef forma bağlandı. (4) 🟡 **Sütun sıralaması** (5 liste) — `SortMap<T>` + `PanelSorts`. 🐛 **Testin yakaladığı gerçek hata:** `title_asc`'in ikincili `CreatedAt`'ti ve başlığı+tarihi aynı iki kayıtta **o da eşitti** → kararsız sıra → sayfalı listede aynı kayıt iki sayfada, başkası hiç görünmez. Her anahtar artık `ThenBy(Id)` ile biter.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #29 ve #30 EKLENDİ:** (29) Toplu aksiyonlar **`…Selected` ile biter** ve **tek-kayıt komutunu çağırır**. (30) Her sıralama anahtarı **benzersiz bir ayraçla** biter ve **varsayılan sıra değişmez**.
>
> **KARARLAR:** varsayılan sıra hiçbir modülde değiştirilmedi (değişseydi mobil liste sessizce ters dönerdi) · bilinmeyen sıralama anahtarında davranış **modülün mevcut sözleşmesi** olarak korundu (İlanlar 400 verir, Etkinlikler varsayılana düşer — tekleştirmek birinin yayındaki istemcilerini kırardı) · toplu silmenin onayı kaydın adını değil **sayısını** yazar (asıl risk "yanlış satır" değil, kaç satır olduğunu fark etmemek) · 2FA **bilinçli olarak kapsam dışı** (TOTP altyapısı gerektiriyor).
>
> **Doğrulama:** `dotnet test` **534/534** · `flutter analyze` **0** · `flutter test` **669/669**. **Kuralı bilerek boz ölçütü:** 5 bozma → **15 test kırmızı (3 sınıfın hepsinde)**. **Canlı:** `admin/Admin123!` → **302 `/Account/ChangePassword`** (Dashboard ve İlanlar da), parola ekranı 200 (döngü yok) · zayıf parola reddedildi, güçlü parola sonrası **kendi oturumu düşmedi** · İlanlar'da 2 satır seçildi → "2 kayıt seçildi" → **"2 ilan onaylandı."** → `expires_at` 2026-08-02 → **2026-09-03** (taze pencere) → `GET /v1/ads` 0→2 → **Android emülatöründe "Toplam 2 ilan"** · denetim izinde **komut başına ayrı satır**. Geçici veri temizlendi.
>
> ⚠️ **Yerel not:** canlı doğrulamada panel admin parolası varsayılandan **değiştirildi** (özelliğin kendisi zorunlu kıldı). 🔑 **Yeni parola bu depoya YAZILMAZ** — repo herkese açık; parolalar Progress/Active_Context'e de girmez. Varsayılana dönülürse `DbSeeder` bayrağı tekrar atar ve ilk girişte yine değişim ister; bu tasarımın kendisi.
>
> ⏭️ **SIRADAKİ: 11.16 yayına hazırlık.** 11.18'in kalan üç maddesi: CSV dışa aktarma · global arama · bağımsız push ekranı (şema değişikliği gerektiriyor). Devralınanlar: **yeni toplu aksiyon `…Selected` ile bitmeli** · **yeni sıralama anahtarı `ThenBy(Id)` ile bitmeli** · **yeni parola kapısı `PanelPasswordPolicy`'den geçmeli** · **yetki-hassas yeni alan `PanelPrincipalValidator`'a yansımalı** · ⚠️ `AppDbContext.SaveChanges` `CreatedAt`'i ekleme sırasında **ezer** (test fixture'ında tarih ikinci geçişte yazılmalı) · ⚠️ `mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de hâlâ bozuk · ⚠️ iOS push APNs `.p8` bekliyor.
>
> ---
>
> Son güncelleme: 4 Ağustos 2026 — **Faz 11.17 (6 maddenin 4'ü) TAMAMLANDI: panel artık gerçek bir yönetim paneli.** Kod `KadirliApp.Application/Features/{Audit,Trash}/` + `Features/Transport/` (2 komut, 2 sorgu) + `KadirliApp.Web/Controllers/{TransportAdmin,AuditLogsAdmin,TrashAdmin,PowerOutagesAdmin}` + `Views/{TransportAdmin,AuditLogsAdmin,TrashAdmin,PowerOutagesAdmin}` + `Web/Common/{PanelDisplay,PanelMenu,PowerOutagePhase}` + 4 yeni test sınıfı. **Backend testleri 382 → 464 (+82).** 11.16 (yayın) kullanıcı isteğiyle 11.17'den SONRAYA alındı.
>
> 🔑 **TESLİM EDİLENLER:** (1) 🔴 **Şehirlerarası ulaşım paneli** — 11.15c'nin bulduğu **tek gerçek işlevsel boşluk** kapandı. Ulaşım ekranı iki sekmeli (`_TransportTabs`; menüde ikinci satır AÇILMADI — mobildeki iki sekmeli ulaşım ekranının aynısı): şehir içi hatlar + **duraklar**, şehirlerarası hatlar + **kalkış saatleri**. 10.8'de yazılıp hiç çağrılmamış dört komut ilk kez istemci buldu; eksik ikisi (`UpdateIntercityRouteCommand`, `DeleteIntercityRouteCommand`) yazıldı. ⭐ **Saatsiz/duraksız hat listede sarı uyarıyla işaretleniyor** — "panel kaydettim diyor, mobilde sefer yok" tam olarak bu fazın kapattığı sessiz hata. ⚠️ `ScheduleDto`'ya **additive `IsActive`**: liste sorgusu (mobil) yalnız aktifleri döndürür, panelin tek-kayıt sorgusu pasifleri de döndürüp işaretler. (2) 🔴 **Denetim izi ekranı** (`AuditLogsAdmin`) — `AuditBehavior` 10.9(i)'den beri yazıyordu, okuyan yoktu. Süzgeç: modül/işlem/personel/tarih/**etkilenen kayıt kimliği**. ⚠️ `details` üzerinde serbest metin araması **bilinçli olarak yok** (jsonb → `like_escape` hatası; belleğe alıp süzmek en hızlı büyüyen tabloyu belleğe çekerdi). ⚠️ Silinen personelin izi isimsizleşmesin diye kullanıcı sorgusunda `IgnoreQueryFilters()`. 🔑 **35 denetim eylemi Türkçeleştirildi ve sözlük KAYNAK TARANARAK kilitlendi** (`AuditAction => "…"` literal'leri) — `restore` eklenince test gerçekten kırmızı oldu. (3) 🔴 **Çöp kutusu** (`TrashAdmin`) — kapsam `TrashModules.Supported`'da **tek liste** (sorgu+komut ondan türüyor). 🔑 **Geri getirme yayına alma DEĞİL:** yalnız `deleted_at` temizlenir, `status`'e dokunulmaz — dokunsaydı sil+geri getir ikilisi moderasyonun **arka kapısı** olurdu. ⚠️ Bilinçli kapsam dışı: `GuideItem` (soft-delete tutmuyor, geri alma *mümkün değil*), `User` (hesap silme talebi yönetici tarafından geri alınmaz), `File`. (4) 🟡 **Kesinti arama/filtre** — mahalle/durum/tarih aralığı + Türkçe rozet + filtrelenmiş/toplam sayacı.
>
> 🔑 **YENİ KALICI DESEN — yalnız admin'e açık panel ekranı:** `[Authorize(Roles="admin,super_admin")]` + **`[PanelPermission]` YOK** + `PanelMenu.Items` satırının `Module`'ü **`null`** + `AdminOnlyControllers`'a controller adı. Modül anahtarı verilseydi izin matrisinde moderatöre dağıtılabilen ama rol kapısı yüzünden asla çalışmayacak bir yetki belirirdi — **11.15b'nin en büyük bulgusunun ("karşılığı olmayan yetki") tekrarı.** `ARCHITECTURE.md` §3'e ve checklist §4'e yazıldı, iki testle kilitli.
>
> 🔴 **GÖRÜNMEZ SÖZLEŞMELERE #27 ve #28 EKLENDİ:** (27) Panelin kesinti **süren/planlı/bitti** tanımı (`PowerOutagePhaseRules`) mobildeki `PowerOutage.isActive/isUpcoming/isPast` ile **birebir** olmak zorunda — başlangıç anı **dâhil**, bitiş anı **hariç**. Uç sayfalamıyor ve tarih süzmüyor (madde 1), ayrım tümüyle istemcide; tanımlar ayrışırsa panel "sürüyor" derken vatandaş "planlı" görür ve **kimse hata almaz**. (28) **Geri getirme yayına alma değildir** (yukarıda). ⚠️ Ayrıca kesinti tarih aralığı **kesişim** üzerinden: yalnız `StartTime`'a bakan süzgeç **uzun** kesintileri sessizce elerdi — ve tam da onlar en önemlileridir.
>
> **KARARLAR:** şehirlerarası menüye ayrı satır olarak konmadı (sekme; mobil paralelliği + menü şişmesin) · denetim izi ve çöp kutusu moderatöre **kapalı** (denetlenen kişi denetim ekranını yönetmemeli; geri getirme, silme kararını tersine çevirmektir — silme yetkisiyle aynı güven değil) · `details` araması yerine **yapılandırılmış süzgeçler** (aynı soruları cevaplıyor, bellek riski yok) · **kalan iki 🟡 madde 11.18'e alındı**: toplu işlem/CSV/global arama/sütun sıralaması (dördü de ayrı ürün kararı, hiçbiri hata kapatmıyor) ve bağımsız push ekranı ("kaç cihaza gitti" FCM yanıtının saklanmasını gerektiriyor → şema değişikliği, tek ekranlık iş değil).
>
> **Doğrulama:** `dotnet test` **464/464** (382 → +82) · `flutter analyze` **0** · `flutter test` **669/669**. **Kuralı bilerek boz ölçütü uygulandı:** geri getirme `status`'ü `approved` yapsın · kesinti bitiş anı dâhil olsun · `IgnoreQueryFilters()` kalksın · `restore` etiketi silinsin · `AddSchedule` komutu göndermesin → **12 test kırmızı (4 sınıfın hepsinde)**, geri alınınca 464/464 yeşil. **Canlı (Chrome + panel + API + Android emülatörü + iOS simülatörü):** panelden Adana hattına **21:15 kalkışı eklendi** → `GET /v1/transport/intercity-routes` onu döndürdü → **Android emülatöründe Ulaşım → Şehirlerarası → Adana kartında 21:15 göründü** (panel → API → telefon halkası kapandı) · denetim izi 11.15c oturumunun **gerçek** silme/onay kayıtlarını Türkçe rozetlerle listeledi · çöp kutusu iki silinmiş kaydı (bir etkinlik, bir ilan) buldu · kesinti filtresi "Toplam 2 kaydın 1 tanesi" dedi. Geçici veri (21:15) temizlendi.
>
> ⏭️ **SIRADAKİ: Faz 11.16 — Yayına hazırlık.** Devralınanlar 11.15c'ninkilere ek olarak: **yalnız-admin ekran deseni** (yukarıda) · **panelde bir zaman/durum ayrımı istemcide de yapılıyorsa iki tanım testle eşitlenmeli** · **`IgnoreQueryFilters()` gerektiren yeni sorguda "önce boş görünür" tuzağı** · **yeni `IAuditableCommand` → `PanelDisplay.AuditAction` sözlüğüne satır** (kaynak taraması kırar) · ⚠️ çöp kutusu boşken sayfada hiç form (dolayısıyla hiç antiforgery token) olmaz — panel testinde token'ı önceden al · C grubunun kalanı: ilk girişte parola değişimi + `OnValidatePrincipal` + parola politikası · ⚠️ `mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de hâlâ bozuk · ⚠️ iOS push APNs `.p8` bekliyor.
>
> ---
>
> Son güncelleme: 3 Ağustos 2026 (4. oturum) — **Faz 11.15c A GRUBU TAMAMLANDI: panel canlı denetiminin bulduğu 9 hatanın tamamı düzeltildi.** Kod `KadirliApp.Web/Common/PanelDisplay.cs` + `Views/Shared/{_StatusBadge,_MenuLinks,_AccountLinks}.cshtml` + `Views/Home/StatusCode.cshtml` + 4 Application handler'ı + `KadirliApp.Tests/Integration/Panel/{PanelDisplay,PanelUsability,PanelBusinessRule}Tests.cs`. **Backend testleri 327 → 368 (+41).**
>
> 🔑 **KÖK SEBEP TEK CÜMLEYLE:** dokuz maddenin **altısı** ortak bir yardımcının olmamasından doğuyordu (durum etiketi, para biçimi, modül adı, silme onayı, dar ekran menüsü, 404 gövdesi). 11.15c'nin teşhisi ("panel modül modül iyi, zayıf olan **ekranların arası**") birebir doğrulandı. Bu yüzden düzeltmeler **çağrı yerinde değil ortak bileşende** yapıldı — 11.15'in "yeni ekran unutamaz" ölçütü.
>
> **TESLİM EDİLENLER:** (1) 🔑 **`PanelDisplay`** — panelin ortak görsel dili: `Status()`/`Role()` (Türkçe etiket + renk + ikon) + `TL()` (₺750.000,00). `_StatusBadge` partial'ı **7 görünümdeki if/else zincirini** birden kaldırdı; her zincirin **son `else` dalı** ham İngilizce (`expired`, `archived`, `SuperAdmin`) basıyordu. ⚠️ Bilinmeyen durum artık ham geçmez, **kırmızı "Bilinmeyen durum (x)"** olur — sorun gizlenmez ama kullanıcıya İngilizce de sızmaz. (2) 🔑 **Dar ekran menüsü JS'siz `<details>` ile**; bağlantılar `_MenuLinks`/`_AccountLinks` partial'larından, kenar çubuğuyla **aynı listeden** geliyor (11.15b'nin 17-kopya düzeltmesini geri getirmemek için). JS olmadığı için "menü açılıyor mu" **sunucu render testiyle** denetlenebiliyor. Dar ekranda **çıkış yapmanın** da yolu yoktu. (3) 🔑 **`StaffAdminController.Modules` artık `PanelMenu.Items`'tan türüyor** (elle yazılmış ikinci anahtar+etiket kopyasıydı — görünmez sözleşme #20'nin uyardığı ayrışma). (4) **21 inline `confirm()` → tek `data-confirm` dinleyicisi**; 10 silme onayı kaydın **adını** yazıyor. 🔑 Yan fayda: kayıt adını inline JS dizesine gömmek kırılgandı (Razor öznitelikleri HTML-encode ettiği için `Ali'nin arabası` JS dizesini bozardı); öznitelikte taşınıp `getAttribute` ile okunuyor. (5) **Dashboard onay kuyruğu** (plandışı, B grubundan öne alındı): `PendingBreakdown` 10.10'dan beri hesaplanıp hiç okunmuyordu; artık kırılım çiziliyor, her satır `?status=pending`'e gidiyor, **sıfır satır çizilmiyor** ve satırlar **menüyle aynı izin süzgecinden** geçiyor (moderatöre "Yetkiniz yok"a götürecek bağlantı çizilmez). Bunun için `QueryAdDto`'ya **additive `Status`** eklendi.
>
> 🔴 **ÜÇ SESSİZ İŞ KURALI HATASI (hiçbiri hata vermiyordu — panel "başarılı" diyor, log temiz):** (1) **`ApproveAdCommandHandler` süresi geçmiş ilana taze 30 günlük pencere verir.** Önce: `expired` ilan onaylanınca panel "İlan başarıyla onaylandı." diyor ama `GET /v1/ads` onu hiç döndürmüyor ve `ExpireAdsJob` bir saat içinde durumu geri alıyordu. ⚠️ Koşul **duruma değil TARİHE** bakıyor — onay kuyruğunda 30 günden fazla bekleyen `pending` ilan da aynı tuzağa düşüyordu. Süresi devam eden ilanın süresi uzatılmaz (onay bir uzatma aracı değil; bu iddia olmasaydı "her onayda +30 gün" gibi bir düzeltme de testi geçerdi). (2) **Dashboard sayaçları public sorguların görünürlük tanımıyla hizalandı** (`ExpiresAt > now` / `Status=="active" && VisibleUntil`); etiketler "Aktif İlanlar" → **"Yayındaki İlanlar"**, "Toplam Duyuru" → **"Yayındaki Duyurular"**. (3) **Ölü bildirim iki katmanda** kapatıldı: `DeleteAnnouncementCommand` bildirimleri **fiziksel** siler (türetilmiş veri, kaynağı yoksa anlamı yok) **ve** `GetMyNotificationsQuery` "hedefi yaşayan" süzgeci uygular — ikincisi silme DIŞINDAKİ görünmezleşme yollarını (draft'a çekme, `VisibleUntil`) kapatır. ⚠️ `unreadCount` **aynı `baseQuery`'den** türüyor; ayrılsaydı rozet "3" derken liste 1 satır gösterirdi.
>
> ⚠️ **GÜVENLİK — `QueryAdDto.Status` handler'da bilinçli `else if`:** public yol (`OnlyPublished=true`) bu alanı **hiç okumaz**. `if` yapılsaydı `GET /v1/ads?status=pending` onaylanmamış ilanları **iletişim telefonlarıyla** herkese açardı (10.5'te bir kez yaşanmış hata).
>
> 🐛 **MOBİLDE ZAMANA BAĞLI GOLDEN'IN DÖRDÜNCÜ TEKRARI (bu oturumda kendiliğinden kırmızıydı):** `NotificationTile` göreli tarihi **gerçek saatten** hesaplıyordu; 11.15b'de `AnnouncementTile` ve `ComplaintCard` düzeltilmiş, **bu kart atlanmıştı**. 🔑 Teşhisi referans PNG'nin **ne kodladığı** doğruladı: golden üretildiği an fixture tarihi **gelecekteydi**, bu yüzden referans "3 Ağustos 2026, 14:40" (tam tarih fallback'i) gösteriyordu — yani referans **hatalı davranışın çıktısıydı**. `now` enjekte edildi, referanslar yenilendi, PNG farkı gözle incelendi (yalnız tarih metni değişti → "20 dakika önce"; düzen aynı).
>
> **KARARLAR:** panel görsel dili `KadirliApp.Web` içinde durur, `Application`'a taşınmaz (renk/ikon bir **sunum** kararı) · dar ekran menüsü **JS'siz** (`<details>`) seçildi ki sunucu render testiyle denetlenebilsin · silme onayında **modal'a geçilmedi**, tarayıcı `confirm()`'i korundu — asıl eksik "neyin silindiği"ydi · **B grubu 11.17'ye alındı** (hepsi *eksik*, *hata* değil; vatandaşın gördüğü uygulamayı etkilemiyorlar), yalnız onay kuyruğu ucuz+etkili olduğu için öne çekildi.
>
> **Doğrulama:** `dotnet test` **382/382** (327 → **+55**; 41'i 11.15c düzeltmeleri, 14'ü doküman tutarlılığı) · `flutter analyze` **0** · `flutter test` **669/669**. **Kuralı bilerek boz ölçütü uygulandı:** Dashboard süzgeci + onay penceresi + `TL()` + `expired` etiketi geri alınınca **7 test kırmızı** (5 farklı sınıftan). **Canlı (Chrome + panel + API + Postgres):** 600 px'de hamburger **açıldı** ve modüle gidildi (önce hiçbir şey olmuyordu) · fiyat **₺750.000,00** · rozet **"Süresi Doldu"** · `AdsAdmin` tablo taşması **335 px → 0** · `/BuBirSayfaDegil` **404 + 6360 bayt** (önce 0) · **süresi dolmuş ilan onaylandı → `GET /v1/ads` 0→1** ve Dashboard da "Yayındaki İlanlar 1" dedi · **push'lu duyuru → 9 bildirim → duyuru silindi → 0 bildirim** (geçen oturumda 9'u ayakta kalmıştı). Geçici veri temizlendi.
>
> ⏭️ **SIRADAKİ: Faz 11.16 — Yayına hazırlık.** Devralınanlar: **yeni panel görünümünde durum/rol ham basılmaz** (`PanelDisplay` + `_StatusBadge`) · **para `PanelDisplay.TL()`'den geçer** · **silme onayı `data-confirm` + kaydın adı** · **menü iki yerde çizilir, tek listeden gelir** (`_MenuLinks`) · **panelin "aktif" sayaçları public görünürlük tanımıyla aynı olmak zorunda** (görünmez sözleşme #23) · C grubunun kalanı: ilk girişte parola değişimini zorlama + `OnValidatePrincipal` oturum tazeleme + parola politikası · ⚠️ `mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de hâlâ bozuk · ⚠️ iOS push APNs `.p8` bekliyor.
>
> Son güncelleme: 3 Ağustos 2026 (3. oturum) — **PANEL CANLI DENETİMİ (kod yazılmadı, yalnız denetim).** Panel bugüne dek `super_admin` gözüyle uçtan uca hiç gezilmemişti (11.15b moderatör tarafını düzeltmişti). Bu oturumda Chrome'da **18 panel sayfası + form/alt ekranlar** gezildi ve gerçek yazma denemeleri yapıldı: ilan onayı, push'lu duyuru oluştur→sil, kategori özellik editörü, boş form doğrulaması, 500 px dar pencere. Bulgular **`Progress.md` → `11.15c`** başlığına A (hata) / B (eksik) / C (güvenlik) olarak yazıldı; C grubu 11.16 kontrol listesine bağlandı. **Geçici veri temizlendi** (test duyurusu + 9 bildirim silindi, onaylanan ilan `expired`'a geri alındı), kodda değişiklik yok.
>
> **Genel teşhis:** panel *modül modül* iyi (18 ekranın 15'i gerçekten sağlam — nöbet takvimi "bugün nöbetçi atanmamış, mobilde görünmeyecek" diye uyarıyor, duyuru formunda Leaflet harita + push + mahalle hedefleme + zamanlama var, kategori özellik editörü mobilin dinamik ilan formunu birebir besliyor). Zayıf olan **ekranların arası**: ortak durum-etiketi yok, dar ekranda ortak navigasyon yok, "kim ne yaptı" izi hiçbir yerde okunmuyor.
>
> 🐛🔴 **En kritik üç bulgu:** (1) **Dar ekranda panelde HİÇ menü yok** — `_Layout.cshtml:19` hamburger butonunda `onclick`/`id`/JS yok, kenar çubuğu `hidden lg:flex`; <1024 px'de modüller arası tek geçiş adres çubuğu. Mobildeki **"işlevsiz buton yok"** kuralının panel ihlali, 11.15b menü tekilleştirmesinde gözden kaçmış. (2) **Silinen duyurunun bildirimleri kalıyor** — canlı kanıt: push'lu duyuru → 9 `notifications` satırı → duyuru silindi → 9 satır durdu, `GET /v1/announcements/{id}` `NOT_FOUND`; `GetMyNotificationsQuery` yalnız `UserId`+`IsRead` süzüyor, hedefin yayında olup olmadığına bakmıyor → kullanıcı bildirime dokunup boş sayfaya düşer (vefat/etkinlik/kampanya silmelerinde de aynı risk). (3) **Şehirlerarası ulaşım panelden hiç yönetilemiyor** — panel `TransportAdminController` baştan sona yalnız `Intracity`; `CreateIntercityRouteCommand`/`CreateIntercityScheduleCommand`/`CreateIntracityStopCommand` **hazır ama yalnız `/v1/admin/*` uçlarında ve onları çağıran istemci yok** (11.15b'deki "karşılığı olmayan yetki" deseninin ikinci örneği). Mobildeki "Şehirlerarası" sekmesi + kalkış saatleri + durak zaman çizelgesi panelden oluşturulamıyor. **Tek gerçek işlevsel boşluk bu; diğer 11 modül panelden tam yönetilebiliyor.**
>
> **Diğer doğrulanmış bulgular:** fiyat `¤750,000.00` (`Program.cs:13` InvariantCulture + `AdsAdmin/Index.cshtml:129` `ToString("C2")`; diğer modüller zaten `₺{x:N2}` yazıyor) · **7 listede ham İngilizce durum/rol** (`expired`/`archived`/`Moderator`/`SuperAdmin`) çünkü panelde **ortak "durum → Türkçe etiket+renk" yardımcısı yok** (mobildeki `AdStatus`'ün karşılığı) · süresi geçmiş ilan uyarısız onaylanıyor, mobilde görünmüyor, `ExpireAdsJob` geri alacak, panelde süre uzatma yok · Dashboard "Aktif İlanlar" `expires_at`'i yok sayıyor (panel 1, public uç 0) · **`PendingBreakdown` hesaplanıyor ama `Web`/`Api`'de hiç kullanılmıyor** → "Bekleyen Onaylar" tıklanamaz tek sayı · **denetim izi ekranı yok** (`AuditBehavior` yazıyor, okuyan tek ekran/uç yok) · çöp kutusu/geri alma yok · toplu işlem, dışa aktarma, global arama, sütun sıralaması (İlanlar hariç) yok · 404 **0 bayt** (`UseStatusCodePages` yok) · `AdsAdmin` tablosu 1470 px'te işlem sütununu ekran dışına itiyor ve tek metin-butonlu liste (diğer 15'i ikon) · `StaffAdmin` izin rozetleri ham modül anahtarı basıyor (Türkçe karşılıkları `PanelMenu.Items`'ta hazır).
>
> 🔒 **Güvenlik (11.16'ya bağlandı):** giriş sayfası `Varsayılan Yönetici: admin / Admin123!` satırını **`IsDevelopment()` koşulu olmadan** basıyor (`Login.cshtml:51`) · **oturum iptali yok** — cookie 8 saat (`Program.cs:41`), `OnValidatePrincipal` yok → silinen/banlanan personelin oturumu çalışmaya devam eder (bu oturumda gözlemlendi: önceki oturumdan kalan moderatör cookie'si panele hâlâ giriyordu) · panel parolası "en az 6 karakter", 2FA/hesap kilidi yok (giriş hız sınırı var) · 21 yerde tarayıcı `confirm()`'i, neyin silindiğini yazmıyor.
>
> Son güncelleme: 3 Ağustos 2026 (2. oturum) — **Faz 11.15b TAMAMLANDI: Emniyet ağı 2. tur — panel + önbellek + moderasyon.** Kod `KadirliApp.Tests/Integration/Panel/` + `Unit/Application/{Caching,Common}/` + **`KadirliApp.Web/Authorization/`** + **`KadirliApp.Web/Common/PanelMenu.cs`**. **Backend testleri 161 → 327 (+166).**
>
> **TESLİM EDİLENLER:** (1) 🔑 **Panelin ilk otomatik test altyapısı** — `WebPanelApplicationFactory` (⚠️ `extern alias WebPanel` **şart**: Api ve Web'in ikisi de global namespace'te `Program` üretir) + `PanelClient` yardımcıları (antiforgery token'ı sayfanın GET'inden çıkarma, cookie oturumu, `ReadDecodedBodyAsync`); tüm panel sınıfları **tek collection fixture** ile aynı container çiftini paylaşıyor. **98 panel testi**: oturumsuz→giriş yönlendirmesi (18 sayfa, ReturnUrl korunumu dâhil), yapısal `[Authorize]` süpürmesi, CSRF, çıkış; **21 liste + 16 form sayfasının render'ı** (Razor derleme zamanında denetlenmiyor — bir ViewBag alanı silinince hata ancak yönetici o sayfayı açınca çıkıyordu); menü bağlantılarının tamamının çözülmesi; yazma yolu + **audit izi** + soft/hard delete ayrımı. (2) 🔑 **Önbellek**: `CacheContractTests` (10 yapısal — grup adı `CacheGroups` sabiti mi, **her cache'lenen grubun invalidator'ı var mı** [tek istisna `dashboard`, bilinçli 60 sn TTL], TTL sınırları, **anahtar her filtreyle değişiyor mu**, iki sorgu aynı anahtarı paylaşıyor mu) + `CacheInvalidationTests` (5 davranışsal, **gerçek Redis**). 🔑 Davranışsal testlerin kritik adımı iddiadan ÖNCE gelen adım: **önce önbelleğin bayat veri döndürdüğü gösteriliyor** — o adım olmadan "invalidate sonrası taze veri geldi" iddiası, önbellek tümüyle kapalıyken bile yeşil kalır. (3) **Moderasyon durum makineleri** (13 test): vefat/etkinlik/kampanya/işletme onay-red, "kim ve ne zaman onayladı" damgası, çift onay zararsız, **silinmiş kayıt onaylanamaz**, karar geri alınabilir, rozet geri alınınca izi de temizlenir. (4) **Arka plan işleri** (8 test): `ArchiveDeathsJob` sınır tarihleri + idempotency, `PublishScheduledAnnouncementsJob` "iki kez koşarsa mükerrer bildirim üretmez". (5) **Handler/saf mantık birim testleri**: `SlugHelper` + `Pagination.Clamp` (25) + `AnnouncementNotificationGenerator` (8 — hedefleme ve tercih mantığı bugüne dek yalnız dolaylı deneniyordu).
>
> 🐛🔴 **BU FAZIN EN BÜYÜK BULGUSU — MODERATÖR HESABI ÇIKMAZ SOKAKTI (düzeltildi):** Panel 10.9(e)'den beri "Moderatör (izin matrisine tabi)" rolüyle personel açıyor ve **16 modüllük izin matrisi** sunuyordu. Ama panelin **tüm** controller'ları `[Authorize(Roles = "admin,super_admin")]` taşıyordu → oluşturulan moderatör giriş yapabiliyor, açılışta `/Dashboard/Index`'e yönlendiriliyor ve **oradan itibaren her sayfada "Yetkiniz yok" görüyordu.** Matris yalnız `/v1/admin/*` uçlarını etkiliyordu; onları da bugün hiçbir istemci çağırmıyor. Yani panel **karşılığı olmayan bir yetki dağıtıyordu**. (11.13'teki Android bildirim izni hatasıyla aynı sınıf: düğme var, hiçbir şey yapmıyor, hata da vermiyor.) **Düzeltme:** `PanelPermissionAttribute` + `PanelPermissionFilter` (`KadirliApp.Web/Authorization/`; ⚠️ katman kuralı gereği Web→Api referansı yok, API'deki eşdeğer sınıf kopyalanmadı, panele özgü yazıldı) — **izin eylemi aksiyon ADINDAN türetiliyor** (18 controller × ~8 aksiyona elle etiket yazılsa biri mutlaka unutulurdu; yanlış türetme daima **dar** tarafa düşüyor: bilinmeyen POST = "update"). 16 controller'a `[PanelPermission("<modül>")]`, **Dashboard iniş sayfası olarak moderatöre açıldı** (kapalı olsaydı çıkmaz sokak sürerdi), **StaffAdmin ve `Dashboard/Seed` bilinçli olarak matris DIŞINDA** (izin dağıtan ekranı, izinleri kendine yazabilecek biri yönetmemeli). ⭐ **Menü tek listeye çekildi** (`PanelMenu.Items`; 17 kopya `<a>` bloğu gitti) ve **izne göre süzülüyor** — mobildeki `kAppModules` + "işlevsiz buton yok" kuralının panel karşılığı. 🐛 **Canlı testte yakalanan ikinci hata:** Dashboard moderatöre açılınca **"Paneli Test Verileriyle Doldur"** butonu da göründü ama aksiyon admin'e kilitli → moderatör tıklayıp "Yetkiniz yok"a düşüyordu; buton role göre gizlendi ve testle kilitlendi.
>
> 🐛 **İKİ GERÇEK BACKEND HATASI DAHA (testlerin yakaladığı):** (1) 🔴 **`SlugHelper` Türkçe `'İ'`yi (U+0130) çeviremiyordu** — `ToLowerInvariant()` onu küçültmez (çok baytlı karşılığı olduğu için .NET olduğu gibi bırakır), küçük harf eşlemesine takılmaz, `IsLetterOrDigit`'i geçer ve slug'a **ham girerdi**: "İstasyon Mahallesi" → `"İstasyon-mahallesi"`. Sonuç: slug ASCII kimlik olmaktan çıkıyor **ve** `"İstasyon"` ile `"istasyon"` farklı slug ürettiği için benzersizlik denetimi ikisini de kabul ediyor → mobilde aynı mahalle iki kez. Kadirli'de İ ile başlayan mahalle adları yaygın (İstasyon, İnönü, İstiklal). **Kök sebep:** 10.9'daki "ortaklaştırma" sırasında büyük harf eşlemesi düşmüş ve kural fiilen **iki yere ayrılmıştı** — `DbSeeder.Slugify` doğru, çalışma zamanının kullandığı `SlugHelper` yanlış. Düzeltme: eşleme tamamlandı, ardışık tireler tek tireye indi, **`DbSeeder.Slugify` artık `SlugHelper`'a delege ediyor** (tek sahip). (2) **Onaylanan kampanyada eski red gerekçesi kalıyordu** (`ApproveCampaignCommandHandler` `RejectedReason`'ı temizlemiyordu) → panelde "Onaylandı" rozetiyle "Reddedilme sebebi: …" yan yana. Aynı düzeltme ilanlarda 10.14(1)'de yapılmış ama kampanyaya taşınmamıştı.
>
> 🐛 **MOBİLDE ZAMANA BAĞLI GOLDEN (düzeltildi):** `AnnouncementTile` ve `ComplaintCard` göreli tarihi (`"3 saat önce"`) **gerçek saatten** hesaplıyordu; fixture tarihi sabit olmasına rağmen referans PNG, "bugünün fixture tarihine uzaklığını" kodluyordu → golden **her gün** kırılıyordu (bu oturumda iki dosya kırmızıydı). Bu, insanı `--update-goldens`'ı refleks hâline getirmeye iter ve **testin değerini sıfırlar** — 11.15'in kendi uyarısı. Düzeltme `EventCard` deseni: iki karta da opsiyonel `now` eklendi, golden senaryosunda sabitlendi, referanslar bir kez yenilendi (PNG farkı gözle incelendi). 📌 11.10 (fixture tarihi) ve 11.14 (fixture saati) derslerinin **üçüncü** biçimi: bu kez sorun fixture'da değil, **widget'ın kendi saate bakmasında**ydı.
>
> **KARARLAR:** panel testleri **yapısal** yazıldı (elle controller listesi çürür; assembly taranıyor, yeni controller kendiliğinden kapsanıyor — 11.14'ün `EndpointAuthorizationSweepTests` yaklaşımının panel eşi) · sayfa render testleri ise **bilinçli olarak tek tek** listelendi (hangi sayfanın kırıldığı doğrudan görünsün) · `Dashboard` grubunun invalidator'ı olmaması testte **açık istisna** olarak yazılı, sessizce geçilmiyor.
>
> **Tuzaklar:** `WebApplicationFactory.CreateClient()` bir **örnek metottur** — aynı adla uzantı yazarsanız hiç çağrılmaz ve yönlendirmeler sessizce izlenir (`CreatePanelClient()`) · `ConfigureAppConfiguration` ile verilen ayar `Program.cs`'te **erken** okunan değerlere yetişmez (panel giriş hız sınırı → ortam değişkeni; bağlantı dizeleri yetişiyor çünkü Build sonrası okunuyor) · TestServer'da `RemoteIpAddress` **null** → tüm testler tek hız-limit partisyonunu paylaşır · panelde model/ViewBag'den gelen Türkçe metin **entity-encoded** (`hatalı` → `hatal&#x131;`) → `ReadDecodedBodyAsync()` · `audit_logs.details` **jsonb**, LINQ `.Contains()` `like_escape` hatası verir → belleğe alıp süz · Hangfire işleri yalnız Api'de kayıtlı → panelde `ActivatorUtilities.CreateInstance` · fixture FK'ları: `events.category_id`, `announcements.type_id`, `businesses.category_id` seed'den alınmalı, `events/campaigns.description` **NOT NULL** · `GuideItem` `ISoftDeletable` **değil** (silme fiziksel).
>
> **Doğrulama:** `dotnet test` **327/327** (161 → **+166**), `flutter analyze` **0**, `flutter test` **669/669**. **Kuralı bilerek boz ölçütü uygulandı:** Dashboard moderatöre kapatılınca + `UsersAdmin`'den `[PanelPermission]` silinince **4 test kırmızı** · lookup cache grubu `"lookup"` yazılınca **6 test kırmızı** (2 yapısal + 4 davranışsal). **Canlı (Chrome + panel + API + Android Pixel_9):** panelden izin matrisiyle moderatör oluşturuldu (`announcements` okuma/ekleme/düzenleme + `deaths` okuma/onay) → **moderatör giriş yaptı, Dashboard açıldı, menüde YALNIZ Duyurular + Vefat İlanları göründü**, `/UsersAdmin` denemesi "Bu sayfaya erişim yetkiniz yok" sayfasına düştü · panelden **"İstasyon Mahallesi"** eklendi → slug **`istasyon-mahallesi`** (ASCII, düzeltme öncesi `İstasyon-mahallesi` olurdu) → Redis anahtarı **silindi** (`EXISTS`=0) → mobilin gördüğü `/v1/neighborhoods` **anında 11 kayda çıktı** (bayat kalmadı). Geçici veri (moderatör + izinleri + mahalle) ve `uploads/` artefaktları temizlendi.
>
> ⏭️ **SIRADAKİ: Faz 11.16 — Yayına hazırlık.** Devralınanlar: **panel testi yazarken `[Collection("panel")]`** (kendi fixture'ını açan sınıf süiti dakikalarca uzatır) · **yeni panel controller'ı = `[Authorize(...,moderator)]` + `[PanelPermission("<modül>")]` + `PanelMenu.Items` satırı** (rol listesine moderator yazıp özniteliği unutmak moderatöre **sınırsız** yetki verir; `PanelModeratorPermissionTests` yakalar) · **yeni cache'lenen sorgu = grup sabiti + invalidator** (yoksa `CacheContractTests` kırmızı) · **tarih gösteren yeni karta `now` enjekte edilebilmeli** · ⚠️ **`mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de hâlâ bozuk (11.16'da düzeltilmeli)** · ⚠️ iOS push APNs `.p8` bekliyor.
>
> Son güncelleme: 3 Ağustos 2026 — **Faz 11.15 TAMAMLANDI: Cilalama, durumlar ve erişilebilirlik. Golden test altyapısı ayakta.** Kod `mobile/test/golden/` + `core/paging/paged_list_footer.dart` + `core/network/connectivity_status.dart` + `core/widgets/state_views.dart`. **KARARLAR:** (1) 🔑 **golden kapsamı bileşen, ekran DEĞİL** — tam ekran golden her metin değişiminde kırılır ve insan "güncelle geç" alışkanlığı edinir, testin değeri sıfırlanır; kapsam 8 ortak bileşen + 7 liste kartı = **32 referans PNG**, her biri **360 dp × (1.0 ve 1.4 ölçek) × açık/koyu**; (2) 🔑 **golden'lar `@Tags(['golden'])` ile ayrıldı** — ubuntu CI `--exclude-tags golden`, **yeni `macos-latest` işi** `--tags golden` (yazı tipi rasterleştirmesi platforma bağlı); ⚠️ `--update-goldens` CI'da **bilinçli olarak yok**, üretirse hatalı düzen "yeni doğru" diye kaydedilir; (3) karşılaştırıcı **%0.5 toleranslı** ama **boyut değişimini hiç tolere etmez**; piksel karşılaştırması `flutter_test`in kendi `GoldenFileComparator.compareLists`'iyle yapılıyor → yalnız eşik için `image` paketi **eklenmedi**; (4) 🔑 **çevrimdışı sinyali bağlantı paketiyle değil GERÇEK İSTEKLERDEN** türetiliyor (`ConnectivityInterceptor`): kullanıcı için soru "Wi-Fi'a bağlı mıyım" değil **"sunucuya ulaşılıyor mu"**; 404/500 çevrimdışı **sayılmaz**; (5) düzeltmeler **çağrı yerinde değil ortak bileşenin içinde** → yeni ekran unutamaz. 🐛 **ÜÇ GERÇEK HATA:** (1) 🔴 **`EmptyView`/`ErrorView` kaydırılamıyordu → pull-to-refresh boş ve hata durumunda SESSİZCE ÖLÜYDÜ** (11.6'da iki ekranda tek tek çözülmüş, kalan **12 liste ekranında** açıkmış) — üstelik tam da kullanıcının en çok ihtiyaç duyduğu iki anda; (2) 🔴 **`OfflineBanner` 11.1'den beri yazılıydı ama uygulamada HİÇ GÖRÜNMEMİŞTİ** (`AppScaffold(offline:)` sabit `false`, hiçbir ekran değer geçmiyordu — yalnız stil kılavuzunda duruyordu); (3) **eczane ekranında liste altbilgisi HİÇ YOKTU** → 2. sayfa patlarsa liste sessizce eksik kalıyordu; ayrıca 10 ekran sayfa hatasının **sebebini** göstermiyordu (boş "Devamını yükle" düğmesi). 🐛🔑 **GOLDEN + ERİŞİLEBİLİRLİK TESTİNİN İLK GÜNDE YAKALADIĞI HATA — dar sütun taşmasının YEDİNCİ tekrarı, ilk kez EL EMEĞİYLE DEĞİL MEKANİK olarak:** `FilterChoiceChip` 1.4 ölçekte uzun etiketle **90 px taşıyordu** ve dokunma hedefi **36 dp** idi → `Flexible`+ellipsis + hap görsel olarak ince kalırken çevresi **gerçekten** dokunulabilir (Material'ın `MaterialTapTargetSize.padded` davranışı; `InkWell` `excludeFromSemantics` + dıştaki 48 dp `GestureDetector` — kozmetik semantik boyutu DEĞİL). ⭐PLANDIŞI: **`PagedListFooter`** (11 birebir kopya tekilleştirildi) · **`ScrollableStateBody`** · **`ConnectivityStatus`+`ConnectivityInterceptor`** · **rozet "pop"** (plandaki "sayaç pop" hiç yapılmamıştı; `TweenSequence` ile tek atomik geçiş, yalnız ARTIŞTA, hareket azaltılmışken hiç) · **`turkish_ui_test.dart`** (hata sözlüğü eksiksizliği **kaynağı tarayarak** — elle liste çürümez) · **`reduced_motion_test.dart`** · `dart_test.yaml` · CI macOS golden işi · README golden/erişilebilirlik bölümleri · `ARCHITECTURE.md` §8 güncellendi. **Tuzaklar:** golden'da `pumpAndSettle` **kullanılamaz** (spinner sonsuz animasyon) ama tek kare de yetmez — **açılış sayfa geçişi** bitmeden çekilen golden yarı saydam ve kaymış çıkar → `pump()` + `pump(1s)`; `LocalFileComparator` taban dizinini **dosya** URI'sinin klasöründen hesaplar (klasör URI'si verilirse golden'lar bir üst klasöre yazılır) ve `getTestUri` yol çözmez → `basedir.resolveUri`; `AppScaffold` artık `ProviderScope` istiyor (mevcut widget testi güncellendi); `waitUntil` **widget testinde kullanılamaz** (gerçek zamanı bekler, süit kilitlenir) → kareleri elle ilerlet; chip 48 dp'ye çıkınca şikayet formunda gönder butonu ekran dışına taştı (`ListView` tembel → testte sürükleme). **Doğrulama:** `flutter analyze` **0**, `flutter test` **669/669** (613 → +56), `dotnet test` **161/161** (backend'e **hiç dokunulmadı**). **Kuralı bilerek boz ölçütü uygulandı:** `ScrollableStateBody` kaldırılınca 2 test kırmızı · `AdCard` görsel boyutu 104→96 yapılınca golden **%19.67 fark** ile kırmızı · sözlüğe karşılıksız kod eklenince Türkçe testi kırmızı. **Canlı (Android Pixel_9 + çalışan API):** ortak altbilgi "Toplam 3 duyuru" · **API durdurulup pull-to-refresh → "İnternet bağlantısı yok" şeridi çıktı, okunan içerik silinmedi; API geri gelince şerit kayboldu** · **boş durumda pull-to-refresh göstergesi çalıştı** (düzeltmeden önce ölüydü). ⚠️ **iOS:** yeni kodla **derlendi ve açıldı** (iPhone 17, açık tema doğru, çökme yok) ama simülatör **sürülerek** doğrulanamadı: **`mobile/tool/ios_sim.sh` koordinat eşlemesi iPhone 17'de kayıyor** (giriş ölçeği ~0.2755, doğrusu ekran-kutusu/ekran-görüntüsü ~0.2303) → iki denemeden sonra bırakıldı, **11.16'da düzeltilmeli**. **⏭️ SIRADAKİ: Faz 11.15b — Emniyet ağı 2. tur (panel + Redis önbellek + moderasyon durum makineleri).** Devralınanlar: **`PagedListFooter`** (yeni sayfalı liste kendi altbilgisini YAZMAMALI) · **`ScrollableStateBody`** (boş/hata görünümleri kendiliğinden kaydırılabilir — çağrı yerinde sarmalamayın, iç içe kaydırma olur) · **`connectivityStatusProvider`** (`offline:` yalnız test/stil kılavuzu için) · **`test/golden/`** (yeni ortak bileşen/liste kartında oraya senaryo düşün, **uzun Türkçe metinle**) · **`accessibility_test.dart`**.
>
> Önceki: 2 Ağustos 2026 (4. oturum) — **Faz 11.13 TAMAMLANDI: Bildirimler + FCM Push. Push uçtan uca CANLI ÇALIŞIYOR.** Kod `mobile/lib/features/notifications/` + **`core/push/`**. **Bildirim merkezi:** sayfalı liste + sonsuz kaydırma, **gün gruplaması** (Bugün/Dün/tam tarih), okunmamış vurgusu (dolu ikon zemini + kalın başlık + nokta), tür rozeti (`relatedType`→Türkçe etiket+ikon), **"Okunmamışlar" filtresi** (uçtaki `?unreadOnly=`), **"Tümünü okundu yap"** (AppBar ikonu), pull-to-refresh, misafirde `SignInPrompt`. **FCM:** `firebase_core`+`firebase_messaging`, Android google-services eklentisi + `POST_NOTIFICATIONS`, izin/token/token-yenileme, ön plan + arka plan + kapalı-uygulama handler'ları. **Deep-link:** `data.relatedType`+`data.relatedId` → `notificationRouteFor` → mevcut detay rotaları. **KARARLAR:** (1) 🔑 **`PushMessaging` arayüzü + `NoopPushMessaging`** — Firebase yapılandırması depoda yok; `Firebase.initializeApp()` patlarsa uygulama **çökmüyor, push'suz açılıyor** (backend `Fcm:Provider=None` kararının istemci aynası). Gerçek sağlayıcı `main.dart`'ta override ediliyor (`sharedPreferencesProvider` deseni) → **widget testleri Firebase kanalı olmadan koşuyor**; (2) 🔑 **11.3'ün sözü tutuldu**: yalnız `deviceFcmTokenProvider` gerçeklendi, `registerAfterLogin` çağrı yeri hiç değişmedi; provider artık **önce izin, sonra token** istiyor; (3) liste `PagedFeedController` üstünde, filtre **sunucuda**; (4) ⚠️ okunan satır "yalnız okunmamışlar" görünümünde **gözünün önünde kaybolmuyor**; (5) okundu iyimser, 404'te geri alınmıyor; (6) ⚠️ sınıf adı **`AppNotification`** (Flutter'ın kendi `Notification`'ı `material.dart`'ta); (7) **uydurma rotaya gidilmez** — tanınmayan tür ya da **GUID olmayan** kimlik → gezinme iptal, okundu yine işaretlenir (yol enjeksiyonu da böyle eleniyor); (8) rozet sunucu-otoriter (mutasyondan sonra invalidate). ⭐PLANDIŞI: 🔑 **ön plan push'u için uygulama içi şerit** (uygulama açıkken FCM sistem bildirimi göstermiyor → kullanıcı habersiz kalırdı; `SnackBar` + **"Görüntüle"** aynı deep-link'i çalıştırıyor, rozet ve liste kendiliğinden tazeleniyor) · 🔑 **bildirim izni şeridi** (izin kapalıyken push düşmüyor, kullanıcı bunu bilmeli) · gün gruplaması saf mantığı · `NotificationKind` (tanınmayan tür genel zile düşer) · AppBar'da "Bildirim tercihleri" kısayolu · **35 yeni test (toplam 613)**. 🐛 **CANLI TESTİN YAKALADIĞI GERÇEK HATA:** **Android'de izin hiç sorulmamışken de `getNotificationSettings()` `denied` döner** (`notDetermined` pratikte yalnız iOS'ta) → "İzin ver" düğmesi yalnız `notDetermined`'da çizildiği için Android kullanıcısı şeridi görüyor ama **hiçbir şey yapamıyordu (çıkmaz sokak)**. Düğme artık iki durumda da var; istendiği hâlde reddedilirse metin telefon ayarlarına yönlendiriyor. 🐛 **TESTİN YAKALADIĞI TAŞMA (bu tuzağın ALTINCI tekrarı):** filtre şeridi `Row`'u 360 dp'ye **113 px taşıyordu** → "Tümünü okundu yap" AppBar ikonuna taşındı. 🐛 **iOS DERLEMESİ KIRILDI, düzeltildi:** `firebase_core` **en az iOS 15** istiyor, proje 13.0 idi → `IPHONEOS_DEPLOYMENT_TARGET` **15.0**'a çekildi (pbxproj 3 yer + `Podfile`). ⚠️ **Yayın etkisi:** iOS 13-14 cihazlar artık desteklenmiyor (bilinçli kabul). **Tuzaklar:** `flutter analyze` **`build/ios/SourcePackages/`** altındaki eklenti kopyalarını tarıyordu (firebase_messaging'in kendi mock'ları farklı mockito sürümüne göre) → **85 sahte hata**, `analysis_options.yaml`'a **`exclude: build/**`**; `find.bySemanticsLabel` semantik ağaç kapalıyken 0 döner → okunmamış noktası `ValueKey`; sabit `Future.delayed` flaky → `waitUntil`; arka plan handler'ı **üst düzey + `@pragma('vm:entry-point')`**. **DOĞRULAMA (canlı, uçtan uca, Android Pixel_9 + gerçek FCM):** panelden duyuru → **8 bildirim satırı** → Hangfire işi **FCM'e gerçekten iletti** (`fcm_sent=t`, `fcm_sent_at` dolu, `fcm_error` boş) → **ön planda uygulama içi şerit** + liste kendiliğinden tazelendi + **rozet 1 oldu** → "Görüntüle" → duyuru detayı → DB'de `is_read=true`; **ikinci duyuru uygulama ARKA PLANDAYKEN** → **gerçek sistem bildirimi** ("Kadirli • now") → dokununca **duyuru detayı açıldı** + okundu. Token kaydı `onTokenRefresh` boru hattıyla **kendiliğinden** yapıldı. `flutter analyze` **0**, `flutter test` **613/613**, `dotnet test` **161/161**. ❌ **iOS push 11.16'ya DEVREDİLDİ (açıkça not edildi, sessizce atlanmadı):** APNs `.p8` **ücretli Apple Developer üyeliği** + **gerçek iPhone** gerektiriyor (simülatörde güvenilir test edilemez). iOS'ta uygulama derleniyor ve bildirim **listesi/okundu/deep-link çalışıyor**; eksik olan yalnız cihaza push **düşmesi**. **⏭️ SIRADAKİ: Faz 11.15 — Cilalama, durumlar ve erişilebilirlik** → sonra **11.15b (yeni)** → 11.16 yayın. 🆕 **PLANA İKİ EKLEME (2 Ağu, 4. oturum sonunda; kullanıcı "sürdürülebilirlik/test sayısı" tartışması üzerine istedi — SONRAKİ oturumlarda yapılacak):** (1) **11.15 içine 🔑 GOLDEN TEST (görsel regresyon) altyapısı** — dar sütunda `Row` taşması bu projede **altı kez** tekrarladı (11.7/11.8/11.9/11.10/11.11/11.13) ve her seferinde **el emeğiyle** yakalandı; golden test bunu mekanikleştirir. Kapsam **ortak bileşenler + modül liste kartları** (tam ekran golden YOK — her metin değişiminde kırılır), matris **360×800 + 1.4 yazı ölçeği × açık/koyu** (taşmaların çıktığı tam koşullar), ⚠️ golden testte **Nunito açıkça yüklenmeli** yoksa makineler arası fark olur, CI yalnız karşılaştırır (golden üretmez). Ayrıca **erişilebilirlik iddiaları testle** (`meetsGuideline` kontrast + dokunma hedefi + etiket). (2) 🆕 **`11.15b — Emniyet ağı 2. tur`** (11.16'dan hemen önce): **panel (`KadirliApp.Web`) 20 controller neredeyse test edilmemiş — en büyük çıplak alan** · **Redis önbellek geçersizleştirme** (sessiz hata alanı: yanlış anahtar temizlenirse mobilde eski veri kalır, kimse hata almaz) · **vefat/etkinlik/kampanya/işletme moderasyon durum makineleri** · handler birim testleri · `ArchiveDeathsJob`+`PublishScheduledAnnouncementsJob`. ⚠️ **HEDEF SAYI DEĞİL:** "1100-3200 test case olmalı" türü ölçü kolayca şişirilir (`[Theory]+InlineData` her satır ayrı sayılır, döngüyle yazılan on doğrulama tek test görünür) → ölçüt 11.14'ünkiyle aynı: **kuralı bilerek boz, test kırmızıya dönüyor mu?** Sayı (161 → ~350-400) bunun sonucu. Bugünkü oran: backend ~40k satır / **161 test** (1/250), mobil ~43k satır / **613 test** (1/70) — backend hâlâ ince taraf. Devralınanlar: **`PushMessaging` arayüzü** (yeni push senaryosunda Firebase'e değil buna bak) · **`PushCoordinator.openNotification`** (liste+push tek yol) · **`notificationRouteFor`** (sunucu yeni `relatedType` üretirse buraya eklenmeli, yoksa sessizce yok sayılır — `ARCHITECTURE.md` §7/18) · ön plan şeridi (`scaffoldMessengerKey` app.dart'ta) · ⚠️ `exclude: build/**` · ⚠️ CI Android derlemesi `google-services.json` yer tutucusu yazıyor.
>
> Önceki: 2 Ağustos 2026 (3. oturum) — **Faz 11.14 TAMAMLANDI: Devir Teslim — mimari haritası + backend emniyet ağı + CI.** ⚠️ **Plan sırası dışında**: kullanıcı 11.13'ten (FCM) önce bunu istedi; 11.13 hâlâ açık. **Teslim edilenler:** (1) 🔑 **`ARCHITECTURE.md` (kök, 10 bölüm)** — sistem şeması + katman kuralı (*yanlış yön DERLENMEZ*, proje referans grafiğiyle), klasör haritası, **20 satırlık modül envanteri** (modül → `Features/` klasörü + public uçlar + panel controller + izin adı + mobil `features/` klasörü + rotalar) + Hangfire tablosu, **§4 "Modül EKLE" 18 adımlı reçete**, **§5 "Modül DEĞİŞTİR"** (additive vs kırıcı; alan silmenin üç adımlı sürüm planı), **§6 "Modül KALDIR"** (mobil önce → uç → panel → application → izin → **veri: soft-delete'li satırlar için tabloyu düşürme, `pg_dump` yedeği** → doküman), **§7 GÖRÜNMEZ SÖZLEŞMELER (15 tablo maddesi + 5 kod-dışı madde)**, **§8 test haritası** (hangi katmanda ne + bilinen tuzaklar), §9 çalıştırma/yapılandırma, §10 değişmez kurallar. (2) **Backend testleri 94 → 161 (+67)**: `AdSubmissionRulesTests` **40 birim testi** (içerik kuralları + dinamik kategori alanları + görsel sahipliği; sınıf `internal` → csproj'a **`InternalsVisibleTo`**), `InvisibleContractsTests` **12** (§7'nin her satırı), `EndpointAuthorizationSweepTests` **5** (**yapısal** — `EndpointDataSource`'tan gerçek uç tablosu; "her `/v1/admin/*` yetki ister", "anonim yazma uçları TAM OLARAK şu 9", "`/v1/users/me*` korumalı", "her admin controller ortak tabandan türer" → **yeni uç kendiliğinden kapsanır**), `ModuleVisibilitySweepTests` **5** (mevcut testler çoğunlukla DETAY ucunu deniyordu; bunlar **liste** seviyesinde: rehber/mekan pasif, etkinlik pending+rejected+soft-delete, vefat pending, kampanya süresi dolmuş). (3) 🔑 **`ArchitectureDocTests` 5 test — doküman çürüme önlemi**: `ARCHITECTURE.md` ↔ gerçek klasörler, **iki yönlü** (eksik modül + fazla modül) + admin controller sayısı + vaat edilen bölümler; **çürümeyi gerçekten yakaladığı doğrulandı** (tabloda `Transport/`→`Ulasim/` yapılınca iki test kırmızı). (4) **CI**: `.github/workflows/mobile.yml` **yeni** (Flutter 3.44.2 pin + `analyze` + `test` + debug APK); mevcut `dotnet.yml` zaten build+test koşuyordu → denetlendi, `services:`+migration adımlarının **Testcontainers yüzünden gereksiz** olduğu not düşüldü (çalışan hattı doğrulamadan bozmamak için bırakıldı). (5) **`CLAUDE.md` (kök)** — 30 saniyelik giriş + "hangi dokümanı ne zaman" tablosu + 8 değişmez kural. 🐛 **TESTİN YAKALADIĞI GERÇEK BACKEND HATASI:** `AdSubmissionRules` sayısal alanları `NumberStyles.Number` ile okuyordu; o stil **`AllowThousands` içerir** ve .NET grup boyutunu denetlemez → Türkçe **`"2020,5"` doğrulamadan GEÇİYOR ve `20205` okunuyordu** (10 kat sapma, sessiz); `"1,000"` da geçiyordu. Düzeltme **`AllowLeadingSign | AllowDecimalPoint`** (binlik ayracı yok, ondalık yalnız nokta) + açık Türkçe mesaj. Risk denetlendi: `ad_property_values`'ta **0 sayısal değer** vardı, panelin property arayüzü yok, mobil zaten virgülü noktaya çeviriyor → mevcut veri/akış etkilenmedi. **Canlı:** `"150,5"`/`"150,000"` → **400**, `"150.5"` → **201**; Android'de kullanıcı **"150,5" yazdı → DB'ye "150.5" yazıldı**. 🐛 **MOBİLDE İKİ SAATE BAĞIMLI TEST (düzeltildi):** `transport_screen_test` sabit `07:00/10:30/14:00/17:30` fixture'ı yüzünden **akşamdan sonra**, `deaths_screen_test` `timeUntilFuneral()`'a `now` verilmediği için **23:59'dan sonra** kırılıyordu; oturum 21:45'te koştuğu için ikisi de yakalandı. Ulaşım fixture'ı saatleri artık **şimdiye göre** üretiyor (gece yarısı taşmasını kolluyor), vefat testi zamanı **sabitliyor**. 📌 11.10'da "fixture TARİHİ `DateTime.now()` olmasın" öğrenilmişti; bu kez sorun **saatte**ydi — aynı sınıfın üçüncü tekrarı. ⭐PLANDIŞI: 🔑 **görünmez sözleşmelerin liste değil TESTLE kilitlenmesi** (liste yazmak korumaz) · 🔑 **yetki denetiminin elle liste yerine YAPISAL yapılması** ("anonim yazma uçları tam olarak şu 9" iddiası **ilk denemede tuttu** = bugün kaçak yok) · `InternalsVisibleTo` · çürüme testinin iki yönlü olması + "tablo okunabildi mi" kontrolü. **Tuzaklar:** test DB'si yalnız `DbSeeder` lookup verisiyle geliyor (`MockDataSeeder` yalnız `Program.cs`'te) → yeni entegrasyon testi **kendi verisini kurmalı** (marker + `IAsyncLifetime` + `ExecuteDeleteAsync`); `Assembly.GetTypes()` **derleyici üretimi durum makinelerini** de döndürüyor → `Name.EndsWith("Controller")`; dosya yükleme alanı **`cdnUrl`**; `POST /v1/complaints` **200** (201 değil); `UpdateMyAdCommand` alanları **`newImageFileIds`/`removeImageIds`**; `Business.BusinessName` (+`IsVerified`, `IsActive` yok); markdown regex'i yalnız **numaralı tablo satırlarına** bakmalı. **Doğrulama:** `dotnet test` **161/161**, `flutter analyze` **0**, `flutter test` **578/578**, canlı API + Android Pixel_9 + iPhone 17. Geçici veri (1 ilan + 4 property) ve `uploads/` artefaktları temizlendi → `ads` oturum öncesi hâlinde (5 satır). **⏭️ SIRADAKİ: Faz 11.13 — Bildirimler + FCM Push** (Firebase service-account bağlı, Android'de uçtan uca doğrulanabilir; APNs `.p8` yoksa iOS push 11.16'ya devreder). Devralınanlar: ⚠️ **yeni `Features/` ya da mobil `features/` klasörü açarsanız `ARCHITECTURE.md` tablosuna satır eklemeden `dotnet test` yeşile dönmez** · `POST /v1/notifications/fcm-token` yetki süpürmesinin **anonim listesinde DEĞİL**, orada kalmalı · push `data` alanlarının sözleşmesi §7'ye + `InvisibleContractsTests`'e yazılmalı.
>
> Önceki: 2 Ağustos 2026 (2. oturum) — **Faz 11.12 TAMAMLANDI: Ulaşım + Şikayet/İstek. Hub ızgarasındaki 12 modülün TAMAMI artık gerçek** (`kAppModules` içinde `ready=false` kalmadı). Kod `mobile/lib/features/transport/` + `features/complaints/`. **Ulaşım** (`/ulasim`): iki sekme — **Şehirlerarası** (arama + kart: hedef/firma/süre/ücret + ⭐**"Sıradaki 14:00 · 1 sa 16 dk sonra"**; kart açılınca tüm kalkış saatleri hap olarak — geçenler üstü çizili+soluk, sıradaki dolu vurgulu — + "Saatleri paylaş") ve **Şehir içi** (hat numarası rozeti + servis saatleri + ⭐**"Şu an çalışıyor · 20 dk arayla · yaklaşık 12:50"**; kart açılınca **durak zaman çizelgesi** `+7 dk`/`+21 dk`). **Şikayet/İstek**: liste `/sikayet` (durum rozeti + tür + **"Yetkili yanıtı" kartı** + sonuçlanma tarihi; misafirde Giriş daveti ama FAB açık) + form `/sikayet-bildir` (6 tür chip'i + konu + mesaj + türe göre değişen ipucu). **KARARLAR:** (1) 🔑 **ulaşımda detay ekranı/rotası YOK** — sunucuda `{id}` ucu yok, saatler ve duraklar liste gövdesinde geliyor; listeyi tarayıp id bulan sahte detay rotası derin bağlantıda ve 2. sayfada kırılırdı → **kart yerinde açılıyor**, aynı anda tek kart; (2) ⚠️ **uçlar sayfalı** (planın "sayfasız olabilir" uyarısının aksine) → `PagedFeedController`; (3) ⚠️ arama parametresi **`searchTerm`** (11.11 taksi tuzağı); (4) ⚠️ **saatler tarihsiz "duvar saati"** — şehirlerarası `"07:00"`, şehir içi `TimeSpan`→**`"06:30:00"`**; hesap **Kadirli gün içi dakikası** üzerinden, saat dilimi kaydırması yok (11.7/11.10/11.11 dersinin dördüncüsü); (5) şehir içi sıradaki kalkış **"yaklaşık"** ve ekranda öyle yazıyor, sefer listesi yoksa **saat uydurulmaz**; (6) **şikayet anonimde de gönderilebilir** (uç `[AllowAnonymous]`) ama anonim kayıt `user_id` NULL → "Bildirimlerim"de görünmez; uyarı **gönderimden ÖNCE** verilir, başarı diyaloğu da anonimde takip vaat etmez; (7) rota `protectedPrefixes`'e **yazılmadı** (misafir listeyi göremez ama gönderebilir); (8) ⚠️ **şikayet türü sunucuda serbest metin** (doğrulayıcı/sözlük ucu yok) — mobil 6 tür tanımlar (`content`/`app` mevcut veriyle uyumlu), **tanınmayan değer ham hâliyle yazılır**; (9) "Bildirimlerim"de **durum filtresi yok** (uç desteklemiyor, istemcide süzmek sayfalamayı bozardı); (10) form `/sikayet`in **kardeşi**. ⭐PLANDIŞI: 🔑 **`departure_times.dart` "sıradaki kalkış" saf mantığı** (17 test; bugünkü seferler bittiyse **yarının ilk seferine** düşer, 30 dk kala kart vurgulanır; şehir içi servis durumu + gece yarısını aşan pencere) · **30 sn'de tazelenen geri sayım** · **hat/saat paylaşımı** · **durak zaman çizelgesi** · 🔑 **ilan detayında "Bu ilanı şikayet et"** (eski metin kullanıcıyı "Ayarlar → Şikayet"e yolluyordu; form artık tür+modül+ilan kimliği+**ilan adıyla** açılıyor, ham kimlik gösterilmez) · 🔑 **panelde şikayet türü rozeti** (`Type` panelde hiç gösterilmiyordu → mobilde seçilen tür yöneticiye ulaşmıyordu; tek additive view değişikliği) · türe göre değişen mesaj ipucu · `LookupDropdown` uçsuz da kullanılabiliyor (`AsyncValue.data(kAppModules)`) · **48 yeni test (toplam 578)**. 🐛 **İKİ GERÇEK HATA:** (1) 🔴 **`AppScaffold(onRefresh:)` pull-to-refresh kısa listelerde SESSİZCE ÖLÜYDU** — canlıda yakalandı, **11.6'dan beri her liste ekranını ilgilendiriyor**: içerik ekrana sığdığında Android'in `ClampingScrollPhysics`i taşmaya izin vermiyor, jest `RefreshIndicator`a ulaşmıyordu. ⚠️ Tetikleyici dar: `ListView` **kendi `controller`ını aldığında** `primary=false` olur ve Flutter'ın otomatik `AlwaysScrollableScrollPhysics` takviyesi devreye girmez — bu projedeki **her sonsuz kaydırmalı liste** `loadMore` için controller veriyor. Düzeltme `AppScaffold`ta `ScrollConfiguration` ile; ⚠️ **ilk denemem çok genişti** (`AlwaysScrollableScrollPhysics()` tek başına platform fiziğini tümden düşürüyor → fling/sınır davranışı bozuluyor, `ads_screen` ve `home_screen` testleri kırıldı) → **`applyTo` ile mevcut fiziğin üstüne**. Regresyon testi düzeltme kaldırılınca gerçekten kırmızı oluyor. (2) **Başarı diyaloğu açıkken gönder butonu arkada dönmeye devam ediyordu** (`AppButton.loading` sonsuz animasyon) → gösterge diyalog açılmadan önce kapanıyor; **11.10 kampanya kod modalı hatasının birebir tekrarı**. **Tuzaklar:** `FilterChoiceChip.onTap` nullable değil → gövdede erken dönüş; misafir formunda başa uyarı şeridi eklenince gönder butonu ekran dışında kalıyor + `ListView` tembel → testte elle sürükleme; `adb shell input text` **boşlukta kesiyor** → `%s`; POST gövdesi testte `String` değil `Map`. **Doğrulama (canlı, Android Pixel_9 + iPhone 17 + çalışan API + admin panel):** şehirlerarası "Sıradaki 14:00 · 1 sa 16 dk sonra" (saat 12:44), açılan kartta 07:00/10:30 üstü çizili + 14:00 vurgulu · şehir içi "Şu an çalışıyor · 20 dk arayla · yaklaşık 12:50" + 4 duraklı çizelge · mobilden gönderilen şikayet **DB'de `type='complaint'` + `user_id` bağlı + `pending`**, liste kendiliğinden tazelendi ("az önce") · **panelden "Çözüldü" + yönetici notu** → mobilde pull-to-refresh ile **"Yetkili yanıtı"** kartı + "Sonuçlandırıldı: 2 Ağustos 2026, 13:00" · panelde tür rozetleri (Şikayet / İçerik şikayeti / Uygulama hatası) · ilan detayından "Bu ilanı şikayet et" → form "İçerik şikayeti" + "İlgili içerik: Sahibinden Temiz Fiat Egea" ile açıldı · iOS'ta ulaşım + şikayet açık temada doğru, geri sayım 40→39 dk tıkladı. `flutter analyze` **0**, `flutter test` **578/578**, `dotnet test` **90/90**, iOS derlemesi geçti. Geçici veri (1 şikayet) ve `uploads/` artefaktları (2 dosya) temizlendi → `complaints` oturum öncesi hâlinde (2 satır). 🆕 **PLANA YENİ ALT-FAZ EKLENDİ (2 Ağustos 2026, aynı oturum): `11.14 — Devir Teslim` (mimari haritası + backend emniyet ağı + CI)**, 11.13 ile cila fazı arasına; cila 11.15'e, yayın 11.16'ya kaydı. **Gerekçe:** proje sahibinin ailesinden gelen ve haklı olan soru — *"yarın biz modül ekler/değiştirir/kaldırırsak yapının bozulmayacağını, neyin nerede olduğunu nereden bileceğiz?"*. Yapı bu soruyu büyük ölçüde zaten cevaplıyor (20 backend modülünün tamamı `Features/X/{Commands,Queries,Dtos}`, mobil modüllerin tamamı `features/x/{application,data,presentation}`, **katman ihlali derlenmiyor** [proje referanslarıyla zorlanmış], modül kaydı tek listede + "ölü buton yok" testi, mobilde 578 test, ortak çekirdekler [11.12 pull-to-refresh hatası **tek düzeltmeyle 11 ekranı** onardı]); **eksik olan yapı değil, ona dışarıdan girişi sağlayan iki şey:** (a) kronolojik günlük değil **harita** niteliğinde `ARCHITECTURE.md` (modül envanteri + ekle/değiştir/kaldır reçeteleri + **görünmez sözleşmeler listesi**), (b) **backend iş kuralı testleri** — bugün 41k satır C#'a **90 test** (çoğu uç seviyesi entegrasyon), mobilde 43k satıra 578 test; yani bir handler değişse testler yakalamaz. Ayrıca CI yok + `CLAUDE.md` yok. Konum bilinçli: daha erken yapılırsa modüller değişmeye devam ettiği için doküman çürür, daha geç yapılırsa yayın telaşına karışır. **⏭️ SIRADAKİ: Faz 11.13 — Bildirimler tamamlama + FCM Push.** ✅ **FIREBASE SERVICE-ACCOUNT BAĞLANDI (2 Ağu, aynı gün):** kullanıcı indirdi → **`secrets/firebase-service-account.json`** (klasör `.gitignore`'da + `chmod 600`; **`secrets/README.md`** commit edilir ve nasıl edinileceğini/sızarsa ne yapılacağını anlatır), `appsettings.Development.json`'da `Fcm:Provider="Firebase"` + `ServiceAccountKeyPath="../secrets/firebase-service-account.json"` (yol `KadirliApp.Api/`'ye göre çözülür); API açılışında **`FCM push sağlayıcısı hazır`** logu doğrulandı. `mobile/.../google-services.json` + `GoogleService-Info.plist` de artık `.gitignore`'da (önce yalnız "commit etmemeye dikkat ediyorduk" — kırılgandı). 🐛 **BAĞLARKEN ÇIKAN GERÇEK HATA:** `FcmPushService` **10.11'den beri bozuktu ama hiç çalıştırılmamıştı** (`Fcm:Provider` hep `"None"` → sınıf hiç kurulmuyordu). FirebaseAdmin **.NET** SDK'sında `FirebaseApp.GetInstance(name)` uygulama yoksa `ArgumentException` **fırlatmaz, `null` döndürür** (Java SDK'sı fırlatır, kod ona göre yazılmıştı) → `catch` çalışmıyor, `Create` çağrılmıyor, `GetMessaging(null)` patlıyordu; anahtar bağlanır bağlanmaz **Hangfire işi dakikada bir hata verdi.** Düzeltme `GetInstance(...) ?? Create(...)` + kurulumun tamamına `try/catch` (bozuk anahtar da çökertmemeli). **4 yeni unit test**, düzeltme geri alınınca 2'si kırmızı → hatayı gerçekten yakalıyor; `dotnet test` **90 → 94**. 📌 **Ders:** bayrakla kapatılmış kod yolu **hiç test edilmiyor demektir**, bayrak açıldığı gün ilk kez çalışır — 11.14'te `ARCHITECTURE.md`'ye görünmez sözleşme olarak yazılacak. ⚠️ **Kalan tek Firebase eksiği: APNs .p8** (iOS push; Apple Developer üyeliği ücretli + gerçek cihaz şart → yoksa iOS push 11.16'ya devreder). ⚠️ **Eski denetim notu (artık geçersiz):** `google-services.json` + `GoogleService-Info.plist` **var** (proje `kadirliapp`, `app.kadirli`, commit edilmedi); **eksik (1) service-account JSON** (backend push gönderimi; `Fcm:Provider="None"`, ücretsiz, Firebase Console → Hizmet hesapları; yoksa `FcmPushService` no-op'a düşer, çökmez) ve **(2) APNs .p8 anahtarı** (iOS push; **Apple Developer üyeliği ücretli** + gerçek cihaz şart → yoksa iOS push 11.16'ya devreder). Bildirim merkezi + token boru hattı + deep-link **Firebase'siz de yazılabilir**, oturum bloklanmaz. Devralınanlar: **detay alt-rotaları deep-link hedefi olarak hazır**, `AppRoutes.complaintForContent` (sorgu parametreli rota üretimi), **`kAppModules` 12/12 `ready`** (deep-link eşlemesi tek listeden), `PagedFeedController`, ⚠️ Firebase config kullanıcıda hazır ama commit edilmedi, ⚠️ `deviceFcmTokenProvider` hâlâ null stub.
>
> Önceki: 2 Ağustos 2026 — **Faz 11.11 TAMAMLANDI: Vefat + Taksi + Mekanlar.** Kod `mobile/lib/features/deaths/` + `features/taxis/` + `features/places/` (+ 🔑 `core/widgets/lookup_dropdown.dart`, `features/lookups/data/models/named_lookup.dart`). **Vefat** (`/vefat` + `/:id` + `/vefat-bildir`): aramalı liste, üstte **"Bugün cenaze namazı: X, 13:30"** hatırlatması (ek istek yok, yüklenmiş listeden türer), bugünkü ilanda ince şerit + yeşil saat; detayda cenaze namazı kartı + **bugünkü cenazede geri sayım**, cami/defin/taziye satırları, yol tarifi, paylaş, **"Merhuma Allah'tan rahmet…"** dileği; **Vefat bildir** `[A]` = ad + tarih/saat seçici (Türkçe, 24 saat) + cami/mezarlık/mahalle dropdown + taziye adresi + opsiyonel foto → `pending`. **Taksi** (`/taksi` + `/:id`): ad **ve plaka** araması, **listede doğrudan "Ara"**, plaka rozeti; çağrı = `ensureSignedIn` → `POST /drivers/{id}/call` → dönen telefonla çevirici. **Mekanlar** (`/mekanlar` + `/:id`): arama + **kategori chip şeridi**, kartta kategori/uzaklık/ücret; detayda kapak, yol tarifi, adres/uzaklık/saat/giriş/mevsim, "Nasıl gidilir?", **olanaklar var/yok**. **KARARLAR:** (1) 🔑 **backend'e tek additive ekleme `GET /v1/places/categories`** (`GetPlaceCategoriesQuery`, lookup cache 15 dk) — `PlaceResponseDto` yalnız `categoryId` taşıyor, public kategori ucu yoktu, mobil ne ad yazabiliyor ne chip çizebiliyordu; 3 entegrasyon testi (**literal segment `{id}` ile çakışmıyor** dahil); (2) **vefat ekranı uygulamanın en sade ekranı** — filtre/rozet/sayaç yok, tek vurgu **bugünkü cenaze**; (3) **taslak kaydı YOK** (11.9 deseninden bilinçli sapma: vefat bildirimi acil ve tek seferlik, "taslağı sakla" yersiz); (4) ⚠️ **`funeralDate` saat dilimi KAYDIRILMAZ** (11.7 `dutyDate` / 11.10 `eventDate` dersinin üçüncüsü), saat ayrı `funeralTime` (`TimeSpan` → `"13:30:00"`); (5) **geri sayım yalnız bugünkü cenazede**; (6) **taziye konumu yoksa cami/mezarlığın lookup koordinatına düşülür**, ikisi de yoksa buton **hiç çizilmez** (gövde yalnız *ad* taşıyor); (7) 🔑 **taksi "Ara" dayanıklılığı** — uç 5xx/ağ hatası verirse çağrı kaydı tutulamaz ama kullanıcı taksiye ihtiyaç duyuyor → listedeki telefonla arama yine denenir ve **sebebi yazılır** (sessiz başarısızlık yok); (8) ⚠️ **taksi arama parametresi `searchTerm`** (diğer modüllerde `search`) — yanlış ad sessizce yok sayılırdı; (9) ⚠️ **`places.amenities` `jsonb` kolonu ama DTO'da `string`** → yanıtta **JSON içeren METİN** geliyor (`"{\"WC\":true}"`), nesne değil; **anahtarda olmayan olanak "belirtilmemiş"** demek, "yok" değil; (10) **mekan sıralaması sunucuda ada göre sabit** → sıralama chip'i yok (sayfalar arası tutarsız olurdu), `0,0` koordinatı "girilmemiş"; (11) **"Vefat bildir" / "Ara" anonimde router'la Giriş'e ATMAZ** → `ensureSignedIn` daveti, anonimde uca istek yok. ⭐PLANDIŞI: 🔑 **`LookupDropdown<T>`** (yükleniyor/hata/**boş liste** durumlu sözlük açılır listesi; 11.5'teki mahalle alanı vefat formunda üç kez tekrarlanınca ortak bileşene çıkarıldı) · **`DeathSubmissionService`** (foto yükle → kayıt yaz, ekransız test edilebilir) + `TimeOfDayValue` · **`RecentTaxiCallsStore` "Son aradıklarınız"** (cihazda, en fazla 3; ⚠️ **telefon SAKLANMAZ** — arama yine uçtan, numara taze + sayaç işler; ad/plaka anlık görüntüsü saklanır ki bölüm yüklenmiş sayfaya bağımlı olmasın) · `todaysFuneralsProvider` · **zorunlu alan boşsa formu başa kaydırma** · üç modülde paylaşım · **54 yeni test (toplam 527)** + **3 dotnet testi (toplam 90)**. 🐛 **TESTİN YAKALADIĞI GERÇEK HATA:** `LookupDropdown` **ve `AppTextField`in etiket `Row`'u** uzun etiketle (`"Cenaze namazının kılınacağı cami"`) `RenderFlex` taşırıyordu → `Flexible`+ellipsis; **aynı sınıf hatanın beşinci tekrarı** (11.7/11.8/11.9/11.10) ama ilk kez **ortak bileşende**, yani tüm formları ilgilendiriyordu. 🐛 **11.10 TESTLERİNDE GİZLİ, YALNIZ GECE PATLAYAN HATA (bu oturumda ortaya çıktı, düzeltildi):** `event_card_test`/`events_screen_test` fixture'ları `eventDate`'i **`DateTime.now().toUtc()`** ile üretiyordu; alan "Türkiye günü, 00:00 UTC" konvansiyonunda ve model onu kaydırmıyor → saat **00:00-03:00 arasında** UTC günü bir geri kalıyor, **5 test yalnız geceleri** kırmızı oluyordu (oturum 01:00'de başladığı için görüldü). Fixture'lar `AppDate.nowInTurkey`e çevrildi; "detay açılır" testi de ekran dışı satırı arıyordu (gün adı uzayınca kart büyüyor) → iddia kaydırmaya bağlandı. **Tuzaklar:** `scrollUntilVisible` kabuk dalları ayakta olduğu için "Too many elements" veriyor → `dragUntilVisible(..., find.byType(ListView).last, ...)`; **5xx `apiRetry` için geçici hata** → "liste gelmezse" testlerinde **kalıcı** hata (404) kullanılmalı, yoksa "pending timer"; kategori şeridi 360 dp'ye sığmıyor → testte şeridi elle kaydır; `AppMoney.plain(12.5)` "12,50" verir (mesafede tek hane doğal → ayrı biçimleyici). **Doğrulama (canlı, Android Pixel_9 + iPhone 17 + çalışan API, geçici veriyle):** vefat listesinde bugünkü ilan şeritli + "Bugün, 13:30", **pending ilan hiçbir yerde görünmedi** ("Toplam 2 ilan"), detayda "Namaza 9 sa 3 dk var." · **mobilden vefat bildirimi gönderildi → DB'de `pending`, `funeral_date` 2026-08-03 (gün kaymadı), `funeral_time` 13:00, cami bağlı** · taksi "Ara" → **`taxi_calls` satırı + `total_calls` 0→1**, çevirici `+90 533 123 00 01` ile açıldı, dönünce **"Son aradıklarınız" belirdi ve uygulama yeniden açılınca korundu** · mekanlarda kategori filtresi 3→2, "Merkeze 12,5 km", olanaklar **Otopark ✓ / WC ✓ / Wi-Fi ✗** (jsonb metin doğru çözümlendi) · iOS'ta üç modül de açık temada doğru. `flutter analyze` **0**, `flutter test` **527/527**, `dotnet test` **90/90**, iOS derlemesi geçti. Geçici veri (4 vefat ilanı + 1 taksi çağrısı + sayaçlar + `Ala Cami` amenities/saat) ve `uploads/` artefaktları temizlendi → tablolar oturum öncesi hâlinde (2 arşivli vefat / 0 taxi_calls / 0 total_calls). **⏭️ SIRADAKİ: Faz 11.12 — Ulaşım + Şikayet/İstek.** Devralınanlar: `LookupDropdown`, form deseni (`_PickerField` + istemci denetimi + başarı diyaloğu + `addPostFrameCallback` ile kapatma), `PagedFeedController`, `ensureSignedIn`, `AppDate.clockLabel` (11.2'den, henüz hiç kullanılmadı — ulaşım saatleri için yazılmıştı).
> Önceki: 1 Ağustos 2026 (2. oturum) — **Faz 11.10 TAMAMLANDI: Etkinlikler + Kampanyalar.** Kod `mobile/lib/features/events/` + `features/campaigns/` (+ 🔑 `core/widgets/month_calendar.dart`, `core/widgets/filter_chip.dart`). **Etkinlikler** (`/etkinlikler` + `/:id`): iki sekme — **Liste** (arama + Yaklaşan/Geçmiş/**Ücretsiz** şeridi + kategori chip'leri + sonsuz kaydırma) ve **Takvim** (aylık ızgara → güne dokununca o günün saat sıralı listesi); kart **takvim yaprağı** + saat/mekan + "Bugün/Yarın/N gün sonra" + Ücretsiz/fiyat; detayda tarih-saat kartı + geri sayım, mekan + **Yol tarifi**, bilet, açıklama, düzenleyen, paylaş. **Kampanyalar** (`/kampanyalar` + `/:id`): aramalı liste (işletme adı + başlık), indirim/kod/**"Son gün!"** rozetleri; detayda **"İndirim kodunu göster"** → `view-code` → **kod modalı** (büyük kod + **kopyala** + ilk görüntüleme anı + koşullar); kodsuz kampanyada buton yerine açıklayıcı şerit. **KARARLAR:** (1) 🔑 **backend'e tek küçük additive ekleme: `GET /v1/events?sort=date_asc`** (varsayılan `date_desc` korundu, bilinmeyen değer varsayılana düşer) — uç `EventDate`'i **azalan** sıralıyordu, "yaklaşan" listesinde ilk sayfa **en uzak tarihli** etkinlikleri getiriyordu ve bu istemcide çözülemezdi (sıralama sayfalar arası); 4 entegrasyon testi eklendi; (2) liste varsayılanı **Yaklaşan**, ayrım **gün bazında** (`startDate=bugün`/`endDate=dün`) → bugün akşamki etkinlik sabah hâlâ "yaklaşan"; (3) ⚠️ **`eventDate` saat dilimi KAYDIRILMAZ** (11.7 `dutyDate` dersi; saat ayrı `eventTime` alanı); (4) kampanyada **kategori/durum filtresi yok** (uç `?categoryId=` **işletme** kategorisine bakıyor ama public lookup ucu yok; public uç zaten yalnız yürürlükteki kampanyaları döndürüyor → süresi dolan detay **404**); (5) ⚠️ **`discountCode` liste gövdesinde geliyor ama gösterilmiyor** — kod `view-code` ile açılır (sayaç = "kaç FARKLI kullanıcı gördü", ikinci istek aynı kaydı döner → modal "ilk görüntüleme" anını yazar); (6) **kod paylaşım metnine konmaz**; (7) "Kodu göster" anonimde router'la Giriş'e ATMAZ → `ensureSignedIn` daveti, anonimde uca istek yok; (8) aciliyet/geri sayım rozetleri **yalnız bir hafta içinde**, süre **Kadirli gününe** göre. ⭐PLANDIŞI: 🔑 **`MonthCalendar` + `MonthSwitcher` ortak takvime çıkarıldı** (`DutyCalendar` artık ince sarmalayıcı, eczane testleri hiç değişmedi) · 🔑 **`FilterChoiceChip` ortak filtre chip'i** (ilan `_FilterChip` + rehber `_CategoryChip` kopyaları silindi; rehberin acil vurgusu `accent` ile korundu; ikon **opsiyonel**) · **"Ücretsiz" filtresi** (`?isFree=`) · **kod modalında panoya kopyala** (`Clipboard`, yeni paket yok) · paylaş (etkinlik+kampanya) · **51 yeni test (toplam 473)** · `waitUntil` zaman aşımı 5→15 sn. 🐛 **ÜÇ GERÇEK HATA:** (1) 🔴 **`PagedFeedController` atılmış provider'ın `ref`'ine dokunuyordu** — `build()`'deki `Future.microtask(loadFirstPage)` ve `await` sonrası `state` yazımı *"Cannot use the Ref after it has been disposed"* üretiyordu; **altı sayfalı listeyi birden** ilgilendiriyordu, süit büyüyünce flaky test olarak ortaya çıktı → mikro-görev ve her `await` sonrası **`ref.mounted`** kontrolü; (2) **kod modalı açıkken buton arkada dönmeye devam ediyordu** (`await showModalBottomSheet` boyunca `loading:true`) → gösterge modal açılmadan önce kapanıyor; (3) **kampanya rozeti 1.4 yazı ölçeğinde 49 px taştı** (`Wrap` çocuğuna sınırlı genişlik verir) → `Flexible`+`ellipsis`; **aynı sınıf hatanın dördüncü tekrarı** (11.7/11.8/11.9). **Tuzaklar:** üç filtre chip'i 360 dp'ye sığmıyordu ("Ücretsiz" ekran dışında kalıyordu) → o şeritte `dense` + **ikonsuz** chip; canlıda **"% %25 indirim"** okunuyordu → ikon `local_offer`; widget testinde `initializeDateFormatting('tr_TR')` şart; `AppMoney.plain(12.5)` → "12,50". **Doğrulama (canlı, Android Pixel_9 + iPhone 17 + çalışan API, geçici veriyle):** yaklaşan liste **en yakın tarih başta** (1/3/10/26 Ağu), "Ücretsiz" 150 ₺'lik etkinliği eledi (4→3), "Geçmiş" iki geçmiş etkinliği soluk tarihle azalan sırada verdi, **pending etkinlik hiçbir yerde görünmedi**; takvimde 1/3/10/26 işaretli + bugün çerçeveli, 10'a dokununca "10 Ağustos Pazartesi · 20:30" → detay; kampanyada "Son 1 gün" rozeti, kod modalı açıldı ve **DB'de `code_view_count` 0→1 + `campaign_code_views` satırı**, **ikinci açış sayacı artırmadı**, kod panoya kopyalandı, kodsuz kampanyada buton yerine şerit; iOS'ta açık temada liste+takvim+kampanya doğru. `flutter analyze` **0**, `flutter test` **473/473** (4 kez üst üste), `dotnet test` **87/87**. Geçici veri (5 etkinlik + 2 kampanya + 1 kod görüntüleme) temizlendi → tablolar oturum öncesi hâlinde (3 etkinlik / 2 kampanya / 0 kod görüntüleme). **⏭️ SIRADAKİ: Faz 11.11 — Vefat + Taksi + Mekanlar.** Devralınanlar: `ContactActions` (taksi+mekan), `FilterChoiceChip`, `MonthCalendar`, `ref.mounted` korumalı `PagedFeedController`, `AdDraftStore` deseni (vefat bildirimi), `AdSubmissionService` (vefat fotoğrafı), `ensureSignedIn`, detay alt-rota deseni.
> Önceki: 1 Ağustos 2026 — **Faz 11.9 TAMAMLANDI: İlanlar Bölüm 2 — ilan verme + İlanlarım + Favorilerim. Mobil artık İÇERİK ÜRETİYOR** (11.6-11.8 yalnız okuyordu). Kod `mobile/lib/features/ads/` (+ `application/ad_submission_service.dart`, `data/ad_draft_store.dart`, `presentation/{ad_form_screen,my_ads_screen,favorites_screen}.dart`, `presentation/widgets/{ad_property_field,ad_image_picker,my_ad_card}.dart`, `core/utils/app_money.dart → plain`). **İlan ver** (`/ilan-ver`, kabuğun DIŞINDA tam ekran): **üç adımlı sihirbaz** Kategori → Bilgiler → Fotoğraflar & gönder; kategori kök→alt drill-in + "X (genel)"; **kategoriye özel dinamik alanlar** sunucudan gelen tanımdan üretiliyor (Text/Number/Select/MultiSelect/Boolean); çoklu görsel + **kapak seçimi**; özet kartı + moderasyon bilgisi. **İlanlarım** (`/profil/ilanlarim`, Profil sekmesinin İÇİNDE): statü şeridi, **red gerekçesi kırmızı kartta**, **performans sayaçları**, süre uyarısı, Düzenle/Sil/Uzat. **Favorilerim** (`/profil/favorilerim`): `isAvailable=false` soluk + metinli rozet, favoriden çıkarma **geri alınabilir**. **KARARLAR:** (1) 🔑 **üç adımlı sihirbaz** — kategoriye özel alanlar ancak kategori bilindikten sonra çekilebiliyor, tek sayfada form ortadan büyüyüp yazılanları kaydırırdı; düzenlemede kategori kilitli → 1. adım hiç çizilmez; (2) ⚠️ **düzenleme rotası `/ilan-ver`in ALT ROTASI DEĞİL, kardeşi (`/ilan-duzenle/:id`)** — go_router iç içe rotada **üst ekranı da kurar** (11.7 tuzağı) → arkada "yeni ilan" formu açılıp kategori isteği atıyor ve **taslak diyaloğunu düzenleme ekranının üstüne fırlatıyordu**; test "pending timer" ile yakaladı; (3) **ilan verme kabuğun dışında** (odaklanmış görev), **me-scoped listeler sekmenin içinde** (geri profile döner); (4) **"İlan ver" anonimde router'la Giriş'e ATMAZ** → `ensureSignedIn` daveti (rota yine `protectedPrefixes`'te); (5) 🔑 **kapak = ilk fotoğraf** (sunucu da böyle yapıyor, tek kural); (6) ⚠️ **düzenlemede kapak/sıra değişimi "yeniden bağlama" ile** — `UpdateMyAdCommand` yalnız ekle/sil biliyor ve yeni görselleri sona+`isCover=false` yazıyor, kapağı ancak "hiç kapak kalmadıysa" en düşük sıradakine veriyor → sıra değiştiyse mevcut görseller **fileId'leriyle** silinip yeni sırada ekleniyor; **sıra değişmediyse bu yola girilmez**; (7) **zorunlu alan denetimi istemcide de** (`AdSubmissionRules` aynası), sunucu yine reddederse mesaj ilgili alanın altına; (8) **boolean başlangıçta seçili değil** ("Hayır" ≠ "cevaplanmadı"), **seçeneksiz select hiç çizilmez**; (9) **uzatma yalnız approved/expired + hak varken açık**, kalan hak butonda (`Uzat (2)`); (10) **sil/uzat listeyi yerinde günceller**; (11) **yayında olmayan favorinin detayı açılmaz** (public uç 404 verirdi), listeden de düşürülmez; (12) ⚠️ **düzenleme ekranı `GET /v1/ads/{id}` çağırdığı için `view_count` 1 artar** — kabul edildi, görsel id'leri + property değerleri yalnız detayda var. ⭐PLANDIŞI: **taslak kaydı** (`AdDraftStore`; çıkışta "Taslağı sakla/Vazgeç/Devam et", açılışta **sorularak** geri yükleme, **görseller taslağa yazılmaz**, 7 günden eski taslak teklif edilmez) · **ilan performans kartı** (`MyAdDto`'nun zaten döndürdüğü 4 sayaç) · **süre uyarısı + uzat CTA** · **Profil satırında ilan sayısı rozeti** (ek istek yok, denetleyiciden türer) · **`AdSubmissionService`** (yükleme + sıra/kapak kararları ekransız, test edilebilir; **yükleme ilerlemesi**) · **`FavoriteAdsController.setFavorite(value:)`** · `AppMoney.plain` · `AdStatus` enum · **68 yeni test (toplam 432)**. 🐛 **ÜÇ GERÇEK HATA:** (1) **favori listesinde "çıkar" POST atıyordu** — ekran `toggle` çağırıyordu, `toggle` favori kimlik kümesine bakıyor, küme `ref.read` ile o an kurulduğundan boştu → yön ters; **durumu bilen ekran yönü kendi söylemeli** (`setFavorite`); (2) **`_FavoriteTile` meta satırı `RenderFlex` taşması** (dar sütun + `Wrap` sınırlı genişlik) → `Flexible`+`ellipsis`; ⚠️ **aynı sınıf hata 11.7 `PharmacyTile` ve 11.8 `AdCard`'da da çıkmıştı** — dar sütunda `Row` içindeki çıplak `Text` bu projenin tekrar eden tuzağı; (3) **zorunlu özellik boşken form en üste kaydırıyordu**, hata aşağıda kalıyordu → yukarı kaydırma yalnız üstteki alanlarda hata varsa. **Tuzaklar:** form uzun + `ListView` tembel → widget testinde yüzey `tester.view.physicalSize` ile yükseltildi; `MultipartFile.fromFile` gerçek dosya ister → servis testinde `Directory.systemTemp`; `find.text` **`EditableText`'i de eşler** (ipucu = değer ise iki eşleşme) → controller doğrudan okunmalı; sabit ipucu her sayısal alana uymuyor ("Kilometre: Örn. 2018") → sayısal property'de ipucu yok. **Doğrulama (canlı, Android Pixel_9 + iPhone 17 + çalışan API + admin panel):** Otomobil kategorisinde **3 fotoğraflı, 5 özellikli** ilan verildi → DB'de `pending` + `ad_images` 3 satır (kapak = kullanıcının seçtiği) + `ad_property_values` 5 satır, telefon `+905321110002` E.164; **panelde "Bekliyor"** göründü; düzenleme fiyatı 525.000→495.000 yaptı, kapağı taşıdı, bir fotoğrafı sildi → DB'de 2 görsel + yeni kapak + `pending`; **panelden reddedildi** → mobilde "Yayınlanmama gerekçesi" kırmızı kartta; uzatma → DB'de `+30 gün` / `extension_count=1`, buton `Uzat (2)`; silme → soft-delete + listeden düştü; favori ekle/çıkar/**geri al** DB'de doğrulandı; taslak sakla→geri yükle çalıştı; iOS'ta form/İlanlarım/boş durum açık temada doğru. `flutter analyze` **0**, `flutter test` **432/432**, `dotnet test` **83/83**. Geçici veri temizlendi (ilan + 3 görsel + 5 property + 2 favori + 1 uzatma + `uploads/`'taki 3 dosya silindi, uzatılan ilanın süresi geri alındı → tablolar oturum öncesi hâlinde). Backend'e **hiç dokunulmadı**. **⏭️ SIRADAKİ: Faz 11.10 — Etkinlikler + Kampanyalar.** Devralınanlar: `PagedFeedController`, `MonthSwitcher`/`DutyCalendar` (etkinlik takvimi), `AdDraftStore` deseni (11.11 vefat bildirimi), `AdSubmissionService` (görsel yükleme), `AdStatus` deseni (metinli durum rozeti), `ContactActions`.
> Önceki: 31 Temmuz 2026 (6. oturum) — **Faz 11.8 TAMAMLANDI: İlanlar Bölüm 1 (liste + detay). Uygulamanın en büyük modülü açıldı.** Kod `mobile/lib/features/ads/` (+ `core/utils/app_money.dart`, `core/utils/debouncer.dart`). **Liste** (`/ilanlar` — sekmenin kendisi): gecikmeli arama + **iki katmanlı kategori şeridi** + 4 sıralama chip'i + **fiyat aralığı** + sonsuz kaydırma + pull-to-refresh + "Toplam N ilan"; kart = kapak görseli/başlık/fiyat/göreli tarih/görüntülenme/**favori kalbi**. **Detay** (`/ilanlar/:id`): galeri (nokta göstergesi + "2/3" + **tam ekran görüntüleyici**), kategori/başlık/fiyat/tarih/görüntülenme, açıklama, **kategoriye özel özellikler tablosu**, satıcı kartı, yayın süresi + güvenlik uyarısı, üstte favori + paylaş, **altta sabit Ara / WhatsApp çubuğu**. **KARARLAR:** (1) **kartta mahalle yok** (plandan bilinçli sapma — `AdResponseDto` mahalle taşımıyor, `Ad` varlığında alan **hiç yok**; boş satır yerine tarih + görüntülenme); (2) 🔑 **kategori tek şerit, drill-in** — ⚠️ **sunucu filtresi TAM EŞLEŞME**, `?categoryId=<Araçlar>` "Otomobil"deki ilanları döndürmez, bu yüzden kök seçilince şerit içine iniyor (`[Tümü][Araçlar][Otomobil]…`), hangi chip vurguluysa filtre odur; `subCategoryCount=0` olan kökte ikinci istek atılmaz; (3) **favori durumu ayrı küme** — `AdDetailDto`'da `isFavorited` YOK, favori uçları yalnız "değişiklik oldu mu" döner → `GET /v1/users/me/favorites` bir kez okunup bellekte tutulur (`FavoriteAdsController`), liste+detay aynı kümeye bakar, kalp **iyimser** dolar, hata olursa geri alınır, **anonimde uca istek gitmez**; (4) **detay sekmenin İÇİNDE** (`/ilanlar/:id` = dalın alt rotası → alt sekme çubuğu kalır, geri liste konumunu korur; diğer modüllerin detayı kabuğun dışında); (5) **`view_count` yanıtı artıştan ÖNCEKİ değer** (her detay çağrısı sunucuda sayacı artırıyor) → +1 eklenmedi, provider gereksiz invalidate edilmiyor; (6) **sayaç uçları beklenmez, hatası yutulur** (arama gecikmesin); (7) **ters fiyat aralığı sessizce takas edilir**; (8) kategoriler patlarsa şerit hiç çizilmez (11.6/11.7 kararı). ⭐PLANDIŞI: **fiyat aralığı filtresi** (uç + panel destekliyordu, mobilde eksikti) · **`AppMoney`** (kuruş yalnız varsa; **fiyatsız ilan "0 ₺" DEĞİL "Fiyat belirtilmemiş"**; `parse` Türkçe binlik noktasını anlar: yalnız nokta + her gruptan sonra tam 3 hane → binlik) · **`Debouncer`** (arama sunucuda başlık+açıklamada koşuyor; canlıda **7 harf → 1 istek**) · **tam ekran galeri + `InteractiveViewer` yakınlaştırma** (yeni paket yok) · WhatsApp'a hazır mesaj · paylaş · **hub ızgarası düzeltmesi** (modül rotası bir **sekme** ise `push` değil `go` — yoksa kabuk üstüne kabuk yığılıyordu) · **61 yeni test (toplam 304)**. 🐛 **CANLI TESTİN YAKALADIĞI ÜÇ GERÇEK HATA:** (1) **"Filtreleri temizle" arama kutusunu temizlemiyordu** (filtre sıfırlanıyor, kutuda eski metin kalıyor) → `ref.listen` ile senkron; ⚠️ **aynı hata 11.7 Rehber ekranında da vardı**, o da düzeltildi, ikisi de regresyon testinde; (2) **tam ekran görüntüleyici tam ekran değildi** — dal Navigator'ına push edildiği için alt sekme çubuğu altta kalıyordu → `Navigator.of(context, rootNavigator: true)`; (3) **görüntüleyicide fotoğraflar arası geçilemiyordu** — `InteractiveViewer` her yatay sürüklemeyi yutuyor → `panEnabled` yalnız yakınlaştırılmışken (+ `NeverScrollableScrollPhysics`), ayrıca AppBar başlığı siyah zeminde koyu çıkıyordu (`foregroundColor` `titleTextStyle`'ı ezmiyor). **Tuzaklar:** yatay `ListView` **tembel** → ekran dışı chip hiç kurulmuyor (erişilebilirlik + test) → şeritler `SingleChildScrollView + Row`; **`pumpAndSettle` `Timer`'ı ilerletmez** → debounce testinde süre elle pump; **`AppNetworkImage` shimmer'ı sonsuz animasyon** → görselli ekranda `pumpAndSettle` kilitleniyor, sabit kare pump; `find.bySemanticsLabel` semantik ağaç kapalıyken 0 döner → ikon finder. **Doğrulama (canlı, Android Pixel_9 + iPhone 17 simülatörü + çalışan API, 25 geçici ilan + 3 görselli ilan):** liste/sıralama/arama/kategori drill-in (Araçlar→Otomobil) · fiyat aralığı (ters girilen 300.000–100.100.000 takas edildi) · sonsuz kaydırma 2. sayfa + "Toplam 29 ilan" · detayda DB'de **`view_count` 41→42** · favori → **`ad_favorites` satırı oluştu** + kalp listede de doldu · **Ara → çevirici açıldı + `phone_click_count` 0→1** · **WhatsApp → wa.me tarayıcıda açıldı + `whatsapp_click_count` 0→1** · boş durum + "Filtreleri temizle" · iOS'ta açık temada liste/detay/tam ekran galeri (kaydırma 1/3→2/3). `flutter analyze` **0**, `flutter test` **304/304**, `dotnet test` **83/83**. 🧪 **AYNI OTURUMDA TEST GÖZDEN GEÇİRMESİ (304 → 364, +60):** beş boşluk kapatıldı — (1) **`core/paging/paged_feed_test.dart`**: çekirdeğin **yarış durumu** (`_requestId`) hiç test edilmiyordu, oysa dört modül buna dayanıyor (geç dönen eski filtre/tazeleme/`loadMore` yanıtı listeyi ezmemeli); (2) **`core/utils/app_links_test.dart`**: dış uygulama URL'leri hiç doğrulanmıyordu — **hatalı numara normalleştirmesi yanlış kişinin WhatsApp sohbetini açar**; `url_launcher` platform kanalı sahtelenip URL yakalanıyor; (3) **`core/widgets/contact_actions_test.dart`**: "veri yoksa buton çizilmez" kuralının kendisi (11.11 buna dayanacak); (4) **`features/ads/ad_card_test.dart`**: uzun başlık / 7 haneli fiyat / **1.4 yazı ölçeği** / dar ekran; (5) **`ads_feed_controller_test.dart`** + yazı ölçeği sınırı + favori kümesinin çıkışta sıfırlanması. 🐛 **Gözden geçirmenin yakaladığı gerçek hata:** `AdCard` sağ sütunu **sabit `SizedBox(height:104)`** idi → 1.4 ölçekte **15 px dikey**, tarih+görüntülenme tek `Row`'da olduğu için dar ekranda **8.6 px yatay** `RenderFlex` taşması; 104 artık yalnız alt sınır (`ConstrainedBox(minHeight:)`), meta satırı **`Wrap`**. Canlıda uzun başlıklı ilanla doğrulandı. ⚠️ **Öğrenilen test kuralı:** provider testlerinde **sabit `Future.delayed` flaky** (tek dosyada yetiyor, tüm süit paralel koşarken yetmiyor) → `test/helpers/pump_app.dart`'a **`waitUntil(condition)`** eklendi; negatif iddialar sınırlı bekleme kullanır. Tam süit 3 kez üst üste koşturuldu. Geçici veri (25 ilan + 1 görselli ilan + 3 dosya + favori) ve `uploads/` görselleri temizlendi → tablolar oturum öncesi hâlinde (5 ilan, tüm sayaçlar 0, 0 görsel/favori/dosya). Backend'e **hiç dokunulmadı**. **⏭️ SIRADAKİ: Faz 11.9 — İlanlar Bölüm 2 (ilan verme + benim ilanlarım + favorilerim).** Devralınanlar: `AdsRepository`, kategori provider'ları, **`FavoriteAd` modeli tam** (Favorilerim ekranı doğrudan kullanacak), `AppMoney.parse`, `features/files/` çoklu yükleme, `AdGallery`, `ensureSignedIn` (⚠️ "İlan ver" ekranı `AppRoutes.protectedPrefixes`'e yazılmalı).
> Önceki: 31 Temmuz 2026 (5. oturum) — **Faz 11.7 TAMAMLANDI: Nöbetçi Eczane + Şehir Rehberi.** Kod `mobile/lib/features/pharmacies/` + `features/guide/` (+ 🔑 `core/paging/paged_feed.dart`, `core/widgets/contact_actions.dart`). **Eczane** (`/eczaneler` + `/:id`): iki sekme — Nöbetçi (bugünün nöbetçisi öne çıkan kart + **aylık nöbet takvimi ızgarası**: ay ileri-geri, nöbetli gün işaretli, bugün çerçeveli, güne dokununca o günün nöbetçisi) ve Eczaneler (aramalı sayfalı liste); detayda eczacı/adres/telefon/saatler + **"bu ayki nöbet günleri"** + paylaş. **Rehber** (`/rehber` + `/:id`): tek ekran — arama + kategori chip'leri (**birlikte** uygulanır) + sonsuz kaydırma + kartta **tek dokunuşla arama düğmesi**; detayda tüm iletişim satırları + `ContactActions` + paylaş. **KARARLAR:** (1) 🔑 **ortak sayfalama çekirdeği çıkarıldı** — 11.6'nın `AnnouncementFeedState` deseni `PagedFeedState<T,F>` + `PagedFeedController<T,F>` oldu (sayfalama/yarış/mükerrer eleme/filtre/2. sayfa hatası tek yerde); duyurular taşındı ve **22 testin hiçbiri değişmedi**, eczane + rehber listesi bedavaya geldi, **11.8 ilanlar da bunu kullanacak**; (2) **rehber tek ekran** (plandan bilinçli sapma: 6 kategori için ayrı ekran fazladan dokunuş; kategori+arama birlikte çalışır) ve **listede doğrudan arama düğmesi** (rehberin işi "numarayı bul, ara"; telefonsuz kayıtta düğme yok); (3) **takvim ızgara, liste değil** (bakarak cevaplanan soru), **nöbetsiz gün dokunulabilir değil**, hafta Pazartesi'den başlar; (4) ⚠️ **`dutyDate` saat dilimi KAYDIRILMAZ** — sunucu zaten "Türkiye günü, 00:00 UTC" yazıyor (`TurkeyClock`), `dayKey` ham UTC'den üretilir; (5) **nöbet saatleri metin** (`"19:00"`), gece yarısını aşan nöbet tespit edilip **"ertesi gün"** notu yazılır (01:00'de eczane arayan için kritik); (6) **detaydaki "bu ayki nöbet günleri" EK UÇ İSTEMEZ** (takvimin aylık listesi süzülüyor, aynı önbellek; takvim patlarsa bölüm sessizce gizlenir); (7) kategori listesi patlarsa filtre şeridi hiç çizilmez (11.6 kararının aynısı). ⭐PLANDIŞI: **`ContactActions` + `InfoRow`** (Ara/Yol tarifi/Web/E-posta tek bileşende; veri yoksa buton çizilmez, dış uygulama açılamazsa şerit mesajı; koordinat yoksa **adres metniyle** harita araması — **11.11 taksi+mekanlar doğrudan kullanacak**) · `DutyCalendar`+`MonthSwitcher` (11.10 etkinlik takvimine hazır zemin) · `PharmacyTile`/`GuideItemTile` · kategori slug'ı → Material ikon (yeni paket yok; sunucunun icon/color alanları seed'de boş) · Acil Numaralar chip'i vurgulu · **33 yeni test (toplam 244)**. 🐛 **TESTİN YAKALADIĞI GERÇEK HATA:** `PharmacyTile` çalışma saati satırı `Expanded` değildi → uzun metinle (**"Nöbet ertesi gün 09:00'a kadar sürer"**) `RenderFlex overflowed by 222 pixels`; canlıda kısa metinle fark edilmezdi. **Tuzaklar:** varsayılan widget-test yüzeyi **800x600** → takvim "off-screen" sayılıp `tap` reddediliyordu, çözüm `tester.view.physicalSize` ile gerçek telefon yüzeyi (kaydırma jimnastiği bitti); yatay chip şeridi tembel → testte dokunulacak kategori `displayOrder` ile başa alınmalı; **iç içe rota (`/eczaneler/:id`) ALT ekranı da kurar** → liste istekleri arkada başlar, `pumpAndSettle` sonrası bir kare daha gerekir (yoksa "pending timer"). **Doğrulama (canlı, Android Pixel_9 + çalışan API, geçici nöbet verisiyle):** bugünün nöbetçisi doğru ("Şifa Eczanesi · 19:00 - 09:00") ve hub şeridine düştü · takvimde 3/25/28/31 işaretli, 31 (bugün) çerçeveli, 25'e dokununca "25 Temmuz Cumartesi → Merkez Eczanesi + *Nöbet ertesi gün 09:00'a kadar sürer*" · eczane detayında "Bu ayki nöbet günleri" 3 Tem + 25 Tem · rehberde 6 kategori + kayıtlar, "hastane" araması 1 kayıt, detayda Ara/Yol tarifi. `flutter analyze` **0**, `flutter test` **244/244**, `dotnet test` **83/83**, **iOS simülatör derlemesi geçti**. Geçici nöbet kayıtları (`source='gecici-test'`) ve `uploads/` artefaktları temizlendi; backend'e **hiç dokunulmadı**. 🔧 **DÜZELTME — iOS simülatörü ARTIK SÜRÜLEBİLİYOR** (aynı oturumda kullanıcının itirazı üzerine teşhis edildi, commit `8b949bd`, araç `mobile/tool/ios_sim.sh`): önceki oturumlarda "erişilebilirlik izni yok" diye not düşülmüştü — **yanlış teşhis, izin zaten vardı.** Gerçek iki sebep: (1) **Simulator penceresi odakta değilken AX ağacından kayboluyor** (`-1719 Geçersiz dizin`); gerçek izin hatası **`-1743`**, daha önce görülen `-25204` ise `kAXErrorCannotComplete` — ikisi de izinle ilgisiz → her komuttan önce `activate` + kısa bekleme; (2) **koordinat eşlemesinde pencere kutusu KULLANILAMAZ** (başlık çubuğu + kenar boşluğu içeriyor) → doğru referans `first UI element of window 1 whose role is "AXGroup"` (cihaz ekranı), screenshot piksel boyutuyla oranlanır. Komutlar: `check` / `shot` / `tap <x> <y>` (**screenshot koordinatı birebir**) / `text` / `key return|escape|delete`. iPhone 17'de 11.7 ekranlarıyla doğrulandı: sekme değiştirme, arama kutusuna "savrun" yazma → liste süzüldü, detay, geri butonu. **Kaydırma da eklendi** (`swipe`): System Events sürükleme üretemediği için **`cliclick`** kuruldu (brew, ~160 KB tek binary; `pyobjc/Quartz` ~30-40 MB + venv gerektirdiğinden seçilmedi) — ara adımlarla sürüklüyor, tek sıçrayışlı sürükleme bazı listelerde hiç hareket ettirmiyor; canlı doğrulandı. ⚠️ Kalan tek sınır: etikete göre dokunma (`entire contents` boş dönüyor). Belge `mobile/README.md` "Canlı doğrulama" (Android `adb` komutları da orada). **⏭️ SIRADAKİ: Faz 11.8 — İlanlar Bölüm 1 (liste + detay).** Devralınanlar: `PagedFeedController` (liste+filtre+sonsuz kaydırma hazır), `ContactActions`, `AppShare`, detay alt-rota deseni, `ready` bayrağıyla modül kaydı.
> Önceki: 31 Temmuz 2026 (4. oturum) — **Faz 11.6 TAMAMLANDI: Duyurular + Elektrik Kesintileri. Mobilde ilk GERÇEK içerik modülleri açıldı** (11.1-11.5 altyapı/hesap işleriydi). Kod `mobile/lib/features/announcements/` + `features/power_outages/` (+ `core/utils/app_share.dart`). **Duyurular** (`/duyurular`): sayfalı liste + **sonsuz kaydırma** + tür filtresi chip'leri (`/types`) + pull-to-refresh + liste sonunda "Toplam N duyuru"; detay (`/duyurular/:id`): yüklendiğinde `POST /{id}/view`, dış bağlantıda `POST /{id}/click` sonra tarayıcı, öncelik şeridi/tür/tarih/gövde/konum kartı/kaynak/paylaş. **Kesintiler** (`/kesintiler` + `/:id`): Güncel/Geçmiş sekmesi (sayı rozetli) · **Şu an sürüyor / Planlanan** başlıkları · **30 sn'de bir tazelenen geri sayım** ("Bitmesine 1 sa 18 dk" / "4 sa 58 dk sonra başlıyor") · **"Sadece \<mahallem\>" filtresi** · detayda başlangıç/bitiş/süre/sebep + paylaş. **KARARLAR:** (1) **sayfalı liste `AsyncValue` değil kendi durumu** (`AnnouncementFeedState`) — sonsuz kaydırmada üç yükleme hâli var ve **ikinci sayfa hatası okunan içeriği silmemeli** (liste kalır, altta "Devamını yükle"); yarış durumu `_requestId` ile, sayfalar arası mükerrer kayıt id'yle eleniyor; (2) **tür filtresi aynı denetleyicide** (liste sıfırlayan işlem), aynı türe tekrar dokunmak filtreyi kaldırır; (3) 🔑 **hub kendi kesinti isteğini ATMIYOR** — `relevantOutagesProvider` artık `allPowerOutagesProvider`'dan türüyor (uç zaten tek istekte tüm kayıtları döndürüyor) → hub'dan modüle girmek ikinci ağ isteği doğurmuyor, `refreshHome` kaynağı tazeliyor; (4) **kesinti gruplaması/filtresi tamamen istemcide** (`PowerOutageGroups.from`; uç sayfalamıyor+tarih filtrelemiyor, 10.x'te bilinçli donduruldu); (5) ⭐ **mahalle filtresi ŞEHİR GENELİNİ elemez** (mahallesi boş kayıt herkesi ilgilendirir) ve gizlenen sayı ekranda yazılır → kullanıcı listeyi boş görüp "veri yok" sanmaz; eşleşme **ad üzerinden** (uç mahalle id'si döndürmüyor), harf/boşluk duyarsız; (6) **tür renginin sınırlı kullanımı** — sunucunun hex'i yalnız seçili OLMAYAN chip'in ikon tonunda, seçili chip tamamen tema birincil rengi (yönetici açık renk seçse de okunabilirlik+koyu tema bozulmaz); FontAwesome sınıfı Material ikonuna eşleniyor, bilinmeyen ad nötr ikona düşüyor (yeni paket YOK); (7) **görüntülenme yalnız başarılı yüklemeden sonra** sayılır (silinmiş duyuru istatistiği kirletmesin), tıklama sayacı bağlantıyı bekletmez; (8) **tür listesi patlarsa filtre şeridi hiç çizilmez** ("işlevsiz buton yok"). ⭐PLANDIŞI: **`share_plus` + `core/utils/app_share.dart`** (Kadirli'de bilgi WhatsApp gruplarından yayılıyor → duyuru/kesinti tek dokunuşla paylaşılır; iPad popover çapası `originOf`; **11.8+ ilan/etkinlik/vefat paylaşımı bunu kullanacak**) · **`AppDate.range` + `AppDate.duration`** (⚠️ gün ayrımı **Kadirli saatine** göre — UTC'de farklı günde olan iki an aynı güne düşebiliyor, teste bağlandı; süre **yukarı yuvarlanır**, "0 dakika kaldı" yazan sayaç bozuk görünür) · **detay rotaları ALT ROTA** (`/duyurular/:id`, `/kesintiler/:id`) + `AppRoutes.announcementDetail/powerOutageDetail` üreteçleri → **11.13 push deep-link hedefi hazır** · hub vitrini artık doğrudan detaya gidiyor · `PowerOutageTile`/`AnnouncementTypeFilter` · liste ekranlarında boş/hata durumları da **kaydırılabilir** (yoksa pull-to-refresh ölür) · **51 yeni test (toplam 211)**. **Doğrulama (canlı, Android Pixel_9 + çalışan API, geçici veriyle):** 27 duyuru iki sayfada sonsuz kaydırmayla yüklendi ("Toplam 27 duyuru") · tür filtresi `?typeId=` gönderdi · detay açılınca DB'de **`view_count` 0→1**, "Bağlantıyı aç" ile **`click_count` 0→1** · kesintide Güncel (3)/Geçmiş (2), süren kırmızı geri sayımlı · mahalle filtresi açılınca yalnız şehir geneli kaldı + "4 kesinti mahalle filtresi yüzünden gizli." · paylaşım sayfası Kadirli saatiyle doğru metni verdi. `flutter analyze` **0**, `flutter test` **211/211**, `dotnet test` **83/83**, **iOS simülatör derlemesi geçti** (yeni `share_plus` pod'u sorunsuz, hub iOS'ta göründü; ⚠️ simülatörde programatik dokunma hâlâ yok → etkileşim doğrulaması Android'de). **Tuzaklar:** `app_modules_test`/`home_screen_test` "yakında" ekranını doğruluyordu → modül `ready=true` olunca kırıldı (**iyi işaret**: kayıt↔ekran eşleşmesi gerçekten denetleniyor; test artık `ready` bayrağına göre iki ayrı iddia kuruyor); kart rozeti bölüm başlığıyla birebir aynıydı → "Şu an sürüyor" rozeti "Sürüyor"a kısaldı. Geçici veri (24 duyuru + 3 kesinti + announcement_views satırı) ve curl denemelerimin bıraktığı sayaçlar temizlendi → tablolar oturum öncesi hâlinde (3 duyuru / 2 kesinti / sayaçlar 0). Backend'e **hiç dokunulmadı**. **⏭️ SIRADAKİ: Faz 11.7 — Nöbetçi Eczane + Şehir Rehberi.** Devralınanlar: `AppShare`, `AppDate.range/duration`, sonsuz kaydırma deseni (`AnnouncementFeedState`), `ready` bayrağıyla modül kaydı, detay alt-rota deseni.
> Önceki: 31 Temmuz 2026 (3. oturum) — **DENETİM DÜZELTME OTURUMU 2/2 BİTTİ → DENETİM LİSTESİ TAMAMEN KAPANDI.** (commit'ler `a5d296c` + `017fe5d`; 1/2 aynı gün `c598b9c`). **(1) 🔴 Panelde çifte hata/başarı balonu — CANLIDA DOĞRULANDI:** ASP.NET Core'da **TempData key'leri HARF DUYARSIZ** (`TempDataDictionary` `OrdinalIgnoreCase`); `_Layout` `TempData["ok"]/["error"]`, 24 view ayrıca `["Success"]/["Error"]` basıyordu → aynı kayıt **iki kez** ekrana geliyordu. Kanıt: geçersiz şikayet statüsü POST'undan sonra "Geçersiz durum." metni 2 kez basılıyordu, düzeltmeden sonra 1. Balonların **TEK yeri `_Layout`** (ikonlu, `is string` desenli); 24 view'dan **43 yerel blok** kaldırıldı (brace eşleştirmeli silme; hiçbir view TempData'yı başka amaçla kullanmıyordu — tarandı); controller key'leri standartlaştı (`SuccessMessage`→`Success` ×3, `ErrorMessage`→`Error` ×3, `ok`→`Success` ×1; kalan yalnız **Error 90 / Success 65**); 155 atamanın tamamı string üretiyor → `is string` mesajı yutmuyor. **(2) Kalan sayfalamalar:** **`UsersAdmin`** — denetimin KAÇIRDIĞI madde; `Index` filtresiz `.ToListAsync()` ile TÜM users tablosunu çekiyordu (en hızlı büyüyecek tablo) ve sayfalama yoktu; **`GetUsersQuery` arama+sayfalamayı zaten sağlıyordu** (Admin API kullanıyor), panel ondan sapmıştı (Faz 9.4 inline-drift) → artık query kullanılıyor, `UserListItemDto`'ya panelin gösterdiği `BanReason`/`BannedAt`/`ProfilePhotoUrl` eklendi (admin-only, additive); ⭐ **arama kutusu ÖLÜYDÜ** (input'un `name`'i, formun `action`'ı yoktu → "Ara" hiçbir şey yapmıyordu) artık `?search=`'e bağlı. **`AnnouncementsAdmin`** 10.8'den kalma `Limit=200` tek-sayfa okumasından sayfalı okumaya döndü. **`PowerOutagesAdmin`** sayfalama **BİLİNÇLİ olarak bellekte** — `GetPowerOutagesQuery` tarih filtresiz TÜM kayıtları döner ve **mobil (Faz 11.4) süren/planlı ayrımını istemcide bu tam listeye bakarak yapar**; sorguyu `PagedResult`'a çevirmek public kontratı KIRARDI, panelin sorunu 1000 satırı ekrana basmaktı. **(3) `AdsAdmin` filtre çubuğu:** sorgu kategori/min-max fiyat/arama/sıralamayı baştan destekliyordu, panelde girecek alan yoktu → form eklendi (+`LoadCategoriesAsync` + `ViewBag.Query` ile değerler forma geri yazılır, koşullu "Temizle"); **`Status` filtresi bilinçli EKLENMEDİ** (`QueryAdDto`'da yok, kontrat donduruldu). ⚠️ **RAZOR TUZAĞI: `<option selected="@(...)">` ifadesi KESİN bool olmalı** — kategori listesi `dynamic` üzerinden gezilirse Razor koşullu öznitelik silmesini yapamaz, `selected="True"` basar ve **TÜM seçenekler işaretli** görünür; somut `AdCategoryAdminDto` + yerel `bool` değişken. **Doğrulama (canlı, admin oturumu, geçici veriyle):** çift balon 2→1 ve başarı balonu 1; Users/Announcements/PowerOutages sayfa1=20 sayfa2=5 ortak 0; `UsersAdmin?search=` filtreliyor ve sayfa 2 linki search'ü koruyor; users toplamı 33 (35 satır − 2 soft-silinmiş → global filtre doğru); 25 panel sayfası 200; Ads filtreleri tek tek doğru (search/minPrice/maxPrice/price_asc/price_desc/categoryId), `selected` içeren option TAM 1, "Temizle" yalnız filtre varken; **filtre+sayfalama birlikte** sayfa 2 linki hem `categoryId` hem `sort` koruyor. `dotnet test` **83/83**. Geçici veri (25 kullanıcı + 25 kesinti + 25 duyuru + 25 ilan + ban) ve `uploads/` artefaktları temizlendi, tablolar orijinal sayılara döndü (ads 5 / users 10 / announcements 3 / power_outages 2). **⏭️ SIRADAKİ: Faz 11.6 — Duyurular + Elektrik Kesintileri.** Mobil kodunda bu iki oturumda HİÇBİR değişiklik yapılmadı. **Denetimden ERTELENENLER (B):** Docker'da API/Web servisi + `uploads` volume (⚠️ **Dockerfile bile yok** → 11.15 yayın), SMS/FCM gerçek sağlayıcı bağlama (dış hesap gerekir → 11.13/11.15). **REDDEDİLEN (C):** "19+ modül için unit test yok" — gerekçe aşağıda (1/2 kaydında).
> Önceki: 31 Temmuz 2026 (2. oturum) — **DENETİM DÜZELTME OTURUMU 1/2 (Faz 11.6'ya ARA VERİLDİ, kod yazımı Faz 11'de değil backend/panelde).** Kullanıcı projeyi Gemini CLI'ye denetletti; bulgular tek tek kodda doğrulanıp **A (yap) / B (ertele) / C (reddet)** diye ayrıldı, kota yarım olduğu için 2 oturuma bölündü. **BU OTURUMDA YAPILAN (commit `c598b9c`):** (1) 🔴 **Panel sayfalama boşluğu — denetimin bulduğundan GENİŞ:** 8 Index view'i `PagedResult`'a bağlıyken sayfalama UI'ı **hiç yoktu** (Complaints/Pharmacies/Transport/Campaigns/Guide/Taxi/Places/Events) → **20. kayıttan sonrasına panelden erişilemiyordu**; yeni ortak **`Views/Shared/_Pagination.cshtml` + `Models/PaginationViewModel`** eklendi, bağlantılar **mevcut query string'i KORUYARAK** yalnız `page`'i değiştirir (tüm Index'ler sayfayı ya `[FromQuery] int page` ya DTO'nun `Page` alanıyla alır; query string bağlama harf duyarsız → tek ad yeter); mevcut 4 blok da partial'a taşındı — **AdsAdmin `href="?page=N"` hardcoded'dı** (filtre 2. sayfada kaybolurdu), **DeathsAdmin yalnız `Search` koruyordu** (Date/Status kaybolurdu), Businesses/Staff doğruydu (tutarlılık için). `From()` null + `PageSize=0`'a karşı korumalı (`TotalPages` sıfıra bölerdi), numaralar ≤7 pencerelenir. ⚠️ **RAZOR TUZAĞI: döngü değişkeni `page` OLAMAZ** — satır içi `@page` sayfa direktifi sanılır, dosya Razor Page'e çevrilir ve `Context`/`Model` kaybolur (6 derleme hatası bundandı). (2) 🔴 **Hangfire dashboard korumasızdı (10.14/(2) KAPANDI):** yeni `HangfireDashboardAuthorizationFilter` — admin/super_admin rolü geçer; değilse **Basic auth** (`Hangfire:Dashboard:Username/Password`, sabit süreli karşılaştırma); **kimlik bilgisi yapılandırılmamışsa yalnız gerçekten yerel istek** (geliştirme davranışı korundu). ⚠️ Hangfire'ın "yalnız yerel" varsayılanı **reverse-proxy arkasında çöker** (her istek localhost'tan gelir) — prod'da anahtarlar DOLDURULMALI. (3) **Test borcu:** `UnitTest1.cs` (boş şablon) silindi; `VerifyOtpCommandHandlerTests` yarımdı (assertion yerine yorum satırı) → **8 teste tamamlandı**; plandışı **`Unit/TestAsyncQueryable.cs`** (mock'lanan `IRepository.Query()` üzerinde EF async LINQ uzantıları çalışsın diye bellek-içi async sağlayıcı — ⚠️ `IgnoreQueryFilters()` burada **no-op**, soft-delete filtresi Moq `SetupSequence` ile modellenir) + `HangfireDashboardAuthorizationFilterTests` **12 test**. **`dotnet test` 65 → 83/83.** **Canlı doğrulama:** panelde 25 geçici şikayetle `?status=pending` 26 kayıt → sayfa 1'de 20 + "Sonraki" **filtreyi koruyor**, sayfa 2'de 6 kayıt, iki sayfada ortak kayıt yok; dokunulan 12 Index 200; hangfire kimlik bilgisi yapılandırılınca **yerel istek dahi 401**+`WWW-Authenticate`, yanlış parola 401, doğru kimlik 200. Geçici veri + `uploads/` artefaktları temizlendi (şikayetler orijinal 1 pending + 1 in_progress hâline döndü). **⏭️ DENETİM OTURUMU 2/2 (kota sıfırlanınca):** (a) **TempData çift mesaj** — `_Layout` `TempData["ok"]/["error"]` basıyor, **25 view** ayrıca `TempData["Success"]/["Error"]` basıyor; controller'larda 5 farklı key (`Error`×87, `Success`×61, `SuccessMessage`×3, `ErrorMessage`×3, `ok`×1) → key standardizasyonu + mesaj YALNIZ `_Layout`'ta (⚠️ **uygulamadan önce canlı panelde çift balonun gerçekten çıktığı doğrulanacak** — iddia "TempData key'leri harf duyarsız"a dayanıyor, bu oturumda doğrulanmadı); (b) **UsersAdmin/PowerOutages/Announcements sayfalaması** — ⚠️ denetim `UsersAdmin`'i **kaçırmış**: `Index` tüm users tablosunu filtresiz `ToListAsync()` ile çekiyor (en hızlı büyüyecek tablo; PowerOutages'tan ciddi), Announcements `Limit=200`; bunlar yeni query parametresi ister; (c) opsiyonel AdsAdmin filtre UI'ı (backend'de kategori/min-max fiyat/arama/sort var, panelde kutucuk yok). **ERTELENDİ (B):** Docker'da API/Web servisi + `uploads` volume (⚠️ **Dockerfile bile yok** → 11.15 yayın), SMS/FCM gerçek sağlayıcı bağlama (dış hesap gerekir → 11.13/11.15). **REDDEDİLDİ (C):** "19+ modül için unit test yok" — handler'ların çoğu ince CRUD; mock'layıp unit test yazmak mock'un doğruluğunu test eder, davranışı değil. Projenin **entegrasyon-ağırlıklı** stratejisi (gerçek DB + gerçek pipeline) bu mimaride daha güçlü güvence; 3-4 oturum maliyetine karşılık yeni bug bulma ihtimali düşük. **Faz 11.6 (Duyurular + Elektrik Kesintileri) hâlâ sıradaki geliştirme fazı; mobil kodunda bu oturumda HİÇBİR değişiklik yapılmadı.**
> Önceki: 31 Temmuz 2026 — **Faz 11.5 TAMAMLANDI: Ayarlar/Kontrol + Profil. Kullanıcı artık kendi hesabını yönetiyor.** Kod `mobile/lib/features/profile/` (+ `features/files/`, `features/settings/`, `features/auth/data/models/notification_preferences.dart`, `core/widgets/user_avatar.dart`, `core/config/app_info.dart`). **Ayarlar (kontrol merkezi):** Hesap özeti + "Profili düzenle" · **6 bildirim anahtarı** · tema · Hakkında (**sürüm `package_info_plus`**) + Şikayet kısayolu · Hesap işlemleri (Çıkış + **Hesabı sil**) · Geliştirici. Misafirde bildirim/hesap bölümleri hiç çizilmiyor. **Profil düzenleme** (`/profil/duzenle`, `PATCH /v1/users/me`): kullanıcı adı/mahalle/yaş/fotoğraf; **yalnız değişen alan gönderilir**, değişiklik yoksa istek atılmaz; fotoğraf `image_picker` → `POST /v1/files/upload` → id → PATCH (**yükleme kaydederken yapılır** → vazgeçilirse yetim dosya yok). **KARARLAR:** (1) **30 gün kısıtı istemcide önden gösterilir** — `CurrentUser.canChangeUsername/DaysLeft` (sabit 30, sunucu sabitiyle aynı; kalan süre yukarı yuvarlanır), alan kilitlenir + "X gün sonra…"; sunucu yine de reddederse `USERNAME_CHANGE_LIMIT`/`NEIGHBORHOOD_CHANGE_LIMIT` **koduna** göre mesaj ilgili alanın altına düşer; (2) **bildirim tercihlerinin tek kaynağı oturum kullanıcısı** — controller kendi kopyasını tutmaz, `AuthController.applyProfile` ile `CurrentUser`'ı günceller; anahtar **iyimser** değişir, hata olursa geri alınır + sebep gösterilir, yanıttaki tüm tercihler senkronlanır; (3) **PATCH yanıtı = güncel profil** → ek `GET /v1/users/me` yok; (4) **hesap silme diyalog değil ayrı ekran** (mağaza şartı: bulunabilir + ne olacağı yazılı), yönetici hesabında buton baştan kapalı, silmeden sonra `logout` ucu çağrılmaz (hesap pasif; refresh token gövdede iptal edilir). ⭐PLANDIŞI: **`UserAvatar`/`UserIdentityRow`** (baş harfte Türkçe `i`→`İ`) · **`features/files/` ortak yükleme repository'si** (11.9 ilan görselleri + 11.11 vefat fotoğrafı bunu kullanacak) · **`package_info_plus` + `core/config/app_info.dart`** · `SectionHeader.subtitle` · **`AppRoutes.protectedPrefixes` ilk kez dolu** (`/profil/duzenle`, `/ayarlar/hesabi-sil`; ⚠️ `startsWith` → `/profil` sekmesi takılmaz) · **40 yeni test (toplam 160)**. 🐛 **CANLI TESTTE YAKALANAN GERÇEK HATA:** `context.push` ile açılan ekran **router redirect'inin ÜSTÜNDE kalıyor** → (1) kaydettikten sonra ekran kapanmıyordu, (2) **hesap silinince sonsuz spinner** (kullanıcı kilitleniyordu), (3) ⚠️ **11.3'ten beri var olan hata: kayıtlı kullanıcı giriş yapınca boşalmış kod ekranında sıkışıyordu** (yeni kullanıcıda fark edilmemiş). Desen: durum değişiminden **bir kare sonra** `addPostFrameCallback` içinde `context.pop()`; oturum kapandıysa `context.go(AppRoutes.home)` (karar yine router'da). Üçü de regresyon testine bağlandı — eski testler "ekran üstte kaldı mı" diye sormadığı için göremiyordu. Diğer tuzaklar: `DropdownButtonFormField.helperText` varsayılan 1 satır (kesiliyordu); mahalle adına " Mahallesi" eklemek yanlış ("Yenimahalle Mahallesi") → ad + 📍 ikon; `MapEntry` yapısal eşitlik taşımaz. **Doğrulama (canlı, Pixel_9 + çalışan API):** mahalle değişti→DB'de `neighborhood_last_changed_at` doldu→alan anında kilitlendi; bildirim anahtarı DB'ye yazıldı; **uçak modunda** anahtar geri alındı + çevrimdışı şeridi; profil fotoğrafı yüklendi (`/uploads/…`) ve kaldırıldı; **hesap silme uçtan uca** (uygulamadan yeni hesap açıldı → silindi → DB'de `del…` anonimleştirme + `is_active=false` → Giriş ekranı → **aynı numarayla yeniden kayıt olundu**). `flutter analyze` 0, `flutter test` **160/160**, `dotnet test` **65/65**, **iOS simülatör derlemesi geçti** (yeni pod sorunsuz). Test kalıntıları temizlendi (yüklenen dosya + files satırı silindi, aysedmr'ın mahallesi/tercihleri geri alındı). **⏭️ SIRADAKİ: Faz 11.6 — Duyurular + Elektrik Kesintileri.**
> Önceki: 30 Temmuz 2026 (2. oturum) — **Faz 11.4 TAMAMLANDI: uygulama kabuğu + Ana Sayfa (Hub). Mobil artık GEZİLEBİLİR bir uygulama.** Kod `mobile/lib/core/router/app_shell.dart` + `core/navigation/app_modules.dart` + `features/home/` + `features/{settings,profile,notifications,announcements,pharmacies,power_outages,ads,common}/`. **Kabuk:** `StatefulShellRoute.indexedStack` 4 sekme (Ana Sayfa / İlanlar / Bildirim[rozet] / Profil), her dalın kendi Navigator'ı → durum+kaydırma korunur, aynı sekmeye tekrar dokunmak kökene döner; **modül ekranları kabuğun DIŞINDA** (hub→modül "içeri girmek", geri hub'a döner). **Hub:** saate göre selamlama (Günaydın/İyi günler/İyi akşamlar/İyi geceler + ad, Kadirli saati) + sağ üst ⚙️→Ayarlar · **acil şerit** "ŞU AN KADİRLİ" (nöbetçi eczane `on-duty` + kesinti `power-outages`; iki satır **bağımsız** yükleniyor/boş/dolu/hata, dokununca modüle gider, hatada satır tekrar dener) · **12 modüllük ızgara** · son 3 duyuru + "Tümü" · pull-to-refresh **4 kaynağı** (3 hub isteği + rozet) birden tazeler. **KARARLAR:** (1) **sekmeler `protectedPrefixes`'e YAZILMADI** (plandan bilinçli sapma) — misafiri router'la giriş ekranına atmak kabuğu kapatıyor ve "misafir gezinme birinci sınıf" kararıyla çelişiyordu; Bildirim/Profil sekmesi **içinde** `SignInPrompt` daveti gösteriyor, mekanizma 11.9 "ilan ver" gibi sekme dışı korumalı ekranlar için duruyor; (2) **modül kaydı tek liste** `kAppModules` (id/etiket/ikon/rota/**hangi faz**/özet/**bağlanacağı uçlar**) → ızgara+rotalar+"yakında" ekranları buradan üretilir, "işlevsiz buton yok" şartı **test edilebilir** oldu; (3) **hub üç ayrı provider** (tek "hub isteği" değil — biri patlarsa diğerleri görünür), `autoDispose` yok → sekme geçişi yeniden istek atmaz; (4) **kesinti filtresi istemcide** (`GET /v1/power-outages` tarih filtresiz TÜM kayıtları döner → `PowerOutage.isActive/isUpcoming/isRelevant`, süren=danger/planlı=vurgulu/yok=sakin); (5) **rozet anonimde istek atmaz** (uç `[A]`), `unreadCount` sayfalı gövdenin İÇİNDEN okunur (10.10 kontrat özelliği), `limit=1`. ⭐PLANDIŞI: **`ModulePlaceholderScreen`** (12 modülün gerçek "yakında" ekranı + debug'da uç listesi → ölü buton yok, yaşayan yapılacaklar panosu) · **`SettingsScreen` iskeleti** `/ayarlar` (⚙️ çalışsın diye; Ana Sayfa'nın geçici Hesap kartı + tema + dev kısayolları buraya taşındı, 11.5 üstüne inşa edecek) · **`ProfileScreen` iskeleti** · **`apiRetry`** (⚠️ **Riverpod 3 hatalı provider'ları sınırsız otomatik yeniden deniyor** → 404/401/400'de boşuna istek + testlerde sönmeyen timer; artık yalnız bağlantı/timeout/5xx/429'da ≤2 tekrar, 429'da `Retry-After`) · **`AppNetworkImage`** (URL mutlaklaştırma + skeleton + nötr fallback, 11.6+ standardı) · **`AnnouncementTile`** (öncelik şeridi + **metinli** Acil/Önemli etiketi — renk tek başına yetmez) · **`SignInPrompt`** · `homeStubs()` test yardımcısı · **32 yeni test**. 🐛 **DÜZELTİLEN GERÇEK HATA:** `SkeletonCardList` başka bir kaydırılabilir alanın içinde "unbounded height" ile patlıyordu (hub'ın duyuru vitrini **yükleniyor** durumuna girdiği an ekran çökerdi) → `shrinkWrap`+`padding` parametreleri. Diğer tuzaklar: `ListView` tembel kurulumu yüzünden vitrin provider'ı hiç tetiklenmiyordu (HomeScreen artık onu da izliyor); Riverpod 3'te `valueOrNull` yok → `.value`; canlı kontrolde Kampanya ikonu İlanlar'la aynı görünüyordu → bilet ikonu. **Doğrulama (canlı, Android Pixel_9 + çalışan API):** şeritte gerçek nöbetçi eczane + süren kesinti kırmızı; nöbet/kesinti yokken sakin metin; 12 kart kendi ekranını açıyor; sekme geçişi yeniden istek atmıyor; giriş sonrası selamlama kişiselleşiyor (`aysedmr`); DB'ye eklenen 2 okunmamış bildirim rozette turuncu göründü; misafir Bildirim/Profil sekmesinde davet gördü; ⚙️→Ayarlar→Koyu tema anında değişti. `flutter analyze` 0, `flutter test` **120/120**. 🍎 **iOS İLK KEZ DENENDİ** (kullanıcı Xcode+simülatör kurdu; `xcode-select` etkin; CocoaPods'u **`brew install cocoapods`** ile ben kurdum — sudo gerekmedi): `pod install` geçti, Xcode derlemesi + iPhone 17 simülatörü sonucu Progress.md 11.4 iOS notunda. **⏭️ SIRADAKİ: Faz 11.5 — Ayarlar/Kontrol + Profil (`users/me`).** Devralınanlar: `SettingsScreen`/`ProfileScreen` iskeletleri (bölümler yerinde, içerik doldurulacak), `AppNetworkImage` (profil fotoğrafı), `apiRetry`, `homeStubs()`, `kAppModules`.
> Önceki: 30 Temmuz 2026 — **Faz 11.3 TAMAMLANDI: kimlik doğrulama akışı uçtan uca çalışıyor. Mobil artık GERÇEK oturum açıyor.** Kod `mobile/lib/features/auth/` (+ `features/lookups/`, `features/notifications/data/fcm_token_service.dart`). **Akış:** Splash (`AuthController.bootstrap`) → token yoksa Giriş / varsa `GET /v1/users/me` ile doğrulanıp Ana Sayfa; Giriş (ulusal 10 hane + sabit `+90` ön ek + `532 111 00 01` maskesi) → `POST /v1/auth/login` → Kod ekranı (6 hane, **6. hanede otomatik doğrulama**, `retryAfter` geri sayımı, dev modda kod otomatik dolu) → `verify-otp` → kayıtlıysa token'lar `SecureTokenStore`'a + `users/me` → Ana Sayfa; yeniyse `tempToken` **yalnız bellekte** + Kayıt ekranı (kullanıcı adı + mahalle dropdown `GET /v1/neighborhoods` + opsiyonel yaş) → `register` → oturum. **`AuthState` sealed class** (unknown/anonymous/registering/authenticated) — freezed YOK (JSON'a çevrilmeyen durum makinesi için `sealed` yeterli; freezed yalnız kontrat modellerinde). **Yönlendirme tek yerde:** ekranlar `context.go` çağırmaz, `routerProvider._redirect` karar verir; `sessionExpiredProvider` (11.2) buraya bağlandı → yenileme reddedilince anonime düşer + "Oturumunuzun süresi doldu" bilgisi Giriş'te görünür. **KARARLAR:** (1) **misafir gezinme birinci sınıf** — Giriş kapı değil davet; "misafir devam" demeyen anonim kullanıcı Ana Sayfa'da tutulmaz (ilk açılış + çıkış sonrası aynı kural; çıkışta misafir tercihi sıfırlanır → plandaki "çıkış → login" kriteri); (2) **telefon tek yerde normalize** (`core/utils/phone.dart` — sunucu OTP'yi ham telefon string'iyle anahtarlıyor → her zaman E.164; 10 hane doluyken yeni hane yok sayılır); (3) **profil önbelleği** (`shared_preferences: auth.cachedUser`) → çevrimdışı açılışta oturum düşmez, selamlama ilk karede dolu (401/403'te silinir, bağlantı hatasında dokunulmaz); (4) `CurrentUser` **kısmi** model (11.5 genişletecek). ⭐PLANDIŞI: **`AppTextField`** (⚠️ Material `prefix` yalnız odaklıyken görünür → ülke kodu `prefixIcon` yuvasına taşındı) + **`InfoBanner`** + **`ensureSignedIn`/`showLoginRequiredSheet`** (korumalı aksiyonların tek kapısı, 11.4+ deseni) + **`features/lookups/`** + **`test/helpers/pump_app.dart`** (gerçek router+interceptor zinciri; ⚠️ splash spinner'ı yüzünden `pumpAndSettle` kilitlenir → `settleApp()`) + Ana Sayfa geçici "Hesap" kartı + **FCM stub** (`deviceFcmTokenProvider` bugün null → uca istek yok; 11.13'te yalnız bu provider override edilecek). 🐛 **BACKEND'E TEK BİLİNÇLİ DOKUNUŞ (yalnız loglama):** hatalı OTP istemciye doğru `400 INVALID_OTP` dönerken Serilog/Seq'e `500 ERR` düşüyordu — `Program.cs`'te `ExceptionMiddleware` Serilog'dan dışta kayıtlıydı; iki satır yer değişti (Serilog en dışta) → artık `400 INF`, kontrat/gövde değişmedi. 📌 **`API_CONTRACT.md` §4 DÜZELTİLDİ:** login yanıtı `{message, expiresIn, retryAfter, otp}` (doküman yanlış olarak `expiresInSeconds/retryAfterSeconds/devOtp` diyordu). **Doğrulama (canlı, Android emülatörü + çalışan API):** yeni kullanıcı kaydı (kullanıcı kendi eliyle: `+905555555555`/`atahanblcr`, DB'de doğrulandı) · kayıtlı kullanıcı `aysedmr` direkt giriş · force-stop sonrası oturum korundu · çıkış → Giriş + DB'de `fcm_token` NULL · hatalı kod mesajı · misafir devam · "giriş gerekli" daveti. `flutter analyze` 0, `flutter test` **88/88** (41 yeni), `dotnet test` **65/65**. **⏭️ SIRADAKİ: Faz 11.4 — alt sekme kabuğu + Ana Sayfa (Hub).** Devralınanlar: `currentUserProvider`, `ensureSignedIn`, `AppRoutes.protectedPrefixes` (sekme yolları yazılınca redirect korur), `AppTextField`/`InfoBanner`, `features/lookups/` deseni.
> Önceki: 29 Temmuz 2026 (2. oturum) — **Faz 11.2 TAMAMLANDI: mobil ağ katmanı + kontrat modelleri. Mobil artık GERÇEK API'den veri okuyor.** Kod `mobile/lib/core/network/` + `core/utils/`. **Yapı:** `DioClient.create` İKİ Dio üretir — ana istemci `[AuthInterceptor, EnvelopeInterceptor, (dev log)]`, yardımcı istemci `[EnvelopeInterceptor]` (yenileme + 401 sonrası yeniden gönderim orada koşar → döngü yok); sıralama kritik (auth ham 401'i önce görmeli). **`EnvelopeInterceptor`:** `{success,data,meta}` açar, `data`'yı döndürür, `meta`'yı `response.extra`'ya koyar; `success:false` HTTP 200 olsa bile `ApiException` (⚠️ **announcements 200-quirk'i burada normalleşir**); zarfsız `/health` dokunulmadan geçer. **`ApiException` tek hata tipi** (`code/message/traceId/statusCode/retryAfter` + `isNotFound`/`isConflict`/`isConnectionProblem`…), 429'da `Retry-After` okunur; `api_error_codes.dart` 14 sunucu + 4 istemci kodu (`NETWORK_ERROR`/`TIMEOUT`/`CANCELLED`/`UNEXPECTED_RESPONSE`), `error_messages.dart` Türkçe sözlük (**öncelik: sunucu mesajı > sözlük > genel**). **`AuthInterceptor`:** Bearer ekler, 401→`/v1/auth/refresh`→**dönen yeni refresh saklanır (rotasyon)**→istek BİR KEZ tekrarlanır; **eşzamanlı 401'ler tek refresh'e düşer** (tek-uçuşlu kilit); refresh reddedilirse token'lar silinir + `sessionExpiredProvider` sinyali (yönlendirmeyi 11.3 yapar); auth uçları yenileme denemez. **`TokenStore`** arayüz + `SecureTokenStore` (secure_storage, bellek önbellekli) + `InMemoryTokenStore` (test); tempToken saklanmaz. **Modeller:** freezed `PagedResult<T>` (+`hasNextPage`) & `ApiMeta` — **build_runner ilk kez çalıştı**. **`ApiClient`:** ham `get/post/put/patch/delete` + tipli `getObject/getList/getPaged`; şekil tutmazsa sessiz null değil `UNEXPECTED_RESPONSE`. **Utils:** `AppImage.url` (göreli→origin, mutlağa dokunmaz), `AppDate` (**KARAR: `timezone` paketi yerine sabit UTC+3** — TR'de yaz saati yok; cihaz saat diliminden bağımsız + testler deterministik), `AppLinks` (call/whatsapp/map/web/email). **KARAR: çevrimdışıyken oturum DÜŞÜRÜLMEZ** (refresh bağlantı hatası alırsa token silinmez). ⭐PLANDIŞI: **`/gelistirici/ag` Ağ tanılama ekranı** (debug; açılışta 7 gerçek uç + süre/traceId — 11.2'nin canlı kanıtı ve sonraki fazlarda ilk bakılacak yer), kompakt `NetworkLogInterceptor` (Dio'nunki gövdeyi basıp konsolu boğuyordu), **teknik sunucu mesajı filtresi** (canlıda `GET /v1/ads/{yok}` → İngilizce `Entity "Ad" (guid) was not found.`; backend dondurulduğu için istemci bu kalıbı eleyip Türkçe sözlük mesajını gösteriyor — 📌 backend'e not: `NotFoundException` Türkçeleşirse filtre gereksizleşir), testlerde sahte `HttpClientAdapter` (ek paket yok, tüm zincir gerçekte olduğu gibi koşuyor; `DioClient.create`'e `adapter` parametresi). **Doğrulama:** Android emülatörü (Pixel_9) + çalışan API — **7/7 uç beklendiği gibi**; `flutter analyze` 0 sorun, `flutter test` **47/47** (36 yeni). **⏭️ SIRADAKİ: Faz 11.3 — kimlik doğrulama akışı** (splash/telefon→OTP→register; 401-refresh zaten otomatik, elle yazılmayacak; `sessionExpiredProvider`'ı go_router redirect'ine bağla; `tempToken` bellekte taşınacak).
> Önceki: 29 Temmuz 2026 (1. oturum) — **Faz 11.1 TAMAMLANDI: Flutter proje iskeleti + tasarım sistemi. MOBİL KOD YAZIMI BAŞLADI.** Kod **`mobile/`** dizininde (Flutter 3.44.2 / Dart 3.12.2), paket kimliği **`app.kadirli`** (Android applicationId = iOS bundle id; ⚠️ mağazadan sonra değişmez), uygulama adı "Kadirli". **Kurulan:** riverpod 3 (`Notifier` API) + go_router 17 + dio 5 + freezed/json_serializable + secure_storage + shared_preferences + cached_network_image + image_picker + intl + url_launcher + flutter_localizations; **Nunito** 400/600/700 `assets/fonts/`'ta (OFL lisansıyla; Türkçe diakritikler cihazda doğrulandı). **Tema:** `core/theme/` — `AppColors` (MOBILE_UX_PLAN §1 hex'leri) + **`AppPalette` ThemeExtension** (accent/success/info/warning/danger/border/muted/skeleton; `Theme.of(context).palette`), elle yazılmış açık+koyu `ColorScheme` (fromSeed tonu kaydırıyordu), `AppTypography` (Display28/H1 22/H2 18/Body16/sm14/caption13/label12), `AppSpacing`+`AppRadius`+`AppDurations`+`AppA11y.minTapSize=48`, tema modu Riverpod `Notifier`+`shared_preferences` (Açık/Koyu/Sistem, kalıcı). **Ortak bileşenler** (`core/widgets/widgets.dart` barrel): `AppButton`(primary/accent/ghost/danger × normal/small, loading, expand, basılı 0.98 ölçek, reduced-motion saygılı) · `AppCard`(+accentStripe, `SectionHeader`) · `AppScaffold`(AppBar+offline şerit+pull-to-refresh) · `SkeletonBox`/`SkeletonCardList`(shimmer) · `LoadingView`/`EmptyView`/`ErrorView`(traceId)/`OfflineBanner`. **`Env`** (`core/config/env.dart`): flavor dev/prod (`--dart-define=FLAVOR=`), Android emülatör `10.0.2.2:5005` / iOS-sim `localhost:5005` / prod `https://api.kadirli.app`, **`--dart-define=API_BASE_URL=` override** (gerçek cihaz LAN testi). ⭐PLANDIŞI: **`/gelistirici/tasarim` yaşayan stil kılavuzu** (debug-only; palet+tipografi+tüm buton/kart/durum varyantları tek ekranda), **11 test** (`flutter test`: açılış smoke + font/renk + tema kalıcılığı + Env + AppButton), Türkçe locale sabitleme (`tr_TR`+`initializeDateFormatting`), dikey kilit, yazı ölçeği 0.9–1.4 clamp, `SegmentedButton` yeşil tint (Material varsayılanı turuncu `secondaryContainer` kullanıyordu), `mobile/README.md`. **Doğrulama:** Android emülatörü (Pixel_9, API 37) — uygulama açılıyor, açık↔koyu anında değişiyor, tercih yeniden açılışta korunuyor; `flutter analyze` 0 sorun, `flutter test` 11/11. ⚠️ **Bu makinede Xcode kurulu değil → iOS derlenemedi/denenmedi** (CocoaPods da yok); iOS 11.15'ten önce bir kez denenmeli. **⏭️ SIRADAKİ: Faz 11.2 — Ağ katmanı (dio + zarf açma + hata sözlüğü + auth interceptor + token deposu + PagedResult/Meta modelleri + imageUrl/formatDate helper'ları). `core/network/` ve `core/utils/` şu an BOŞ; build_runner kurulu ama hiç çalıştırılmadı.**
> Önceki: 25 Temmuz 2026 (4. oturum) — **MOBİL (Flutter) TASARIM + PLANLAMA yapıldı; kod YAZILMADI. FAZ 11 açıldı.** Kullanıcıyla tasarım yönü belirlendi: his=**sıcak & topluluk**, ana renk=**doğa yeşili** (#2C7A57), navigasyon=**alt sekme + Ana Sayfa hub + sağ üst Ayarlar/Kontrol** (kullanıcının özel isteği: ayarlar ekranı = uygulama kontrol merkezi). Üretilen dokümanlar: **`Memory_Bank/MOBILE_UX_PLAN.md`** (tasarım sistemi: renk/tip/ikon/hareket + UX/navigasyon + modül ekran deseni + ortak durumlar + backend'e göre davranış), **`docs/mobile-mockup.html`** (6 ekran görsel mockup: Ana Sayfa hub / İlanlar liste / İlan detay / Ayarlar / Bildirimler / Giriş-OTP; HER ekranda "buton→uç" haritası — kullanıcının şartı: işlevsiz buton yok; açık+koyu tema; claude.ai artifact olarak da yayınlandı). **Progress.md'ye FAZ 11 (Mobil) eklendi:** 15 alt-faz (11.1 iskelet+tema → 11.2 ağ katmanı → 11.3 auth → 11.4 hub → 11.5 ayarlar/profil → 11.6 duyuru+kesinti → 11.7 eczane+rehber → 11.8-11.9 ilanlar → 11.10 etkinlik+kampanya → 11.11 vefat+taksi+mekan → 11.12 ulaşım+şikayet → 11.13 bildirim+FCM → 11.14 cila → 11.15 yayın), her biri **1 oturumda tam bitirilebilir** boyutta (yarım iş yok kuralı); teknoloji kararları (Flutter+Riverpod+go_router+dio+freezed+secure_storage), çalışma kuralları ve tasarım token'ları Progress'te. ⚠️ **11.13 FCM oturumunda Firebase config (google-services.json / GoogleService-Info.plist) kullanıcıdan istenecek.** **⏭️ SIRADAKİ OTURUM: Faz 11.1 (Flutter proje iskeleti + tema). Referanslar: API_CONTRACT.md + MOBILE_UX_PLAN.md + docs/openapi.json + docs/mobile-mockup.html.**
> Önceki: 25 Temmuz 2026 (3. oturum) — **Faz 10.13 API kontrat temizliği TAMAMLANDI → FAZ 10 TÜM MADDELERİ BİTTİ.** (1) Meta tutarlılığı: `ApiResponseWrapperFilter` kendi `ApiResponse<T>`'sini dönen ~13 handler'ın boş meta'sını da doldurur (reflection; handler'a dokunulmadı) → TÜM public uçlarda meta.timestamp/path/traceId. (2) CORS: `AddCors`+`UseCors("Default")` ← `Cors:Origins` (native mobil CORS istemez, Flutter WEB için; boşsa etkisiz). (3) Swagger JWT `AddSecurityDefinition` (⚠️ Microsoft.OpenApi 2.7.5: tipler `Microsoft.OpenApi` ns'inde, `.Models` düzleşti, reference API kalktı). (4) **Path kebab-case:** yeni `SlugifyParameterTransformer`+`RouteTokenTransformerConvention` → `[controller]` token'lı 5 controller (Announcements/PowerOutages/Files/Notifications/Users) artık kebab; ⚠️ `power-outages` tireli → eski `/v1/PowerOutages` 404 (test güncellendi). (5) `docs/openapi.json` (3.0.4, 135 uç, Bearer). (6) `Memory_Bank/API_CONTRACT.md` = Flutter el kitabı (zarf/hata kodları/auth akışı/sayfalama/tarih/görsel/rate limit/60 public uç). (7) Ölü kod: AutoMapper paketi + 6 FluentValidation validator + IDapperContext/DapperContext + ölü `Files` appsettings bloğu silindi; FluentValidation→core paket; `FileStorage:BaseUrl` belgelendi. KARARLAR: görsel URL göreli kalır (istemci origin ekler / prod `FileStorage:BaseUrl` mutlak); announcements NOT_FOUND 200+success:false quirk kontrata yazıldı, davranış korundu. ⭐PLANDIŞI: path kebab-case (Flutter codegen tutarlılığı). Build 0 hata, xUnit **65/65**. **⏭️ FAZ 10 BİTTİ. Kalan production/deploy (mobil geliştirmeyi bloklamaz, YAYINDAN önce): 10.14/(2) hangfire dashboard auth, 10.14/(3) uploads docker volume; gerçek SMS sağlayıcısı + Firebase service-account bağlama. Sıradaki büyük faz: MOBİL (Flutter) — API_CONTRACT.md ana referans.**
> Önceki: 25 Temmuz 2026 (2. oturum) — **Faz 10.11 FCM push TAMAMLANDI (no-op default'la; gerçek Firebase İSTENMEDİ — bilinçli).** SMS/e-posta adaptör deseninin aynısı: `FirebaseAdmin` 3.6.0 + `IPushService`(`SendAsync(list)`→`list<PushResult>` + `IsConfigured`) + `NoOpPushService`(varsayılan `Fcm:Provider=None`) / `FcmPushService`(`Fcm:Provider=Firebase`; service-account yoksa yine no-op+uyarı). DI switch + `SendPushNotificationsJob`(Cron.Minutely, 9.4 resiliency): IsConfigured=false→DB'ye dokunmadan döner; aksi `fcm_sent=false && User.FcmToken!=null` bildirimleri ≤500 batch `SendEachAsync`. **İşaretleme:** fcm_sent=true terminal; başarı→fcm_sent_at dolu+error null, başarısız→fcm_sent_at null+error sebep; UNREGISTERED→User.FcmToken temizlenir; token'sız kullanıcı sorguya girmez (mobil öncesi doğal boş koşar). Config `Fcm:{Provider:None,ServiceAccountKeyPath:""}` Api+Web. ⭐ **PLANDIŞI:** push `data` yükü `notificationId`(+type/relatedId/relatedType) → mobil deep-link+okundu işaretleme. xUnit **65/65** (yeni `PushNotificationsJobTests` 2 test + `FakePushService`). Build 0 hata. **⚠️ Kalan tek bağlama işi (mobil bitince):** Firebase service-account JSON al → `Fcm:Provider=Firebase` + `Fcm:ServiceAccountKeyPath` — başka kod değişmez (FCM ücretsiz). **⏭️ SIRADAKİ: 10.13 kontrat temizliği (API_CONTRACT.md + CORS + zarf/meta denetimi + openapi.json; en son). Kalan deploy: 10.14/(2) hangfire auth, 10.14/(3) uploads volume; gerçek SMS bağlama.**
> Önceki: 25 Temmuz 2026 — **Faz 10.14/(1) Ads reddi red gerekçesini kaydetmiyordu — DÜZELTİLDİ.** `RejectAdCommandHandler` yanlışlıkla `ApprovedBy`/`ApprovedAt` dolduruyordu → artık `RejectedReason`/`RejectedAt` yazıyor, onay izlerini null'lıyor ("kim reddetti" zaten IAuditableCommand'da; command'e opsiyonel `Reason`+`AuditDetails` eklendi, RejectCampaign deseni). Web reject action sebep alıyor + Index'te JS'siz `<details>` popover (ban-sebep deseni); Admin API `POST /v1/admin/ads/{id}/reject?reason=`. 🔑 **BAĞLANTILI YAN DÜZELTME:** `ApproveAdCommandHandler` red alanlarını null'lıyor — yoksa reddet→onayla akışında bayat gerekçe kalırdı (red alanları ilk kez dolduğundan artık ulaşılabilir). `ApprovedBy`/`ApprovedAt` DTO/view'da HİÇ okunmuyor (grep doğrulandı; yalnız yazma+audit) → temizleme güvenli. xUnit **63/63** (yeni Reject regresyon testi: reason yazılır + approval trail temiz + MyAds'te görünür + reddet→onayla gerekçe temizlenir). Build 0 hata. **⏭️ SIRADAKİ: 10.11 FCM push (⚠️ oturum başında Firebase service-account JSON'u istenecek) → 10.13 kontrat temizliği (en son).**
> Önceki: 19 Temmuz 2026 (6. oturum) — **Faz 10.10-A (plan dışı vizyon turu, kullanıcı talebi): panel etkileşim istatistikleri TAMAMLANDI.** Kapsam ayrı bir tartışma ajanıyla KES/KALSIN/EKLE + karşı-itiraz turuyla belirlendi. 🔑 Kilit karar: panel Index'leri public query paylaştığından public DTO'lara sayaç EKLENMEDİ — panel-only **`Get{Modül}AdminStatsQuery`** deseni (Taxis: taxi_calls GROUP BY count+MAX(called_at) — denormalize total_calls OKUNMAZ, tek kaynak; Announcements: view/click + announcement_views tekil erişim [timestamp yok → trend imkansız, toplam]; Ads: GetAdAdminStatsQuery(AdId) — AdDetailDto tel/WA sayaçlarını taşımıyordu). Panel: TaxiAdmin "Çağrı/Son Çağrı", AnnouncementsAdmin "Görüntülenme (n tekil)/Tıklama", CampaignsAdmin "Kod Gör.", AdsAdmin Index "Görüntülenme" + Edit'e salt-okunur Etkileşim kartı (10.9g deseni). Dashboard "Etkileşim" satırı: 7g yeni kayıt / 7g taksi çağrısı / 7g yeni ilan / toplam duyuru görüntüleme (GetDashboardStatsQuery +4 alan, 60sn cache bedava). **KVKK çizgisi: "kim gördü/kim favoriledi" listeleri panele GİRMEZ, yalnız sayı.** KES'ler: ayrı istatistik sayfası (veri sıfır — boş vitrin), bildirim okunma metriği (10.11 SONRASI aday), JS tablo sıralaması (JS'siz panel konvansiyonu), admin API stats uçları (tüketici yok; query hazır, uç açmak dakikalık). xUnit **62/62** (PanelStatsTests); canlı panel smoke psql geçici verisiyle doğrulandı, kalıntılar+dashboard cache temizlendi. ⚠️ Öğrenim düzeltmesi: view STATİK Türkçe metni ham UTF-8 (entity-encoding yalnız model-bound çıktıda). **⏭️ SIRADAKİ: 10.11 FCM push (⚠️ oturum başında Firebase service-account JSON'u istenecek) → 10.13 kontrat temizliği (en son).**
> Önceki: 19 Temmuz 2026 (5. oturum) — **Faz 10.12 (etkileşim sayaçları) TAMAMLANDI — 10.11'den ÖNCE yapıldı** (kullanıcı onayıyla öne alındı: FCM'den bağımsız; 10.11 Firebase service-account JSON'u bekliyor). `AnnouncementView`/`CampaignCodeView`/`TaxiCall` ilk kez kullanımda. Uçlar: `POST /v1/announcements/{id}/view|click` (anonim + public-write rate limit; sayaçlar atomik ExecuteUpdate; yalnız active+süresi geçmemiş duyuru 404 aksi; giriş yapmışsa view'da announcement_views'a composite-PK TEK satır — view_count ise her çağrıda artar), `POST /v1/campaigns/{id}/view-code` ([Authorize]; kullanıcı başına tek kayıt, 2. istek AYNI kaydı döner, code_view_count="kaç farklı kullanıcı" semantiği; KARAR: kodsuz kampanya 400 VALIDATION_ERROR iz düşülmez), `POST /v1/taxis/drivers/{id}/call` ([Authorize] — telefon döndüğü için; her çağrı yeni taxi_calls satırı + total_calls; verified+active şart). Cache şartı doğrulandı: announcements/campaigns/taxis sorguları cache'siz — sayaçlar hiçbir cache grubunu invalidate etmiyor. **PLANDIŞI (altyapı):** `IUnitOfWork.SetQuery<T>()/AddToSetAsync<T>()` (where T:class) — AnnouncementView BaseEntity değil, IRepository kısıtına takılıyordu (IDapperContext ölü + Dapper Application'da yok → EF Set<T> tercih edildi). xUnit **61/61** (yeni CountersTests 3 test); canlı curl tam senaryo (⚠️ mock kampanyaların tarihi geçmiş — end_date geçici uzatıldı, TATLI20/orijinal tarihe geri alındı); kalıntılar temiz. **⏭️ SIRADAKİ: 10.11 FCM push (⚠️ oturum başında kullanıcıdan Firebase service-account JSON'u istenecek) → 10.13 kontrat temizliği (en son).**
> Önceki: 19 Temmuz 2026 (4. oturum) — **Faz 10.10 (bildirim modülü) TAMAMLANDI.** `Notification` entity'si ilk kez kullanımda. Uçlar (`NotificationsController`, hepsi [Authorize]): `GET /v1/notifications?unreadOnly=` (paged; **unreadCount `data` içinde** — zarf meta'sı filter'da sabit olduğundan; filtre bağımsız toplam okunmamış), `PATCH {id}/read` (sahiplik: başkasınınki 404, tekrar idempotent), `POST read-all` (atomik ExecuteUpdate, `{markedCount}`). Üretim: yeni `IAnnouncementNotificationGenerator` + `AnnouncementNotificationGenerator` (Application DI scoped) — çağıranlar: CreateAnnouncement (anında yayın), **UpdateAnnouncement (plandışı: scheduled→active geçişi de yayın anı)**, PublishScheduledAnnouncementsJob (set-UPDATE'ten duyuru-başına "önce üret sonra yayınla" akışına geçti; çökme arası güvenli, Faz 9.4 resiliency korundu). KARARLAR: send_push=false → satır DA yazılmaz (10.11 sade kalsın); **plandışı: NotificationPreferences.Announcements=false kullanıcıya satır yok** (EF8 ToJson üzerinde jsonb sorgusu çalışıyor) + **body 500 karaktere kırpılır**; idempotency = duyuru başına related_id işareti (varsa komple atla); hedefleme neighborhood → PrimaryNeighborhoodId VEYA UserNeighborhood, diğer targetType'lar "all". xUnit **58/58** (yeni NotificationsTests 4 test); canlı: all/mahalle hedefleme, 401/404/idempotent read, read-all, tercih-kapalı üretim yok, zamanlanmış duyuru job'la 8 kullanıcıya mükerrersiz üretim. Kalıntılar temiz. **⏭️ SIRADAKİ: 10.11 FCM push (⚠️ oturum başında kullanıcıdan Firebase service-account JSON'u istenecek) → 10.12 sayaçlar → 10.13 kontrat.**
> Önceki: 19 Temmuz 2026 (3. oturum) — **10.9 DENETİMİ (kullanıcı talebi): a-i kod düzeyinde yeniden tarandı, 5 bulgu kapatıldı.** (1) 🔴 Web paneli artık **global antiforgery** kullanıyor (`AutoValidateAntiforgeryTokenAttribute` — eski ~30 POST aksiyonu korumasızdı; `Login.cshtml` düz form olduğundan `@Html.AntiForgeryToken()` eklendi; AnnouncementsAdmin fetch'i zaten header gönderiyordu). (2) 🔴 `AccessDeniedPath` var olmayan sayfaya işaret ediyordu → `Account/Denied` action+view eklendi (panele girip yetkisiz sayfa açan moderatör artık 404 değil açıklayıcı sayfa görür; moderatörün modül sayfalarına erişememesi TASARIM GEREĞİ). (3) 🟠 `ResolveComplaintCommand` handler'ına status whitelist (`in_progress|resolved|rejected`) — Admin API ham string geçiriyordu; API doc'taki yanlış "in_review" düzeltildi. (4) 🟠 13 admin komutuna daha `IAuditableCommand`: guide item/category delete, **DeleteIntracityRoute (10.9h'nin kendi komutu — kaçmıştı)**, intercity-schedule/intracity-stop delete, taxi delete/**verify**, place delete, announcement/power-outage delete (eski `ApiResponse<bool>` desen — `AuditBehavior` artık `Success=false`'ta iz bırakmıyor), pharmacy delete + **nöbet assign-duty/delete-duty** (kim atadı izleniyor), **ChangeMyPassword** (staff/change-password, detaysız). Self-servis komutlar (DeleteMyAd/MyAccount/MyFile) bilinçli kapsam dışı. (5) 🟡 StaffAdmin Create hata sonrası girilen değerleri (şifre hariç, matris dahil) koruyor. Dokunulmayanlar (rapor): Logout GET, CreateStaff telefon format validasyonu (Faz 8), DeathsAdmin inline lookup okumaları (10.13 notu). xUnit **54/54**; canlı: token'sız POST 400/token'lı 302, Denied 200, taxi verify + nöbet assign-duty audit izleri, API'den "banana" statüsü 400. Kalıntılar temiz.
> Önceki: 19 Temmuz 2026 (2. oturum) — **Faz 10.9 BÖLÜM 5: (e) Staff UI + (g-panel) + (i-kapsam) tamamlandı → 10.9 BAŞLIĞI TAMAMEN KAPANDI (a-i hepsi).** (e): yeni Web `StaffAdminController` + Index/Create/Edit + paylaşımlı `_PermissionMatrix.cshtml` (16 modül × 5 eylem checkbox matrisi; modül listesi `StaffAdminController.Modules` — API `[RequirePermission]` adlarıyla birebir, "lookups" dahil; indexed binding `permissions[i].X`; tüm bayrakları boş satır kaydedilmez — `CleanPermissions`); Faz 8 command/query'leri olduğu gibi kullanıldı, yeni command yok; Index'te izinsiz moderatöre "İzin yok!" uyarısı, super_admin "Korumalı" (UI'da gizli + command reddi); Edit'te bilgiler/izinler AYRI form (SetPermissions komple-değiştir semantiği), şifre sıfırlama bölümü; sidebar "Personel". (g-panel): `AdsAdmin.Edit` GET+invalid-POST `ViewBag.PropertyValues` (GetAdPropertyValuesQuery) → Edit.cshtml'de salt-okunur "Kategori Özellikleri" kartı (Boolean→Evet/Hayır; düzenleme bilinçli yok). (i-kapsam): 9 komuta marker — deaths approve/delete, events approve/reject/delete, campaigns approve/reject(reason→details)/delete, complaints resolve(details {status}; AdminNotes bilinçli dışarıda). xUnit **54/54**; canlı: moderatör oluştur→izin matrisi DB'de doğru bayraklarla→komple izin değişimi→şifre reset (hash değişti)→soft delete; ilan Edit'te psql'le eklenen "Yakıt Tipi: Dizel" göründü; panel reject/approve/resolve akışları audit_logs'a affected_id'li düştü. ⚠️ Öğrenim: bazı mock kayıtlar (örn. "Kadirli Yaz Konseri" etkinliği) 3 Tem'den beri soft-silinmiş — canlı test hedefi `deleted_at IS NULL` ile seçilmeli. Kalıntılar temizlendi (smokemod, özellik değerleri, statüler geri, audit 0). **⏭️ SIRADAKİ: 10.10 bildirim modülü (uçlar + duyuru yayınında bildirim üretimi) → 10.11 FCM → 10.12 sayaçlar → 10.13 kontrat.**
> Önceki: 19 Temmuz 2026 — **Faz 10.9 BÖLÜM 4: (d-panel) LookupsAdmin panel UI tamamlandı → (d) alt maddesi TAMAMEN kapandı.** Yeni Web `LookupsAdminController` (`admin,super_admin`; tek `Index(open?)` GET + 10 POST: 5 lookup × Create/Update, hepsi antiforgery'li, silme bilinçli YOK) + `Models/LookupsIndexViewModel` + `Views/LookupsAdmin/Index.cshtml` — plandaki gibi tek sayfa, 5 `<details>` akordiyon bölüm (Mahalleler/Mezarlıklar/Camiler/Etkinlik Kategorileri/Mekan Kategorileri; sayı rozetleri, satır içi ekleme formu + `<details>` düzenleme popover'ı — JS'siz). **Desen notu: POST-redirect `?open=<bölüm>` parametresiyle döner, view yalnız o bölüme `open` basar (akordiyon kapanmaz).** Mahalle satırında sakin sayısı + Aktif/Pasif rozeti + pasife alma etki uyarısı; tip select'i boş seçenekli (boş → NULL). Index sorguları: admin query'ler (mahalle/mekan kat.) + public query'ler (mezarlık/cami/etkinlik kat. — command'ler lookups grubunu invalidate ettiğinden bayat cache riski yok). Sidebar'a "Tanımlar" (fa-tags, en altta Şikayetler'in altı). xUnit **54/54** (yeni test yok — salt panel işi; Application/API testleri 18 Tem'den); canlı: panelden mahalle ekle → public `/v1/neighborhoods` 10→11 TAZE → pasife al → 10'a düştü; mükerrer ad banner'ı; mezarlık/etkinlik kat./mekan kat. create+update public uçlarda taze; audit_logs 6 satır panel aktörüyle doğrulandı. Test kalıntıları + audit satırları + lookups cache'i temizlendi. **⏭️ SIRADAKİ OTURUM (10.9'un kalanı, tek paket): e-Staff UI (izin matrisi, modüllere "lookups" dahil), g-panel (AdsAdmin Edit'te salt-okunur özellikler), i-kapsam (deaths/events/campaigns/complaints onaylarına marker) — ayrıntı Progress.md 10.9 "KALAN İŞLER"; sonra 10.10 bildirim.**
> Önceki: 18 Temmuz 2026 (3. oturum) — **Faz 10.9 BÖLÜM 3: (c) İlan kategori & özellik yönetimi tamamlandı; oturum kullanıcı talebiyle (c) sonrası bilinçli KESİLDİ.** (c): `Features/Ads/Commands/AdCategoryCommands.cs` (AdCategory + CategoryProperty + PropertyOption CRUD — hepsi `ICacheInvalidator(ads-lookup)` [10.5 ŞARTI KAPANDI] + audit; KARARLAR: ParentId taşıma yok, rename slug'ı yeniler [unique 409], PropertyType değiştirilemez, option update yok [değer kopyası — silme ilanları bozmaz], kategori silme 409: alt kategori ∥ ilan [IgnoreQueryFilters] ∥ özellik; özellik silme değer varsa 409; Select seçeneksiz 400) + `AdCategoryAdminQueries` (pasifler dahil + sayaçlar, cache'siz) + API `v1/admin/ads/categories` ("categories" literal'i `{id}`'den öncelikli) + panel `AdCategoriesAdmin` (ağaç Index + Create/Edit + Properties: `<details>` formlar, seçenek chip'leri; AdsAdmin'e "Kategoriler" butonu; PLANDIŞI: AdsAdmin.LoadCategoriesAsync inline→query drift düzeltmesi). Slugify `Common/Utils/SlugHelper`'a ortaklaştı. **YAN ÜRÜNLER (panel UI'ları YOK):** (i-ÇEKİRDEK) `AuditBehavior` MediatR pipeline + `IAuditableCommand`/`IAuditContext` (Api: user_id claim, Web: NameIdentifier — İKİSİ DE CANLIDA KANITLANDI; hata isteği düşürmez, bool-false iz bırakmaz, Guid yanıt create'te AffectedId olur, komut ASLA serialize edilmez) — marker: Ads approve/reject/delete, SetUserBan, Staff×5, Business delete/verify + tüm yeni komutlar; (d-API) `LookupCommands` + `LookupAdminQueries` + `v1/admin/lookups/*` (mahalle/mezarlık/cami/etkinlik+mekan kategorisi Create+Update; DELETE YOK — FK'lı sözlük; `ICacheInvalidator(lookups)` [10.4 ŞARTI KAPANDI]; ⚠️ yeni izin modülü "lookups"); (g-API) `GetAdPropertyValuesQuery` + `GET v1/admin/ads/{id}/properties`. xUnit **54/54** (yeni `AdCategoryAdminTests`: invalidation + audit assert'lü); canlı: public kategori 8→9 TAZE (invalidation kanıtı), panel POST akışı antiforgery'yle çalıştı, audit_logs iki aktör tipiyle doğrulandı; test kalıntıları + smoke audit satırları temizlendi. **⏭️ SIRADAKİ OTURUM (tek paket): d-panel (LookupsAdmin UI + sidebar "Tanımlar"), e-Staff UI (izin matrisi, modül listesine "lookups" dahil), g-panel (AdsAdmin Edit'te salt-okunur özellikler), i-kapsam (deaths/events/campaigns onaylarına marker) — ayrıntı Progress.md 10.9 Bölüm 3 "KALAN İŞLER".**
> Önceki: 18 Temmuz 2026 (2. oturum) — **Faz 10.9 BÖLÜM 2 tamamlandı: (b) İşletme/Business yönetimi — kampanya modülü artık gerçek işletmelerle kullanılabilir.** Yeni `Features/Businesses/` (Dtos + Queries + Commands): `GetBusinessesQuery` (arama/kategori/isVerified, Clamp AdminMaxLimit, cache'siz), `GetBusinessByIdQuery`, `GetBusinessCategoriesQuery`, Create/Update (`BusinessRules.ValidateAsync` paylaşımlı; Instagram `@` soyulur), **`DeleteBusinessCommand` — KARAR: campaigns FK DB'de CASCADE + Business soft-delete değil → `IgnoreQueryFilters` ile HERHANGİ bir kampanyası (soft-silinmiş dahil) olan işletme 409**, `SetBusinessVerificationCommand` (verify/unverify, izleri NULL'lar), `CreateBusinessCategoryCommand` (aynı ad 409). Yeni Admin API `v1/admin/businesses` (GET/POST/{id} PUT/DELETE + verify/unverify + categories GET/POST, `RequirePermission("businesses",...)`) + yeni panel `BusinessesAdminController` + Index/Create/Edit view'ları (logo upload "business" modülü; **hızlı kategori ekleme `<details>` formu ana formun DIŞINDA — iç içe form HTML'de geçersiz**) + sidebar "İşletmeler". `CampaignsAdmin.LoadBusinessesAsync` inline sorgudan `GetBusinessesQuery`'ye geçti (Faz 9.4 kuralı; DTO `.Id/.BusinessName` taşıdığından view kırılmadı) + kampanya formuna "yeni işletme ekleyin" linki. xUnit **51/51** (yeni `BusinessesAdminTests` 2 test); canlı panel akışı doğrulandı (kategori→dropdown→işletme→verify→kampanya formunda görünüm→kampanyalı silme 409 banner→temiz silme OK), test kalıntıları temizlendi. ⚠️ curl form testi öğrenimi: `-F "alan=@x"` dosya upload olur — `--form-string` kullan. Detay: Progress.md 10.9 Bölüm 2. **Sıradaki: 10.9 Bölüm 3 — kalan c (ilan kategori/özellik; ads-lookup invalidator ŞART) / d (lookup CRUD) / e (Staff UI) / g (moderasyonda property) / i (AuditLog).**
> Önceki: 18 Temmuz 2026 — **Faz 10.9 BÖLÜM 1 tamamlandı: (a) nöbet takvimi UI + (f) panel şifre değiştirme + (h) inline drift düzeltmeleri.** (a): `PharmaciesAdmin`'e `Schedule/ScheduleCreate/ScheduleDelete` action'ları + `Schedule.cshtml` (EventsAdmin/Calendar deseni birebir — server-rendered aylık grid; gün hücresinde eczane chip'i + × silme, "+" formu doldurur); mevcut 10.4 command/query'leri kullanıldı, `Source:"panel"`; PLANDIŞI: "Bugün nöbetçi" banner'ı (atama yoksa kırmızı uyarı) + atanmamış gelecek günler amber işaretli; canlıda panelden atama → `GET /v1/pharmacies/on-duty` TAZE döndü (cache invalidation kanıtı), mükerrer atama ConflictException mesajıyla banner'da. (f): YENİ `ChangeMyPasswordCommand` (mevcut şifre doğrulanır; `Password==null || Role==User` reddi — OTP kullanıcısının şifresi yok) + `AccountController.ChangePassword` GET/POST + sidebar linki; PLANDIŞI: header'da giriş yapan kullanıcı adı; canlıda admin şifresi değiştirilip test edildi ve **seed şifresi `Admin123!`'e geri döndürüldü**. (h): `UsersAdmin.Ban/Unban` → `SetUserBanCommand` (ban_reason/banned_at/banned_by artık DOLU — psql'le kanıtlandı; PLANDIŞI: JS'siz `<details>` popover'ıyla ban sebebi giriliyor, listede sebep görünüyor); `TransportAdmin.Delete` → YENİ `DeleteIntracityRouteCommand` (bilinçli hard delete — IntracityRoute soft-delete değil, duraklar cascade; transport cache'siz → invalidator gerekmedi). Yeni panel POST'larında `[ValidateAntiForgeryToken]`. xUnit **49/49** (yeni test eklenmedi — panel işi, canlı smoke ile doğrulandı; iki yeni command panel-only). Test kalıntıları temizlendi. Detay: Progress.md 10.9 Bölüm 1. **Sıradaki madde: 10.9 Bölüm 2 — önerilen (b) İşletme/Business CRUD (kampanya modülünün ön koşulu); sonra c/d/e/g/i.**
> Önceki: 17 Temmuz 2026 (7. oturum) — **Faz 10.8 (eksik public uçlar ve kontrat boşlukları) tamamlandı.** Yeni uçlar: `GET /v1/complaints/my` ([Authorize], paged — anonim şikayetler user_id NULL olduğundan listelenmez); `DELETE /v1/files/{id}` (sahiplik 403, 13 referans alanı taranır — referanslıysa 409; KARAR: soft delete + fiziksel dosya best-effort silinir; yetim dosya Hangfire job'ı ERTELENDİ; 🐛 plandışı fix: `LocalFileStorageService.DeleteFileAsync` göreli URL'de fırlatıyordu); `DELETE /v1/users/me` (STORE ZORUNLULUĞU KAPANDI — KARAR: soft delete + anonimleştirme: phone→"del"+12hex yeniden kayda açılır, kişisel alanlar NULL, ilanlar soft-silinir, favoriler silinir, refresh jti iptal + kalan refresh'ler global filtre sayesinde 401; yalnız Role=User silebilir, admin 403); **Transport saat/durak** (`IntercitySchedule`/`IntracityStop` ilk kullanım: public DTO'larda `schedules:[{id,departureTime:"HH:mm"}]` + `stops:[{stopName,stopOrder,timeFromStart}]`, admin CRUD `v1/admin/transport/intercity/{routeId}/schedules` + `intracity/{routeId}/stops` POST/DELETE — 400/404/409 kuralları; MockDataSeeder'a idempotent seed; panel formu 10.9'da); **Ads** `?sort=` whitelist (newest/oldest/price_asc/price_desc, bilinmeyen 400) + KARAR: arama artık başlık+AÇIKLAMADA (description indeksi yok — büyürse eklenir, 10.13 notu); **Announcements** sayfalama+`?typeId=` — `GetAnnouncementsQuery` `PagedResult`'a geçti (⚠️ kontrat: data artık `{items,totalCount,...}`; Web paneli Limit=200 ile uyarlandı; mahalle hedefleme kararı 10.10'A ERTELENDİ — "istemci filtreler" geçici kural). ⚠️ Yeni öğrenim: entity config'lerinde `HasQueryFilter(DeletedAt==null)` global filtreleri VAR — soft-silinmiş satır okumak `IgnoreQueryFilters()` ister. xUnit **49/49** (yeni `MissingEndpointsTests` 6 test); tüm uçlar canlı curl ile doğrulandı, test kalıntıları temizlendi. Detay: Progress.md 10.8. **Sıradaki madde: 10.9 (panel tamamlama — a: nöbet takvimi UI EN ACİL; muhtemelen 2-3 oturuma bölünür).**
> Önceki: 17 Temmuz 2026 (6. oturum) — **Faz 10.7 (Public API görünürlük/güvenlik Bölüm 2 + istek sertleştirme) tamamlandı.** Denetimdeki tüm görünürlük bug'ları kapatıldı — desen: her sorguya varsayılanı `false` opsiyonel bayrak (admin/panel davranışı birebir korunur, yalnız public controller `true` geçer): **Deaths** liste yalnız approved (`?status=` public'te yok sayılır; **KARAR: archived public'e dahil değil**), detay approved-değilse yalnız ekleyen (RequesterId claim'den, diğerine 404); **Events/Campaigns/Announcements detayları** id ile artık pending/scheduled/süresi-geçmiş dönmüyor (campaign approved+tarih-geçerli şartı; announcements NOT_FOUND'u mevcut kontrat gereği hâlâ HTTP 200+success:false — 10.13 konusu); **Taxis** public'te IsVerified+IsActive zorunlu (istemci parametreleri etkisiz), **Places/Pharmacies/Transport** IsActive zorunlu — ⚠️ `GetPharmaciesQuery` cache'li olduğundan `OnlyActive` bayrağı CacheKey'e eklendi (`:pub{...}`). **Sayfalama:** yeni `Common/Models/Pagination.Clamp` TÜM 16 sayfalı handler'da — public 50 / admin 200 (bayraksız paylaşımlı listelerde tek sınır 200; paneldeki en büyük sabit limit 50, kırılmadı). **Rate limit:** yeni `public-write` policy (15/dk/IP, `RateLimiting:PublicWrite`) → deaths/complaints/ads POST + track-phone/whatsapp + **files/upload (ekstra)**; favorite/extend gibi hafif+authorize uçlar bilinçli global limitte. xUnit **43/43** (yeni `PublicVisibilityTests` 6 test + RateLimitingTests'e 429 senaryosu); canlı curl: pending vefat sızıntısı kapalı, psql ile pasifleştirilen kayıtlar public'te 404 (sonra geri alındı), 16. anonim complaint 429. Detay: Progress.md 10.7. **Sıradaki madde: 10.8 (eksik uçlar — complaints GET my, files DELETE, hesap silme [store zorunluluğu], transport saat/durak, ads sıralama, announcements sayfalama).**
> Önceki: 17 Temmuz 2026 (5. oturum) — **PROJE GENELİ DENETİM yapıldı (geliştirme YOK, yalnız tespit; kullanıcı talebi).** Tüm public API + Admin API + Web panel controller/view'ları ve entity kullanımı tarandı; bulgular Progress.md Faz 10'a **3 yeni madde** olarak eklendi ve eski 10.7-10.10 maddeleri **10.10-10.13'e ötelendi** (eski kayıtlardaki 10.7/10.10 referansları eski numaradır — Progress'te numaralandırma notu var). Yeni maddeler: **10.7 🔴 görünürlük bug'ları Bölüm 2** (Deaths public liste/detay status filtresiz — kullanıcı gönderimi pending ilanlar YAYINDA; Events/Campaigns/Announcements detayları id ile her statüde okunuyor; Taxis doğrulanmamış sürücüleri telefonuyla dönüyor; Places/Pharmacies/Transport pasif kayıtları dönüyor; hiçbir listede Page/Limit clamp'i yok — ?limit=1000000 tüm tabloyu çeker; anonim/user yazma uçlarında hedefli rate limit yok), **10.8 eksik uçlar** (complaints GET my Faz 6 kaydında var kodda YOK; files DELETE yok; hesap silme DELETE /users/me yok — App Store/Play Store ZORUNLU, mobil yayın engeli; IntercitySchedule/IntracityStop hiç kullanılmıyor — ulaşım yanıtlarında saat/durak yok; Ads sıralama parametresi yok; Announcements listesinde sayfalama yok), **10.9 ⭐ ÖZELLİK EKLEMELERİ — panel tamamlama** (a: nöbet takvimi UI'ı YOK — mobilin 1 no'lu özelliği panelden girilemiyor, EN ACİL; b: Business CRUD hiçbir katmanda yok — kampanya modülü fiilen kullanılamaz; c: AdCategory/CategoryProperty/PropertyOption yönetimi yok — yalnız seed; d: mahalle/mezarlık/cami/kategori lookup CRUD'ları yok; e: Staff paneli yok — API var UI yok; f: admin panelden şifre değiştiremiyor; g: ilan moderasyonunda property değerleri görünmüyor; h: UsersAdmin Ban/Unban inline — BanReason/BannedAt/BannedBy yazılmıyor + TransportAdmin inline hard delete; i: AuditLog tamamen ölü). **Sıradaki madde: 10.7 (görünürlük bug'ları — güvenlik önce).**
> Önceki: 17 Temmuz 2026 (4. oturum) — **Faz 10.6 (Ads mobil uçları Bölüm 2) tamamlandı.** Yeni uçlar: `PUT /v1/ads/{id}` (kendi ilanını güncelleme — sahiplik 403, kategori değiştirilemez, **her düzenleme yeniden moderasyona düşürür** status=pending + onay/red izleri temizlenir; masterclass PATCH derdi, plan gereği PUT seçildi), `DELETE /v1/ads/{id}` (soft delete, sahiplik 403), `POST/DELETE /v1/ads/{id}/favorite` (**idempotent karar** — 2. istek 200+data:false; yalnız approved favorilenebilir, aksi 404), `GET /v1/users/me/ads?status=` (`MyAdDto`: rejectedReason + favoriteCount + phone/whatsappClickCount + extension bilgileri — sahibe özel alanlar) + `GET /v1/users/me/favorites` (silinen ilan listeden düşer, yayından düşen `isAvailable:false`), `POST /v1/ads/{id}/extend` (sabit 30 gün, hak MaxExtensions=3 dolunca 409; **expired ilan uzatmayla yeniden approved olur**, yeni bitiş max(now, eski)+30g; opsiyonel `{adsWatched}` gövdesi `ad_extensions`'a yazılır), `POST /v1/ads/{id}/track-phone` + `/track-whatsapp` (anonim, atomik ExecuteUpdate — cache invalidation tetiklemez). 10.5'in handler validasyonları `Features/Ads/AdSubmissionRules.cs`'e çıkarıldı (CreateAd + UpdateMyAd paylaşır). `AdFavorite`/`AdExtension` entity'leri ilk kez kullanımda. xUnit 36/36 (yeni `AdsMobilePart2Tests` 5 test — ExpireAdsJob etkileşimi dahil); tam canlı curl senaryosu (iki kullanıcı + admin). Detay: Progress.md 10.6. **Sıradaki madde: 10.7 (bildirim modülü: uçlar + duyuru yayınında bildirim üretimi).**
> Önceki: 17 Temmuz 2026 (3. oturum) — **Faz 10.5 (Ads mobil uçları Bölüm 1) tamamlandı.** Yeni public uçlar: `GET /v1/ads/categories?parentId=` + `GET /v1/ads/categories/{id}/properties` (yeni `CacheGroups.AdsLookup` "ads-lookup" grubunda 15 dk TTL; `AdCategoryQueries.cs`), `GET /v1/ads/{id}` (detay: kategori adı + görseller + property değerleri; approved olmayanı YALNIZ sahibi görür — diğerlerine 404; view_count ayrı atomik `ExecuteUpdateAsync` ile artar — bunun için Application'a `Microsoft.EntityFrameworkCore.Relational` paketi eklendi), `POST /v1/ads` `[Authorize]` (UserId claim'den, status=pending, imageFileIds + propertyValues; `CreateAdCommand.IsUserSubmission` bayrağı: cep telefonu regex + görsel sahipliği (`files.uploaded_by==UserId`) + zorunlu property denetimi yalnız user akışında — panel etkilenmez). **🐛 Güvenlik düzeltmesi:** public `GET /v1/ads` status filtrelemiyordu — pending/rejected ilanlar telefonlarıyla sızıyordu; `GetAdsQuery.OnlyPublished` eklendi (public=true → approved + süresi geçmemiş; panel/admin davranışı değişmedi). **Seed:** DbSeeder'a alt kategoriler (Araçlar→Otomobil/Motosiklet/Ticari Araç, Emlak→Satılık/Kiralık Konut/Arsa) + kategori özellikleri (Otomobil 5, Satılık Konut 4; Select'ler options'lı) idempotent eklendi — dev DB'de oluştuğu doğrulandı. **⚠️ 10.10 notu:** `Features/Ads/Validators/*` FluentValidation sınıfları hiçbir pipeline'a kayıtlı değil (ölü kod) — 10.5 validasyonu handler'a yazıldı, genel karar 10.10'da. xUnit 31/31; tam canlı curl senaryosu (cache 36ms→3.7ms, onay akışı, viewCount, 5 validasyon reddi). Detay: Progress.md 10.5. **Sıradaki madde: 10.6 (Ads Bölüm 2: benim ilanlarım, favoriler, uzatma, iletişim sayaçları).**
> Önceki: 17 Temmuz 2026 (2. oturum) — **Faz 10.4 (nöbetçi eczane + public lookup uçları) tamamlandı.** `PharmacySchedule` ilk kez kullanıma açıldı (önceden yalnız seeder'daydı): `GET /v1/pharmacies/on-duty?date=` (varsayılan gün **Türkiye saati** — `TurkeyClock`, Europe/Istanbul + UTC+3 fallback; UTC olsaydı 00:00-03:00 arası yanlış gün dönerdi) ve `GET /v1/pharmacies/schedule?year&month`; admin nöbet CRUD'u `v1/admin/pharmacies/schedule` (GET/POST/DELETE, aynı eczane+gün 409 — aynı güne farklı eczaneler serbest). Lookup'lar: `GET /v1/neighborhoods` + `/v1/deaths/cemeteries` + `/v1/deaths/mosques` + `/v1/events/categories` (`Features/Lookups/LookupQueries.cs`). Cache: on-duty/schedule `pharmacies` grubunda (nöbet command'leri ICacheInvalidator — invalidation canlıda redis-cli ile kanıtlandı), lookup'lar yeni `CacheGroups.Lookups` grubunda 15 dk TTL (CRUD'ları yok — eklenirse invalidator şart). xUnit 27/27; canlı curl tam senaryo. Detay: Progress.md 10.4. **Sıradaki madde: 10.5 (Ads mobil uçları Bölüm 1: kategoriler, detay, kullanıcı ilan verme).**
> Önceki: 17 Temmuz 2026 — **Faz 10.3 (users/me + fcm-token) tamamlandı + 10.2'nin bekleyen dev DB temizliği kullanıcı onayıyla yapıldı.** Yeni uçlar: `GET /v1/users/me` (profil + mahalle adı + bildirim tercihleri), `PATCH /v1/users/me` (username/age/primaryNeighborhoodId/profilePhotoFileId/removeProfilePhoto; username+mahalle **30 günde bir** değişebilir — ihlal 400 `USERNAME_CHANGE_LIMIT`/`NEIGHBORHOOD_CHANGE_LIMIT`, ilk değişiklik serbest; username çakışması 409; profilePhotoFileId yalnız kullanıcının kendi yüklediği dosya), `PATCH /v1/users/me/notifications` (kısmi güncelleme), `POST /v1/notifications/fcm-token` (yeni `NotificationsController` — aynı token başka kullanıcıdaysa ondan temizlenir, cihaz hesap değiştirme senaryosu). KARAR: eski `GET/PUT /v1/users/{id}/profile` uçları ve ölü profile CQRS'leri SİLİNDİ (IDOR yüzeyi tamamen kalktı). EKSTRA: `xunit.runner.json` ile test koleksiyonları artık sıralı koşuyor (5 sınıfın paralel Testcontainers çakışması flaky hata veriyordu). xUnit 22/22; tüm senaryolar canlı curl ile doğrulandı. Detay: Progress.md 10.3. **Sıradaki madde: 10.4 (nöbetçi eczane + public lookup uçları).**
> Önceki: 16 Temmuz 2026 (3. oturum) — **Faz 10.2 (auth: refresh/logout/register) tamamlandı.** KARAR: masterclass §12.3 temp_token+register akışına geçildi (verify-otp artık kullanıcı OLUŞTURMAZ; yeni kullanıcıya `{isNewUser:true, tempToken}`, kayıtlıya `{isNewUser:false, accessToken, refreshToken, expiresIn}` döner — eski `{token}` alanı kaldırıldı). Yeni uçlar: `POST /v1/auth/register` (username+mahalle+yaş, 409/400 validasyonları), `POST /v1/auth/refresh` (jti rotasyonu — eski refresh Redis `revoked_jti:*` iptal listesine, kullanıcı DB'den taze okunur), `POST /v1/auth/logout` ([Authorize], refresh iptali + FcmToken temizliği). Temp/refresh token'lar RefreshSecret+`token_type` ile imzalı — [Authorize] uçlarından geçemez. Access süresi 1 güne indirildi (`Jwt:AccessExpiresDays`, artık config'ten okunuyor). **EKSTRA (kritik):** entegrasyon testlerinin aslında Testcontainers'a değil DEV veritabanına yazdığı keşfedildi ve düzeltildi (AddInfrastructure bağlantıları artık kullanım anında IConfiguration'dan okur); Program.cs'teki güvensiz JWT fallback secret kaldırıldı. xUnit 17/17; tüm senaryolar canlı curl ile doğrulandı. ~~Eski oturum test kalıntılarının dev DB temizliği kullanıcı onayı bekliyor~~ → 17 Tem'de onayla yapıldı. Detay: Progress.md 10.2.
> Önceki: 16 Temmuz 2026 (2. oturum) — **Faz 10.1 (KRİTİK GÜVENLİK: public yazma uçları) tamamlandı.** Admin-işi public yazma kopyaları SİLİNDİ (announcements/pharmacies/guide-categories/events/places/taxis-drivers/transport POST-PUT-DELETE + deaths PUT/DELETE + PowerOutages'ın korumalı kopyaları) — karşılıkları `v1/admin/*`'ta, Web paneli ISender kullandığından etkilenmedi. Deaths POST `[Authorize]` + `AddedBy` claim'den (pending'e düşer). Files upload `[Authorize]` + 10 MB + magic-byte (yalnız jpeg/png/webp, uzantı/Content-Type'a güvenilmez; dosya adı sanitize + uzantı tespit edilen türden). Users `{id}/profile` IDOR kapatıldı (`[Authorize]` + id==user_id claim, kalıcısı 10.3'te /users/me). `ApiControllerBase.CurrentUserId` eklendi. Yeni `PublicEndpointAuthorizationTests` ile xUnit 12/12; tüm senaryolar canlı curl ile doğrulandı. Detay: Progress.md 10.1.
> Önceki: 16 Temmuz 2026 — **Faz 9.2 (Güvenlik & İletişim) altyapısı tamamlandı** (sağlayıcı anlaşması olmadığı için gerçek SMS/mail BAĞLANMADI, bağlamaya hazır): `ISmsService`/`IEmailService` + Dev/log adaptörleri (`Sms:Provider`/`Email:Provider` config switch), OTP login yanıtından kaldırıldı (yalnız `Otp:DevMode=true` iken `otp` alanı döner; DevMode=false'ta kod `ISmsService`'e gider), masterclass §12.2 sertleştirmesi (MaxAttempts→5 dk blok, timing-safe karşılaştırma, saatlik limit artık 500 değil 429), .NET 8 Rate Limiting (Api: auth 5/dk/IP + global 300/dk/IP, zarf'lı 429 + Retry-After; Web: panel-login 5/dk/IP). Sağlayıcı bağlama talimatı Progress.md Faz 9.2'de. xUnit 7/7; tüm senaryolar canlı doğrulandı.
> Önceki: 15 Temmuz 2026 — Faz 9.3 (Gözlemlenebilirlik) ve Faz 9.4 (Performans & Mimari) tamamlandı. 9.3: Serilog (Console + günlük rolling JSON dosya + Seq) Api+Web'de, yanıt zarfı `meta`'sına `traceId`, `/health` + `/health/live` + `/health/ready` (Postgres/Redis/Hangfire). 9.4: Redis distributed cache (MediatR `CachingBehavior`/`CacheInvalidationBehavior`; guide+pharmacies 15 dk grup-invalidation'lı, dashboard 60 sn TTL), Hangfire job'ları dirençli (`ExecuteUpdateAsync` idempotent + `AutomaticRetry{60,300,900}→Fail` dead-letter + `DisableConcurrentExecution`), BFF geçişi DEĞERLENDİRİLDİ ve bilinçli ertelendi (tetikleyici koşullar Progress.md 9.4'te). Ekstra: Web Dashboard ve GuideAdmin CategoryDelete inline kod yerine Application command/query'lerine geçirildi. Hepsi canlı doğrulandı; detay Progress.md Faz 9.

## Mevcut Teknik Durum
- **Çalışma Alanı**: `/Users/atahanblcr/Desktop/dotnet/KadirliApp`
- **Mimari**: Clean Architecture (Domain, Application, Infrastructure, Api, Web).
- **Build**: `dotnet build KadirliApp.sln` → 0 hata (yalnızca Tests projesinde Testcontainers deprecation uyarıları; Hangfire storage uyarısı 15 Tem'de giderildi).
- **Çalışma ortamı**: Docker (`kadirliapp_db` Postgres :5432, `kadirliapp_redis` :6379, `kadirliapp_seq` Seq UI :8081 / ingestion :5341) — `docker compose up -d` KadirliApp/ dizininden. launchSettings portları: Api :5005, Web :5203.
- **Loglar**: Console + `KadirliApp.Api/logs/api-*.ndjson` ve `KadirliApp.Web/logs/web-*.ndjson` (JSON, 14 gün) + Seq (`http://localhost:8081`, Application property'siyle Api/Web ayrışır, TraceId ile arama). Hata yanıtlarındaki `meta.traceId` Seq'teki olayla eşleşir.
- **Cache**: Redis'te `cache:*` anahtarları + `cache-group:*` set'leri; `redis-cli --scan --pattern 'cache*'` ile gözlenebilir. Redis çökerse istekler cache'siz devam eder (fail-open).

## Ne Gerçekten Çalışıyor (canlı doğrulandı, 4 Temmuz 2026)
- **Panel girişi gerçek**: `admin / Admin123!` → DB'den kullanıcı bulunur, BCrypt doğrulanır, claim'lere GERÇEK user.Id yazılır. Approve/Verify aksiyonları `approved_by`/`verified_by` kolonlarına gerçek admin id'sini yazıyor (DB'den doğrulandı).
- **Seed**: `DbSeeder` açılışta migration + admin + tüm lookup tablolarını (mahalle, kategoriler, mezarlık, cami vb.) idempotent doldurur. Dashboard'daki "Paneli Test Verileriyle Doldur" butonu `MockDataSeeder`'ı çağırır (idempotent — dolu tablolara dokunmaz): 4 kullanıcı, 5 ilan, 3 duyuru, 2 vefat, 3 eczane+nöbet, 2 kesinti, 2+2 ulaşım hattı, 2 işletme+2 kampanya, 3 etkinlik, 3 mekan, 3 taksici, 2 şikayet.
- **Dashboard gerçek veri**: Toplam kullanıcı / aktif ilan / bekleyen onaylar (5 modülün pending toplamı) / toplam duyuru + "Son Aktiviteler" (son ilan+duyurular) DB'den geliyor (`DashboardViewModel`). **15 Tem:** panel artık inline sorgular yerine `GetDashboardStatsQuery`/`GetRecentActivitiesQuery` (ISender) kullanıyor — 60 sn Redis cache'li.
- **Tüm 13 admin modülü Index'i 200 dönüyor** ve sidebar'da linkli: İlanlar, Duyurular, Etkinlikler, Kampanyalar, Kullanıcılar, Vefat, Eczaneler, Kesintiler, Ulaşım, Taksiciler, Mekanlar, Şehir Rehberi, Şikayetler. Faz 7 ile birlikte bu modüllerin mantıksal eksikleri giderildi (Örn: Duyurular için yeni tür ekleme, mahalle seçimi düzeltmeleri, etkinlik/kampanya ve mekanlar için fotoğraf ve konum eklemeleri yapıldı).
- **API OTP akışı gerçek**: POST `/v1/auth/login` → Redis'e OTP yazar ve döner; `/v1/auth/verify-otp` → kullanıcıyı bulur/oluşturur, gerçek JWT döner (canlı test edildi; route 8 Tem'de `api/auth`'tan `v1/auth`'a taşındı, eski yol 404).

## Ne Gerçekten Çalışıyor — Faz 8 eklemeleri (canlı doğrulandı, 7 Temmuz 2026)
- **Response zarfı kontratı artık uygulanıyor**: `ApiResponseWrapperFilter` tüm başarılı API yanıtlarını `{success:true, data, meta}` zarfına sarıyor (zaten `ApiResponse<T>` dönen eski handler'larda çift sarma yok); `ExceptionMiddleware` hataları `{success:false, error:{code,message}, meta}` + doğru HTTP koduna çeviriyor (NotFound→404 canlı doğrulandı).
- **Admin API (Faz 4 karşılığı) yazıldı**: `Api/Controllers/Admin/` altında 13 controller, `v1/admin/*`, hepsi `AdminPanel` policy korumalı. 15 liste endpoint'i 200 + zarf; approve/ban/unban mutasyonları çalışıyor; yetkisiz istek 401. JWT'deki `user_id` claim'i `CurrentAdminId` ile okunuyor.
- **Application'a yeni CQRS'ler**: `GetDashboardStatsQuery`, `GetRecentActivitiesQuery`, `GetUsersQuery`, `SetUserBanCommand`, `DeleteGuideCategoryCommand` (8 Tem — item/alt kategori varsa 409 CONFLICT; guide FK'ları `ON DELETE RESTRICT`). Web hâlâ eski inline kodunu kullanıyor — Admin API bunları kullanıyor.
- **Güvenlik**: Public `PowerOutagesController` POST/PUT/DELETE artık `AdminPanel` yetkisi istiyor (öncesinde tamamen açıktı). **GÜNCELLEME (16 Tem, Faz 10.1):** bu korumalı kopyalar dahil TÜM admin-işi public yazma uçları silindi — public yüzey artık salt-okunur + 3 bilinçli yazma ucu: deaths POST (`[Authorize]`, pending), files upload (`[Authorize]`, 10 MB, magic-byte), complaints POST (bilinçli anonim).

## Bilinen Sınırlar / Dikkat
- ✅ **ÇÖZÜLDÜ (8 Tem):** Auth route'u `v1/auth` yapıldı; yanlış OTP artık 400 `INVALID_OTP`, banlı/pasif hesap 403 `FORBIDDEN` dönüyor (VerifyOtp handler tipli exception'lara geçirildi — eski `UnauthorizedAccessException`'lar middleware'de 500'e düşüyordu).
- ✅ **ÇÖZÜLDÜ (8 Tem):** Staff CRUD / admin profile / change-password / `[RequirePermission]` ince yetkilendirme (Application katmanında ve Admin API'de tamamlandı ve test edildi).
- Mekan `amenities` alanı jsonb — API'ye JSON-string gönderilmeli (`"{\"WC\":true,...}"`, panelin formatı); düz metin 500 verir (ileride 400'e çevrilebilir).
- ✅ **ÇÖZÜLDÜ (8 Tem):** `Otp:DevMode` artık gerçekten çalışıyor — `RedisOtpService` config'i okumuyordu, düzeltildi; DevMode'da OTP sabit `123456`. **16 Tem:** OTP artık response'ta YALNIZ DevMode'da dönüyor; DevMode=false'ta `ISmsService`'e gidiyor (bugün Dev/log adaptörü). Prod öncesi kalan tek iş: gerçek SMS sağlayıcısı + `Otp:DevMode=false`.
- ✅ **ÇÖZÜLDÜ (13 Tem):** Dosya yükleme tüm ilgili admin formlarına bağlı — Duyuru/Etkinlik/Kampanya/Mekan/Vefat (Create+Edit) ve artık İlanlar (çoklu görsel, kapak yönetimi). Mock verilerde görsel hâlâ yok (görseller elle yüklenmeli).
- Ziyaretçi telemetrisi yok (Dashboard'dan sahte "Günlük Ziyaretçi" kartı kaldırıldı, yerine "Toplam Duyuru" geldi).
- Npgsql `EF.Functions.ILike` Application katmanında kullanılamıyor → aramalar `ToLower().Contains()` deseniyle.
- Timestamptz kolonlara yazarken `DateTime.SpecifyKind(..., DateTimeKind.Utc)` şart.
- ✅ **ÇÖZÜLDÜ (8 Tem):** Birim/entegrasyon testleri + CI/CD (Masterclass Faz 7) tamamlandı. `KadirliApp.Tests` xUnit projesi kuruldu, Testcontainers ile entegrasyon testleri yazıldı ve `.github/workflows/dotnet.yml`

## Bir Sonraki Olası Adımlar (Faz 9 - Sürdürülebilirlik & Production)
- ✅ **TAMAMLANDI (13 Tem):** Panel & UI Geliştirmeleri — dosya yükleme UI entegrasyonu + mobil istemci filtreleri.
- ✅ **TAMAMLANDI (16 Tem — altyapı):** Güvenlik & İletişim (Faz 9.2) — OTP yanıttan kaldırıldı (DevMode hariç), ISmsService/IEmailService soyutlaması (Dev/log adaptörleri, config switch), OTP deneme bloğu, Rate Limiting (Api auth+global, Web panel-login). **KALAN (mobil yayın öncesi):** gerçek SMS sağlayıcısı satın alınıp bağlanması (`Infrastructure/Notifications/`'a implementasyon + DI switch'e case + `Sms:Provider` + `Otp:DevMode=false`) ve o zaman health check'e SMS kontrolü.
- ✅ **TAMAMLANDI (15 Tem):** Gözlemlenebilirlik — Serilog (Console/dosya-JSON/Seq) + traceId + `/health` uçları.
- ✅ **TAMAMLANDI (15 Tem):** Performans & Mimari — Redis distributed cache (MediatR behavior'ları ile invalidation) + Hangfire retry/dead-letter/idempotency.
- ✅ **DEĞERLENDİRİLDİ (15 Tem):** BFF geçişi bilinçli ertelendi — karar, gerekçeler ve geçişi tetikleyecek koşullar Progress.md Faz 9.4'te. Kural: yeni panel özellikleri inline kod yerine HER ZAMAN Application command/query üzerinden yazılmalı (hem BFF hazırlığı hem cache invalidation için).

## 🎯 AKTİF PLAN: Faz 10 — Mobil Öncesi Hazırlık (15 Tem 2026'da açıldı)
- Mobil (Flutter) tarafına geçmeden önce public API'nin hazırlanması için **10 oturum-boyutunda madde** Progress.md Faz 10'da: 10.1 KRİTİK güvenlik taraması (public yazma uçları tamamen anonim!, Files upload anonim 100MB, Users {id}/profile IDOR) → 10.2 auth (refresh/logout/register YOK) → 10.3 users/me + fcm-token → 10.4 nöbetçi eczane + lookup'lar → 10.5-10.6 Ads mobil uçları (kategori/detay/create; me-scoped/favori/extend) → 10.7 bildirim modülü (Notification entity hiç kullanılmıyor) → 10.8 FCM push (Firebase service-account kullanıcıdan istenecek) → 10.9 etkileşim sayaçları → 10.10 kontrat temizliği + API_CONTRACT.md + CORS (AddCors/UseCors hiç yok, ölü config).
- Her oturumda BİR madde; ayrıntılar ve doğrulama kriterleri Progress.md'de. **Referans kuralı:** DOTNET_MASTERCLASS.md ilk referans ama tek kaynak DEĞİL (Faz 7/8/9 geliştirmeleri onu kısmen eskitti) — her maddede mevcut kod + Memory_Bank kontrol edilmeli, çelişkide mevcut kod kazanır.
- Faz 9.2 (SMS + rate limiting) ayrı oturumda; mobil YAYIN öncesi zorunlu ama geliştirme başlangıcına engel değil.
