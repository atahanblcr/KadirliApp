# KadirliApp — Mimari Haritası

> **Bu doküman ne işe yarar?** *"Yarın bir modül eklemek, değiştirmek ya da kaldırmak
> istersek yapının bozulmayacağını nereden bileceğiz? Neyin nerede ve ne amaçla olduğunu
> nasıl bulacağız?"* — Bu dosya o sorunun cevabıdır.
>
> **Bu doküman ne DEĞİLDİR?** Kronolojik bir günlük değil (o `Memory_Bank/Progress.md`),
> öğretici bir rehber değil (o `DOTNET_MASTERCLASS.md`), istemci kontratı değil
> (o `Memory_Bank/API_CONTRACT.md`). Burası **harita**: bugün neyin nerede olduğu.
>
> Son güncelleme: 4 Aralık 2026 (**12.24c push kuyruğu** — kesinti önce, parti döngüsü, panoda kuyruk derinliği — §7 madde 101 · `docs/openapi.json` artık `OpenApiDocTests` ile kilitli). Önceki: 3 Aralık 2026, 4. oturum (**karşılama ekranları** `/tanitim` + **açıklamalı bildirim izni** — §7 madde 100). Önceki: 3 Aralık 2026 (**KARAR 3 — misafir gezinme yok** · **yayın bildirimi** (vefat/etkinlik/kampanya, §7 madde 97) · **e-posta + kod ile giriş** (§7 madde 98) · misafirsiz router (madde 99)). Önceki: 15 Ağustos 2026 (Faz 12.17 — **KVKK: mobil**. Kayıt akışında **ön işaretsiz** rıza kutuları (`ConsentSelection` — tek karar sahibi), `/yasal` · `/yasal/:type` · `/yasal-surum/:id` · `/yasal-onay` ekranları, ayarlardan izin geri alma ve **yeniden onay kapısı**. 🔴 **Metin gösterilemiyorken kayıt AÇILMAZ** — projedeki *"şüphede kalınca göster"* kuralının bilinçli tersi (§7 madde 76). ➕ Plan dışı ek: `GET /v1/legal/versions/{id}` — 12.16 rızayı sürüme bağlamıştı ama o sürümün **metnine** giden bir yol yoktu; vatandaş kabul ettiği metni yeni sürümden sonra bir daha göremiyordu (§7 madde 77). 🐛 Widget testi ilk koşusunda `ConsentCheckTile`'da **gerçek bir taşma** buldu. Önceki: Faz 12.16 — **KVKK: belge yönetimi + rıza kaydı**. `legal_documents` / `legal_document_versions` / `user_consents`, anonim `/v1/legal/*`, `register` gövdesinde **additive** `consents`, panelde **Hukuki Metinler** + yalnız-admin **Rıza Defteri**. 🔑 Modelin merkezinde **sürüm** var, "onaylandı" bayrağı değil — §7 madde 71–74. 🐛 Bozma turu **gerçek bir hata buldu**: kısmi unique indeks altında iki satırı tek `SaveChanges`'te güncellemek **8 koşudan 5'inde** patlıyordu. Önceki: Faz 12.7 — **Sosyal giriş: backend**. `POST /v1/auth/social` (Google/Apple), `user_identities` tablosu, bağla/çöz uçları ve panelde "Bağlı hesaplar". 🔑 Telefon **çıpa olarak kaldı**: sosyal giriş OTP'yi atlamıyor, kayıt **iki jeton birden** istiyor. Doğrulama tümüyle sunucuda ve `aud` kontrolü **iki yönlü** testle kilitli — §7 madde 68–70. Önceki: Faz 12.15 + 12.15b — **Haber bildirimi**: panelden tek tıkla push, `relatedType="news"` deep-link, **terminal** gönderim (kısmi unique indeks) ve görünmez olan haberin bildirimlerinin düşmesi. Plan dışı ekler: **gönderim önizlemesi**, **"bildirimi gönderilmemiş" süzgeci** ve panodan habere **geri bağlantı**. **12.15b:** bildirim tercihi artık **kaynağa göre** seçiliyor — haberin kendi ekseni açıldı ve mevcut satırlar migration'la geri dolduruldu).

## Hangi dokümanı ne zaman okumalı

| Soru | Doküman |
|---|---|
| "Neyin nerede? Nasıl modül eklerim?" | **Bu dosya** |
| "Mobil istemci sunucuyla nasıl konuşuyor?" | `Memory_Bank/API_CONTRACT.md` |
| "Bu karar neden böyle verilmiş?" | `Memory_Bank/Progress.md` + `Memory_Bank/Active_Context.md` |
| "Bu .NET/Clean Architecture kalıbı ne demek?" | `DOTNET_MASTERCLASS.md` |
| "Mobil tasarım sistemi / UX kuralları?" | `Memory_Bank/MOBILE_UX_PLAN.md` |
| "Uçların makine-okur şeması?" | `docs/openapi.json` |
| "Projeyi nasıl çalıştırırım?" | `CLAUDE.md` (30 saniyelik özet), `mobile/README.md` |

---

## 1. Sistem bir bakışta

```
┌──────────────────┐        ┌──────────────────────┐
│  Mobil (Flutter) │        │  Admin Panel (MVC)   │
│  mobile/         │        │  KadirliApp.Web      │
└────────┬─────────┘        └──────────┬───────────┘
         │  HTTPS /v1/*                │  Razor + cookie auth
         │  JWT Bearer                 │
         ▼                             ▼
┌───────────────────────────────────────────────────┐
│  KadirliApp.Api  (ASP.NET Core, port 5005)        │
│  Controllers/ (public) + Controllers/Admin/       │
└────────────────────────┬──────────────────────────┘
                         │  MediatR (Command/Query)
                         ▼
┌───────────────────────────────────────────────────┐
│  KadirliApp.Application  — iş kuralları           │
│  Features/<Modül>/{Commands,Queries,Dtos}         │
└────────────────────────┬──────────────────────────┘
                         ▼
┌───────────────────────────────────────────────────┐
│  KadirliApp.Domain  — varlıklar, enum'lar         │
└───────────────────────────────────────────────────┘
                         ▲
┌───────────────────────────────────────────────────┐
│  KadirliApp.Infrastructure — EF Core, Redis,      │
│  Hangfire, dosya depolama, FCM, JWT               │
└───────────────────────────────────────────────────┘

Dış servisler: PostgreSQL 15 · Redis 7 · Seq (log) · Firebase FCM (push) · SMS sağlayıcısı
```

### Katman kuralı — **yanlış yön DERLENMEZ**

Bu bir "disiplin meselesi" değil, proje referanslarıyla zorlanmış:

```
Domain      → (hiçbir şeye bağımlı değil)
Application → Domain
Infrastructure → Application
Api         → Infrastructure
Web         → Infrastructure, Application
```

`Domain`'e `Microsoft.EntityFrameworkCore` sızdıramazsınız; `Application` içinden
`DbContext`'e dokunamazsınız (`IUnitOfWork`/`IRepository<T>` arayüzleri üzerinden gidilir).
Bir katman ihlali denerseniz **build hata verir** — bu güvence bilinçlidir ve yeni gelen
birinin yanlışlıkla mimariyi bozmasını imkânsız kılar.

Aynı disiplin mobilde de var: `lib/features/<modül>/{data,application,presentation}` ve
ortak `lib/core/*`. Bir feature başka bir feature'ın `presentation`'ına bakmaz.

---

## 2. Klasör haritası

### Backend

| Yol | İçerik |
|---|---|
| `KadirliApp.Domain/Entities/` | 50+ EF varlığı (`Ad`, `Announcement`, `Place`…). Varlıklar kural olarak **veri taşıyıcıdır** — tek istisna **moderasyonlu dört varlık** (`Ad` · `Campaign` · `DeathNotice` · `Event`): 12.11'de moderasyon alanları `init`'e çevrildi ve geçişler (`Approve`/`Reject`/`Archive`/`Resubmit`/`Extend`) varlığın metotlarına indi. ⚠️ Bu **genel bir "zengin domain" kararı değil**, tek bir alan için alınmış hedefli bir karardır (§7 madde 52) |
| `KadirliApp.Infrastructure/Persistence/*Backfill.cs` | 🔑 Açılışta koşan **idempotent geri doldurmalar** (`PowerOutageNeighborhoodBackfill` 12.3, `EventDistrictBackfill` 12.4). ⚠️ **12.5'te bilinçli olarak geri doldurma YOK**: 12.5 öncesi hatların kalkış noktası gerçekten bilinmiyor ve bir tahmin ("hepsi otogardan") vatandaşı **yanlış yere** götürürdü — panel o boşluğu uyarı olarak gösteriyor, doldurmuyor — migration'da kör SQL değil, çünkü eşleştirme kuralı uygulama kodunda (§7 madde 40/45) |
| `KadirliApp.Domain/Enums/` | `UserRole`, `PropertyType`, `LegalDocumentType`… + 🔑 saf değer nesneleri: `OperatingDays` (7 bitlik sefer gün maskesi, **Pazar=0 kaymasının tek çözüm yeri**), `TransportVehicleTypes` (12.5) ve `ModerationStatuses`/`AdStatuses`/`CampaignStatuses`/`DeathStatuses`/`EventStatuses` (12.19c — **`const string`, enum DEĞİL**: değer DB'de `varchar` ve DTO'da metin olarak mobile çıkıyor, §5). ⚠️ 12.19c'ye kadar burada `AdStatus`/`CampaignStatus`/`DeathStatus`/`EventStatus` adlı **dört ölü enum** duruyordu — kendi dosyaları dışında **0** kullanım (ölçüldü), silindiler |
| `KadirliApp.Domain/Common/` | `BaseEntity` (Id/CreatedAt/UpdatedAt), `ISoftDeletable` |
| `KadirliApp.Application/Features/<Modül>/` | **24 modül**, her biri `Commands/`, `Queries/`, `Dtos/` |
| `KadirliApp.Application/Common/` | `IUnitOfWork`, `IRepository<T>`, istisnalar, davranışlar + 🔑 `Moderation/ModerationStatusGuard` (12.10 — `Update*` komutlarına gelen farklı bir durum değerini **reddedip sebebini söyleyen** kapı. ⚠️ Artık *yazmayı engellemiyor* — onu 12.11'den beri derleyici yapıyor; bu kapının işi gelen değeri **sessizce yutmamak**) |
| `KadirliApp.Infrastructure/Persistence/` | `AppDbContext`, `Configurations/`, `DbSeeder`, `MockDataSeeder` |
| `KadirliApp.Infrastructure/Migrations/` | EF migration'ları |
| `KadirliApp.Infrastructure/Jobs/` | Hangfire işleri (aşağıda) |
| `KadirliApp.Infrastructure/{Caching,Files,Identity,Notifications,Health}/` | Redis, dosya depolama, JWT, FCM, health-check |
| `KadirliApp.Infrastructure/Identity/Social/` | 🔑 **Faz 12.7 — sosyal giriş doğrulaması.** `JwksSocialTokenVerifier` (Google **ve** Apple için **tek** gerçekleme: ikisi de OIDC/RS256, fark yalnız `iss`/`aud`/JWKS adresi — yani **veri**, kod değil) · `CachingJsonWebKeySetProvider` (6 saat TTL, tanınmayan `kid`'de **kısmalı** zorla yenileme, erişilemezse **fail-closed**) · `SocialProviderSettings` (issuer ve JWKS adresi **koda gömülü**; yapılandırmadan yalnız client id gelir). ⚠️ Ayarlar **çözülme anında** okunur, DI kaydında değil — kayıt anında okunan bir değer `ConfigureAppConfiguration` ile ezilemez, yani kod kendi testinden erişilemez olurdu (§8 "bilinen test tuzakları") |
| `KadirliApp.Application/Features/Legal/` | 🔑 **Faz 12.16 — KVKK.** `LegalConsentRules` (*"hangi belge sorulur, hangisi kaydı bloklar?"* — tek sahip; 🔴 **yayında sürümü olmayan belge zorunlu OLAMAZ**, yoksa uygulama hiç kayıt alamaz hâle gelirdi) · `LegalConsentWriter` (rıza satırı yazmanın tek sahibi; `SaveChanges` **çağırmaz**, çağıranın işlemine katılır — §7 madde 73) · `LegalProjection` (liste ve detay **aynı** DTO şekli + *"yeniden onay gerekiyor mu?"*nun tek hesaplandığı yer) · `LegalSettings` (zorunluluk kapısı; ⚠️ değer **çözülme anında** okunur) |
| `KadirliApp.Application/Features/News/NewsBodyImages.cs` | 🔑 **Faz 12.14** — metin arası `<img src>`'lerin bulunması/yeniden yazılması (saf). ⚠️ Regex kullanır ve tek gerekçesi girdinin **rastgele HTML değil** kendi temizleyicimizin dar çıktısı olmasıdır — bu bağımlılık görünmezdir, `NewsBodyImagesTests` gerçek sanitizer çıktısıyla besleyerek kilitler |
| `KadirliApp.Infrastructure/News/` | 🔑 **Faz 12.12 — projedeki ilk dış İÇERİK entegrasyonu.** `WordPressNewsSourceClient` (adlandırılmış `HttpClient`, üstel geri çekilmeli 3 deneme, `X-WP-Total*` başlıkları) · `NewsHtmlSanitizer` (`Ganss.Xss`, beyaz liste **Application**'da) · `HttpNewsImageDownloader` (2 MB tavanı + `image/*` denetimi + zaman aşımı; **asla fırlatmaz**). ⚠️ Alım mantığının kendisi burada **değil** — `Application/Features/News/Services/NewsSyncService`; bu ayrım sayesinde bütün senkron testleri **ağa çıkmadan** koşuyor |
| `KadirliApp.Infrastructure/Observability/` | 🔑 `ChannelErrorLogSink` — hata kaydının **isteği bloklamayan** yazıcısı (kuyruk + `BackgroundService`) |
| `KadirliApp.Api/Controllers/` | **18 public controller** (`/v1/*`) + `PublicPagesController` (Y8 — `/gizlilik` · `/hesap-silme`, JSON değil **HTML**, zarfsız, Swagger'da yok; §7 madde 96) |
| `KadirliApp.Api/PublicPages/` | 🔑 `PublicPageHtml` — iki herkese açık sayfanın HTML'i (saf) + **betiksiz** CSP. Hukuki metnin tek kaynağı 12.16'nın yayındaki sürümü |
| `deploy/backup/` | 🔑 **Yedek** (Play Gün 4 — §7 madde 94): `backup.sh` (dump + **geri yükleyerek doğrulama** + görsel arşivi + rotasyon) · `restore.sh` (**geri yüklemenin tek sahibi** — her gece sınanan yol felaket günü koşulacak yolun kendisi) · `healthcheck.sh` · `README.md` (felaket günü runbook'u) |
| `KadirliApp.Api/Controllers/Admin/` | **18 admin controller** (`/v1/admin/*`) + ortak taban |
| `KadirliApp.Api/Authorization/` | `RequirePermissionAttribute` + policy sağlayıcı |
| `KadirliApp.Web/Controllers/` + `Views/` | **24 panel controller** + Razor görünümleri |
| `KadirliApp.Web/{package.json,tailwind.config.js,Assets/,tools/}` | 🔑 **Panel varlık araç zinciri (12.9)** — Tailwind derlemesi + üçüncü taraf kopyalama. ⚠️ `tailwind.config.js`'in `content` listesi `Views/**` ile **sınırlı değil**: rozet renkleri `Common/PanelDisplay.cs`, `Common/PowerOutagePhase.cs` ve `Models/BulkToolbarViewModel.cs`'te yaşıyor; taranmazsa panelin **bütün durum rozetleri sessizce renksiz** kalır |
| `KadirliApp.Web/wwwroot/{css/panel.css,js/panel.js,lib/}` | **Türetilmiş ama COMMİT EDİLEN** varlıklar — depoyu klonlayan `npm` kurmadan paneli açabilmeli. `npm` adımı **CI'da doğrulanır** (sürüklenme kapısı), geliştirici makinesinde zorunlu değil. `lib/` altındaki **altı** kütüphane: `npm run vendor`'ın kopyaladığı `leaflet` · `fontawesome` · `inter` ve `dotnet new mvc`'den kalan ama **hâlâ kullanılan** `jquery` · `jquery-validation` · `jquery-validation-unobtrusive` (`_ValidationScriptsPartial`). 🔴 **12.20b'ye kadar yedincisi vardı** (`bootstrap`, **7,2 MB, 0 referans**): panel 12.9'da Tailwind'e geçince ölmüş ama silinmemişti ve kilit **tek yönlü** olduğu için hiçbir test bunu söylemiyordu — artık `EveryLocalAssetOnDisk_IsReferencedBySomething` söylüyor |
| `KadirliApp.Web/Common/{ContentSecurityPolicyMiddleware,PanelAssetGuard}.cs` | 🔑 CSP başlığı + istek başına nonce · Production'da varlıklar eksikse **uygulama açılmaz** (§7 madde 51) |
| `KadirliApp.Tests/` | `Unit/` + `Integration/` (aşağıda test haritası) |
| `secrets/` | **git'e girmez**; `secrets/README.md` neyin nasıl edinileceğini anlatır |

### Mobil (`mobile/`)

| Yol | İçerik |
|---|---|
| `lib/core/config/` | `Env` (flavor, base URL, `--dart-define` override'ları) |
| `lib/core/network/` | İki Dio istemcisi, `EnvelopeInterceptor`, `AuthInterceptor`, `ApiClient`, hata sözlüğü, `retry_policy` |
| `lib/core/router/` | `app_routes.dart`, `app_shell.dart` (4 sekmeli `StatefulShellRoute`), tek redirect noktası, 🔑 `app_nav.dart` (**kabuk rotasına güvenli gezinme** — §7 kod-dışı) |
| `lib/core/navigation/app_modules.dart` | 🔑 **Modül kaydı** — ızgara + rota + uç listesi tek yerde |
| `lib/core/theme/` | Renk token'ları, `AppPalette` ThemeExtension, açık/koyu tema |
| `lib/core/paging/paged_feed.dart` | 🔑 Ortak sayfalama çekirdeği (yarış, mükerrer eleme, filtre) |
| `lib/core/push/` | 🔑 Push soyutlaması: `PushMessaging` arayüzü + `NoopPushMessaging` + Firebase gerçeklemesi. **Yapılandırma yoksa uygulama push'suz açılır, çökmez** |
| `lib/core/widgets/` | `AppScaffold`, `AppButton`, `AppCard`, `ContactActions`, `LookupDropdown`, `MonthCalendar`… |
| `lib/core/utils/` | `AppDate` (sabit UTC+3), `AppMoney`, `AppLinks`, `AppImage`, `AppShare`, `Debouncer` |
| `lib/core/observability/` | `ErrorReporter` — çökme/hata bildirimi (ateşle-unut, yeniden denemez, kendi hatasını raporlamaz) |
| `lib/core/preferences/app_preferences.dart` | 🔑 **Faz 12.23 — tercih deposunun tek sahibi.** `sharedPreferencesProvider` (7 anahtar; **jeton YOK** — o `flutter_secure_storage`ta) + `preferencesDegradedProvider` + `PreferencesBootstrap.open()`: depo açılamazsa **bellek içine düşer**, uygulama açılır, sebep raporlanır ve durum Ayarlar ekranında **yazılır** (§7 madde 85) |
| `lib/features/<modül>/data/` | Model + repository (yalnız burası Dio görür) |
| `lib/features/<modül>/application/` | Provider'lar, denetleyiciler, saf mantık |
| `lib/features/transport/application/` | 🔑 `operating_days.dart` (**mobilde gün ↔ bit dönüşümünün tek sahibi**, 12.6) · `departure_times.dart` (günü hesaba katan "sıradaki sefer") · `transport_vehicle.dart` |
| `lib/features/news/` | 🔑 **Faz 12.14 — 13. modül.** `presentation/widgets/news_body.dart` gövdenin **tek çizim sahibi** (`flutter_html`; istemcide **ikinci beyaz liste yok**, §7 madde 61) · `data/saved_news_store.dart` "Kaydedilenler"in yerel deposu (kaydın **anlık görüntüsü**, §7 madde 62) · `application/news_text_scale.dart` okuma boyutu (sistem ölçeğiyle **çarpılır** ve `kNewsMaxTextScale` ile **tavanlanır**) |
| `lib/features/legal/` | 🔑 **Faz 12.17 — KVKK mobil.** `application/consent_selection.dart` rıza kutularının **tek karar sahibi** (saf: *"devam edebilir mi, edemiyorsa neden?"*; `initial` **ön işaretsiz** başlar — §7 madde 75) · `application/reconsent_prompt.dart` yeniden onay ekranının **kullanıcı başına** oturumluk işareti · `presentation/widgets/reconsent_gate.dart` sekme kabuğunu saran açılış kapısı |
| `lib/features/onboarding/` | 🔑 **3 Ara 2026 (4. oturum) — karşılama ekranları** (`onboarding/`, rota `/tanitim`; modül kaydında **yok** — hub kartı değil, giriş akışının parçası). `application/onboarding_controller.dart` "görüldü" işaretinin **tek sahibi** (önce bellek içi — §7 madde 85/100) · `presentation/onboarding_screen.dart` üç sayfa; bildirim sayfası `notifications/presentation/widgets/notification_soft_ask.dart`'ı paylaşır (giriş sonrası kapı `NotificationSoftAskGate` da orada) |
| `lib/features/<modül>/presentation/` | Ekranlar + `widgets/` |
| `lib/core/widgets/rich_html_body.dart` | 🔑 **Sunucudan gelen HTML gövdenin ortak çizim çekirdeği** (12.17'de `NewsBody`'den çıkarıldı). İstemcide **ikinci beyaz liste yok** — temizlik sunucuda (§7 madde 61). `NewsBody` sahipliğini korur, **çizimi** buraya delege eder |
| `test/` | **922 test** (87 dosya); klasör yapısı `lib/`'i aynalar |

---

## 3. Modül envanteri

**Nasıl okunur:** "İlan fiyatı doğrulaması nerede?" → İlanlar satırı → `Features/Ads/AdSubmissionRules.cs`.
`<M>` = modül klasör adı. Panel sütunu `KadirliApp.Web/Controllers/` + aynı adlı `Views/` klasörü.

| # | Modül | Backend `Features/` | Public uçlar (`/v1/…`) | Panel | İzin adı | Mobil `lib/features/` | Mobil rota |
|---|---|---|---|---|---|---|---|
| 1 | **İlanlar** | `Ads/` (+`AdSubmissionRules.cs`; geçişler `Domain/Entities/Ad.cs`) | `ads`, `ads/{id}`, `ads/categories`, `ads/categories/{id}/properties`, `ads/{id}/favorite`, `ads/{id}/extend`, `ads/{id}/track-phone`, `ads/{id}/track-whatsapp` | `AdsAdmin`, `AdCategoriesAdmin` | `ads` | `ads/` | `/ilanlar`, `/ilanlar/:id`, `/ilan-ver`, `/ilan-duzenle/:id` |
| 2 | **Duyurular** | `Announcements/` | `announcements`, `announcements/types`, `announcements/{id}`, `…/view`, `…/click` | `AnnouncementsAdmin` | `announcements` | `announcements/` | `/duyurular`, `/duyurular/:id` |
| 3 | **Eczane** | `Pharmacies/` | `pharmacies`, `pharmacies/on-duty`, `pharmacies/schedule`, `pharmacies/{id}` | `PharmaciesAdmin` | `pharmacies` | `pharmacies/` | `/eczaneler`, `/eczaneler/:id` |
| 4 | **Vefat** | `Deaths/` (geçişler `Domain/Entities/DeathNotice.cs`) | `deaths`, `deaths/{id}`, `deaths/cemeteries`, `deaths/mosques` *(vatandaşın `POST deaths`'i **Y21 / KARAR 2** ile kalktı — ilanı yalnız yönetim yayınlar)* | `DeathsAdmin` | `deaths` | `deaths/` | `/vefat`, `/vefat/:id` |
| 5 | **Etkinlikler** | `Events/` (geçişler `Domain/Entities/Event.cs`) | `events`, `events/categories`, `events/calendar`, `events/{id}` | `EventsAdmin` | `events` | `events/` | `/etkinlikler`, `/etkinlikler/:id` |
| 6 | **Kampanyalar** | `Campaigns/` (geçişler `Domain/Entities/Campaign.cs`) | `campaigns`, `campaigns/{id}`, `campaigns/{id}/view-code` | `CampaignsAdmin` | `campaigns` | `campaigns/` | `/kampanyalar`, `/kampanyalar/:id` |
| 7 | **İşletmeler** | `Businesses/` | *(public uç yok — kampanyanın sahibi)* | `BusinessesAdmin` | `businesses` | *(yok)* | — |
| 8 | **Mekanlar** | `Places/` | `places`, `places/categories`, `places/{id}` | `PlacesAdmin` | `places` | `places/` | `/mekanlar`, `/mekanlar/:id` |
| 9 | **Taksi** | `Taxis/` | `taxis/drivers`, `taxis/drivers/{id}`, `taxis/drivers/{id}/call` | `TaxiAdmin` | `taxis` | `taxis/` | `/taksi`, `/taksi/:id` |
| 10 | **Rehber** | `Guide/` | `guide/items`, `guide/items/{id}`, `guide/categories`, `guide/categories/{id}` | `GuideAdmin` | `guide` | `guide/` | `/rehber`, `/rehber/:id` |
| 11 | **Ulaşım** | `Transport/` (+`OperatingDays` · `IntercityRouteProjection` · `TransportDeparturePointResolver`) | `transport/intercity-routes`, `transport/intracity-routes` | `TransportAdmin` | `transport` | `transport/` | `/ulasim` *(detay rotası YOK — §6)* |
| 12 | **Kesintiler** | `PowerOutages/` | `power-outages`, `power-outages/{id}` | `PowerOutagesAdmin` | `power-outages` | `power_outages/` | `/kesintiler`, `/kesintiler/:id` |
| 13 | **Şikayet/İstek** | `Complaints/` | `POST complaints`, `complaints/my` | `ComplaintsAdmin` | `complaints` | `complaints/` | `/sikayet`, `/sikayet-bildir` |
| 14 | **Bildirimler** | `Notifications/` | `notifications`, `…/{id}/read`, `notifications/read-all`, `notifications/fcm-token` | *(yok — gönderim panosu 26. satırda)* | — | `notifications/` (+ `core/push/`) | Bildirim sekmesi |
| 15 | **Kimlik** | `Auth/` (+`SocialIdentityLinker` — bağlamanın tek sahibi) | `auth/login`, `auth/verify-otp`, `auth/register`, `auth/refresh`, `auth/logout`, **`auth/social`**, **`auth/email/request`**, **`auth/email/verify`** (3 Ara 2026; tek oturum sahibi `IdentitySignIn`) | `Account` | — | `auth/` | `/giris`, `/giris/eposta`, `/kayit` |
| 16 | **Kullanıcı** | `Users/` | `users/me`, `users/me/notifications`, `users/me/ads`, `users/me/favorites`, `DELETE users/me`, **`users/me/identities`** (+ `DELETE …/{provider}`) | `UsersAdmin` | `users` | `profile/`, `settings/` | Profil sekmesi, `/ayarlar` |
| 17 | **Dosyalar** | `Files/` | `files/upload`, `DELETE files/{id}` | *(yok)* | — | `files/` | *(ekran yok — ortak repo)* |
| 18 | **Sözlükler** | `Lookups/` | `neighborhoods` (+ modül içi `cemeteries`/`mosques`/`categories`) · **`districts` ve `transport_departure_points` public uç YOK** (ad/etiket/koordinat DTO'da hazır geliyor) | `LookupsAdmin` | `lookups` | `lookups/` | *(ekran yok)* |
| 19 | **Personel** | `Staff/` | *(public uç yok)* | `StaffAdmin` | *(matris dışı — yalnız admin, **12.2'de düzeltildi**)* | *(yok)* | — |
| 20 | **Panel istatistik** | `Dashboard/` | *(public uç yok)* | `Dashboard` | `dashboard` | *(yok)* | — |
| 21 | **Denetim izi** | `Audit/` | *(public uç yok)* | `AuditLogsAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 22 | **Çöp kutusu** | `Trash/` | *(public uç yok)* | `TrashAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 23 | **Global arama** | `Search/` | *(public uç yok)* | `GlobalSearch` | *(matris dışı — **sonucu süzer**, aşağıya bak)* | *(yok)* | — |
| 24 | **Hata kayıtları** | `ErrorLogs/` | `POST client-errors` *(anonim)* | `ErrorLogsAdmin` | *(matris dışı — yalnız admin)* | *(ekran yok — `core/observability/`)* | — |
| 25 | **Giriş denemeleri** | `LoginAttempts/` | *(public uç yok — kayıt giriş akışında düşer)* | `LoginAttemptsAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 26 | **Bildirim gönderimleri** | `PushCampaigns/` | *(public uç yok — kayıt gönderim anında düşer)* | `PushCampaignsAdmin` | *(matris dışı — yalnız admin)* | *(ekran yok — bildirim modülü 14. satırda)* | — |
| 27 | **Haberler** | `News/` (+`WordPressTimeWindow` · `NewsImagePicker` · `NewsHtmlPolicy` · `NewsVisibility` · `NewsStates` · `NewsSearch` · `NewsProjection` · `NewsAdminProjection` · `NewsNotificationText` · `NewsNotificationRules` · `Services/NewsSyncService` · `Services/NewsNotificationCleanup`) | `news`, `news/{id}`, `news/categories` | `NewsAdmin` | `news` | `news/` | `/haberler`, `/haberler/:id`, `/kaydedilen-haberler` |
| 28 | **Haber senkronu** | `News/` (paylaşılan; `NewsSyncHealth` · `Commands/TriggerNewsSyncCommand`) | *(public uç yok — koşu kaydı alım anında düşer)* | `NewsSyncAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 29 | **Hukuki metinler (KVKK)** | `Legal/` (+`LegalConsentRules` · `LegalConsentWriter` · `LegalProjection` · `LegalSettings`) | `legal/documents`, `legal/documents/{type}`, **`legal/versions/{id}`** *(üçü de **anonim**)* · `users/me/consents` (GET+POST) · `auth/register` gövdesindeki `consents` | `LegalAdmin` | `legal` | `legal/` | `/yasal`, `/yasal/:type`, `/yasal-surum/:id`, `/yasal-onay` |
| 30 | **Rıza defteri** | `Legal/` (paylaşılan; `Queries/GetConsentLedgerQuery`) | *(public uç yok — kayıt rıza anında düşer)* | `ConsentLedgerAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 31 | **Performans** | `Performance/` (+`Common/Performance/RequestHistogram` · `PerformanceBehavior`) | *(public uç yok — ölçüm boru hattında düşer)* | `PerformanceAdmin` | *(matris dışı — yalnız admin)* | *(yok)* | — |
| 32 | **Sürüm kapısı** *(Y10)* | `AppVersion/` (`AppVersionPolicy.cs` — yapılandırmadan okur) | **`app/version`** *(anonim)* | *(yok — değer yapılandırmada, panelde DEĞİL: yanlışlıkla şehri kilitleyen bir alan olmamalı)* | — | *(yok — `lib/core/update/`)* | — *(sarmalayıcı, rota değil)* |

**Mobilde ayrıca ekran taşıyan ama backend modülü olmayan klasörler:** `home/` (hub),
`common/`, `dev/` (yalnız debug: `/gelistirici/tasarim`, `/gelistirici/ag`).

### Ana Sayfa ızgarasındaki 13 modül

`mobile/lib/core/navigation/app_modules.dart` → `kAppModules`. Bu liste **tek doğruluk
kaynağıdır**: ızgara kartları, "yakında" ekranları ve (11.13'te) push deep-link eşlemesi
buradan türer. `app_modules_test.dart` her kartın açılabilir bir ekrana gittiğini
denetler — **"işlevsiz buton yok" şartı test edilebilir hâlde**.

### Panelde roller ve izinler (Faz 11.15b)

| Rol | Panelde ne görür |
|---|---|
| `super_admin` / `admin` | Her şey. İzin matrisi bu roller için **atlanır**. |
| `moderator` | Yalnız `admin_permissions`'ta **okuma izni** verilmiş modüller + Dashboard. Yazma/silme/onaylama ayrı bayraklara tabi. **Personel yönetimi, örnek veri basma, denetim izi ve çöp kutusu kapalı.** |
| diğer roller | Panele hiç giremez (`AccountController` girişte reddeder). |

Uygulama noktaları — üçü aynı modül anahtarını kullanır:
`KadirliApp.Web/Authorization/PanelPermissionAttribute.cs` (controller kapısı) ·
`KadirliApp.Web/Common/PanelMenu.cs` (menü, tek liste) ·
`StaffAdminController.Modules` (matris arayüzü).

⚠️ Yeni panel controller'ı eklerken: sınıfa `[Authorize(Roles = "admin,super_admin,moderator")]`
**ve** `[PanelPermission("<modül>")]` yazın, `PanelMenu.Items`'a satır ekleyin. Rol listesine
"moderator" yazıp özniteliği unutursanız moderatör o modülde **sınırsız** yetki kazanır —
`PanelModeratorPermissionTests` bunu yakalar.

⚠️ **Tek modüle ait olmayan bir ekran** ekliyorsanız (Faz 11.16b: `GlobalSearch`) üçüncü bir
desen var: `[Authorize(Roles = "admin,super_admin,moderator")]` + `[PanelPermission]` **yok** +
controller adı `PanelMenu.PermissionFilteredControllers`'ta. Burada izin **ekranın kapısında
değil sorgunun içinde** uygulanır: aranacak modüller `IPanelMenuProvider`'dan gelir, yani
moderatör menüde göremediği bir modülden **tek sonuç bile** almaz.
🔑 Bu istisna yalnız *kanıtlanabildiği* için güvenli: listeye ad yazmak yapısal testi
susturmaya yetmez — `GlobalSearchTests` süzmenin gerçekten çalıştığını ayrıca denetler,
`PanelModeratorPermissionTests` de listenin muafiyet çöplüğüne dönmesini engeller.

⚠️ **Yalnız admin'e açık bir ekran** ekliyorsanız (`StaffAdmin`, `AuditLogsAdmin`, `TrashAdmin`,
`ErrorLogsAdmin`, `LoginAttemptsAdmin`, `PushCampaignsAdmin`) desen farklıdır:
`[Authorize(Roles = "admin,super_admin")]` + `[PanelPermission]` **yok** +
`PanelMenu.Items` satırının `Module`'ü **`null`** + `AdminOnlyControllers`'a controller adı.
Modül anahtarı verirseniz izin matrisinde moderatöre dağıtılabilen ama rol kapısı yüzünden
asla çalışmayacak bir yetki belirir — 11.15b'nin en büyük bulgusu ("karşılığı olmayan yetki")
tam olarak buydu.

🔒 **Faz 12.2'den beri bu kural yapısal testle kilitli**
(`PanelModeratorPermissionTests.AdminOnlyControllers_AreOutsideThePermissionMatrix`):
`AdminOnlyControllers`'taki **her** controller'ın menü satırının `Module`'ü `null` olmak
zorunda. 🐛 Test yazıldığı gün **kırmızıydı**: dört ekrandan üçü kurala uyuyordu ama
`StaffAdmin` hem listede hem de `Module = "staff"` taşıyordu, yani "staff" izin matrisinde
görünüyor ve yöneticinin moderatöre verdiği o yetki hiçbir zaman çalışmıyordu. Aynı commit'te
düzeltildi; `admin_permissions`'taki ölü satırlar migration ile temizlendi.
⚠️ Komutlar hâlâ `AuditModule = "staff"` yazıyor — karşılığı `PanelDisplay.NonMatrixModules`'ta
(yoksa denetim izi ekranı ham İngilizce basar).

### Arka plan işleri (Hangfire)

> 🔴 **İşleri YALNIZ API süreci koşturur** (Play Gün 3 — §7 madde 91). Panel aynı Hangfire
> deposuna yalnız **iş atar** (`IBackgroundJobClient`); sunucu kurmaz. Yerelde yalnız paneli
> açarsanız kuyruğa atılan işler (ör. *"Senkronu başlat"*) API açılana kadar **bekler** — bu
> beklenen davranış, hata değil.

| İş | Ne yapar | Sıklık |
|---|---|---|
| `ExpireAdsJob` | Süresi dolan ilanı `approved` → `expired` | Saatlik |
| `ArchiveDeathsJob` | `auto_archive_at` geçen vefat ilanını arşivler | Günlük |
| `PublishScheduledAnnouncementsJob` | Zamanlanmış duyuruyu yayınlar + bildirim satırı üretir | Dakikalık |
| `SendPushNotificationsJob` | Gönderilmemiş bildirimleri FCM'e yollar | Dakikalık |
| `PurgeErrorLogsJob` | Hata kaydı saklama süresi: çözülmüş 30 gün, çözülmemiş 90 gün | Günlük |
| `SecurityAlertJob` | İşlenmemiş şüpheli giriş denemelerini **tek e-postada** gruplar, `super_admin`'lere yollar (kural+alıcı başına saatte 1 kısma) | 5 dakikada bir |
| `PurgeLoginAttemptsJob` | Giriş denemesi saklama süresi: başarılı 90 gün, başarısız 180 gün | Günlük |
| `PurgeNotificationsJob` | **Okunmuş** bildirimler 90 gün sonra silinir; kampanya satırı **kalır** | Günlük |
| `SyncNewsJob` | WordPress'ten yeni/değişen haberleri çeker (imleç yoksa önce arşiv derinleştirmesi) | 15 dakikada bir |
| `ReconcileNewsJob` | Kaynakta olmayan haberi `gone`, geri döneni `published` yapar — **silmeyi öğrenmenin tek yolu** | Gecelik 03:00 |
| `NewsSyncTriggerJob` | Panelin "Senkronu başlat" butonunun kuyruğa attığı koşu (istek içinde koşmaz — 12.13) | İstekle |
| `PurgeNewsSyncRunsJob` | Senkron koşu defterinin saklama süresi: 30 gün (günde ~96 satır) | Günlük |
| `MirrorNewsBodyImagesJob` | **12.14 öncesinden** kalan haberlerin gövde görsellerini aynalar (turlu, idempotent) — senkron yalnız *kaynakta değişen* haberi yeniden yazdığı için o kayıtlar başka türlü hiç düzelmezdi | Saatlik |

⚠️ Panoya (`/hangfire`) erişen biri `PurgeLoginAttemptsJob`'ı elle tetikleyerek **yeni
topladığımız güvenlik kanıtını silebilir** — panonun korumasının 12.2'de gözden geçirilmesi
(`HangfireDashboardAuthorizationFilter` + `ForwardedHeaders`) tesadüf değil.

---

## 4. 🔑 Reçete: **Modül EKLE**

Sırayla; her adım bir öncekine dayanır. (Örnek: "Kayıp Eşya" modülü.)

### Backend

1. **Varlık** — `KadirliApp.Domain/Entities/LostItem.cs`, `BaseEntity`'den türet.
   Silinebilir olacaksa `ISoftDeletable` ekle (`DeletedAt`).
2. **Yapılandırma** — `KadirliApp.Infrastructure/Persistence/Configurations/LostItemConfiguration.cs`:
   tablo/kolon adları **snake_case**, indeksler, ilişkiler. Soft-delete varsa global query
   filtresi burada.
3. **`AppDbContext`** — `DbSet<LostItem> LostItems` ekle.
4. **Migration** —
   `dotnet ef migrations add AddLostItems -p KadirliApp.Infrastructure -s KadirliApp.Api`
   → üretilen SQL'i **oku**, sonra `dotnet ef database update`.
5. **Feature klasörü** — `KadirliApp.Application/Features/LostItems/`:
   - `Dtos/LostItemResponseDto.cs`, `Dtos/QueryLostItemDto.cs` (sayfalama/filtre)
   - `Queries/GetLostItemsQuery.cs`, `Queries/GetLostItemByIdQuery.cs`
   - `Commands/CreateLostItem/…`, `Commands/UpdateLostItem/…`, `Commands/DeleteLostItem/…`
   - MediatR handler'ları `IUnitOfWork` üzerinden çalışır — `DbContext`'e **dokunmaz**.
6. **Public controller** — `KadirliApp.Api/Controllers/LostItemsController.cs`,
   `ApiControllerBase`'den türet, `[Route("v1/lost-items")]`.
   ⚠️ Yol **kebab-case** olmalı (§6, `SlugifyParameterTransformer` çok kelimeli controller
   adını zaten çevirir; elle `[Route]` yazarken de kebab yaz).
   Public listede görünürlük filtresini **controller'da zorla**
   (`dto.IsActive = true;` gibi) — DTO'dan gelen değere güvenme.
7. **Admin controller** — `KadirliApp.Api/Controllers/Admin/LostItemsAdminController.cs`,
   **`AdminApiControllerBase`'den türet** (yetki politikası orada), her eyleme
   `[RequirePermission("lost-items", "read|create|update|delete|approve")]`.
8. **İzin adı** — `lost-items` anahtarını **`PanelMenu.Items`'a** yaz (adım 9). İzin matrisi
   (`StaffAdminController.Modules`) **o listeden türüyor**, yani modül Personel ekranında
   kendiliğinden belirir ve yönetici moderatöre okuma/yazma/onay bayraklarını oradan verir.
   Yetkiler kullanıcı başına **`admin_permissions`** tablosuna yazılır; izin denetimi
   (`IPermissionService.HasAsync` → hem API'nin `[RequirePermission]`'ı hem panelin
   `[PanelPermission]`'ı) **yalnız o tabloyu** okur. İzin verilmemişse moderatör 403 alır.
   ⚠️ **`permissions` / `role_permissions` tablolarına satır eklemene gerek YOK.** Şemada
   duruyorlar ama **çalışma anında hiç okunmuyorlar** — 12.13'te ölçüldü (canlıda 0 satır) ve
   13 Ağu 2026'da kaynak taramasıyla doğrulandı: `RolePermission` yalnız `AppDbContext` ve
   kendi yapılandırmasında geçiyor, hiçbir sorgu ona dokunmuyor.
   📌 Bu adım, doküman testinin **yakalayamadığı** çürüme sınıfının canlı örneğiydi: atıfları
   geçerliydi (tablolar gerçekten var), dilbilgisi sağlamdı ve **yanlıştı**. Doküman testi
   *sarkan işaretçi* garantisi verir, **doğruluk** garantisi değil.
9. **Panel** — `KadirliApp.Web/Controllers/LostItemsAdminController.cs` +
   `Views/LostItemsAdmin/{Index,Create,Edit}.cshtml`. Mevcut bir modülün view'larını
   kopyalayıp uyarlamak en hızlısı (tablo + filtre + form deseni sabittir).
   Sınıfa **`[Authorize(Roles = "admin,super_admin,moderator")]` + `[PanelPermission("lost-items")]`**
   yazın ve **`PanelMenu.Items`'a bir satır ekleyin** (§3 "Panelde roller ve izinler").
10. **Kontrat** — `Memory_Bank/API_CONTRACT.md`'ye uçları ve DTO alanlarını yaz;
    `docs/openapi.json`'ı yenile.
11. **Testler** — en az:
    - görünürlük (`ModuleVisibilitySweepTests` desenine bir test ekle),
    - yetki (yeni uçlar `EndpointAuthorizationSweepTests`'te **kendiliğinden** kapsanır —
      anonim yazma ucu eklediysen o testin beklenen listesini bilinçli güncelle),
    - iş kuralı varsa birim testi (`AdSubmissionRulesTests` deseni).

### Mobil

12. **Model + repository** — `lib/features/lost_items/data/`:
    `lost_item.dart` (freezed değil, elle `fromJson` — proje deseni budur) +
    `lost_items_repository.dart` (yalnız burası `ApiClient` görür).
13. **Provider'lar** — `lib/features/lost_items/application/`:
    liste sayfalıysa **`PagedFeedController`** kullan (yeniden yazma).
    ⚠️ Her uç provider'ına **`retry: apiRetry`** ver (yoksa Riverpod 3 hatalı provider'ı
    sınırsız yeniden dener).
14. **Ekranlar** — `presentation/lost_items_screen.dart` (+ detay). `AppScaffold` kullan
    (pull-to-refresh + offline şeridi + kaydırma fiziği düzeltmesi orada).
15. **Rota** — `lib/core/router/app_routes.dart`'a sabit ekle, `app_router.dart`'a `GoRoute`.
    ⚠️ Form/detay rotalarını **kardeş** yap, iç içe değil (§6).
16. **Modül kaydı** — `lib/core/navigation/app_modules.dart` → `kAppModules`'a bir
    `AppModule(...)` satırı, `ready: true`. Izgara ve "yakında" ekranı kendiliğinden uyar.
17. **Testler** — `test/features/lost_items/`: model ayrıştırma + ekran durumları
    (boş/yükleniyor/hata) + varsa saf mantık.
18. **Doküman** — bu dosyadaki modül tablosuna satır ekle.
    ⚠️ `ArchitectureDocTests` tabloyu gerçekle karşılaştırıyor: satırı eklemezsen
    **`dotnet test` kırmızı olur.**

---

## 5. 🔑 Reçete: **Modül DEĞİŞTİR**

### DTO alanı eklemek — güvenli (additive)

Yeni alan eklemek kontratı **kırmaz**: mobil istemci bilmediği JSON alanlarını yok sayar,
eski sürümdeki uygulamalar çalışmaya devam eder. Yapılacaklar: DTO + Query/Command
projeksiyonu → `API_CONTRACT.md` → mobil modelde alanı oku → ekranda göster.

### DTO alanı silmek / yeniden adlandırmak — **KIRICI**

Mağazadaki eski sürümler o alanı okumaya devam eder. Kural:
1. Önce yeni alanı ekle, ikisini birlikte doldur.
2. Mobil yeni alana geç, sürüm yayınla.
3. Kullanıcıların ezici çoğunluğu güncelledikten **sonra** eski alanı sil.

Bu üç adım aynı gün yapılamaz — planla.

### Uç davranışını değiştirmek

- **Görünürlük kuralı** (hangi kayıtlar dönüyor): `ModuleVisibilitySweepTests` kırılır —
  kırılması doğrudur, testi bilinçli güncelle.
- **Sıralama / sayfalama:** sayfalar arası tutarlılığı bozmayan biçimde yap. Yeni bir
  `?sort=` değeri eklemek additive'dir (bilinmeyen değer varsayılana düşmeli);
  **varsayılanı değiştirmek** mobil listeyi sessizce ters çevirir.
- **Sayfalamayı kaldırmak/eklemek:** `data` şekli değişir (`[…]` ↔ `{items,…}`) →
  istemci ayrıştırıcısı patlar. `power-outages` bilerek sayfasız (§6).
- **Doğrulama sıkılaştırmak:** eski istemciler 400 almaya başlar. Gevşetmek güvenlidir.

### İş kuralı değiştirmek

Kural `Features/<M>/` içindedir (handler ya da `…Rules.cs`). Değiştirmeden önce:
`grep -r "KuralAdı" KadirliApp.Tests/` — hangi test kilitliyor? O testi **önce** güncelle,
sonra kuralı; böylece testin gerçekten o kuralı tuttuğunu görürsün.

### Mobil ekran değiştirmek

Ortak bileşene dokunuyorsan (`AppScaffold`, `PagedFeedController`, `ContactActions`,
`FilterChoiceChip`, `MonthCalendar`, `LookupDropdown`) **tek düzeltme 10+ ekranı
etkiler** — bu bir avantaj (11.12'de tek pull-to-refresh düzeltmesi 11 ekranı onardı) ama
tam süiti koşmadan commit etme.

---

## 6. 🔑 Reçete: **Modül KALDIR**

1. **Mobil önce.** `kAppModules`'tan satırı sil → ızgara kartı ve rota kaybolur.
   `app_routes.dart` + `app_router.dart`'tan rotaları, `lib/features/<m>/` klasörünü ve
   `test/features/<m>/` testlerini sil. Modülü referans veren ortak ekranlar
   (hub şeridi, deep-link eşlemesi) kalmışsa temizle.
2. **API uçları.** `Controllers/<M>Controller.cs` ve `Controllers/Admin/<M>AdminController.cs`
   sil. ⚠️ Mağazadaki **eski sürümler o uçları çağırmaya devam eder** → uç kaldırıldığında
   404 alır ve ekranı hata gösterir. Kabul edilebilirse sil; değilse önce uç "boş liste"
   döndürsün, bir sürüm sonra kaldırılsın.
3. **Panel.** `KadirliApp.Web/Controllers/<M>AdminController.cs` + `Views/<M>Admin/`,
   ayrıca menüdeki bağlantı (`Views/Shared/_Layout.cshtml`).
4. **Application.** `Features/<M>/` klasörünü sil. Başka modül bu DTO'ları kullanıyorsa
   derleme hatası verir — iyi haber, sessiz kalmaz.
5. **İzin.** `permissions` tablosundan modül iznini ve `role_permissions`/`admin_permissions`
   satırlarını temizleyen bir migration yaz.
6. **Veri — en kritik adım.** Tablo kalabilir mi?
   - **Soft-delete'li veriye ne olur?** `deleted_at` dolu satırlar zaten görünmüyor;
     tabloyu düşürürsen **geri dönüşü olmayan** silme yaparsın.
   - **Önerilen:** tabloyu düşürme. `DbSet`'i ve varlığı kaldır, tabloyu veritabanında
     bırak (yer kaplaması ihmal edilebilir, veri kurtarılabilir kalır). Migration'da
     yalnız yabancı anahtarları/indeksleri düşür.
   - Gerçekten silinecekse **önce yedek al** (`pg_dump -t tablo_adi`).
7. **Doküman.** Bu dosyadaki modül tablosundan satırı sil (yoksa `ArchitectureDocTests`
   kırmızı olur — bilerek), `API_CONTRACT.md`'den uçları çıkar, `openapi.json`'ı yenile.
8. **Testler.** `KadirliApp.Tests` içindeki modüle özel testleri sil; süpürme testleri
   (`EndpointAuthorizationSweepTests`) kendiliğinden uyar.

---

## 7. 🔑 GÖRÜNMEZ SÖZLEŞMELER

Koda bakarak anlaşılmayan, bozulunca **sessizce** hasar veren bağımlılıklar (**101 madde**). Hepsi
**testle kilitli** — 1–22 `KadirliApp.Tests/Integration/Contracts/InvisibleContractsTests.cs`
(⚠️ **bu satır yaklaşıktır**: o dosyada 12 test var, 13–22'nin kilitleri başka dosyalarda —
maddenin gerçekten hangi dosyada kilitli olduğu **`Memory_Bank/Contract_Audit.md`**'de satır
satır yazılı),
**23–26 (Faz 11.15c)** `Integration/Panel/PanelBusinessRuleTests.cs`, **27 (Faz 11.17)**
`Integration/Panel/PanelPowerOutageFilterTests.cs`, **28 (Faz 11.17)**
`Integration/Panel/PanelTrashTests.cs`, **29 (Faz 11.18)**
`Integration/Panel/PanelBulkActionTests.cs`, **30 (Faz 11.18)**
`Integration/Panel/PanelSortingTests.cs`, **31–33 (Faz 12.1)**
`Integration/Panel/PanelErrorLogTests.cs` + `Unit/Application/Observability/`,
**34–36 (Faz 12.2)** `Integration/Panel/PanelLoginAttemptTests.cs` +
`Unit/Application/Security/`, **37–39 (Faz 12.2b)**
`Integration/Panel/PanelPushCampaignTests.cs` + `Unit/Application/Notifications/`,
**40–42 (Faz 12.3)** `Integration/Panel/PanelPowerOutageNeighborhoodTests.cs` +
`Unit/Application/PowerOutages/`, **43–45 (Faz 12.4)**
`Integration/Panel/PanelEventDistrictTests.cs` + `Unit/Application/Events/`,
**46–48 (Faz 12.5)** `Integration/Panel/PanelTransportFieldModelTests.cs` +
`Unit/Application/Transport/`
içinde (panelin canlı denetiminde bulundular ve
gerçek Postgres isterler). **49–50 (Faz 12.6)** istisnadır — tümüyle **istemci
tarafı** oldukları için karşılıkları mobilde:
`mobile/test/features/transport/{operating_days_test.dart,departure_times_test.dart,transport_screen_test.dart}`.
**51 (Faz 12.9)** `Integration/Architecture/PanelExternalOriginTests.cs` +
`Integration/Panel/PanelContentSecurityPolicyTests.cs` + `Unit/Web/PanelAssetGuardTests.cs`,
**52–53 (Faz 12.10/12.11)** `Integration/Architecture/ModerationSingleOwnerTests.cs` +
`Integration/Panel/PanelModerationOwnershipTests.cs` + `Unit/Application/Moderation/`,
**54–57 (Faz 12.12)** `Unit/Application/News/` (`WordPressTimeWindowTests` ·
`NewsSourceRulesTests` · `NewsArticleTransitionTests`) +
`Integration/News/` (`NewsSyncTests` · `NewsEndpointTests`) +
`Integration/Architecture/NewsSourceOwnershipTests.cs`,
**58–60 (Faz 12.13)** `Integration/Panel/PanelNewsTests.cs` + `Unit/Application/News/` (`NewsSearchTests` · `NewsStatesTests`).
**63 (Faz 12.14)** `Unit/Application/News/NewsBodyImagesTests.cs` (saf) +
`Integration/News/NewsSyncTests.cs` (davranış: aynalama · sağlama sırası · tekilleştirme ·
geri doldurma). **61–62 (Faz 12.14)** 49–50 gibi **tümüyle istemci tarafı**, karşılıkları mobilde:
`mobile/test/features/news/{news_body_test.dart,news_screen_test.dart,news_detail_screen_test.dart,news_card_test.dart,news_article_test.dart}`.
**64–66 (Faz 12.15)** `Integration/Panel/PanelNewsNotificationTests.cs` (davranış — gerçek Postgres) +
`Unit/Application/News/` (`NewsNotificationTextTests` · `NewsNotificationRulesTests` ·
`NewsArticleTransitionTests`'in bildirim bölümü).
**67 (Faz 12.15b)** `Integration/Panel/NotificationPreferenceAxisTests.cs`.
**68–70 (Faz 12.7)** `Unit/Infrastructure/SocialTokenVerifierTests.cs` (saf — **gerçek RSA
anahtarıyla imzalanmış gerçek biçimli jetonlar**, sahte JWKS) + `Unit/Infrastructure/JwtProviderSocialTokenTests.cs`
(jeton türü ayrımı) + `Unit/Application/Auth/SocialProvidersTests.cs` +
`Integration/Auth/SocialLoginTests.cs` (davranış — gerçek Postgres ve **gerçek doğrulayıcı**).
**71–74 (Faz 12.16)** `Unit/Application/Legal/` (`LegalConsentRulesTests` · `LegalDocumentVersionTests` — saf) +
`Integration/Legal/` (`LegalConsentTests` · `LegalPublishTests` — davranış, gerçek Postgres) +
`Integration/Panel/PanelLegalTests.cs` (izin + panel davranışı) +
`Integration/Architecture/LegalImmutabilityStructureTests.cs` (**yapısal — kaynak taraması
değil YANSIMA**: `init` erişimcisi IL'de `modreq(IsExternalInit)` taşır; kapsam **tipin
kendisinden** türetilir, elle tutulan şey yalnız **muafiyetler**dir).
**75–76 (Faz 12.17) istemci tarafı** — 49–50 ve 61–62 gibi tümüyle mobilde:
`mobile/test/features/legal/{consent_selection_test.dart,register_consent_test.dart,reconsent_test.dart,legal_documents_screen_test.dart}`
(+ golden: `module_cards_golden_test.dart`'ın `ConsentCheckTile` sayfası).
**77 (Faz 12.17)** `Integration/Legal/LegalVersionEndpointTests.cs` (davranış — gerçek Postgres).
**78–80 (Faz 12.19)** — üçü de **container gerektirmeyen yapısal/saf** kilitler + bir davranış ayağı:
`Unit/Application/Common/DevelopmentOnlyBehaviorTests.cs` (saf — kapının kendisi, **iki yönlü**) +
`Integration/Architecture/DevelopmentOnlyCommandTests.cs` (**yansıma**: boru hattı kaydı ve sırası,
panel aksiyonlarının POST + ortam kapısı, `MockDataSeeder`'a host'tan doğrudan erişim yok) +
`Integration/Panel/PanelSeedActionTests.cs` (davranış — GET reddi · antiforgery · rol · Production 404 ·
denetim izi; ⚠️ **sahte** `IMockDataSeeder` ile, paylaşılan panel veritabanına yazmadan) +
`Integration/Dashboard/MockDataSeederTests.cs` (seeder'ın **kendi** davranışı, **kendi** veritabanında) +
`Integration/Architecture/ModerationSingleOwnerTests.cs`'in 12.19c ayağı
(`NoModeratedEntity_WritesARawStatusLiteral` — yasak kelime dağarcığı `*Statuses` sınıflarından
**yansımayla** türetilir) + `Integration/Architecture/CommentReferenceTests.cs`.
**81 (Faz 12.20a)** `Integration/Panel/PanelAuthenticationTests.cs` — **üç ayaklı ve üçü de gerekli**:
`ThePanel_FailsClosed_WhenAnActionForgetsItsAuthorizeAttribute` (kapının **varlığı**; iddia
`Program.cs`'in kaynağından değil **çalışan uygulamanın servislerinden** okunur — politikayı yazıp
kaydetmeyi unutmak mümkün ve o durumda kaynak taraması yeşil kalırdı, madde 51'in
"kaynak ≠ yanıt" ayrımı) · `NoAdminPanelController_OptsOutOfAuthorization` (kapının **istisnaları**;
muafiyet artık **aksiyon** granülaritesinde) · `TheScaffoldingPages_AreGone` +
`TheErrorPage_StaysOpenToAnonymousVisitors` + `TheLivenessProbe_IsNotRedirectedToLogin`
(**davranış**, ve **iki yönlü**: "hiçbir /Home adresi açılmıyor" gerçeklemesi de yeşil kalırdı).
⚠️ `TheScaffoldingPages_AreGone` bilinçli olarak **oturumlu** istemciyle ölçer: fallback policy
eşleşmeyen isteklere de uygulandığı için anonim yanıt *"aksiyon silindi"* ile *"aksiyon duruyor ama
korumalı"*yı **ayırt edemez** — ikisi de 302'dir.
**82 (Faz 12.21b)** `Integration/Panel/SchemaMigrationLockTests.cs` — **davranış, gerçek Postgres
ve ÜÇ ayaklı**: iki eşzamanlı açılışın **kesişmediği** · kilidin **bırakıldığı** (yoksa birinci
iddia, kilidi hiç bırakmayan bir gerçeklemede de yeşil kalırdı — §7 madde 68'in dersi) · **düşen**
bir göçün de kilidi bıraktığı (12.13'ün *"kurtarma da yazılır"* dersi).
⚠️ Sahte bir bağlantıyla yazılamaz: kilit bir `if` değil, **veritabanının bir özelliği**.
**83 (Faz 12.22a)** `Unit/Application/Performance/RequestHistogramTests.cs` (**saf** — çekirdek;
yaklaşıklığın **yönü**, birleştirmenin **toplama** olduğu, serileştirmenin **iki yönlü** olduğu) +
`Unit/Application/Performance/PerformanceBehaviorTests.cs` (**davranış + boru hattındaki YER**:
`Measurement_WrapsTheCache_NotTheOtherWayAround` ve `Measurement_RunsAfterTheEnvironmentGuard`) +
`Integration/Panel/PanelPerformanceTests.cs` (ekranın **kendi ölçümünü** gösterdiği — boş bir
kabuk değil).
🔑 Sıra iddiası **iki testte birden** yaşıyor ve bu bilinçli: `DevelopmentOnlyCommandTests`
*"kapı en başta"* der, bu dosya *"ölçüm hemen ardından ve cache'ten önce"* der. İkisi çakışsaydı
biri diğerini **sessizce** geçersiz kılardı.
**70 (Y18 — tersine döndü)** `Integration/Auth/PhonelessRegistrationTests.cs` (**iki yönlü**: bayrak kapalıyken telefon yolu kapalı — kayıt arka kapısı dahil · sosyal kayıt telefonsuz uçtan uca · iki telefonsuz kullanıcı yan yana · son giriş yolu çözülemez) + `Unit/Api/ProductionReadinessGuardTests.cs` (yalnız sosyal açık → **açılır**; ikisi de kapalı → **durur**) + istemci `mobile/test/features/profile/current_user_model_test.dart` (`phone` null ayrıştırılır). `JwtProviderSocialTokenTests` jeton türü ayrımını **hâlâ** kilitliyor (gerekçesi güncellendi).
**87 (Faz 12.24a)** `Unit/Application/Files/UploadPolicyTests.cs` (saf: ad temizleyici + tür tespiti) + `Unit/Infrastructure/FileStorageGateTests.cs` (**kapsam yansımayla türer**: `IFileStorageService`'i uygulayan **her** somut tip denenir — yarınki S3 gerçeklemesi kapıyı taşımıyorsa kendiliğinden kırmızı; **iki yönlü**: kötü dosya reddedilir *ve* gerçek görsel tespit edilen türüyle kabul edilir) + `Integration/Panel/PanelUploadSecurityTests.cs` (panelin **gerçek** formu; ret **sessiz değil** — sebep ekranda) + `Integration/Security/ApiSecurityHeadersTests.cs` (`/uploads` ikinci hattı + B5 başlıkları).
**88 (Y10)** `Unit/Application/AppVersion/AppVersionPolicyTests.cs` + `Integration/AppVersion/AppVersionEndpointTests.cs` (**anonimlik** sözleşmenin kendisi) + **istemci tarafı** `mobile/test/core/update/update_policy_test.dart` (iki yönlü + fail-open + Kural 5).
**89 (Y11) istemci tarafı** → `mobile/test/core/network/api_client_test.dart` (429/500/502/503 oturumu korur · 403 temizler).
**90 (Y2) istemci tarafı** → `mobile/test/release/release_config_test.dart` (kapının varlığı · base64 çözümü · imza kapısından önce) — ⚠️ Kotlin kapısını bir Dart testi **çalıştıramaz**; iki yön gerçek `flutter build appbundle` ile ölçüldü.
**97–99 (3 Ara 2026 — misafir yok · yayın bildirimi · e-posta girişi)** `Integration/Panel/PublicationNotificationTests.cs` (MediatR üzerinden + `pg_indexes`) · `Integration/Auth/EmailLoginTests.cs` + `Unit/Application/Auth/EmailAddressesTests.cs` + `Unit/Api/ProductionReadinessGuardTests.cs` + `mobile/test/features/auth/email_login_test.dart` · `mobile/test/features/auth/login_flow_widget_test.dart` (**iki yönlü**: oturumsuz her modül adresi → Giriş **ve** hukuki metinler açık).
**101 (4 Ara 2026 — 12.24c push kuyruğu)** `Unit/Application/Notifications/PushQueuePolicyTests.cs` · `Integration/Notifications/PushNotificationsJobTests.cs` · `Integration/Panel/PanelPushQueueTests.cs`.
**100 (3 Ara 2026, 4. oturum — tanıtım + açıklamalı bildirim izni)** `mobile/test/features/notifications/push_controller_test.dart` · `mobile/test/features/notifications/notification_soft_ask_test.dart` · `mobile/test/features/onboarding/onboarding_test.dart` (**iki yönlü**).
**94–96 (Play Gün 4)** `Integration/Deploy/BackupScriptTests.cs` (betiklerin **kendisi**, gerçek `postgres:15`'te) + `Unit/Deploy/ProductionStackTests.cs` · `Integration/Legal/LegalConsentTests.cs` + `Unit/Infrastructure/QueryFilterRelationshipTests.cs` (**kapsam EF modelinden**) · `Integration/Legal/PublicPagesTests.cs` + `Unit/Api/ProductionReadinessGuardTests.cs`.
**84 (Faz 12.22b)** `Integration/Architecture/TrigramIndexTests.cs` — **davranış, gerçek Postgres
ve kapsam VERİTABANINDAN türer** (`pg_indexes`), migration taramasından değil: indeksi elle SQL'le
ya da ikinci bir migration'la ekleyen de yakalanır. **Üç ayaklı:** ölü indeks yok ·
*hiç* trigram indeksi yoksa **kırmızı** (boş küme üzerinde her iddia doğrudur) · ve kuralın
**premisi** (*"aramalar kolonu küçük harfe çeviriyor"*) hâlâ geçerli mi — premis çökerse kural
yanlış hâle gelir ama **yeşil kalırdı**.
⚠️ **80 bilinçli olarak EKSİK bir kilittir ve bunu kendisi yazıyor**: sarkan işaretçiyi yakalar,
*yanlış iddiayı* yakalayamaz (madde 67'nin `VacuousOnAFreshDatabase` dürüstlüğü deseni).
⚠️ **77'nin kilidi İKİ YÖNLÜ ve ikinci yön şart** (§7 madde 68'in dersi): *"taslak 404 döner"*
iddiası, **hiçbir sürümü döndürmeyen** bir gerçeklemede de yeşil kalırdı —
`ALiveVersion_SaysItIsLive…` ile `ASupersededVersion_IsStillReadable…` birlikte reddin
sebebinin **gerçekten yayınlanmamışlık** olduğunu gösterir.
⚠️ **75 bir kez daha farklı bir tür:** kural **saf bir sınıfta** yaşıyor ve **tek karakterle**
bozulabiliyor; bu yüzden kilidi hem **saf** (`consent_selection_test`) hem **davranış**
(`register_consent_test` — kutunun gerçekten boş çizildiği *ve* butonu kapattığı) ayaklarıyla
kuruldu. Yalnız saf test yazılsaydı ekran kendi başlangıç değerini üretmeye başladığında
kural sessizce delinirdi.
⚠️ **72 bir kez daha farklı bir tür:** üç ayağı var ve **ilki testle ölçülemez** —
`version.Body = "…"` bir derleme hatasıdır (`CS8852`), yani onu ölçen şey derlemenin
kendisidir; yapısal test o **derleyici güvencesinin sökülmesini** kilitler (12.11'in
madde 53 ile aynı ayrımı).
⚠️ **73 iki yönlü ölçülür ve ikinci yön şart:** "eksik rıza reddedilir" iddiası,
*hiçbir kaydı kabul etmeyen* bir gerçeklemede de yeşil kalırdı.
`ARejectedRegistration_LeavesNoUserBehind_SoThePhoneStaysRegisterable` **aynı telefonla
ikinci denemenin başarılı olduğunu** gösterir — yani reddin arkasında iz kalmadığını.
⚠️ **68 bir kez daha farklı bir tür:** kilidi **iki yönlüdür** ve ikinci yön olmadan
birincisi zayıftır — *"yanlış `aud`'lu jeton reddedilir"* iddiası **hiçbir jetonu kabul
etmeyen** bir gerçeklemede de yeşil kalır. `TheSameToken_IsAccepted_OnceItsAudienceIsOneOfOurs`
birebir aynı jetonun, yalnız `aud` listesine eklendiğinde **kabul edildiğini** gösterir; ikisi
birlikte reddin sebebinin **gerçekten o kontrol** olduğunu kanıtlar (§7 madde 50'nin dersi).
🐛 **70'in kilidi ilk yazımda SAHTEYDİ ve bozma turu onu yakaladı** (14 Ağu 2026):
`token_type` kontrolü `ValidateTempToken`'dan tamamen silindiğinde test **yeşil kaldı** —
bugünkü sosyal jetonun `phone` claim'i **zaten yok**, yani metot tür kontrolü olmasa da
`null` dönüyordu. Sözleşme *"türler ayrıdır"* diyordu, test *"sosyal jetonda telefon yok"*u
ölçüyordu: iki bağımsız sebep koruyordu ve **biri tesadüfiydi**. Kilit artık `token_type`'ı
doğrudan hedefliyor — `ASocialTypedToken_IsRejectedAsAPhoneToken_EvenWhenItCarriesAPhoneClaim`
jetonu **elle** üretiyor (sosyal türde **ama telefon taşıyan**), yani tesadüfi korumanın
devre dışı kaldığı hâli kuruyor; ters yönü de var. 🔑 Ders: *iki bağımsız sebep koruyorsa,
testin **hangisini** tuttuğunu ölç* — yoksa tesadüfi olan kaybolduğunda kilit de kaybolur
ve kimse fark etmez.
⚠️ **67 bir kez daha farklı bir tür:** maddenin bir yüzü **ölçüm**dür
(`MissingJsonKey_MaterialisesAsFalse` — EF'in JSON materyalizasyonu varsayılan başlatıcıyı
çalıştırmıyor), diğer yüzü ise bir **migration**dır ve migration'lar bir kez koştuğu için
davranış testiyle kilitlenemez: `SmokeCheck_NoUserRowLacksTheNewsKey_VacuousOnAFreshDatabase` (eski adı
`TheBackfill_…`) bozma turunda
**yeşil kaldı** (test veritabanı yeniden kullanılıyor) ve bu, dosyada dürüstçe yazılı.
Asıl kilit ölçümün kendisidir.
⚠️ **55 diğerlerinden bir kez daha farklı bir tür:** karşılığı kaynak **taraması değil
YANSIMA** (`init` erişimcisi IL'de `modreq(IsExternalInit)` taşır). Sebep 12.11'in dersi —
*"bir taramanın KAPSAMI da elle tutulan bir listedir"*: yansıma alan listesini **tipin
kendisinden** türetir, yarın eklenen bir `Source*` kolonu kendiliğinden kapsama girer.
⚠️ **53 diğerlerinden farklı bir tür:** kuralın kendisini değil, kuralı koruyan
**derleyici güvencesinin sökülmesini** kilitler.
**52 (Faz 12.10)** `Integration/Architecture/ModerationSingleOwnerTests.cs` (kaynak taraması) +
`Integration/Panel/PanelModerationOwnershipTests.cs` (davranış) + `Unit/Application/Moderation/` (saf).
**51 (Faz 12.9)** ikinci istisna: karşılığı **iki** yerde ve bu bilinçli —
`Integration/Architecture/PanelExternalOriginTests.cs` **kaynağı tarar**
(görünümlerde dış origin / satır içi işleyici / nonce'suz blok var mı),
`Integration/Panel/PanelContentSecurityPolicyTests.cs` ise **canlı yanıta** bakar.
Ayrı olmak zorundalar: politika metnini üretip pipeline'a **bağlamayı unutmak**
mümkün ve o durumda kaynak taraması yeşil kalır, panel korumasız çalışır ve hiçbir
belirti olmaz. Çalışma anındaki üçüncü ayak `Unit/Web/PanelAssetGuardTests.cs`.
Biri kırmızıya dönerse ya sözleşme
bilinçli değişmiştir (o zaman burayı ve mobil istemciyi aynı commit'te güncelle) ya da kazadır.

🔍 **"Testi var" ≠ "kilitli".** 13 Ağustos 2026'da bu tablonun **kilit denetimi** koşuldu
(Faz 0 — tasnif): her maddenin kilidini taşıyan dosya açıldı ve **iddianın şekli** incelendi.
Sonuç `Memory_Bank/Contract_Audit.md`: 67 satırlık kalıcı tablo (*madde · kilit cinsi · risk ·
dosya*) ve **yedi somut delik** (B1–B7) — hepsi **aynı oturumda kapatıldı**, bozma turlarıyla
birlikte. Kapatılanlar ve yeni kilitleri:

- **16** → anahtar adlarının tek sahibi `Application/Features/Notifications/PushDataKeys`;
  `PushNotificationsJobTests` anahtar kümesini **düz metin** iddia eder (sabiti yeniden
  adlandırmak testi kurtarmaz).
- **26 · 15 · 21 · 6** → `Integration/Contracts/InvisibleContractsTests`
  (`PublicAdsList_IgnoresTheStatusFilter…` · `AdCategoryFilter_IsAnExactMatch…` ·
  `SlugGeneration_HasASingleOwner…` · `DayOnlyDateFields_…`'ın `funeralDate` ayağı).
- **17** → `Integration/Notifications/NotificationsTests`; iddia bilerek **sayfalamaya**
  bağlıdır (`?limit=1` → sayaç değişmez), çünkü `unreadOnly` üzerinden kurulan eşitlik bu
  uçta totolojidir.
- **19** → `PanelModeratorPermissionTests.EveryWriteAction_SaysWhatItIs_InsteadOfSilentlyFallingBackToUpdate`:
  kapsam matris controller'larından **yansımayla türetilir** ve adı hiçbir şey söylemeyen bir
  yazma aksiyonu artık sessizce `update`'e değil **kırmızıya** düşer.

**Denetim aynı gün tamamlandı** (Faz 0 tasnif → B1–B7 → T1/T2 → Faz A bozma turu) ve
**on iki delik** kapatıldı. Faz A'nın kalıcı dersi: bulunan beş deliğin **dördü kapsam**
deliğiydi — kilit doğru şeye bakıyordu ama **dar bir kümede**:

- **30** sekiz sıralama haritasından yalnız birini süpürüyordu → kapsam artık `PanelSorts`'tan
  **yansımayla** türetiliyor.
- **51** yalnız `Views/**`'ı tarıyordu; aynı bağımlılık `panel.css`'e bir `@import` olarak
  yazılabilirdi → `wwwroot` (lib hariç) **dizinden türetilerek** taranıyor.
- **52** modül kümesini türetiyor ama dosyaları `Update*.cs` **deseniyle** buluyordu —
  12.11'in dersi aynı testin içinde hâlâ açıktı → kapsam artık **tipten** kuruluyor
  (`Status` taşıyan her `IRequest<>`).
- **27** panelde kilitliydi, **mobil aynada** hiç iddia edilmiyordu → istemci sınır testi eklendi.
- **61** *"istemci kırpmaz"* iddiası **metnin** kaldığına bakıyordu → iddia doğru değişmeze
  çevrildi (`Html`'e giden veri birebir aynı).

Risk dağılımı bugün: **🟢🟢 6 · 🟢 61 · 🟠 0 · 🔴 0.**
Yeni bir sözleşme yazarken `Contract_Audit.md`'ye de bir satır ekle: madde numarası, kilidin
**cinsi** ve neden o cinsin yeterli olduğu. ⚠️ Kilit bir **tarama** ya da **elle tutulan
liste** ise şunu sor: *kapsam dizinden mi, tipten mi, elden mi geliyor?*

| # | Sözleşme | Bozulursa ne olur |
|---|---|---|
| 1 | `GET /v1/power-outages` **sayfalamıyor**, düz dizi döner | Mobil süren/planlı ayrımını **tam listeden** yapıyor; sayfalanırsa acil şeritte kesinti kaybolur, hata görünmez |
| 2 | Duyuru uçları bulunamayan kayıtta **200 + `success:false`** döner (diğer modüller 404) | `EnvelopeInterceptor` bunu normalleştiriyor; uç 404'e çevrilirse yorumlar ve kontrat yalan söyler |
| 3 | `GET /v1/ads/{id}` **her çağrıda** `view_count` artırır, **artıştan ÖNCEKİ** değeri döner | Semantik değişirse ekranda sayı bir fazla görünür; istemci bilerek +1 eklemiyor |
| 4 | Arama parametresi: taksi + ulaşım → **`searchTerm`**, diğerleri → **`search`** | Yanlış ad **sessizce yok sayılır** (400 gelmez); arama çalışmıyor gibi görünür |
| 5 | `places.amenities` DB'de `jsonb` ama DTO'da `string` → **JSON içeren metin** gelir | DTO nesneye çevrilirse mobil "olanaklar yok" göstermeye başlar. Anahtarda olmayan olanak "yok" değil, **"belirtilmemiş"** demektir |
| 6 | `dutyDate` / `eventDate` / `funeralDate` = **"TR günü, 00:00 UTC"**; saat ayrı alanda | İstemci saat dilimine çevirirse **gün bir geri kayar** (00:00–03:00 arası patlayan testler bundandı) |
| 7 | Ulaşım saatleri **tarihsiz duvar saati**, iki farklı biçimde: şehirlerarası `"07:00"`, şehir içi `"06:30:00"` | Tek biçim varsayan çözümleyici sessizce yanlış saat hesaplar |
| 8 | `UpdateMyAdCommand` görsel **sırasını/kapağını bilmiyor** (yalnız `newImageFileIds` + `removeImageIds`) | Mobil kapak değişiminde görselleri silip yeniden bağlıyor; uç sıra desteği kazanırsa o hile kaldırılmalı |
| 9 | Görsel URL'leri **göreli** (`/uploads/…`); origin'i istemci ekler | Sunucu mutlak URL dönerse istemci `http://…http://…` üretir |
| 10 | Her yanıt `{success, data, meta}` zarfında; `meta` **her zaman** `traceId` taşır | Hata ekranı traceId gösteriyor; boşalırsa destek "hangi istek?" diye soramaz |
| 11 | `complaints.type` sunucuda **doğrulanmıyor** (serbest metin) | Doğrulayıcı eklenirse eski sürüm istemciler 400 almaya başlar |
| 12 | Yollar **kebab-case** (`/v1/power-outages`); PascalCase 404 | Transformer kapatılırsa çok kelimeli tüm uçlar kırılır |
| 13 | İlan sayısal özellikleri **InvariantCulture**, binlik ayracı **yok** (`2020.5` ✓, `2020,5` ✗) | *(11.14'te düzeltildi — eskiden `2020,5` geçiyor ve `20205` okunuyordu)* |
| 14 | Kategori `select`/`multiSelect` değeri **seçenek metniyle** ve **harf duyarlı** doğrulanır | Seçenek metni panelden yeniden adlandırılırsa eski ilanlar güncellenemez hâle gelir |
| 15 | `AdCategory` filtresi **TAM EŞLEŞME** — kök kategori alt kategori ilanlarını getirmez | Mobil bu yüzden kategori şeridinde "içeri iniyor"; filtre hiyerarşik yapılırsa şerit tasarımı gereksizleşir |
| 16 | Push `data` sözlüğü **tam olarak** `notificationId` (her zaman) + `type` + `relatedId` + `relatedType` taşır ve hepsi **metin**tir (`SendPushNotificationsJob.BuildData`; adların tek sahibi **`PushDataKeys`**, Faz 0 — B1) | Anahtar adı değişirse deep-link **sessizce ölür**: bildirime dokunan kullanıcı hiçbir yere gitmez, hata da görmez |
| 17 | `GET /v1/notifications` `unreadCount`'u **sayfalı gövdenin İÇİNE** koyar (zarf `meta`'sı filtreyle sabitlendiği için) ve bu sayı **filtreden bağımsız** toplamdır | `unreadOnly=true` isteğinde de rozet doğru kalsın diye; `meta`'ya taşınırsa istemci sayacı kaybeder |
| 18 | `relatedType` değerleri mobilde **rota üretir** (`announcement`→`/duyurular/:id` …); tanınmayan tür ve GUID olmayan kimlik **gezinmeyi iptal eder** | Sunucu yeni bir `relatedType` üretmeye başlarsa mobil onu sessizce yok sayar → `app_notification.dart` eşlemesine eklenmeli |
| 19 | Panelde izin eylemi **aksiyon adından türetilir** (`PanelPermissionFilter.ActionFor`): `Approve/Reject/Verify/Ban/UpdateStatus…` → `approve`, `Delete…` → `delete`, `Create/Add…` → `create`, `Update/Edit…` → `update`, geri kalan GET → `read`, geri kalan POST → `update` | Aksiyon **yeniden adlandırılırsa** izin sessizce değişir. Örnek: `UpdateStatus` → `SetStatus` yapılsa şikayet sonuçlandırma `approve` yerine `update` iznine düşer ve düzenleme yetkisi olan moderatör moderasyon kararı verebilir hâle gelir |
| 20 | Panel menüsü (`PanelMenu.Items`), izin matrisi (`StaffAdminController.Modules`) ve `[PanelPermission("…")]` **aynı modül anahtarını** kullanır | Ayrışırlarsa yöneticinin matriste verdiği yetkinin panelde karşılığı olmaz (ya da tersi) ve sebep hiçbir yerde görünmez |
| 21 | Slug üretiminin tek sahibi `SlugHelper`; `DbSeeder.Slugify` ona delege eder | İkinci bir gerçekleme yazılırsa seed'lenen kayıtla panelden eklenen kayıt farklı slug alır. 10.9–11.15b arasında tam olarak bu oldu: `'İ'` (U+0130) `ToLowerInvariant()` ile küçülmediği için slug'a ham giriyordu ("İstasyon" ≠ "istasyon" → mükerrer mahalle) |
| 22 | Cache grup adları **yalnız `CacheGroups` sabitleri** olabilir; her cache'lenen grubun en az bir invalidate eden komutu vardır (**tek istisna `dashboard`** — bilinçli olarak 60 sn TTL'e dayanır) | Serbest metin grup adı invalidation'ı **sessizce** kapatır: panelde güncellenen veri mobilde 15 dakika eski kalır, ne log düşer ne istisna |
| 23 | Panelin **"aktif/yayında" sayaçları** public sorguların görünürlük tanımıyla **birebir aynı** olmak zorunda (`GetDashboardStatsQueryHandler` ↔ `GetAdsQueryHandler:32`, `GetAnnouncementsQuery:46`) | Ayrışırsa panel ile vatandaş **farklı gerçeklik görür** ve kimse hata almaz. 11.15c'de canlıda görüldü: panel "Aktif İlanlar 1" derken `GET /v1/ads` **0** döndürdü (süresi dolmuş ilan sayılıyordu) |
| 24 | **Bildirim, hedefi yayında olduğu sürece görünür.** `GetMyNotificationsQuery` "hedefi yaşayan" süzgeci uygular ve `unreadCount` **aynı** süzgeçten geçer; ayrıca `DeleteAnnouncementCommand` ilgili bildirimleri **fiziksel** siler | Süzgeç kalkarsa kullanıcı bildirimi görür, dokunur, `NOT_FOUND` sayfasına düşer (11.15c canlı kanıtı: silinen duyurunun 9 bildirimi ayakta kaldı). Sayaç süzgeçten ayrılırsa rozet "3 okunmamış" derken liste 1 satır gösterir |
| 25 | **İlan onayı, ilanı gerçekten görünür kılar**: `ApproveAdCommandHandler` süresi geçmiş (`ExpiresAt <= now`) ilana taze 30 günlük pencere verir | Kaldırılırsa panel "onaylandı" der, mobil hiçbir şey göstermez ve `ExpireAdsJob` bir saat içinde durumu sessizce geri alır. Koşul **duruma değil tarihe** bakar: onay kuyruğunda 30 günden fazla bekleyen `pending` ilan da aynı tuzağa düşüyordu |
| 26 | `QueryAdDto.Status` **yalnız panel/admin yolunda** okunur; public uç (`OnlyPublished=true`) onu yok sayar | `else if` `if`'e çevrilirse `GET /v1/ads?status=pending` onaylanmamış ilanları **iletişim telefonlarıyla** herkese açar (10.5'te bir kez yaşandı) |
| 27 | Panelin kesinti **süren/planlı/bitti** tanımı (`PowerOutagePhaseRules`) mobildeki `PowerOutage.isActive/isUpcoming/isPast` ile **birebir** aynı olmak zorunda: başlangıç anı **dâhil**, bitiş anı **hariç** | `GET /v1/power-outages` bilinçli olarak sayfalamaz ve tarih süzmez (madde 1); ayrım tümüyle istemcide. Tanımlar ayrışırsa yönetici "sürüyor" derken vatandaş "planlı" görür ve **kimse hata almaz** (madde 23'ün aynı sınıfı) |
| 28 | **Geri getirme, yayına alma DEĞİLDİR:** `RestoreRecordCommand` yalnız `deleted_at`'i temizler, `status`'e dokunmaz | Dokunsaydı çöp kutusu moderasyonun arka kapısı olurdu: reddedilmiş bir ilan silinip geri getirilerek yayına sokulabilirdi. Kapsam `TrashModules.Supported`'da **tek listede** — sorgu ve komut ayrı `switch` yazarsa "listede görünen ama geri getirilemeyen kayıt" doğar |
| 29 | Toplu işlem aksiyonları **`…Selected` ile biter** (`ApproveSelected`, `DeleteSelected`), `Bulk…` ile **başlamaz** | İzin eylemi aksiyon adının **önekinden** türetilir (madde 19). `BulkApprove` hiçbir moderasyon önekiyle eşleşmez, POST olduğu için sessizce **`update`**'e düşer → yalnız *düzenleme* yetkisi olan moderatör **toplu onay** yapabilir hâle gelir. Ayrıca toplu işlem her kayıt için modülün **tek-kayıt komutunu** çağırmalıdır: toplu SQL yazılırsa denetim izi, önbellek geçersizleştirmesi ve madde 25'in onay penceresi hiç çalışmaz — panel "42 ilan onaylandı" der, mobil hiçbirini göstermez |
| 30 | Her sıralama anahtarı **benzersiz bir ayraçla** (`ThenBy(Id)`) biter (`PanelSorts`) | Eşit değerli satırlarda Postgres sırayı garanti etmez: sayfalı listede **aynı kayıt iki sayfada birden görünür, bir başkası hiç görünmez** — hata vermeyen veri kaybı. ⚠️ "Bir ikincil anahtar koymak" yetmez, ayracın **benzersiz** olması gerekir (`title_asc`'in ikincili `CreatedAt`'ti ve başlığı+tarihi aynı iki kayıtta o da eşitti). Ayrıca **varsayılan anahtar** modülün eski sırasıyla birebir aynı kalmalıdır; değişirse mobil liste sessizce ters döner |
| 31 | **Hata kaydı yazımı isteği DÜŞÜREMEZ**: `IErrorLogSink.TryWrite` asla fırlatmaz, asla beklemez; yazıcının kendi hatası **asla** `error_logs`'a gitmez, yalnız `ILogger`'a düşer | `ExceptionMiddleware`'in `catch` bloğunda **senkron DB yazmak** en tehlikeli tasarım: veritabanı çöktüğünde hata yazma denemesi de patlar, istisna `catch`'in İÇİNDE doğar, yanıt zarfı hiç yazılmaz ve istemci **zarfsız ham 500** alır → madde 10 tam da her şeyin kötü gittiği anda kırılır. Yazıcı kendi hatasını tabloya yazarsa: DB hatası → kayıt denemesi → DB hatası… sonsuz döngü |
| 32 | **`Fingerprint` tekilleştirmesi zorunludur** ve `ErrorFingerprint.Normalize` GUID/sayı/tarihi maskeler; benzersiz indeks veritabanındadır | Normalize kalkarsa `"Ad {guid} bulunamadı"` her istekte ayrı parmak izi üretir → tekilleştirme **hiç** çalışmaz. Tekilleştirme kalkarsa tek bir 500 döngüsü tabloyu dakikada on binlerce satırla doldurur. İkisi de **hiçbir hata vermeden** olur; tek belirti tablonun sessizce şişmesi. Benzersiz indeks ayrıca Api/Web yarışını yakalar — olmasaydı iki süreç aynı yeni hatayı aynı anda görüp mükerrer satır üretirdi |
| 33 | Hata kaydının `Source`'u **sunucuda sabitlenir** (`POST /v1/client-errors` gövdesinde `source` alanı yoktur); `Path` **maskelenir** (`SensitiveDataMasker`) | İstemci `api` diyebilseydi kendi çökmesini sunucu hatası gibi gösterip "sunucumuzda kaç hata var?" sorusunun cevabını zehirlerdi. Maskeleme kalkarsa OTP akışındaki telefon numarası tabloya girer — kayıtlar panelde görülüyor, **CSV olarak dışa aktarılıyor** ve 90 gün saklanıyor |
| 34 | **Giriş denemesinde `Identifier` MASKELİDİR** (`LoginIdentifierMasker`) ve maskeleme **deterministiktir** — aynı telefon her zaman aynı değeri üretir | Ham saklansaydı bir güvenlik tablosu, kendisi bir sızıntı hedefine dönerdi: satırlar panelde görülüyor, **CSV'ye çıkıyor**, başarısız denemeler **180 gün** duruyor. Determinizm ayrı bir bağımlılık: hatalı OTP satırlarında `UserId` **bilerek boştur** (o dalda kullanıcı tablosuna dokunulmuyor) ve kullanıcı ekranındaki "son giriş denemeleri" kutusu onları **yalnız maskeli kimlikle** hesaba bağlar. Maskeleme rastgeleleşirse o satırlar hiçbir hesapla eşleşmez ve kutu sessizce **boş** görünür |
| 35 | **R1 eşiği `PanelLockoutPolicy.MaxFailedAttempts` ile aynı olmak zorundadır** (`SuspicionThresholds.AccountFailureThreshold`) | Ayrışırsa iki taraf farklı gerçeklik görür: eşik yüksekse hesap kilitlenir ama **uyarı hiç doğmaz** (kilit yüzünden eşiğe ulaşacak deneme zaten gelemez), düşükse kilitlenmeyen hesaplar için uyarı yağar. 11.18'in kilidi çalışmaya devam ettiği için **kimse fark etmez** — madde 23'ün aynı sınıfı |
| 36 | **Uyarı e-postası kısılır** (`security_alert:{hash}`, kural+alıcı başına saatte 1) ve `SecurityAlertJob` her koşuda **tek** e-posta üretir | Kısma kaldırılırsa bir kaba kuvvet saldırısı, yöneticinin posta kutusuna **kendi kendimize yaptığımız DoS**'a döner: uyarılar filtreye atılır ve **gerçek** uyarı da o filtreye düşer. Sistem çalışmaya devam eder, hiç hata vermez ve tamamen işe yaramaz hâle gelir. ⚠️ Redis erişilemezse **fail-open**'dır (gönderir) — güvenlik uyarısını sessizce yutmak fazladan e-postadan kötüdür; tavanı koşu başına tek e-posta zaten sağlar |
| 37 | **`Notification.FcmSent = true` TERMİNALDİR**: `SendPushNotificationsJob` o satırı bir daha almaz, mesaj bazlı hatalar (bad token vb.) kalıcı sayılır. Yeniden gönderim **yeni kampanya** açar; eski satırlara dokunulmaz (`CancelPushCampaignCommand` yalnız `FcmSent=false` satırları geri çekebilir) | Panele "yeniden gönder" butonu konursa **hiçbir şey yapmaz ve kimse hata almaz** — panelin en sinsi yalan biçimi: yönetici bastığını sanır, sayaç değişmez, log temizdir. Aynı sebeple iptal butonu iletilmiş mesajı geri almayı **teklif etmez**: geri alınamayacak bir şeyi teklif eden bir buton, işlevsiz butondan kötüdür |
| 38 | **Hedefleme mantığının tek sahibi `INotificationDispatcher`**: mahalle süzgeci + `NotificationPreferences` + gövde kırpması orada, duyuru üreticisi de panelin manuel gönderimi de **aynı** metottan geçer. Panelin "tahmini alıcı" önizlemesi de aynı sorguyu çağırır. ⚠️ `NeighborhoodIds` **`null` ≠ boş liste**: null "liste yok → herkes" (10.10'dan beri), boş liste "hiçbir mahalle seçilmemiş → kimse" | İkinci bir hedefleme gerçeklemesi yazılırsa duyuru ile manuel gönderim **aynı mahalleye farklı kişi kümesi** yollar ve iki taraf da hiç hata vermez (#23'ün aynı sınıfı). Önizleme ayrılırsa panel "342 kişiye gidecek" der, gönderim 280 satır yazar ve fark hiçbir yerde görünmez. null/boş ayrımı kalkarsa ya duyurular ölür (null'ı "kimse" saymak) ya da **bozuk bir JSON tüm şehre giden bildirime dönüşür** |
| 39 | **Kampanya sayaçları `SendPushNotificationsJob` tarafından ARTIMLI yazılır** (`sent`/`failed`/`invalidTokens`), sorgu anında `COUNT` ile hesaplanmaz; `CompletedAt`'in ölçütü "işlenen = alıcı" değil **"gönderilebilir bekleyen satır kalmadı"** | Sayaç yazımı atlanırsa pano sonsuza kadar "Kuyrukta" gösterir: bildirimler gider, `fcm_sent` dolar, hiçbir hata oluşmaz ve **yalnız pano yalan söyler** — üstelik artımlı olduğu için "bir kez daha say, düzelir" yolu yoktur. Tamamlanma ölçütü "işlenen = alıcı" yapılırsa **hiçbir kampanya tamamlanmaz**: job yalnız `FcmToken != null` satırları alır, token'ı olmayan alıcılar sonsuza kadar bekleyen görünür. ⚠️ Tamamlanma sorgusu **bu batch'in satırlarını dışlamalı** — henüz `SaveChanges` olmadığı için veritabanı onları hâlâ `fcm_sent = false` görür ve kampanya asla kapanmaz |
| 40 | **`power_outages.neighborhood` metni `NeighborhoodId` doluyken SÖZLÜKTEN TÜRETİLİR** (`PowerOutageNeighborhoodResolver`), elle yazılmaz; geri doldurma da adı kanonikleştirir | Kolon bilerek duruyor: `GET /v1/power-outages` onu düz metin veriyor ve **mağazadaki eski sürümler mahalle eşleşmesini ad üzerinden** yapıyor (`power_outage.dart → matchesNeighborhood`). Türetme kalkarsa panelde "Cengiz Topel Mah." yazan bir kayıt, kullanıcının profilindeki "Cengiz Topel" ile tutmaz ve **"sadece mahallem" süzgeci sessizce boş kalır** — 12.3 öncesinde tam olarak bu oluyordu. ⚠️ Serbest metni sözlüğe bağlayan normalleştirmenin tek sahibi `SlugHelper` (madde 21): ikinci bir gerçekleme yazılırsa `'İ'` yüzünden kesinti **yanlış mahalleye** bağlanır ve o kaydın bildirimi **başka mahallenin sakinlerine** gider |
| 41 | **Kesinti bildirimi ayrı bir tür değil, BİR DUYURUDUR** (`IPowerOutageAnnouncementWriter` — tek sahip): kesinti silinince duyurusu ve bildirimleri de silinir, **güncelleme ikinci duyuru üretmez** | Ayrı bir `relatedType` uydurulsaydı görünmez sözleşme #18 gereği eski sürümler bildirime dokunduğunda **sessizce hiçbir yere gitmezdi**. Silme temizliği #24'ün uzantısı: kalsalardı vatandaş bildirime dokunup **boş sayfaya** düşerdi (11.15c'de duyurularda birebir yaşandı, 9 ölü bildirim). Güncelleme yeniden üretseydi bir **yazım düzeltmesi** bile şehre ikinci bir push atardı. ⚠️ Yazıcı duyuruyu `Query(tracking: true)` ile almak zorunda — `Repository.Query()` varsayılan olarak **AsNoTracking**'tir ve `SoftRemove` bağlantısız nesneye yazınca duyuru "silinmiş görünür, `deleted_at` boş kalır", hiçbir hata oluşmaz (12.3'te canlı testte yakalandı) |
| 42 | **Bildirim yalnız `NeighborhoodId` DOLU kesintide gönderilebilir**; hedefsiz kayıtta komut `NotTargetable` döner ve panel bunu **söyler** | Serbest metinli kayıt hedeflenemez. Kapı kalkarsa dispatcher'a **boş mahalle listesi** gider; `NotificationDispatcher`'da boş liste "kimseye" demek (null "herkese"), yani en iyi hâlde bildirim sessizce buharlaşır — panel "gönderildi" der, kimse almaz. Panel bu yüzden hem butonu kapatır hem sebebini yazar: sessizce "gönderildi" demek bu fazın savaştığı hasar sınıfının ta kendisi |
| 43 | **`locationLabel` SUNUCUDA tek yerde üretilir** (`DistrictLabel.For`) ve liste ile detay **aynı** projeksiyondan (`EventProjection`) geçer. Panel de kendi biçimini yazmaz — `PanelDisplay.DistrictLabel()` aynı sınıfa delege eder | İstemcide üretilseydi panel "Osmaniye / Merkez", mobil "Merkez" yazardı ve **kimse hata almazdı** (madde 23'ün aynı sınıfı). Projeksiyon ayrışırsa daha sinsi: 12.4 öncesinde liste ve detay iki ayrı `Select` bloğuydu — yeni alanlar yalnız birine eklendiğinde **detay ekranı sessizce konumsuz kalır**, ne derleyici ne test yakalar. ⚠️ Ev ilçesi/ili karşılaştırması `SlugHelper`'dan geçer (madde 21): ham `ToLowerInvariant` ile Türkçe `İ` yüzünden **Kadirli etkinliği "çevre il" sayılırdı** |
| 44 | **`Event.IsLocal` TÜRETİLMİŞTİR**: yazma anında `DistrictId`'den hesaplanır (`EventDistrictResolver` — tek sahip, Create ve Update aynı metottan geçer); formdan gelen değere **güvenilmez**. Ev ilçesinin çıpası `DistrictDefaults.HomeSlug` sabitidir, veritabanındaki bir bayrak değil | Kolon 10.x'ten beri DTO'da ve mobil onu okuyor — silmek kırıcı olurdu (§5), türetmek additive. İki komutta ayrı yazılsaydı biri güncellenip diğeri unutulduğunda kayıt **ilçesi Kadirli ama `IsLocal=false`** hâline düşer ve mobilin "Kadirli" süzgeci onu **hiç göstermezdi**. Çıpa bir DB bayrağı olsaydı panelden yanlışlıkla başka ilçeye taşınabilir ve o an **bütün etkinlikler sessizce "yerel değil"** olurdu — bu yüzden ev ilçesi panelden **yeniden adlandırılamaz ve pasifleştirilemez** |
| 45 | **Etkinlikte ilçe ZORUNLUDUR** ve sözlükte **silme yoktur** (yalnız `IsActive`); `districts` FK'si `SetNull` | İkisi birlikte tek bir şeyi garanti eder: `district_id IS NULL` **yalnızca "12.4 öncesinden kalma"** demektir. `EventDistrictBackfill` her açılışta o satırları Kadirli'ye bağlıyor ve varsayımı ancak bu iki kapı ayakta tutuyor — biri kalkarsa yöneticinin **bilerek boş bıraktığı** bir kayıt bir sonraki açılışta sessizce "Kadirli" olur. ⚠️ Geri doldurma silinmişleri de tarar (`IgnoreQueryFilters`): çöp kutusundan geri gelen etkinlik ilçesiz olurdu. 🐛 **12.5 canlı denetimi:** "pasif ilçe seçilemez" kuralı kaydın *şu anki* ilçesini tanımıyordu → ilçesi sonradan pasifleştirilen etkinlik **hiç düzenlenemez** hâle geliyordu (bkz. madde 48) |
| 46 | **Sefer gün maskesinin tek sahibi `OperatingDays`** (Pazartesi=1 … Pazar=64); `0` **yasaktır** ve uç seferleri günlere göre **elemez**, yalnız `days`/`runsDaily` ile bildirir | Üç ayrı sessiz hasar tek maddede: (a) .NET `DayOfWeek` **Pazar=0**'dan başlar, maske Pazartesi'den — ikinci bir eşleme yazılırsa **"Salı seferi Pazartesi görünür"**, ne derleyici ne test yakalar; (b) `0` maskesi panelde *duran* ama mobilde *hiç görünmeyen* bir sefer üretir: yönetici saati girdiğini sanır, vatandaş asla göremez; (c) sunucu günlere göre elerse `days`'i tanımayan **mağazadaki eski sürümler için liste sebepsiz boşalır** — bugünkü davranış "her sefer her gün" olduğu için elememek regresyon değil, **uyumluluğun kendisidir**. ⚠️ Kodlar (`"mon"`…`"sun"`) DTO'ya çıkıyor, yani kontrat: yeniden adlandırılırsa eski sürümler günü tanımaz |
| 47 | **`intercity_routes.vehicle_type` METİNDİR** (`bus`/`minibus`), enum sırası değil; kayıt yolunda `TransportVehicleTypes.Normalize`'dan geçer, **süzgeç yolunda** ise tanınmayan değer **süzmez** (`NormalizeFilter` → `null`) | Sayı saklansaydı araya üçüncü bir tip girdiğinde **bütün kayıtlar sessizce kayar** ve eski sürümler yanlış tip gösterir. İki dönüşümün ayrı olması da bilinçli: tek metot olsaydı `?vehicleType=otobus` yazan istemci, tüm listeyi görmesi gerekirken **yalnız otobüsleri** görürdü — hata vermeyen yanlış liste (`ARCHITECTURE.md` §5: bilinmeyen değer 400 değil **varsayılan**). 12.5 öncesi satırlar migration'da `bus` ile göç etti; varsayılan değişirse o satırların anlamı geriye dönük değişir |
| 48 | **Hattın kalkış noktası SÖZLÜKTEN gelir** (`TransportDeparturePoint`); pasif nokta **yeni olarak seçilemez** ama var olan bağ korunur, o kayıtta **seçili kalır** ve **kaydın düzenlenmesini engellemez**; liste ile detay **aynı projeksiyondan** geçer (`IntercityRouteProjection`) | Serbest metin olsaydı "Kadirli Otogarı" on hatta ayrı yazılır ve **koordinatı düzeltmek on kaydı düzeltmek** olurdu — oysa koordinat bu tablonun varlık sebebi (12.6'nın "Yol tarifi" butonu). Pasif nokta seçili kayıttan düşseydi form kaydedildiğinde hattın kalkış noktası **sessizce boşalırdı** (12.4'te ilçe seçiminde birebir aynı karar). Projeksiyon ayrışırsa madde 43'ün aynısı: yeni bir alan yalnız listeye eklendiğinde **panelin düzenleme ekranı sessizce eksik** kalır ve ne derleyici ne test yakalar. 🐛 **"Yeni olarak" kaydı 12.5 canlı denetiminde eklendi:** kapı kaydın *şu anki* değerini tanımazsa, form pasif değeri seçili tuttuğu için (bu doğru bir karar) ikisi birlikte **düzenlenemeyen bir kayıt** üretir — yönetici yalnız fiyatı düzeltmek istese bile **hiç dokunmadığı bir alan** yüzünden reddedilir. Aynı hata 12.4'te `EventDistrictResolver`'da canlıda görüldü ve iki resolver aynı anda düzeltildi |
| 49 | **İstemcide `days` BOŞ ya da EKSİK ise anlamı "her gün"dür** (`OperatingDays.fromCodes` — mobilde gün ↔ bit dönüşümünün **tek sahibi**), ve istemci de seferleri günlere göre **elemez**: hafta içi seferi Pazar günü listede **durur**, yalnız soluklaşır ve "sıradaki sefer" onu atlar | Üç ayrı sessiz hasar tek maddede: (a) boş listeyi "hiçbir gün" saymak, 12.5 **öncesinden kalan** (alanı hiç olmayan) her seferi ekrandan **sessizce siler** — panel saatleri gösterir, vatandaş hiçbir şey görmez, log temizdir; sunucunun `runsDaily` varsayılanı zaten `true` olduğu için "şüphede kalınca göster" tek tutarlı yön. (b) İstemci elemeye başlarsa hafta içi çalışan bir hattın kartı Pazar günü **boş** görünür — madde 46'nın "elemek ≠ bildirmek" kuralının istemci tarafı. (c) Dart'ın `DateTime.weekday`'i **Pazartesi=1 … Pazar=7** olduğu için maskeyle *tesadüfen* hizalıdır ve tam bu yüzden tehlikelidir: `1 << weekday` ya da `weekday % 7` yazan ikinci bir eşleme **derlenir, çalışır ve günü bir kaydırır** — .NET'teki Pazar=0 kaymasının (madde 46) aynası. Bağıntı tek satırda yaşamak zorunda: `bit = 1 << (weekday - 1)` |
| 50 | **"Kalktı" (üstü çizili saat) yalnız BUGÜN çalışan sefer için doğrudur**; bugün çalışmayan sefer *soluk* gösterilir, **üstü çizilmez**. Aynı ayrım cümlede de var: "Bugünkü seferler bitti" ≠ "Bugün sefer yok" | İki *ayrı ayrı doğru* kural çarpışıyor: "saati geçen sefer geçmiştir" ve "sefer yalnız bazı günler çalışır". Gün kontrolü düşerse Pazar günü bakan vatandaş, o gün **hiç kalkmamış** bir 07:00 seferini "kalkmış" olarak görür — hata yok, log yok, yalnız yanlış bilgi. 🐛 **Bu madde bir test boşluğundan doğdu:** bozma denemesinde gün kontrolü kaldırıldı ve **hiçbir test kırılmadı** — golden'ın %0.5 piksel toleransı (anti-aliasing için bilinçli) tek bir üstü çizili hapı yutuyor, semantik etiket ise `isOffDay`'i `isPast`'ten **önce** kontrol ettiği için zaten doğru kalıyordu. Kural artık `Text.style.decoration`'a bakan **davranış** testiyle ve **iki yönlü** kilitli (çizilmeyen kadar çizilen de denetleniyor; yoksa "hiç çizme" gerçeklemesi de yeşil kalır). Cümle farkı canlı emülatör denetiminde bulundu |
| 51 | **Panel DIŞ ORIGINE bağlı olamaz** ve satır içi `on*=` işleyicisi kullanamaz: görünümler yalnız `~/css`, `~/js`, `~/lib` altındaki yerel varlıkları yükler, her satır içi `<script>` bloğu **nonce** taşır ve CSP'de `script-src`'ta `'unsafe-inline'` **yoktur**. Tek bilinçli dış origin **harita kareleridir** (`img-src`) | Üç ayrı sessiz hasar tek maddede: (a) 12.9 öncesinde Leaflet `unpkg`'den geliyordu ve **10 formda** kullanılıyor — origin erişilemediğinde `L.` çağrıları `undefined` üzerinde patlıyor, yönetici **boş bir kutu** görüyor, koordinat seçemiyor ve **hiçbir hata mesajı çıkmıyordu**; hata yalnız *kötü koşulda* (belediyenin kısıtlı ağı, CDN kesintisi) doğduğu için geliştiricinin makinesinde **hiç görünmez** (`CODE_REVIEW_CHECKLIST` §11'in var olma sebebi). (b) Satır içi bir `on*=` işleyicisi CSP tarafından **çalıştırılmaz**: buton tıklanır, hiçbir şey olmaz, sunucuda iz kalmaz — "işlevsiz buton yok" kuralının panel karşılığı; nonce **yalnız blokları** kapsar, öznitelikleri kapsamaz (12.9'da **47** işleyici bu yüzden taşındı). (c) `script-src`'a `'unsafe-inline'` eklemek korumayı **iptal eder**: panelde basılan metnin bir kısmı *vatandaştan* geliyor (hata kaydı mesajı, şikayet başlığı) ve depolanmış XSS madde 33'ün zaten savaştığı sınıf. ⚠️ Harita **karesi** ile **Leaflet'in kendisi** aynı şey değil: kareler gelmezse harita gri kalır ama **koordinat seçimi çalışır**; bu yüzden istisna yalnız `img-src`'ta. 🔴 **12.20b — bu maddenin kilidi 16 Ağustos 2026'ya kadar TEK YÖNLÜYDÜ:** *"başvurulan varlık diskte var mı?"* soruluyor, tersi (*"diskteki her varlığa başvuran var mı?"*) hiç sorulmuyordu. Bedeli ölçüldü: `wwwroot/lib/bootstrap` **7,2 MB · 45 dosya · SIFIR referans** olarak depoda yaşıyordu (panel 12.9'da Tailwind'e geçince ölmüş, silinmemişti), klonlayan herkes indiriyordu ve statik dosya ara katmanı onu **anonim servis ediyordu**. Ters kilit yazılınca aynı kökten **iki kalıntı daha** düştü (`wwwroot/js/site.js` — yalnız bir yorum satırı; `wwwroot/css/site.css` — ölü Bootstrap kuralları). Kilit `EveryLocalAssetOnDisk_IsReferencedBySomething`, kapsamı **dizinden türer**. 🔑 Kalıcı ders: bir *"X ⊆ Y"* kilidi yazarken **"Y ⊆ X gerekiyor mu?"** diye sor — tek yönlü kilitler **ölü kod biriktirir ve biriktirdiklerini hiçbir zaman söylemez**. ⚠️ `style-src`'taki `'unsafe-inline'` bilinçli bir tavizdir (Leaflet elemanların `style` özniteliğine yazıyor; `style-src-attr` Firefox/Safari'de yok sayılıp harita seçiciyi **o tarayıcılarda** kırardı). 🐛 Nonce **base64url** üretilir: düz base64'ün `+`'sı Razor tarafından `&#x2B;` olarak kaçırılıyor ve başlıktaki metin ile sayfadaki metin **bayt bayt ayrışıyordu** (çalışıyordu, ama fark hiçbir yerde görünmüyordu — canlı doğrulamada bulundu) |
| 52 | **Moderasyon durumu (`pending`/`approved`/`rejected`/`archived`) yalnız `Approve`/`Reject`/`Archive` komutlarından yazılır**; `Update*` komutları `Status`'e **dokunmaz** ve gelen farklı bir değeri sessizce yutmaz — **reddedip sebebini söyler** (`ModerationStatusGuard`). 🔴 **Faz 12.11: tek sahiplik bir TARAMADAN DERLEYİCİYE devredildi.** Moderasyon alanları (`Status`/`ApprovedBy`/`ApprovedAt`/`RejectedReason`/`RejectedAt`) varlıkta `init`, geçişler varlığın metotlarında (`Ad.Approve/Reject/Resubmit/Extend` · `Campaign.Approve/Reject` · `DeathNotice.Approve/Reject/Archive` · `Event.Approve/Reject`); yüklenmiş bir varlığa `entity.Status = …` yazmak artık **CS8852 derleme hatasıdır** | Üç ayrı sessiz hasar tek maddede ve **hiçbiri hata vermiyordu**: (a) **İş kuralı atlanır.** 12.10 öncesinde panelin Düzenle formundaki durum menüsü `UpdateXCommand` üzerinden doğrudan `Status`'e yazıyordu; gerçek Postgres'te kanıtlandı: süresi 3 gün önce dolmuş bir ilan bu yoldan `approved` yapıldığında `ExpiresAt` geçmişte kalıyor (#25'in taze penceresi çalışmıyor), `ApprovedBy` **NULL** kalıyor ve **vatandaş ilanı göremiyor** — panel "güncellendi" der, `ExpireAdsJob` bir saat içinde durumu sessizce geri alır. Reddedilmiş bir kayıt aynı yoldan onaylanınca panelde "Onaylandı" rozeti ile "Reddedilme sebebi: …" satırı **yan yana** durur. (b) **Yetki yükselir.** Panelde izin eylemi aksiyon adından türer (madde 19): `Edit` → `update`, `Approve`/`Reject`/`Archive` → `approve`. Form `approved` sunduğu sürece **yalnız düzenleme yetkisi verilmiş moderatör moderasyon kararı verebilir** — madde 29'daki `BulkApprove` hatasının üçüncü biçimi, ama tersi: burada yetki *fazladan* çalışıyordu. (c) **Denetim izi yalan söyler.** Dört `Update` komutundan üçünde `IAuditableCommand` hiç yoktu, dördüncüsü izi `update` olarak yazıyordu → "bu ilanı kim onayladı?" sorusunun cevabı yoktu. ⚠️ Alan **DTO'dan SİLİNMEZ** (§5 — silmek kırıcı olurdu): `Status` dört komutta da duruyor, yalnız `null`'a çevrildi (MVC'de non-nullable referans tipi **örtük olarak zorunludur**; alan formdan kaldırılınca `ModelState` kırılır ve hiçbir düzenleme kaydedilemezdi). ⚠️ Guard handler'ın **ilk yazmasından ÖNCE** çağrılmalı — sonra çağrılırsa reddedilen istek kaydın diğer alanlarını yine de ezer (madde 46'nın "reddetme kaydı ezmemeli" kuralı). ⚠️ Karşılığı hem **davranış** hem **yapısal** testte olmak zorunda: yalnız davranış testi yazılsaydı **beşinci** bir moderasyonlu modül eklendiğinde kural sessizce delinirdi; bu yüzden yapısal test moderasyonlu modül kümesini `Approve*.cs` varlığından **türetir**, elle liste tutmaz |
| 53 | **Moderasyonlu varlıkların moderasyon alanları `init` olmak zorunda, `set` DEĞİL** — ve yeni bir moderasyonlu modül eklendiğinde varlığına da geçiş metotları inmeli (`ModerationSingleOwnerTests.EveryModeratedEntity_ExposesItsModerationFieldsAsInitOnly` + `EveryModeratedModule_HasAnEntityThatOwnsItsTransitions`) | 🔴 **Bu madde 12.10'un kendi korumasının delik çıkmasından doğdu ve dersi 12.9'un dersinin birebir tekrarıdır.** 12.10 tek sahipliği yapısal bir testle koruyordu; test **modül listesini** türetiyordu ama taradığı **dosya adı desenini** (`Update*`/`Approve*`/`Reject*`/`Archive*`) elle tutuyordu. `ExtendMyAdCommand` hiçbir desene uymadığı için **hiç taranmadı** ve içinde ham `ad.Status = "approved"` satırı duruyordu — dosya yeşilken. Kayıt bozulmuyordu (ilan `expired`'a yalnız `approved` iken düştüğü için onay izi zaten doluydu), yani **hasar yoktu; koruma tesadüfen çalışıyordu.** Ders: *bir taramanın kapsamı da elle tutulan bir listedir.* Çözüm testi genişletmek değil, korumayı taramanın erişemeyeceği yere taşımaktı. ⚠️ **Yeni tehlike bu maddenin kendisi:** `init`'i bozan biri `CS8852` alır ve o hatayı çözmenin *kolay* yolu geçişi varlığa taşımak değil, alanı `set`'e **geri açmaktır** — o an her şey derlenir, bütün testler yeşil kalır ve koruma sessizce kaybolur. Bu yüzden `init`'in kendisi ayrıca testle kilitli. ⚠️ `init` bilinçli bir tercih (`private set` değil): nesne başlatıcıdan yazmaya izin verir, **yüklenmiş varlığa** yazmaya izin vermez — `private set` olsaydı `new Ad { Status = "pending" }` yazan ~40 çağrı yeri (oluşturma, seed, test kurulumu) fabrika metoduna dönüşecekti; kazanç aynı, bedel çok daha büyük olurdu. 📌 **Kapsam bilinçli olarak dar:** bu genel bir "zengin domain modeli" kararı değil. Projede canlı hasar üretmiş **tek** değişmez moderasyon durumudur; 50 varlığı fabrika metotlarına çevirmek kanıtsız bir risk olurdu. ⚠️ Arka plan işleri (`ExpireAdsJob`, `ArchiveDeathsJob`) `ExecuteUpdateAsync` ile SQL seviyesinde yazar ve bu korumanın **dışındadır** — bilinçli ve belgelidir: set-tabanlı tek UPDATE atomik/idempotent olsun diye. |
| 54 | **`modified_after` SİTE-YEREL saattedir** (kaynağın `gmt_offset`'i +3). İmleç `modified_gmt`'den (UTC) saklanır, sorguya `WordPressTimeWindow.QueryFloor` ile **30 dk çakışma payı düşülüp yerele çevrilerek** gider. ⚠️ `DateTime.UtcNow` asla doğrudan `modified_after`'a yazılmaz | Ölçüldü (11 Ağu 2026, canlı API): `modified_after=…T10:11:36` (yerel) → **0 sonuç**, aynı anın UTC hâli `…T07:11:36` → **4 sonuç**. 🔑 Bu, madde 6'daki *"TR günü, 00:00 UTC"* tuzağının birebir kardeşi — o sınıf bu projede **4 kez** tekrarladı (11.7/11.10/11.11/11.13). **Yön kritik:** pencereyi geniş tutmak (yerel yerine UTC göndermek) mükerrer okuma üretir ve upsert idempotent olduğu için **zararsızdır**; ters yön (damgayı "UTC'ye çevireyim" diye 3 saat **ileri** almak) her koşuda **3 saatlik haberi sessizce atlar** — hiçbir hata oluşmaz, koşu "tamamlandı" der, panelde hiçbir belirti yoktur ve kayıp ancak biri o haberi elle ararsa fark edilir. ⚠️ Aynı sebeple arşiv derinleştirmesi **sayfa numarasıyla değil tarih imleciyle** (`before=`) ilerler: koşular arasında yayınlanan tek bir haber bütün sayfaları kaydırır ve tam sınırdaki haber **sonsuza kadar atlanır** |
| 55 | **Senkron ile panel AYNI KOLONA yazamaz**: `Source*` alanları kaynağın (`NewsArticle.ApplySourceSnapshot`), `*Override` alanları yöneticinin (`SetOverrides`/`ClearOverrides`); ikisi de **`init`**, ihlal **`CS8852`**. Aynı ayrım `NewsCategory`'de de var (kaynak: ad/slug/sayı · yönetici: dışlama/şerit/sıra) | Tek kolon olsaydı klasik "iki sahip" hasarı doğardı (madde 23'ün sınıfı): yönetici başlığı düzeltir, **bir sonraki senkron üstüne yazar**, panel "kaydedildi" demişti ve **kimse hata almaz**. Alternatif "kilit bayrağı" (`IsLocked` → senkron kilitli kaydı atlar) **reddedildi**: kilitli kayıt kaynaktaki bir düzeltmeyi **hiç almaz** (kilit sessizce eskir), "kaynakta ne değişti?" bilgisi kaybolur, geri alma belirsizdir — ve en önemlisi koruma *senkron kodunun kilidi kontrol etmesine güvenmek* olurdu. Burada senkron o kolonu **göremez**. ⚠️ Gezinme özellikleri (`SourceImage`) de `init`: açık setter FK'yı da değiştirir, yani ayrımın üçüncü kapısı olurdu (yansıma testi bunu bulmuştu) |
| 56 | **Kaynakta silinen haber yalnız `ReconcileNewsJob` ile öğrenilir**; kayıt **silinmez**, `SourceState = "gone"` olur ve public uçtan düşer. Ters yön de var: kaynağa dönen haber `published`'a döner. ⚠️ Tarama penceresi **arşiv derinliğimizle aynı** olmak zorunda ve kaynak **boş liste** döndürürse iş hiçbir şey işaretlemeden durur | `modified_after` **silmeyi hiç bildirmez** — iş kaldırılırsa WordPress'te yayından kalkan haber uygulamada **sonsuza kadar** durur; uçlar 200 döner, log temizdir, kimse hata almaz. Kayıt silinseydi *"haber neden gitti?"* sorusunun cevabı hiçbir yerde olmazdı. Pencere derinlikten genişse "bizde yok" ile "kaynakta yok" karışır ve **her eski haber `gone` işaretlenir**; boş liste kapısı olmasaydı kaynağın tek bir kesintisi (ya da yanlış bir yol) **bütün arşivi tek 200 yanıtıyla** düşürürdü |
| 57 | **Senkron sessizce susabilir ve tek göstergesi `news_sync_state.last_successful_run_at`'tır** (`NewsSyncHealth`: 45 dk → gecikmiş, 3 saat → durmuş). Kısmi hatalı koşu **başarılıdır** (veri akıyor), tümden düşen koşu bu damgayı yazmaz | Projedeki diğer 26 modülde veriyi **biz** giriyoruz; girilmediğinde bunu bilen bir insan var. Burada kaynak durursa uygulama **eski haberi göstermeye devam eder**: uçlar 200 döner, liste dolu görünür, hiç kimse hata almaz — arıza yalnız *"bugün hiç haber yok mu?"* diye soran bir insanın sezgisiyle bulunur. Eşikler tek yerde olmak zorunda: pano ile (12.13) ileride eklenecek bir uyarı ayrışırsa biri "taze" derken diğeri "durdu" der (madde 35'in sınıfı) |
| 58 | **Haberin panelde görünen durumu TÜRETİLİR ve `gone` her zaman `archived`'ı yener** (`NewsStates.Of`); durum bir kolonda saklanmaz. Görünürlüğü yazan tek yol `Archive`/`Unarchive`'dır — Düzenle formunda anahtar **yoktur** ve `UpdateNewsOverridesCommand`'a o alan **hiç eklenmemiştir** | Sıra ters olsaydı, hem arşivlenmiş hem kaynaktan kalkmış bir kayıtta panel "Yayından kaldırıldı" derdi; yönetici "Geri al"a basar, kayıt **yine görünmez** ve sebebi ekranda hiçbir yerde yazmaz (geri alma kaynağın durumuna dokunmaz). Durum kolonda saklansaydı üçüncü bir yazma yolu doğardı (12.10'un bütün dersi) ve kategori dışlaması gibi *kayıt dışı* bir sebeple görünmeyen haberde kolon **yalan söylerdi**. ⚠️ `Unarchive` öneki `PanelPermissionFilter.ActionFor`'a **elle eklendi**: `Archive` öneki onu yakalamaz (eşleşme baştan) → POST olduğu için sessizce `update`'e düşerdi, yani *yayından kaldırmak `approve` isterken yayına döndürmek `update` ile yapılabilirdi* (§7 madde 19'un birebir tekrarı) |
| 59 | **Kategori görünürlüğünün semantiği DIŞLAMA'dır** ("dışlanmış tek bir kategorisi bile varsa haber görünmez"), "en az bir görünür kategorisi olsun" **değil**; ve panelin dışlama önizlemesi **gerçek görünürlük sorgusundan** (`NewsVisibility`) gelir | Ölçüm zorluyor: bir haber çoklu kategoride (`[49,51,52]`). OR semantiğinde **E-Gazete'yi kapatmak işe yaramaz** — o haberler "Haberler"e de ait olduğu için görünmeye devam eder: yönetici anahtarı çevirir, **hiçbir şey olmaz** (§7 madde 37'nin *"panelin en sinsi yalan biçimi"*). Önizleme ayrı bir sayımdan gelseydi 12.2b'nin hatası tekrarlanırdı: panel "366 haber kalkacak" der, 41'i zaten görünmezdi ve fark **hiçbir yerde görünmezdi**. ⚠️ Ters yön de aynı özenle sayılır: dışlamayı kaldırmak yalnız **başka dışlanmış kategorisi olmayan** haberleri geri getirir |
| 60 | **Aynı anda en fazla BİR haber senkron koşusu olabilir** ve kilit veritabanındadır (`news_sync_runs` üzerinde `WHERE completed_at IS NULL` kısmi unique indeksi); yarıda kalmış koşuyu 30 dakika sonra **`NewsSyncService.ReapStuckRunsAsync`** kapatır. Panelin butonu koşuyu istek içinde **çalıştırmaz**, kuyruğa atar | Redis kilidi **yanlış araç**: bu projede Redis bilinçli olarak fail-open (§7 madde 36), yani tam yarış anında kilidi açar — §7 madde 32'nin dersi birebir geçerli (*"benzersiz indeks Api/Web yarışını yakalar"*). ⚠️ Koruma ile **kurtarma birlikte yazılmak zorundaydı**: süreç öldürülürse (deploy, OOM) satır sonsuza kadar `completed_at IS NULL` kalır ve indeks **bütün gelecek koşuları** engellerdi — hiçbir hata vermeden, yalnız haberler akmayı bırakarak; yani arızayı önleyen koruma tam da o arızanın sebebi olurdu. ⚠️ Buton istek içinde koşsaydı panelin zaman aşımı dolar, yönetici F5'ler ve **ikinci koşu** açılırdı. ⚠️ Kilide takılan koşu `Failed` **değil** `Blocked`'tır: koşu düşmedi, hiç açılmadı — hata sayılsaydı panonun hata sayacı yalancı olurdu |
| 61 | **Haber gövdesinin tek çizim sahibi `NewsBody`'dir**: istemci **ikinci bir beyaz liste yazmaz** (temizlik alım anında sunucuda — `NewsHtmlPolicy`, 12.12), `<a>` dokunuşu `onLinkTap` ile `AppLinks.web`'e bağlıdır ve `<img>` **önbellekli** bir bileşenle çizilip **açılmadığında hiç yer kaplamaz** | Üç ayrı sessiz hasar tek maddede: (a) **ikinci beyaz liste** iki sahipli bir güvenlik kuralı üretir — ayrıştıkları anda gazetenin yarın kullanacağı bir etiket istemcide **sessizce kaybolur** ve kimse fark etmez (sunucu "gönderdim" der, ekran boş kalır); (b) `onLinkTap` bağlanmazsa gövdedeki bağlantı **çizilir, tıklanır, hiçbir şey olmaz** — "işlevsiz buton yok" kuralının gövde içindeki karşılığı, üstelik sunucuda iz bile kalmaz; (c) paketin varsayılan `<img>` çizimi `Image.network`'tür: önbelleklemez (aynı görsel her kaydırmada yeniden iner) ve hata durumunda **kırık kutu** basar. Metin arası görseller **aynalanmıyor** ve %9'u **süreli** `fbcdn` linki (12.12 ölçümü) → zamanla mutlaka 403 olacaklar; paragrafların arasında duran kırık bir kutu, hiç olmayan bir görselden **daha çok** dikkat çeker ve sıfır bilgi taşır. ⚠️ Yükleme sırasında da yer tutulmaz: yükseklik bilinmediği için ayrılan boş alan görsel gelince metni **zıplatır** |
| 62 | **"Kaydedilenler" kaydın ANLIK GÖRÜNTÜSÜNÜ saklar** (yalnız kimliğini değil), gövde **saklanmaz**, liste **tavanlıdır** (100) ve bozuk tek bir satır listeyi düşürmez | Yalnız `id` saklansaydı ekran her açılışta N istek atardı **ve** kaynakta yayından kalkan bir haber (12.12'nin `gone` durumu) listede *"bulunamadı"* satırına dönüşürdü: kullanıcı **neyi kaydettiğini bile göremezdi**. Anlık görüntüyle başlık, özet ve kaynak adresi elde kalır; detay 404 verse bile "Kaynakta oku" çalışır. ⚠️ Gövde saklansaydı tek haber 11 KB'a kadar çıkıyor (12.12 ölçümü) ve `SharedPreferences` **bütün dosyayı belleğe alır**. ⚠️ Tavan olmasaydı depo tek yönlü büyür ve sorun ancak yıllar sonra fark edilirdi (`CODE_REVIEW_CHECKLIST` §11'in "sınırsız büyüyen tablo" maddesinin istemci aynası). ⚠️ Bozuk satır tolere edilmeseydi bir sürüm geçişinde bozulan **tek** bir JSON, kullanıcının 40 kaydını birden götürürdü |
| 63 | **Metin arası görseller de aynalanır** (12.14; 12.12'de bilinçli borçtu) ve **sağlama aynalanmadan ÖNCEKİ, kaynağın gövdesiyle** hesaplanır. İndirilemeyen görsel gövdede **olduğu gibi kalır** ve **yeniden denenmez**; 12.14 öncesinden kalan kayıtları `MirrorNewsBodyImagesJob` turlu olarak onarır ve o iş **sağlamaya dokunmaz** (`NewsArticle.ReplaceSourceBodyImages`) | Dört ayrı sessiz hasar tek maddede: (a) **Aynalamamak zamanla kötüleşen bir borçtu:** gövde görsellerinin **%9'u imzalı/süreli** `fbcdn`/`outlook` linki (12.12 ölçümü) → mutlaka 403'e düşecekler ve istemci onları *zarifçe gizlediği* için (madde 61) **hiçbir belirti olmayacaktı**: haberler sessizce görselsizleşir, uçlar 200 döner, log temiz kalır. (b) 🔴 **Sağlama aynalanmış gövdeyle hesaplanırsa** kaynağınkine **hiçbir zaman** eşitlenemez → her koşu haberi "değişmiş" sayıp yeniden yazar, **sonsuza kadar**; ne hata, ne belirti, yalnız durmadan artan bir `Updated` sayacı (bozma turunda kırmızıya döndü). (c) **Yeniden deneme yok** ve bu ölçüme dayanıyor: imzalı bir adresin hatası **kalıcıdır**, sağlamaya "eksik kaldı" bilgisi eklenseydi senkron o haberi her 15 dakikada bir yazıp asla başaramayacağı bir indirmeyi **günde 96 kez** denerdi. (d) **Geri doldurma sağlamaya dokunursa** bir sonraki senkron kayıtları "değişmiş" sayar ve az önce yazılan göreli adresleri **kaynağınkilerle geri ezer** — aynalama çalışır görünür, sonucu kalıcı olmaz. ⚠️ Tekilleştirme `files.metadata` üzerinden **koşular arası** çalışır (gövde görselleri `news_articles.source_image_url`'de **görünmez**; o kolon yalnız kapağı tanır) — testler bu yüzden görsel adresi paylaşamaz. ⚠️ `srcset` beyaz listede **olmamalı**: kalsaydı istemci onu `src`'ye tercih eder ve aynaladığımız görsel **hiç kullanılmazdı** |
| 64 | **Haber bildirimi TERMİNALDİR ve kural ÜÇ katmanda birden yaşar**: panelin butonu (görünüm), `SendNewsNotificationCommand`'ın `NotificationSent` denetimi (sunucu) ve `push_campaigns` üzerindeki **kısmi unique indeks** (`source = 'news' AND source_id IS NOT NULL`). `NewsArticle.MarkNotificationSent` ikinci çağrıda kaydı **değiştirmez** ve `false` döner; işaret ne arşivlemede, ne `gone`'da, ne geri almada düşer | İlk iki katman bir **YARIŞI** yakalayamaz: gönderim ile işaretleme aynı `SaveChanges` içinde değil (kampanya kimliği ancak dispatcher yazdıktan sonra doğuyor), yani iki eşzamanlı istek ikisi de "gönderilmemiş" görüp **şehre iki push** atabilirdi. İşaret sessizce ezilseydi daha kötüsü olurdu: ilk kampanyanın kimliği kaybolur, panel yeni kampanyaya bağlanır ve *iki kez gönderildiği* **hiçbir yerde görünmezdi**. İşaret geri alınsaydı (arşivle → geri al) panel ikinci bir push teklif ederdi — oysa FCM'e iletilmiş mesaj geri çağrılamaz (madde 37). ⚠️ İndeksin kapsamı **bilerek dar**: duyuru/kesintide aynı kaynağa ikinci gönderim **meşrudur** (yeniden gönderim yeni kampanya açar) ve genel bir unique indeks o yolu sessizce kapatırdı. ⚠️ 12.13'ün *"koruma ile kurtarma birlikte yazılır"* dersi burada **gerekmiyor**: senkron kilidinin aksine bu satır terminal, yani "takılmış" bir durumu yok |
| 65 | **Bildirim gönderilebilirliği, GÖRÜNÜRLÜĞÜN ÜÇ EKSENİNİ birden sorar** (`NewsNotificationRules` — tek sahip; ölçüt `NewsVisibility.Published` sorgusunun kendisi, yeniden yazılmış bir bellek kopyası değil): arşiv · kaynağın `gone` olması · **dışlanmış kategori**. Aynı cevabı hem panelin önizlemesi hem komut kullanır | 🔴 **Üçüncü eksen 12.15 planının listesinde YOKTU** ve eksikliği sessizdi: dışlanmış kategorideki bir haber panelde *"Yayında"* görünür ama uygulamada **yoktur** (madde 58/59). Bildirimi gönderilseydi vatandaş bildirimi alır, dokunur ve **boş sayfaya** düşerdi — 11.15c'de duyurularda birebir yaşanan hasar (madde 24). İki taraf ayrı yazılsaydı 12.2b'nin dersi tekrarlanırdı: *görünüm kendi koşulunu yazarsa komutun reddedeceği bir buton çizilir* (madde 37). ⚠️ Görünürlük kuralının bellek kopyası yazılmamalı: ifade ile kopya ayrıştığı an panel bir şey der, vatandaş başkasını görür (madde 23) |
| 66 | **Haber görünmez olduğunda bildirimleri FİZİKSEL olarak düşer** (`NewsNotificationCleanup` — tek sahip; hem `ArchiveNewsArticleCommand` hem `ReconcileNewsJob`'ın `gone` dalı çağırır) ama **kampanya satırı ve "gönderildi" işareti DURUR**. Temizlik kendisi `SaveChanges` **çağırmaz** — çağıranın işlemine katılır. 🔑 Push gövdesi `NewsNotificationText` ile **kendi kendine yeterlidir** (başlık + özetin ilk cümlesi), asla "Detay için dokunun" demez | Bildirim **türetilmiş** veridir; hedefi yaşamıyorsa kendisi de yaşamamalı (madde 24) — 11.15c'de silinen duyurunun **9 ölü bildirimi** ayakta kaldı ve vatandaş dokunup boş sayfaya düştü. Kampanya silinseydi *"bu haberi şehre biz mi duyurmuştuk?"* sorusunun izi kaybolurdu (madde 37/39). Temizlik kendi `SaveChanges`'ini çağırsaydı mutabakat işi tek koşuda yüzlerce kez kaydeder ve yarıda kesilen bir koşu *bildirimleri silinmiş ama hâlâ yayında* kayıtlar bırakırdı. 🔴 Gövdenin kendi kendine yeterliliği, madde 18'in **kabul edilmiş bedelinin tek hafifletmesi**: mağazadaki eski sürümler `news` türünü tanımaz, dokununca hiçbir yere gitmez — gövdesi *"Detay için dokunun"* diyen bir bildirim o kullanıcılara **yalan söyler**. 📌 Bilinçli sınır: bir **kategori dışlaması** yüzünden görünmez olan haberin bildirimleri silinmez (o eksen geri alınabilir ve toplu; tek anahtarla yüzlerce kullanıcının listesini budamak çözdüğünden çoğunu bozardı) |
| 67 | **Bildirim tercihi KAYNAĞA GÖRE seçilir** (`PushPreferenceTopics` — tek sahip; gönderim ve panelin "kaç kişiye gidecek" önizlemesi **aynı** metottan geçer): `news` → `NotificationPreferences.News`, `announcement`/`power_outage`/`manual` ve **bilinmeyen** her kaynak → `Announcements`. ⚠️ Alanın varsayılanı `true` ama **EF'in JSON materyalizasyonu varsayılan başlatıcıyı ÇALIŞTIRMAZ** — eksik anahtar `false` okunur, bu yüzden `BackfillNewsNotificationPreference` migration'ı zorunludur | 12.15b öncesinde dispatcher **her kaynağı** `Announcements`'a bağlıyordu ve haber gönderimi eklendiği an iki yönlü sessiz hasar doğdu: (a) "Duyurular"ı kapatan kullanıcı **haberleri de** kaybediyordu ve ayar ekranı bunu söylemiyordu; (b) daha kötüsü tersi — haber push'u istemeyenin **tek çıkışı** "Duyurular"ı kapatmaktı, o da madde 41 gereği **kesinti bildirimini** öldürüyordu; yani 12.15'in *"otomatik değil elle gönderim"* gerekçesinin (bildirim yorgunluğu → hepsini kapatır → kesintiyi de almaz) korktuğu senaryo **tek anahtarla** ulaşılabilirdi. 🔴 **Geri doldurma bir "temizlik" değil:** ölçüldü (13 satırın 13'ünde anahtar yoktu) ve migration olmasaydı 12.15b **mevcut bütün kullanıcıları** haber bildiriminden sessizce çıkarırdı — uçlar 200 döner, kampanya satırı yine açılır, tek belirti "kimse almıyor" olurdu. ⚠️ Önizleme kaynağı **söylemek zorunda**: söylemezse duyuru eksenine göre sayar, gönderim haber eksenine göre yazar (madde 38'in birebir tekrarı). ⚠️ Kesinti **duyuru ekseninde kalmalı**: kendi eksenine taşınsaydı bugün kesinti bildirimi alanların bir kısmı hiçbir tercih değiştirmeden susardı. ⚠️ Bilinmeyen kaynağın `Announcements`'a düşmesi §5'in *"şüphede kalınca göster"* kuralının **tersi** ve bilinçli: orada bedel bir kaydın görünmemesi, burada bedel **tercihini kapatmış birine bildirim göndermek** |
| 68 | **Sosyal giriş jetonunun `aud`'u DOĞRULANIR** ve kabul edilen değerler *bizim* client id'lerimizdir (`JwksSocialTokenVerifier`; issuer ve JWKS adresi **koda gömülü**, yapılandırmadan yalnız client id listesi gelir). ⚠️ Client id listesi **boşsa sağlayıcı KAPALIDIR** ve jeton reddedilir (fail-closed); algoritma **RS256'ya sabitlenmiştir**; anahtar sunucusuna ulaşılamazsa jeton **reddedilir** | 🔴 **Sosyal girişin bir numaralı gerçek zafiyeti.** `aud` doğrulanmazsa *başka bir uygulamanın* Google jetonu bizde de geçerli olur: saldırgan kendi uygulamasına giren kurbanın jetonunu alıp **kurbanın KadirliApp hesabına girer** — imza doğru, issuer doğru, süre doğru ve **hiçbir yerde hata görünmez**. "Boş liste = herkesi kabul et" yorumu aynı deliğin en geniş hâli olurdu; anahtar sunucusu erişilemezken jetonu geçirmek (fail-open — §7 madde 36'nın bilinçli tersi) ise doğrulamayı tümüyle iptal ederdi. Algoritma sabitlenmezse jetonun kendi `alg` başlığı belirleyici olur (`alg: none` / HS256 karıştırması). ⚠️ `sub`'ı boş bir jeton da reddedilir: kabul edilseydi `sub`'sız iki farklı kişi **aynı** kimliğe eşlenir ve benzersiz indeks yüzünden ikincisi **birincinin hesabına** girerdi |
| 69 | **E-posta eşleşmesiyle OTOMATİK hesap bağlama YASAKTIR** — eşleştirmenin tek ölçütü `(provider, sub)`. Bağlamanın tek meşru yolu oturum sahibinin kendi ucudur (`POST /v1/users/me/identities`); bağlamanın tek sahibi `SocialIdentityLinker`, ve `(provider, provider_user_id)` **benzersizdir** | `User.Email` **panelden elle giriliyor ve hiçbir zaman doğrulanmıyor**. Otomatik bağlansaydı saldırgan kurbanın e-postasıyla bir Google hesabı açıp (ya da yönetici tek bir yazım hatası yapıp) **doğrudan o hesaba girerdi** — en çekici kısayol, en sessiz hesap ele geçirme. `sub` yerine e-postaya bakmak ayrıca kullanıcı Google adresini değiştirdiğinde bağı **sessizce koparırdı**. Benzersizlik kalksaydı bir kişi aynı sosyal hesapla iki kayıt açıp ilan/şikayet kısıtlarını ikiye katlardı. ⚠️ Zaten başkasına bağlı bir kimlik **sessizce taşınmaz**, çatışma **söylenir**: taşımak, sosyal hesabına erişimi olan birinin **dilediği** KadirliApp hesabına geçmesi demekti. ⚠️ Bir kullanıcı bir sağlayıcıdan **tek** hesap bağlayabilir ve bu kural rastgele değil **ucun şeklinin dayattığı** bir kuraldır (`DELETE …/identities/{provider}` bağlantıyı sağlayıcı adıyla adresliyor) — kısmi değil, **veritabanı** kısıtı |
| 70 | 🔄 **Y18 / KARAR 1 (1 Ara 2026) ile BİLEREK TERSİNE DÖNDÜ — TELEFONSUZ KAYIT.** `register` artık şu ikisinden **biriyle** tamamlanır: sosyal kayıt jetonu (telefonsuz hesap, `users.phone = NULL`) **ya da** telefon jetonu — ikincisi yalnız `Auth:Phone:Enabled` **açıkken** (kapalıyken `login` · `verify-otp` · telefonlu `register` açık bir kodla, `PHONE_LOGIN_DISABLED`, reddedilir — fail-closed). Jeton türleri hâlâ **ayrı** (`token_type`). ⚠️ Telefonsuz hesabın **son giriş yolu çözülemez** (`SocialIdentityLinker.UnlinkAsync` → 409). ⚠️ Hesap silinince `user_identities` satırları **fiziksel olarak silinir** | **Eski değişmez (12.7):** *"sosyal giriş OTP'yi atlamaz, kayıt iki jeton ister, telefon çıpadır"* — moderasyon *"her hesabın doğrulanmış bir telefonu vardır"* varsayımına dayanıyordu. **Neden bırakıldı (kullanıcı kararı):** SMS sağlayıcısı + gönderici başlığı onayı kritik yolun en uzun dış kuyruğuydu; Play'den kuran herkesin Google hesabı var; mağazada sürüm yokken auth kontratını değiştirmek bedavaydı. **Bedeli yazılı:** yasaklanan kişi yeni Google hesabıyla dönebilir — ilan `pending` başladığı ve vefat yalnız yönetimde olduğu (Y21) için hasar moderatör yükünde kalır. 🔴 **Yeni değişmezin iki yüzü de sessiz hasar:** bayrak yalnız giriş uçlarında uygulansaydı bayraktan önce alınmış (30 dk geçerli) bir telefon jetonu kayıttan **arka kapı** olurdu; son bağ çözülebilseydi telefonsuz hesap **kalıcı olarak kilitlenirdi** (giriş yolu yok, silme oturum ister) ve bunu hiçbir ekran söylemezdi — 12.7'de bu serbestti çünkü *"telefon çıpaydı"* (yorumu Y18'de bulundu ve düzeltildi). ⚠️ Panelde telefonsuz kullanıcı düzenlenirken boş telefon **NULL** yazılır (`""` benzersiz indekste ikinci kullanıcıda patlardı) |
| 71 | **Rıza, kullanıcının GÖRDÜĞÜ sürüme yazılır** — sunucu "o anki yayında sürüm"ü kendi başına seçmez; istemci `versionId` gönderir ve **yayında olmayan** sürüme rıza yazılmaz (`LegalConsentWriter` — tek sahip; kabul edilen küme `LiveVersionsAsync`'ten gelir). ⚠️ Görünür bedeli bilinçli: kullanıcı formu doldururken yönetici yeni sürüm yayınlarsa kayıt **reddedilir** ve kişi ekranı tazeleyip yeni metni onaylar | Yönetici, kullanıcı formu okurken yeni sürüm yayınlarsa kayıt, kullanıcının **hiç görmediği** bir metne rıza verdiğini söyler. Hiçbir hata oluşmaz; kanıt sessizce yanlış olur — ve kanıt olarak yanlış olan bir rıza, hiç alınmamış rızayla aynı kapıya çıkar |
| 72 | **Yayınlanmış sürüm DEĞİŞTİRİLEMEZ** ve kural **üç katmanda**: alanlar `init` (ihlal **`CS8852`**) · varlığın kapısı `TryRevise` yayınlanmış sürümde **`false` döner ve yazmaz** · panelin formu yayınlanmış sürümü **hiç çizmez**. Değişiklik **yeni bir sürümdür** (`Publish`/`Supersede`) ve **aynı anda en fazla bir yayında sürüm** olabilir — o kural **veritabanında** (kısmi unique indeks). ⚠️ İki geçiş **tek `SaveChanges`'e sığmaz**, tek **işleme** sığar (bkz. madde 74'ün altındaki not) | Değiştirilebilseydi bütün geçmiş rıza kayıtları **retroaktif olarak** başka bir metni işaret ederdi: tablo dolu, kanıt yok, hata yok. Bu bloğun var olma sebebi birebir budur |
| 73 | **Zorunlu rıza kaydı ile kullanıcı satırı AYNI `SaveChanges`'te yazılır** (`LegalConsentWriter.AttachToNewUserAsync` — bağ FK skalerinden değil **gezinme özelliğinden** kurulur, çünkü `users.id` store-generated) ve doğrulama **yazmadan ÖNCE** biter: reddedilen kayıt **hiçbir iz bırakmaz** | Ayrı yazılsalardı araya düşen bir hata **rızasız bir hesap** bırakırdı: uygulama çalışır, uçlar 200 döner ve o hesabın verisini işlemenin dayanağı **hiçbir yerde olmaz**. Daha kötüsü doğrulama sonraya alınırsa: telefon "zaten kayıtlı" olur, hesap yoktur ve vatandaş **bir daha hiç** kayıt olamaz |
| 74 | **Hesap silinince rıza kaydı KALIR** — 12.7'nin `user_identities` kararının **bilinçli tersi**; FK'lar `Restrict` ve `DeleteMyAccountCommand`'a bu tabloyu silen bir satır **eklenmez**. ⚠️ Hesap silme zaten **anonimleştirmedir** (10.8), yani satır **anonim kullanıcıya** bağlı kalır. 📌 Saklama süresi işi (`Purge…Job`) **bilinçli olarak yazılmadı** | Silinseydi geçmişte yapılmış işlemenin hukuki dayanağı kaybolurdu. Fark kaydın *cinsinde*: sosyal kimlik **kanıt değeri olmayan kişisel veridir** → silinir; rıza kaydı **işlemenin dayanağının kanıtıdır** → kalır. Kanıtı süreyle silmek, kanıtı hiç tutmamakla aynı kapıya çıkar |
| 75 | **Rıza kutusu ÖN İŞARETLİ OLAMAZ** ve kararın tek sahibi `ConsentSelection` (mobil, saf): `initial` **boş** bir kümeyle başlar, "devam" zorunlu kutuların hepsi işaretlenene kadar **kapalıdır** ve kapalıyken **sebebini yazar**. Aynı sınıftan kayıt · yeniden onay · ayarlar ekranlarının üçü de geçer | Ön işaretli kutu KVKK'da **rıza sayılmaz** — yani hukuken alınmamış bir rızadır. Kural **tek karakterle** bozulabilir (`grantedVersionIds: {...documents.map(...)}`) ve bozulduğunda uygulama çalışmaya devam eder, hiçbir test kırılmaz, hiçbir log düşer, kayıt **hızlanır** bile: elde 5.000 satır rıza kaydı olur ve hiçbiri geçerli değildir. İkinci sahip yasağı ayrı bir hasar: üç ekran ayrı yazılsaydı biri kutuyu zorunlu sayar, diğeri saymaz (§7 madde 23/38/65'in sınıfı) ve kullanıcı **hangi ekrandan geldiğine göre** farklı kural görürdü |
| 76 | **Hukuki metin gösterilemiyorsa KAYIT AÇILMAZ** (mobil): `GET /v1/legal/documents` hata verdiğinde ya da henüz yüklenmediğinde "Kaydı Tamamla" **kapalıdır** ve sebebini söyler. 🔴 Bu, projedeki varsayılan yönün (§5 *"şüphede kalınca göster"*, §7 madde 49) **bilinçli tersidir** ve tersliği yazılmak zorunda | Diğer bütün ekranlarda "veri gelmediyse yine de göster" doğru yön: bedel bir kaydın görünmemesi. Burada aynı davranışın bedeli **hiç okunmamış bir metne verilmiş onay** — ve o onay, hiç alınmamış rızayla aynı kapıya çıkar. ⚠️ `AsyncLoading` dalı da kapalı olmak zorunda: yalnız hata dalı kapatılırsa hızlı davranan bir kullanıcı, metinler inerken kaydı tamamlar. ⚠️ Kayıt akışı yarım kalmışken (`isRegistering`) yönlendirme kuralı *"tek çıkış kayıt ekranıdır"* der; **hukuki metin ekranları istisna olmak zorunda** (`AppRoutes.isLegalReading`), yoksa "oku" bağlantısı kullanıcıyı kayıt ekranına geri fırlatır ve geriye **okumadan onaylamaktan başka seçenek kalmaz** |
| 77 | **Rıza kaydının işaret ettiği metin, SAHİBİ tarafından okunabilir olmak zorunda**: `GET /v1/legal/versions/{id}` yürürlükten kalkmış sürümü de döndürür (`isLive:false` ile) ama **taslağı 404** yapar; belgenin `IsActive`'ine **bakmaz** | 12.16 rızayı sürüme bağladı ve `GET /v1/users/me/consents` `consentedVersionId`'yi söylüyordu — ama o kimlikten **metne** giden bir yol yoktu: yönetici yeni sürüm yayınladığı an vatandaş, kabul ettiği metni bir daha **hiç göremiyordu**. Bloğun açılış cümlesi (*"kayıt duruyor, metin ortada yok"*) vatandaş tarafında hâlâ geçerliydi; kanıt bizdeydi, **sahibinde** değildi. ⚠️ `IsActive`'e bakmamak bilinçli: bakılsaydı kanıt, yöneticinin tek bir panel anahtarıyla ve **hiçbir uyarı olmadan** kaybolurdu. ⚠️ Taslağın 404 olması iki sebepten: yayınlanmamış bir hukuki metin kimliğini eline geçirene açılırdı **ve** kullanıcı onu yürürlükteki metin sanabilirdi. ⚠️ `isLive` **veriyle taşınır**, istemcide `supersededAt`'ten türetilmez (§7 madde 43'ün sınıfı) — ekranın *"bu metin artık yürürlükte değil"* diyebilmesi ona bağlı |
| 78 | **Yalnız geliştirmeye açık bir komut, ortam kapısını KENDİ İÇİNDE taşımaz** — kapı MediatR boru hattındadır (`DevelopmentOnlyBehavior` + `IDevelopmentOnlyCommand` işaretleyicisi) ve boru hattının **en başındadır**. Panel aksiyonu ayrıca `[HttpPost]`'tur ve Production'da **404** döner; buton hiç çizilmez | 14 Ağu 2026 denetiminin bir numaralı bulgusu: `/Dashboard/Seed` Production'da **açıktı**, `[HttpGet]` olduğu için `AutoValidateAntiforgeryToken` onu **kapsamıyordu** ve `AppDbContext`'i doğrudan alarak MediatR'ı atlıyordu (yani **denetim izi hiç düşmüyordu**). Bileşik hasar: yöneticinin ziyaret ettiği kötü niyetli bir sayfadaki tek bir `<img src="…/Dashboard/Seed">` **onun oturumuyla** canlıda boş kalan her tabloya sahte içerik yazdırırdı — sahte ilan, uydurma telefon, **sahte vefat ilanı** — ve yönetici hiçbir şey tıklamamış olurdu. 🔑 Kapının controller'da **olmaması** şart: oradaki bir `if`, yarın yazılacak ikinci bir bakım aksiyonunda **unutulabilir** ve unutulduğunu hiçbir şey söylemez; boru hattında kapsam **tipten türer**. ⚠️ Sıra da kuralın parçası — `AuditBehavior` izi handler döndükten *sonra* yazar, kapı ondan sonra dursaydı reddedilen komut çoktan koşmuş olurdu |
| 79 | **Moderasyon durumunun DEĞERİ de tek sahiplidir**: dört moderasyonlu varlık ham literal (`"approved"`) değil `AdStatuses.Approved` gibi `const string` sabitleri yazar (`Domain/Enums/ModerationStatuses.cs`) | 12.11 *kimin* yazdığını derleyiciye bağlamıştı (`init` → CS8852) ama *ne* yazıldığını bağlamamıştı: `Ad.Approve` içinde `_status = "apprved"` yazmak 12.19c'ye kadar **derleniyordu**. Hasarı tamamen sessiz olurdu — kayıt yazılır, panel "Bilinmeyen durum" rozeti çizer, mobil listede ilan **hiç görünmez** (§3: public uç yalnız `approved` döner) ve hiçbir hata oluşmaz. 🔴 Çözüm `enum` **değil** `const string`: değer DB'de `varchar` ve **DTO'da metin olarak mobile çıkıyor**, tipini değiştirmek §5'i kırardı. Desen projede zaten vardı (`PushCampaignStatuses` 12.2b · `TransportVehicleTypes` 12.5); dört moderasyonlu modüle uygulanmamıştı ve karşılığında **dört ölü enum** duruyordu (kendi dosyaları dışında 0 kullanım, ölçüldü → silindiler) |
| 80 | **Yorumdaki bir atıf (test adı · `Tip.Üye` · dosya yolu) gerçek bir şeye işaret etmek zorundadır** — `CommentReferenceTests` üçünü de tarar, kapsam **dizinden** türetilir | 14 Ağu 2026 denetimi `User.cs`'te var olmayan bir teste atıf yapan bir yorum buldu; testin ilk koşusu **ikinci bir gerçek çürük** buldu (`PanelAssetGuard.cs` → `EveryLocalAssetReference_Exists`, gerçek ad `…_ExistsOnDisk`). ⚠️ `<see cref>` **derleyici tarafından denetlenmiyor** — XML belge üretimi hiçbir projede açık değil, yani `<see cref="OlmayanTip"/>` uyarı bile üretmiyor. 🔑 Bu projede *"bu kural nerede kilitli?"* sorusunun cevabı neredeyse her zaman bir test adı ya da bir dosya yoludur; çürük atıf, okuyucuya kuralın kilitli **olduğunu** söyleyip aramaktan vazgeçirir — yani atıf olmamasından **kötüdür**. ⚠️⚠️ **Bu kilit sarkan işaretçiyi yakalar, YANLIŞ İDDİAYI yakalayamaz** (aynı `User.cs` yorumu hem kırık atıf hem ölçümün tersini söyleyen bir cümle taşıyordu; ikincisini hiçbir otomatik denetim göremez) |
| 81 | **Panelde yetkilendirme FAIL-CLOSED'dır**: `Program.cs`'te bir `FallbackPolicy` (`RequireAuthenticatedUser`) kurulu ve öznitelik taşımayan bir aksiyon **anonim değil KAPALI** doğar. Gerçekten anonim olması gereken üç yer bunu **açıkça** söyler: giriş akışı (`AccountController.Login`/`Logout`), hata sayfaları (`HomeController.Error`/`StatusCode`) ve `/health/*` probe'ları. ⚠️ Panel muafiyetleri **aksiyon** granülaritesindedir (`PanelAuthenticationTests.AnonymousActions`), controller değil. ➕ **API karşılığı (12.24e, 4 Ara 2026):** `/v1/*` dışındaki her API ucu sayılıdır (`/health*` · `/gizlilik` · `/hesap-silme`) — `EndpointAuthorizationSweepTests.EndpointsOutsideV1_AreExactlyTheDeliberateOnes` (kapsam uç tablosundan) + `ApiRoot_IsNotServed`; iskeleden kalan kimliksiz `GET /` silindi | 🔴 **16 Ağustos 2026 denetiminin B1 bulgusu tek bir cümleye dayanıyordu:** *"`FallbackPolicy` yok, yani öznitelik yoksa aksiyon anonimdir."* O varsayılan yüzünden `dotnet new mvc` iskelesinden kalan `/Home/Index` ve `/Home/Privacy` **kimliksiz 200** dönüyordu — panelin kabuğunu, varlık adreslerini, ortam rozetini ve *"Çıkış Yap"* bağlantılarını oturumsuz bir ziyaretçiye gösteriyorlardı; üstelik `/Home/Privacy` **tahmin edilebilir bir gizlilik metni adresi** ve orada *"Use this page to detail your site's privacy policy"* yazıyordu — projenin 12.16–12.17'de bütün bir KVKK bloğunu kapattığı hafta. 🔑 **Bunu söylemesi gereken yapısal test kapsamını assembly'den TÜRETİYORDU (doğru) ama MUAFİYETİ controller adı üzerindeydi**: gerekçe yalnız `Error`/`StatusCode`'u karşılarken muafiyet dört aksiyonu birden örtüyordu, yani o sınıfa yarın eklenecek bir aksiyon da **sessizce anonim doğacaktı.** Faz A'nın sorusuna (*"kapsam dizinden mi, tipten mi, elden mi?"*) bir soru daha eklendi: ***"muafiyet hangi granülaritede?"*** ⚠️ **Ölçülmüş bedeli var ve bilinçli:** fallback policy **hiçbir uca eşleşmeyen** isteklere de uygulanır → oturumsuz bir ziyaretçi var olmayan bir panel adresinde markalı 404 yerine **302 → giriş** alır. Kabul edildi: oturumsuz birine hangi panel adreslerinin var olduğunu söylememek daha doğru, ve markalı 404 **oturumlu** kullanıcıda (yani onu görmesi gereken kişide) korunuyor. ⚠️ Kilit **iki ayaklı olmak zorunda**: fallback *"unutulan aksiyon kapalı doğsun"* der, yapısal test *"açıkça açılan aksiyon gerekçeli olsun"* der — ikincisi olmadan tek satırlık bir `[AllowAnonymous]` fallback'i sessizce delerdi |
| 82 | **Açılıştaki şema göçü ve başlangıç verisi bir POSTGRES ADVISORY KİLİDİNİN arkasında koşar** (`SchemaMigrationLock`; anahtar **bütün host'larda aynı** olmak zorunda) ve kilit **`DbContext`'in bağlantısında değil, KENDİ bağlantısında** alınır. Kapsam yalnız `Migrate()` değil **seed bloklarının tamamıdır** | Bugün risk yok — iki süreç elle sırayla başlıyor. 12.21 onları **konteynerleştirdiği** an iki replika aynı anda açılır ve iki eşzamanlı `Migrate()`'in belirtisi bir hata mesajı **değil, BOZUK BİR ŞEMADIR**: aynı migration iki kez uygulanmaya çalışılır, biri yarıda düşer ve `__EFMigrationsHistory` gerçek şemayla ayrışır. Seed tarafı da yarışır: her blok *"tablo boş mu?"* diye sorup yazıyor, yani iki süreç birden "boş" görüp aynı süper admini ekler — kilidi yalnız göçe sarmak sorunun **yarısını** çözüp diğer yarısını görünmez bırakırdı. 🔑 **Neden advisory lock, neden Redis değil:** §7 madde 60'ın kararının aynısı — Redis bu projede bilinçli olarak **fail-open** (§7 madde 36) ve tam yarış anında kilidi açar. 🔑 **Ve üçüncü bir üstünlüğü var:** 12.13'ün *"koruma ile KURTARMA birlikte yazılır"* dersi burada **yapısı gereği** karşılanıyor — advisory kilit **oturuma bağlıdır**, konteyner OOM ile ölürse bağlantı düşer ve Postgres kilidi kendiliğinden bırakır; haber senkronunun kısmi unique indeksinde gereken `ReapStuckRuns` adımı burada **gerekmiyor**. ⚠️ Kilidin `DbContext` bağlantısında alınması **sessiz bir delik** olurdu: advisory kilit *oturum* kapsamlıdır ve EF havuzdan aldığı bağlantıyı komutlar arasında bırakabilir → kilit düşer, koruma **var görünür, yok olur**. ⚠️ Anahtarın host'lar arasında ayrışması da sessizdir: farklı sayı = kilit yok ve bunu hiçbir şey söylemez. ⚠️ Bekleme **sonsuz değil** (`lock_timeout`): patolojik durumda açılış **gürültüyle** düşer ve orkestratör yeniden dener |

| 83 | **İstek ölçümü `CachingBehavior`'ı SARAR** (boru hattında ortam kapısından hemen sonra, cache'ten önce) ve gecikme dağılımı **sabit sınırlı kovalarda** tutulur — ham örnek saklanmaz, yüzdelik kovanın **üst sınırını** (gerçek tepeyle tavanlanmış) döndürür | 🔴 **Sıra bir stil tercihi değil, sayının doğruluğu.** Ölçülmek istenen şey *"handler ne kadar sürdü"* değil **"çağıran ne kadar bekledi"**; cache HIT'te handler hiç koşmaz ama bekleyen yine bekler. Halka cache'in **içine** konsaydı sıcak uçların p95'i **sistematik olarak iyi** görünürdü ve bunu hiçbir şey söylemezdi — ölçümün yalan söylemesinin en sinsi biçimi. ⚠️ Kova yapısı üç gereksinimi birden karşılamak zorunda: **sınırlı bellek** (handler başına sabit), **birleştirilebilirlik** (API ve panel **ayrı süreçlerdir**; süreç içi bir ölçüm panelde *doğru görünen yanlış* bir p95 basardı) ve **ucuzluk** (sıcak yolda kilit/ayırma yok). Bedeli bilinçli: yüzdelikler **yaklaşıktır ve gerçeğin ÜSTÜNÜ söyler** — yaklaşıklığın *yönü* sözleşmenin parçası, çünkü altını söyleyen bir ölçer yavaşlığı **gizler**. 🐛 Tavanlama canlı ölçümde doğdu: p99 = 100 ms yazarken max = 80 ms yazıyordu; ikisi de doğruydu ama ekran **kendi kendisiyle çelişiyordu** |
| 84 | **Her `gin_trgm_ops` indeksi `lower(...)` İFADESİ üzerinde olmak zorunda** — ham kolon üzerine kurulmuş bir trigram indeksi **ölüdür** | 🔴 Projedeki **her** arama `x.Kolon.ToLower().Contains(...)` yazıyor → Postgres'e `lower(kolon) LIKE '%…%'` gidiyor ve **ifade indeksinde ifade birebir eşleşmek zorundadır**: `title` ≠ `lower(title)` → indeks **sessizce** kullanılmaz. Ne hata, ne uyarı, ne log. 🔬 Haziran 2026'dan beri iki indeks tam olarak böyleydi (`ix_ads_title_trgm` · `ix_places_name_trgm`); 12.22c'de 20.005 satırda ölçüldü: `Seq Scan`, **29,2 ms** → düzeltmeden sonra `BitmapOr`, **0,75 ms (39×)**. ⚠️ Hasarın ikinci katmanı daha sinsi: indeks **vardı**, yani *"arama yavaş, indeks var mı?"* sorusunun cevabı **yanlış bir 'var'**dı. ⚠️ `OR`'lu aramada **her iki tarafta** indeks şart (`BitmapOr`), yoksa planlayıcı yine tam tarama seçer — yalnız başlığı indekslemek hiçbir şey değiştirmezdi. 📌 Kilidin kapsamı **veritabanından türer** (`pg_indexes`), migration taramasından değil: indeksi başka bir yoldan ekleyen de yakalanır |
| 85 | **Tercih deposu (`shared_preferences`) AÇILIŞI ÖLDÜREMEZ**: `main()` `PreferencesBootstrap.open()` çağırır, depo açılamazsa **bellek içi** bir depoya düşülür, uygulama normal açılır, sebep **yakalayıcılar kurulduktan sonra** raporlanır ve bozulma kullanıcıya **Ayarlar ekranında yazılır** | 12.23 öncesinde `main()` çıplak bir `await SharedPreferences.getInstance()` bekliyordu ve o çağrı atarsa belirti **siyah ekran**, sebep **hiçbir yerde** oluyordu: `FlutterError.onError` ile `PlatformDispatcher.onError` o satırdan **20 satır sonra** bağlanıyor, yani açılışta oluşan hata tam da hiç raporlanamayan hata sınıfıydı. 🔑 Karar zaten projede vardı, tercih deposuna **uygulanmamıştı**: `FirebasePushMessaging.tryInitialize()` *"uygulama hiçbir durumda push yüzünden açılamaz hâle gelmez"* diyor — bu onun aynası, üstelik prefs push'tan **önce** koşuyor. 🔑 **Bellek içine düşmek güvenli ve bu ÖLÇÜLDÜ, varsayılmadı**: yedi anahtarın yokluğu tek tek sayıldı — tema/okuma boyutu varsayılana döner, `auth.guestChoice` okunamayınca kullanıcı Giriş ekranını görür (*misafire sessizce düşmez*), `auth.cachedUser` boşalır ama **oturum düşmez** çünkü jetonlar ayrı depoda ve `bootstrap()` yine `hasSession()`'a bakar. Hiçbiri bir şeyi *yanlış* yapmaz, yalnız *unutur*. 🔴 **Ama sessiz olamaz:** bellek içi depoda yazma **başarılı GÖRÜNÜR** — kullanıcı haberi kaydeder, yer imi dolar, ertesi gün liste boştur. Şerit olmasaydı 12.21b'nin dersi tekrarlanırdı (*"blokaj doğruydu, eksik olan dürüstlüktü"*). ⚠️ `SharedPreferences.setMockInitialValues` bu iş için **kullanılamaz**: paket onu `@visibleForTesting` işaretlemiş → üretimde çağrılırsa `flutter analyze` kırmızı. Yol `InMemorySharedPreferencesStore` (public, `PlatformInterface` belirteçli). ⚠️ İkinci `getInstance()` **çalışır**, çünkü paket ilk hatada `_completer`'ı `null`'a çeker — yeniden deneme paketin *tasarımıdır*, bizim şansımız değil |
| 86 | **Android'de yedekleme/aktarma KAPALI ve kapı İKİ YÖNLÜ**: `android:allowBackup="false"` **ve** `android:dataExtractionRules` (`cloud-backup` + `device-transfer` bölümlerinin **ikisi de** `sharedpref` dahil her alanı dışlar) | Android Auto Backup manifest bir şey demezse **varsayılan olarak AÇIKTIR** — yani 12.23'e kadar iki şey buluta ve yeni cihaza kopyalanıyordu: (a) `auth.cachedUser`, yani **düz metin bir profil** (ad · mahalle · e-posta) — 12.16–12.17'de bütün bir KVKK bloğu kapatılmışken kişisel verinin sessizce Google Drive'a gitmesi; (b) `flutter_secure_storage`ın **`EncryptedSharedPreferences`** dosyası — şifreleme anahtarı **cihaza bağlıdır**, yedekten dönen cihazda o dosya **çözülemez** ve okuma anında patlar. (b) Flutter'da en sık bildirilen *"oturum bozuldu / dış servis çalışmıyor"* vakalarından biridir ve **suçlusu Flutter değil Android'dir** — native'e geçmek onu çözmezdi. 🔴 **`allowBackup` TEK BAŞINA YETMEZ ve bu ölçüldü, tahmin edilmedi:** Android belgesi birebir *"API 31+ hedefleyen uygulamalarda bazı üreticilerin cihazlarında `allowBackup="false"` bulut yedeklemesini kapatır ama cihazdan cihaza aktarımı kapatmaz"* diyor. Yalnız o yazılsaydı koruma modern Android'lerin bir kısmında **yarım ölü** olur ve *"yedekleme kapalı mı?"* sorusunun cevabı **yanlış bir 'evet'** olurdu — madde 84'ün *"indeks vardı ama ölüydü"* hasarının birebir aynısı. ⚠️ Dışlama **anahtar seviyesinde yapılamaz**: kural dosyası *dosya* seviyesinde çalışır ve yedi tercih anahtarı ile şifreli jeton deposu **aynı `sharedpref` alanında** yaşar → seçim hep-ya-hiçtir. Feda edilen: cihaz değiştiren kullanıcı tema · okuma boyutu · kaydedilenlerini kaybeder. Kabul edildi, çünkü *"kaydedilenler tek cihaza bağlıdır"* zaten **yazılı** bir sınır (madde 62) — karar var olan sözleşmeyi bozmuyor, **teyit ediyor**. ⚠️ Bölüm içinde varsayılan **"her şey dahil"**dir: dışlanmayan bir alan sessizce aktarılır, o yüzden dokuz alanın hepsi tek tek sayılır |
| 87 | **Diske dosya yazmanın TEK kapısı `LocalFileStorageService`'tir** (12.24a): tür **içerikten** (magic-byte: JPEG/PNG/WebP/GIF) · ad beyaz listeden (`[a-z0-9_-]`, uzantı tespit edilen türden) · hedef yol yazmadan önce yükleme kökünün **altında** doğrulanır · tavan 10 MB. `/uploads` statik servisi (API **ve** panel, tek tanım `UploadsStaticFiles`) yalnız görsel uzantılarını verir + `nosniff` + `CSP: sandbox` | 🔴 20 Ağu 2026'da uçtan uca ölçüldü: koruma yalnız `FilesController`'da (**bir çağıranda**) yaşıyordu; panel **ikinci çağırandı** (8 controller · 15 çağrı yeri) ve tekrarlamıyordu → en düşük panel rolü yükleme kökünün **dışına** yazabiliyor, görsel olmayan dosyayı API origin'inden `text/html` + 200 ile servis ettirebiliyordu. Konteynerde yayın ağacı `app` kullanıcısınındı → panelin kendi betiği ezilebilirdi (**artık root'un**, ölçüldü). 🔑 Kural çağırana değil **diske yazmanın tek sahibine** indi: yarınki üçüncü çağıran da kendiliğinden korunur. ⚠️ Haber aynası (12.12) da bu kapıdan geçer — kaynağın `image/*` beyanı SVG'yi de kapsıyordu. ⚠️ Panelde ret **500 değil**: `FileRejectedExceptionFilter` formun sayfasına Türkçe sebeple döner (15 çağrı yerine `try/catch` yazmak aynı hatanın UX'teki tekrarı olurdu) |
| 88 | **`GET /v1/app/version` ANONİMDİR ve istemci kapısı FAIL-OPEN'dır** (Y10): build numarası `AppVersion:{Android,Ios}:MinSupportedBuild`'den **küçükse** uygulama *"Güncelleme gerekli"* ekranında kalır; sunucuya ulaşılamazsa, cevap tanınmazsa ya da build okunamazsa **engellemez**. Varsayılan `0` = kimse engellenmez | 🔴 **Sonradan eklenemeyen tek özellik:** kapı yalnız onu taşıyan sürümde çalışır; v1 kapısız yayınlansaydı v1 kurulu telefonlara bir güvenlik/KVKK düzeltmesi için **hiçbir zaman** "güncelle" denemezdi. ⚠️ Uç `[Authorize]` alırsa istemci 401'i "erişilemedi" sayar → kapı **hata vermeden, sessizce hiç çalışmaz**. ⚠️ Fail-closed yazılsaydı sunucunun tek bir kesintisi şehrin tamamını uygulamanın dışında bırakırdı ve çevrimdışı mod (madde 62) ölürdü. ⚠️ Kapı **rota değil sarmalayıcıdır** (`MaterialApp.builder`): derin bağlantı/bildirimle atlanamaz |
| 89 | **Jeton yenileme oturumu YALNIZ kesin retle düşürür** (Y11, istemci): 401/403 ve isteği reddeden diğer 4xx → oturum temizlenir; **408/429/5xx ve bağlantı sorunu → jetonlar kalır** | 🔴 Yorum *"yalnız sunucu reddettiyse temizle"* diyordu, kod **bağlantı sorunu dışındaki her hatayı** ret sayıyordu → dağıtım anındaki bir 502 ya da hız sınırının 429'u erişim jetonu dolmuş her kullanıcıyı **sessizce çıkarıyordu** (*"abim sorun yaşıyor"* sınıfı). Testler 401'i ve çevrimdışını kapsıyor, 429/5xx'i **kapsamıyordu**. Kilit iki yönlü: geçici hata oturumu korur **ve** 403 hâlâ temizler (yoksa *"hiç çıkış yapma"* da yeşil kalırdı) |
| 90 | **Yayın app bundle'ı (`bundleRelease`) `--dart-define=FLAVOR=prod` olmadan DERLENMEZ** (Y2) ve bu kapı imza kapısından **önce** değerlendirilir | 🔴 `Env` FLAVOR'ı varsayılan `dev` okur → flavorsuz bir AAB `10.0.2.2:5005`'e bağlanır: uygulama açılır, her ekran "bağlantı yok" der, **hiçbir şey durdurmaz** (imza kapısının kapattığı sınıfın aynısı). ⚠️ Flutter değerleri Gradle'a **base64** kodlu geçirir — ham dizgide `FLAVOR=prod` aramak **hiçbir zaman** eşleşmez ve kapı prod dahil her AAB'yi durdururdu. ⚠️ APK serbest (yerelde release denemesi meşru; APK mağazaya yüklenemez). 1 Ara'da gerçek derlemeyle iki yönü ölçüldü |
| 91 | **Arka plan işlerini YALNIZ API süreci koşturur** (Play Gün 3): `AddInfrastructure(cfg, runsBackgroundJobs)` — API `true`, panel `false`. Panel işleri yalnız **kuyruğa atar** (`IBackgroundJobClient`) ve depoyu açılışta `HangfireClientInitializer` ile başlatır. Parametre **yapılandırma değil koddur**: panelde bir ortam değişkeniyle geri açılamaz | 🔴 Öncesinde iki süreç de Hangfire sunucusu kuruyordu ve her iş **rastgele** birinde koşuyordu. Panel konteynerine `Email__*` geçmediği için orada `Email:Provider=Dev` idi → `SecurityAlertJob` panelde koştuğunda uyarıyı loga yazıp kaydı `AlertedAt` ile işaretliyordu: **şüpheli giriş uyarısı kalıcı olarak kayboluyordu**. Kök neden **sahiplik**: `ProductionReadinessGuard` yalnız API'de koşuyor, yani işleri koşturan iki süreçten birini yayın kapısı hiç denetlemiyordu. ⚠️ İkinci yüz (canlıda bulundu): sunucuyu kaldırmak depoyu başlatanı da kaldırdı ve panelin `/health/ready`'si **kalıcı 503** oldu — sağlık denetimi **statik** `JobStorage.Current`'ı okuyor. Testler yeşil kaldı çünkü aynı test sürecindeki API fabrikası o statiği zaten kurmuştu | `Integration/Architecture/BackgroundJobOwnershipTests.cs` (**iki yönlü** — panelde sunucu yok *ve* API'de var; `HangfireClientInitializer` varlık kilidi) + 3 Ara'daki canlı yığın ölçümü (`hangfire.server`'da **tek** satır = API) |
| 92 | **Üretim yığınının şablonu ile compose'u HER DEĞİŞKENDE ANLAŞIR** (iki yönlü) ve yığının dört kararı metinde kilitli: güvenilen vekil ağı = yığının **sabit** alt ağı (Y4) · e-posta ayarları **tek çapadan** (`x-email`) api **ve** panele (Y14) · FCM yalnız api'ye, anahtar **dizin** olarak salt-okunur (Y3) · panel/API/Seq yalnız `127.0.0.1`'e, dışarıya yalnız Caddy (TLS) | Dört bulgunun dördü de **sessiz** sınıftan: yığın açılır, uçlar 200 döner — yalnız herkes **tek IP** görünür (auth hız sınırı bütün kullanıcıların **toplamına** uygulanır; canlıda ölçüldü: eski şablonla her istek vekilin `172.30.0.6`'sı) · SMTP ayarları konteynere **hiç ulaşmaz** · push **hiç gitmez**. ⚠️ FCM anahtarı **dosya** olarak bağlansaydı, dosya yokken Docker onu sessizce **dizin** olarak yaratırdı | `Unit/Deploy/ProductionStackTests.cs` (kaynak taraması — compose bir metin sözleşmesidir) · 🧪 bozma turu **8/8 kırmızı** |
| 93 | **Prod'da vatandaş girişinin TEK yolu Google'dır ve telefon yolu İKİ katmanda kapalıdır** (Y19, istemci): `phoneLoginEnabledProvider` (`Env.phoneLoginEnabled` — prod varsayılanı **kapalı**) bağlantıyı çizmez **ve** router `/giris/telefon` + `/giris/kod`'u `/giris`'e çevirir. Kullanıcının hesap seçiciden **vazgeçmesi hata DEĞİLDİR** (istek yok, mesaj yok) ve kayıt gövdesi **yalnız bir** jeton taşır (`socialToken` ya da `tempToken`, diğerinin anahtarı **hiç yazılmaz**). Prod app bundle'ı `GOOGLE_SERVER_CLIENT_ID` (boş değil) olmadan **derlenmez** | Bağlantıyı gizlemek yetmezdi: bir derin bağlantı ya da eski bir yığın kapalı ekranı açardı ve sunucu `PHONE_LOGIN_DISABLED` derdi — kullanıcı açısından "uygulama bozuk". Client id'siz bir AAB'de giriş butonu *"henüz etkin değil"* der → **mağazadan inen uygulamada kimse hesap açamaz** ve bunu ilk görecek kişi bir kullanıcıdır. ⚠️ `""` değeri de "yok" sayılır (bozma turu: `startsWith` tek başına geçiyordu) | `mobile/test/features/auth/social_sign_in_test.dart` (**iki yönlü** bayrak · vazgeçme · tek jeton) + `mobile/test/release/release_config_test.dart` + `mobile/test/golden/` (`google_sign_in_button_*`) + 3 Ara'daki **üç yönlü** gerçek derleme ölçümü (yok · boş · var) |
| 94 | **Bir yedek, ancak GERİ YÜKLENEBİLDİĞİ ölçüldükten sonra yedektir** (Play Gün 4 — `deploy/backup/`): `backup.sh` her `pg_dump`'ı alır almaz `restore.sh verify` ile karalama bir veritabanına **gerçekten** geri yükler (migration geçmişi + `users` + `user_consents` okunur); yarım dosya **hiçbir zaman** yedek adı taşımaz (`.partial` → doğrulanınca `mv`); rotasyon eskiyi **yalnız** yeni doğrulandıktan sonra siler; başarısızlık `last-failure` yazar ve konteyner **unhealthy** olur. Elle geri yükleme **aynı betikten** geçer (her gece sınanan yol, felaket günü koşulacak yolun kendisidir); canlıyı değiştiren kip onay ister, açık bağlantı varken **reddeder**, eski veritabanını **silmez** (yeniden adlandırır). Yedekleyicinin imajı `postgres` servisininkiyle **aynı** | 🔴 Yığının tek geri alınamaz varlığı. 🐛 **Yazım sırasında yakalandı:** koşu ilk taslakta `if run_once` ile çağrılıyordu — bash, `if` bağlamındaki fonksiyonda `set -e`'yi **devre dışı bırakır** → görsel dizini yokken `tar` düştü, betik devam etti, boş bir arşivi **yedek adıyla** bıraktı, `last-success` yazıp **0** ile çıktı. Ölçümle kanıtlandı (bozuk sürüm `backup_exit=0`), koşu artık ayrı bir süreçte. ⚠️ pg_dump sunucudan eski ana sürümse yedek almayı **reddeder** — imajlar ayrışırsa ilk gece yedek düşer. ⚠️ `backups/` `.dockerignore`'da değilse sonraki her `build` bütün vatandaş verisini bir imaj katmanına gömer | `Integration/Deploy/BackupScriptTests.cs` (**davranış — gerçek `postgres:15`'te betiğin kendisi**: iyi koşu · ilk adım sağlamken ikinci adımın düşmesi · şema kimliği · rotasyon sırası · onay/açık bağlantı/eskiyi saklama) + `Unit/Deploy/ProductionStackTests.cs` (aynı imaj · salt-okunur `uploads` · sağlık · `backups/` imaja ve depoya girmez) + 3 Ara canlı tatbikat (boş Postgres'e geri yükleme → API onun üstünde → **61 tablonun tamamı** satır satır aynı, karşı yönü de ölçüldü) · 🧪 bozma **5/5** |
| 95 | **Soft-delete süzgeçli bir asıla ZORUNLU gezinen her ilişkinin YAZILI bir kararı vardır** (12.24b): ya *"asılla birlikte gizlenir"* ya da *"kanıt/istatistik — okunabilir kalmalı, gezinti `IgnoreQueryFilters()` yazar"*. Kapsam **EF modelinden** türer (19 ilişki). Rıza defteri silinmiş hesabın satırını **gösterir** ("Silinmiş hesap", `UserDeleted`) | 🔴 12.24b: `UserConsent → User` iç birleşimi hesabını silen vatandaşın **KVKK rıza kanıtını** defterden siliyordu ve ekran *"Henüz hiç rıza kaydı yok"* diyordu — madde 74 *"rıza KALIR"* diyor, test **saklanmayı** ölçüyordu, **okunabilmeyi** değil. Görünümdeki "(silinmiş hesap)" dalı bu yüzden **erişilemez koddu**. 🔬 **EF'in uyarısı EKSİK SAYIYOR:** bağımlı başına yalnız **ilk** gezintiyi raporlar → 15 uyarı, 19 ilişki; dört ilişki (`AnnouncementView/CampaignCodeView/TaxiCall → User`, `CampaignImage → File`) **hiç uyarılmıyordu**. Kapsam uyarı metninden alınsaydı tasnif de dar kalırdı. Ölçüm: 19'un yalnız üçünde bugün gerçek gezinti var (`UserConsent` hata · `AdFavorite` ve `Notification` istenen eleme) | `Integration/Legal/LegalConsentTests.cs` (`DeletingTheAccount_KeepsTheConsentReadableInTheLedger` — **iki yönlü**: silmeden önce "silinmiş" değil) + `Unit/Infrastructure/QueryFilterRelationshipTests.cs` (**modelden türer, iki yönlü**: tasnifsiz yeni ilişki kırmızı · modelde olmayan tasnif satırı kırmızı · türetmenin kendisi 19/15 ile sınanır) · 🧪 bozma **4/4** — eski test iki bozmada da **yeşil kaldı** (denetimin ölçtüğü boşluk) |
| 96 | **Mağazaların istediği iki herkese açık sayfa API'dedir, panelde DEĞİL** (Y8): `/gizlilik` (yayındaki gizlilik politikası + KVKK aydınlatma metni — tek kaynak 12.16'nın sürümü; yayın yoksa **dürüst 404**, taslak sızmaz) ve `/hesap-silme` (uygulama içi yol + uygulamasız talep adresi `PublicPages:SupportEmail` — Production'da **boş olamaz**, guard'ın 11. engelleyicisi). Sayfalarda **hiçbir betik çalışamaz** (CSP `default-src 'none'`, `script-src` yok). Gizlilik adresi dört dosyada **aynı** gerçektir: mobilin gömülü `privacyPolicyUrl`'i ↔ şablonun `SITE_DOMAIN`'i ↔ Caddy'nin kök alan adında açtığı **yalnız iki yol** ↔ controller rotaları | 🔴 Hukuki metin gövdesi **yöneticinin HTML'idir ve sunucuda temizlenmez** (mobil betik çalıştırmayan `flutter_html` ile çizer); aynı HTML bir tarayıcıda API origin'inden servis edilseydi depolanmış XSS yüzeyi açılırdı. 🔴 Adres mobilde **derlemeye gömülü**: kayarsa mağazadaki sürümün gizlilik bağlantısı 404'e düşer ve o sürümde geri alınamaz. Panelde anonim sayfa açmak 12.20a'nın kapattığı yüzeyi yeniden açardı | `Integration/Legal/PublicPagesTests.cs` (anonim · taslak 404 · yayındaki metin · CSP) + `Unit/Deploy/ProductionStackTests.cs` (`PublicPageAddresses_AgreeAcrossMobile_Template_Proxy_AndApi`) + `Unit/Api/ProductionReadinessGuardTests.cs` · Caddyfile gerçek Caddy ile doğrulandı · 🧪 bozma **3/3** |
| 97 | **Vefat · etkinlik · kampanya YAYINA ÇIKTIĞINDA bildirim gider — kendi tercih ekseninde ve kayıt başına BİR KEZ** (3 Ara 2026). Tetikleyici "onay butonu" değil **yayına çıkış**: hem `Approve*Command` hem panelden doğrudan yayınlı oluşturma (`AutoApprove`) → tek sahip `PublicationNotifier`. Eksenler `PushPreferenceTopics`'te (`Deaths` · `Events` · `Campaigns`). Görünmeyen içerik bildirilmez: dünden eski cenaze · geçmiş etkinlik · başlamamış/bitmiş kampanya. ➕ **4 Ara 2026: ileri tarihli kampanya BAŞLADIĞINDA da gider** — `NotifyStartedCampaignsJob` (yalnız API, 5 dk) aynı tek sahibin `NotifyStartedCampaignsAsync`'ini çağırır: onaylı + başlangıcı son **24 saat** içinde + hâlâ geçerli + henüz duyurulmamış; **sessiz saatlerde (TR 21–09) bekler** (panelin tarih alanı başlangıcı UTC gece yarısına = TR **03:00**'e yazıyor — ölçüldü). Pencere sessiz saatlerin en uzun kesintisinden (12 sa) uzun olmak zorunda; aday sorgusu "zaten duyuruldu"yu **sorguda** eler (yoksa 50'lik parti duyurulmuşlarla dolup yenisini aç bırakırdı). ⚠️ API `InvariantGlobalization` ile koşar: bildirim metni kültür verisine **dayanmaz** (`DayMonth` · `Number`; `CultureIndependenceTests`). "Bir kez" veritabanında: `ix_push_campaigns_publication_source_id_unique` (filtresi `PushCampaignSources.Publication` ile aynı) | 🔴 Vefatın bugünkü TEK yolu doğrudan yayınlı oluşturma (KARAR 2) — tetikleyici yalnız onaya bağlansaydı vefat bildirimi **hiç** gitmezdi. 🔴 Yeniden onay / iki yöneticinin yarışı şehre **ikinci push** atardı; kod ön-denetimi yarışı yakalayamaz. 🔴 Eczane ve İlan anahtarlarının arkasında gönderim **yok** (ürün kararı) → mobil onları **çizmez**; yeni bir anahtar eklenirse sunucu karşılığı da yazılmalı | `Integration/Panel/PublicationNotificationTests.cs` (16 test: eksen · doğrudan yayın · bir kez · geçmiş/başlamamış · indeks iki yönlü · filtre ↔ kod kümesi · **başlarken**: iki yönlü · bir kez · gece→sabah · pencere · bekleyen/bitmiş · aç kalma) + `Unit/Application/Notifications/CampaignStartPolicyTests.cs` (sessiz saat iki yönlü · pencere > sessiz kesinti) + `ApiBackgroundJobOwnershipTests.Api_SchedulesTheStartedCampaignJob` + `mobile/test/features/profile/current_user_model_test.dart` (ekrandaki anahtar listesi) · 🧪 bozma **4/4** (+ ön-denetim kaldırılınca yeşil kalması ölçüldü: o durumda kuralı indeks tutuyor) · başlarken **8/8** (biri aç kalma testi eklendikten sonra) |
| 98 | **E-posta + kod ile giriş, Google ile AYNI tek yoldan oturuma/kayda gider** (3 Ara 2026): `POST /v1/auth/email/request` → `…/verify`; kod doğrulanınca kimlik `user_identities`'e `provider="email"`, `provider_user_id` = **biçimlenmiş adres** (`EmailAddresses.Normalize`: kırp + küçük harf, takma ad birleştirme YOK) olarak girer ve oturum/kayıt kararını `IdentitySignIn` verir (yasak · pasif · silinmiş denetimleri **paylaşılır**). Yanıt `auth/social` ile birebir (`socialToken` → `register`). Kod çekirdeği telefonla **ortak** (`RedisOneTimeCodeStore`, önek `email_otp`). Bayrak `Auth:Email:Enabled` (varsayılan **kapalı**, kapalıyken **fail-closed**); Production'da açıkken `Email:Provider=Dev` ya da `Otp:DevMode=true` → **açılış durur** | 🔴 Biçimlendirme iki yerde farklı olsaydı "Ali@" ile istenen kod "ali@" ile doğrulanamaz, daha kötüsü aynı kişinin **iki hesabı** açılırdı. 🔴 Oturum yolu kopyalansaydı yasaklanan kişi diğer kapıdan girerdi. 🔴 `Email:Provider=Dev` ile açılan üretim: uç 200 döner, kod **hiç gitmez**, kimse giremez — hata yok, log yok. 🔴 E-posta eşleşmesiyle Google hesabına **otomatik bağlama YOK** (12.7) | `Integration/Auth/EmailLoginTests.cs` (yeni/kayıtlı · harf farkı tek hesap · yanlış kod · başka adresin kodu · yasaklı · bayrak kapalı) + `Unit/Application/Auth/EmailAddressesTests.cs` + `Unit/Api/ProductionReadinessGuardTests.cs` (iki yönlü) + `mobile/test/features/auth/email_login_test.dart` · 🧪 bozma **3/3** (mobil) |
| 99 | **Misafir gezinme YOK** (KARAR 3, 3 Ara 2026) — oturumsuz kullanıcı **yalnız** giriş akışını (`/giris` · bayrak açıksa `/giris/telefon`·`/giris/kod`·`/giris/eposta`) ve **hukuki metinleri** (`AppRoutes.isLegalReading`) görür; router bir **izin listesi** tutar, geri kalan her adres → `/giris`. Giriş ekranı Y9 ibaresini ve "Yasal metinler" bağlantısını taşır (oturum açmamış birinin gördüğü tek ekran) | 🔴 Misafir hiçbir zaman push alamıyordu (alıcılar `users`'tan, FCM jetonu girişten sonra) → **kesinti bildirimi şehrin bir kısmına sessizce hiç gitmezdi**. 🔴 Liste bir yasak listesi olsaydı yarın eklenen ekran **açık** doğardı. 🔴 Hukuki metinler kapanırsa kayıttaki "oku" bağlantısı kullanıcıyı geri fırlatır (12.17) ve Play gizlilik bağlantısı oturumsuz açılamaz. ⚠️ Backend'in public uçları **anonim kaldı** (karar mobilde; sunucu tarafında kontrat değişmedi) | `mobile/test/features/auth/login_flow_widget_test.dart` (10 adres → Giriş **ve** `/yasal` açık) + `mobile/test/features/settings/settings_screen_widget_test.dart` (Y9 ibaresi + yasal bağlantı oturumsuz) · 🧪 bozma **2/2** |
| 100 | **Bildirim izni yalnız açıklamalı bir ekranda istenir; jeton yalnız oturum varken gönderilir** (3 Ara 2026, 4. oturum). Giriş sonrası kayıt (`registerAfterLogin` → `deviceFcmTokenProvider`) izni **istemez, yalnız bakar**; izin isteğinin tek yolu `PushCoordinator.enableNotifications` (tanıtımın 2. sayfası · girişten sonra **bir kez** çıkan açıklama sayfası `NotificationSoftAskGate` · Bildirimler şeridi) ve izin verilince oturum varsa jeton **hemen** gönderilir. `FcmTokenService.registerToken` oturum yoksa istek atmaz. Tanıtım (`/tanitim`) oturumsuz + görülmemiş kullanıcının ilk ekranıdır; "görüldü"/"soruldu" işaretleri (`onboarding.seen` · `notifications.softAskShown`) **önce bellek içinde** tutulur | 🔴 Bağlamsız izin isteği Android 13+'ta iki retten sonra **bir daha sorulamaz** → kesinti bildirimi o kullanıcıya bir daha hiç gelmez, hiçbir log söylemez. 🐛 Şerit eskiden yalnız izin istiyordu → izni sonradan veren kullanıcının jetonu **hiç gitmiyordu** (izin "açık", bildirim yok). 🐛 Canlıda: izin verildiği an FCM ilk jetonu `onTokenRefresh` ile yayıyor → oturumsuz **401**. 🔴 İşaretler diskten türetilseydi bozuk depoda "Atla" bir **döngüye** dönerdi (§7 madde 85). ⚠️ Tanıtımın bildirim sayfası izin durumunu **kendisi de** sorar: koordinatör durumu açılıştan sonra eşzamansız okuyor, önce çizilirse sayfa sessizce atlanırdı | `mobile/test/features/notifications/push_controller_test.dart` · `mobile/test/features/notifications/notification_soft_ask_test.dart` · `mobile/test/features/onboarding/onboarding_test.dart` (**iki yönlü**: ilk açılışta tanıtım VAR · görüldükten sonra YOK; yarışın iki yönü) · golden `onboarding_pages` · 🧪 bozma **12/12** (ikisi eksik test eklendikten sonra) |
| 101 | **Push kuyruğunda elektrik kesintisi sıranın önüne geçer, koşu kuyruğu parti parti boşaltır ve pano kuyruğun derinliğini söyler** (4 Ara 2026, 12.24c). Sıra, tavan ve tahminin tek sahibi `PushQueuePolicy` (Application — iş ve pano **aynı** değeri okur): öncelik kampanyanın **kaynağından** türer (`UrgentSources` = yalnız `power_outage`), ayrı bir kolonda **tutulmaz**; `SendPushNotificationsJob` her partiyi **yeniden sorgular** (20.000'lik duyurunun ortasında yazılan kesinti bir sonraki partide gider), her partiyi **ayrı** kaydeder, en az **bir** parti gönderir ve `MaxBatchesPerRun` (40) ya da `RunTimeBudget` (45 sn) dolunca durur. Pano (`PushCampaignsAdmin/Index`) jetonlu bekleyeni · acil olanı · en eski satırın yaşını · tahmini boşalmayı ve **"kuyruk ilerlemiyor"** uyarısını gösterir | 🔴 12.24c öncesi koşu başına **tek** 500'lük parti + **global FIFO** → 20.000 alıcılı rutin duyurudan sonra yazılan kesinti bildirimi **40 dk** bekliyordu ve pano yalnız "Kuyrukta" diyordu. Öncelik bir kolonda tutulsaydı yazan unutur, kesinti **sessizce** yine arkaya düşerdi. Pano jetonsuz satırı da saysaydı kuyruk **hiç boşalmıyor** görünürdü; tahmin tek başına "~1 dk" deyip dururdu — duruşu söyleyen ölçülmüş **yaş**tır. ⚠️ Tahmin tavana göre, yani **en iyi durum**: canlıda gerçek FCM'le parti ~1,3 sn ölçüldü → 45 sn bütçede dakikada ~17.000 | `Unit/Application/Notifications/PushQueuePolicyTests.cs` (saf; tavanın iki yönü · duruşun iki yönü) · `Integration/Notifications/PushNotificationsJobTests.cs` (öncelik · döngü · tavan · sıfır bütçe) · `Integration/Panel/PanelPushQueueTests.cs` (jetonsuz sayılmaz · acil ayrı · duruş) · 🧪 bozma **11/11** |

🐛 **Madde 72'nin ikinci ayağı bir GERÇEK HATADAN doğdu (12.16 bozma turu).** "Eskiyi
yürürlükten kaldır + yeniyi yayınla" ilk yazımda **tek `SaveChanges`'teydi** ve testler üst
üste **üç kez yeşil** koştu. Ölçüldüğünde gerçek çıktı: aynı senaryonun **8 koşusundan 5'i**
`23505` ile düşüyordu (`ix_legal_document_versions_one_live_per_document`). Sebep — kısmi
unique indeks Postgres'te **deyim başına** denetlenir ve **ertelenemez** (`DEFERRABLE` yalnız
*kısıtlarda* var; kısmi unique indeks kısıt olamaz), EF ise aynı tablonun UPDATE'lerini
**birincil anahtar sırasına** göre gönderir ve anahtarlar `gen_random_uuid()` olduğu için sıra
**rastgeledir**. Çözüm ikiye bölmek **ama tek işlemde** tutmak oldu
(`IUnitOfWork.ExecuteInTransactionAsync` — 12.16'da eklendi; ⚠️ `BeginTransactionAsync`
**hiç kullanılmamıştı ve kullanıldığı an patlıyordu**: `EnableRetryOnFailure` elle açılan
işlemleri reddediyor). 🔑 **Ders: rastgeleliğe bağlı bir hata, tek koşuluk bir testle
kilitlenemez** — `LegalPublishTests` geçişi **10 kez** tekrarlıyor.


### Kod dışı görünmez sözleşmeler (testle kilitlenemeyenler)

- 📌 **Yapılandırma bayrağıyla kapatılmış kod yolu = hiç test edilmemiş kod yolu.**
  `FcmPushService` 10.11'de yazıldı, `Fcm:Provider="None"` olduğu için **hiç çalışmadı**;
  gerçek anahtar bağlanır bağlanmaz ilk çalıştırmada patladı (FirebaseAdmin .NET'te
  `GetInstance` null döner, Java'daki gibi fırlatmaz). **Bayrakla kapalı her yola en az bir
  birim testi yaz.**
- 📌 **`go_router` iç içe rotada ÜST ekranı da kurar.** Bir detay/form rotasını başka bir
  ekranın alt rotası yaparsan üstteki ekran arka planda kurulur, istek atar, diyalog açar.
  Form ve detay rotaları **kardeş** olmalı (ulaşım modülünde detay rotası hiç yok — id ucu
  olmadığı için).
- 📌 **`context.push` ile açılan ekran router redirect'inin ÜSTÜNDE kalır.** Durum
  değiştikten sonra ekranı `addPostFrameCallback` içinde `pop()`/`go()` ile kapat.
- 🐛 **KABUK (sekme) ROTASI, kabuk en üstte değilken `push` EDİLMEZ — `go` edilir.**
  Tek sahibi `lib/core/router/app_nav.dart` (`AppNav.push` / `AppNav.of`).
  **12.2'den devralınan ve iki oturum boyunca açık kalan çökmenin kanıtlanmış kök nedeni
  budur** (12.3'te bulundu, `test/core/navigation/shell_page_key_test.dart` ile kilitlendi):
  `go_router` imperative sayfalara **rastgele**, `StatefulShellRoute` sayfalarına ise
  **`route.hashCode`** anahtarı verir. Kabuk anahtarı deterministik olduğu için, araya kabuk
  dışı bir sayfa girmişken bir kabuk rotası `push` edilirse
  `RouteMatchList._createNewMatchUntilIncompatible` birleştirme yapamaz ve listeye **aynı
  anahtarla ikinci bir `ShellRouteMatch`** ekler → `Navigator._debugCheckDuplicatedPageKeys`.
  ⚠️ Karar elde tutulan bir rota listesinden değil **router'ın kendisinden** okunur; elle
  liste tutulsaydı yeni bir sekme eklendiğinde çürür ve çökme sessizce geri gelirdi
  (`module_grid`'in `AppRoutes.tabs` kontrolü doğru sezgiye sahipti ama yalnız sekme
  **köklerini** tanıyordu — `/ilanlar/:id` gibi **alt** rotalar, yani push bildiriminin
  deep-link hedefleri, kapsam dışındaydı).
- 📌 **Riverpod 3 hatalı provider'ları sınırsız yeniden dener** → her uç provider'ına
  `retry: apiRetry`.
- 📌 **Mobil tarihte sabit UTC+3** (`timezone` paketi yok). Türkiye 2016'dan beri kalıcı
  +03; yaz saati gelirse `AppDate`'teki tek sabit güncellenir.

---

## 8. Test haritası

### Ne nerede test edilir

| Katman | Nerede | Ne test edilir |
|---|---|---|
| Saf iş kuralı (C#) | `KadirliApp.Tests/Unit/Application/` | Kuralın kendisi; container yok, milisaniyeler |
| Altyapı (C#) | `KadirliApp.Tests/Unit/Infrastructure/` | FCM kurulumu, Hangfire dashboard yetkisi |
| Uç davranışı (C#) | `KadirliApp.Tests/Integration/<Konu>/` | Gerçek HTTP + gerçek Postgres/Redis (Testcontainers) |
| Görünmez sözleşmeler | `Integration/Contracts/InvisibleContractsTests.cs` | §7 tablosunun her satırı |
| Yetki (yapısal) | `Integration/Security/EndpointAuthorizationSweepTests.cs` | `EndpointDataSource`'tan **tüm** uçlar — yeni uç kendiliğinden kapsanır |
| Görünürlük | `Integration/Security/ModuleVisibilitySweepTests.cs` | Liste seviyesinde "gizli kayıt sızmıyor" |
| Doküman tutarlılığı | `Integration/Architecture/ArchitectureDocTests.cs` | **Bu dosya** ↔ gerçek klasörler/modüller |
| **Panel dış bağımlılığı (yapısal)** | `Integration/Architecture/PanelExternalOriginTests.cs` | §7 madde **51**'in *kaynak* ayağı, container gerektirmez: `Views/**` taranır → **alt kaynak** yükleyen hiçbir öznitelikte mutlak/protokol-göreli URL yok, satır içi `on*=` işleyicisi yok, her satır içi `<script>` **nonce** taşıyor, `~/…` başvurularının hepsi diskte var, türetilmiş varlıklar (`PanelAssetGuard.RequiredAssets`'ten **türetilerek**) depoda ve boş değil. 🔴 **12.20b'den beri TERS YÖNÜ de var** (`EveryLocalAssetOnDisk_IsReferencedBySomething`): `wwwroot/lib` altındaki her **dizin** ve `wwwroot/{css,js}` altındaki her **dosya** en az bir yerden başvuru almak zorunda — kapsam **dizinden türer**, elle liste yok. ⚠️ Rozet sınıfı denetimi de **elle liste değil**: yalnız C#'ta geçen sınıflar hesaplanıp CSS'te aranır (`content`ten `**/*.cs` düşerse kırmızı) |
| **Panel CSP (canlı)** | `Integration/Panel/PanelContentSecurityPolicyTests.cs` | §7 madde **51**'in *yanıt* ayağı: başlık **gerçekten gönderiliyor** mu, `script-src`'ta `'unsafe-inline'`/`'unsafe-eval'` **yok** mu, nonce **her istekte değişiyor** ve **sayfadakiyle aynı** mı, dış origin **yalnız `img-src`'ta (harita kareleri)** mı, giriş ekranı (`Layout = null`) da kapsanıyor mu, harita seçici taşıyan 5 form Leaflet'i **yerelden** mi yüklüyor. 🔑 Kaynak taramasından **ayrı** olmak zorunda: politikayı üretip pipeline'a bağlamayı unutmak mümkün ve o durumda tarama yeşil kalır |
| **Panel varlık kapısı** | `Unit/Web/PanelAssetGuardTests.cs` | Saf, container'sız: Production'da türetilmiş varlık **eksikse** ve **boşsa** uygulama açılmıyor (0 baytlık bir `panel.css` yalnız varlığa bakan bir kapıyı geçerdi), hata mesajı **neyin kırıldığını** söylüyor, Development/Staging **engellenmiyor** |
| **Moderasyonun tek sahibi (yapısal)** | `Integration/Architecture/ModerationSingleOwnerTests.cs` | §7 madde **52**'nin *kaynak* ayağı, container gerektirmez: moderasyonlu Düzenle görünümlerinde `asp-for="Status"` **yok** ve salt-okunur blok **var**, hiçbir `Update*` komutu `.Status =` yazmıyor, durum alanı taşıyan her modül guard'ı çağırıyor, `Approve`/`Reject`/`Archive` komutları geçiş sınıfına **delege ediyor**. ⚠️ Moderasyonlu modül kümesi **türetilir** (`Approve*.cs` var mı), elle liste tutulmaz — beşinci modül kendiliğinden kapsanır |
| **Moderasyonun tek sahibi (davranış)** | `Integration/Panel/PanelModerationOwnershipTests.cs` | §7 madde **52**'nin *çalışma* ayağı, gerçek Postgres: Düzenle yolundan durum değiştirilemiyor mu, reddetme kaydı **ezmiyor** mu (madde 46), durum **aynı** ya da **hiç gönderilmediğinde** düzenleme geçiyor mu, #25'in taze penceresi ve bayat gerekçe temizliği **taşındıktan sonra da** çalışıyor mu, vefatın 12.10'da doğan Reddet/Arşivle komutları çalışıyor mu (`AutoArchiveAt`'e dokunulmadan). 🔑 Yapısal testten ayrı: kuralı doğru yazıp handler'a **bağlamayı unutmak** mümkün |
| **Moderasyon geçişleri (saf)** | `Unit/Application/Moderation/` | Container'sız: dört modülün `Approve`/`Reject`(/`Archive`/`Resubmit`) geçişleri, guard'ın boş değeri **kabul** edip farklı değeri **reddetmesi**, red mesajının yöneticiye **ne yapacağını** söylemesi |
| Checklist tutarlılığı | `Integration/Architecture/CodeReviewChecklistDocTests.cs` | `CODE_REVIEW_CHECKLIST.md`'nin **atıfları** ↔ gerçek test sınıfları/yardımcılar (maddelerin *doğruluğu* değil, işaret ettikleri yerlerin *varlığı*) |
| **Şema göçü kilidi** | `Integration/Panel/SchemaMigrationLockTests.cs` | §7 madde **82**, gerçek Postgres: iki eşzamanlı açılış **kesişmiyor** mu, kilit **bırakılıyor** mu (ikinci açılış beklemiyor), **düşen** bir göç de kilidi bırakıyor mu |
| **SMS sağlayıcı uyuşması** | `Unit/Infrastructure/SmsProviderAgreementTests.cs` | 🔴 12.21b: *readiness kapısının ÖNERDİĞİ değerin DI tarafından gerçekten kabul edildiği.* Ölçülmüş bir kilitlenmeden doğdu — kapı `Dev`'i reddediyor, DI `Dev` dışını tanımıyordu, yani API Production'da **hiçbir değerle açılamıyordu**; iki hata mesajı birbirinden habersizdi. İddia **iki yönlü**: üretime uygun sağlayıcı yokken kapı bunu **söylemek**, varken **adıyla saymak** zorunda |
| **Panel kapısı (fail-closed)** | `Integration/Panel/PanelAuthenticationTests.cs` | §7 madde **81**: `FallbackPolicy` **çalışan uygulamanın servislerinden** okunarak var mı ve gerçekten `RequireAuthenticatedUser` mı, `[AllowAnonymous]` taşıyan aksiyonlar **gerekçeli muafiyet listesinde** mi (muafiyet **aksiyon** granülaritesinde), iskele sayfaları **super_admin'e bile 404** mı ve oturumsuza **200 değil** mi, hata sayfası + `/health/live` oturumsuz **açık** kalmış mı |
| **Panel (Razor/MVC)** | `Integration/Panel/` | Gerçek panel + Postgres + Redis: oturum/yetki, her sayfanın render'ı, form yazımı + audit izi, moderatör izin matrisi |
| **Panel görsel dili** | `Integration/Panel/PanelDisplayTests.cs` | Kodun ürettiği **her** durum/rolün Türkçe karşılığı var mı, para `¤` basıyor mu, izin matrisi ↔ menü ayrışması (container gerektirmez) |
| **Panel kullanılabilirliği** | `Integration/Panel/PanelUsabilityTests.cs` | Dar ekranda menü açılıyor mu, listede ham İngilizce/`¤` sızıyor mu, 404 gövdeli mi, onay kuyruğu bağlantısı çalışıyor mu |
| **Panel ↔ vatandaş paritesi** | `Integration/Panel/PanelBusinessRuleTests.cs` | §7 madde **23–26**: sayaçlar public görünürlük tanımıyla aynı mı, onay ilanı gerçekten görünür kılıyor mu, ölü bildirim (iki katman + `unreadCount` tutarlılığı) |
| **Ulaşım paneli** | `Integration/Panel/PanelTransportTests.cs` | Şehirlerarası hat + kalkış saati + durak yazımı; iddia "kayıt oluştu" değil **"mobilin gördüğü sorguya düştü"** |
| **Denetim izi** | `Integration/Panel/PanelAuditLogTests.cs` | Gerçek bir silmenin ize düşmesi; eylem sözlüğü **kaynak taranarak** kilitli (`AuditAction => "…"`), menü satırı matris dışında mı |
| **Çöp kutusu** | `Integration/Panel/PanelTrashTests.cs` | §7 madde **28**: geri getirme `status`'e dokunmuyor, `IgnoreQueryFilters` unutulmamış, ikinci geri getirme iz bırakmıyor |
| **Kesinti süzgeci** | `Integration/Panel/PanelPowerOutageFilterTests.cs` | §7 madde **27**: süren/planlı/bitti sınır anları mobil tanımıyla birebir; tarih aralığı **kesişim** üzerinden |
| **Hata günlüğü** | `Integration/Panel/PanelErrorLogTests.cs` | §7 madde **31–33**: tekilleştirme gerçekten tek satır üretiyor mu, çözülmüş hata tekrar edince kendiliğinden açılıyor mu, istemciden gelen metin panelde **kaçırılıyor** mu (depolanmış XSS), ekran matris dışında mı |
| **Hata parmak izi / maskeleme** | `Unit/Application/Observability/` | Saf mantık: GUID/sayı/tarih normalize ediliyor mu (yoksa tekilleştirme hiç çalışmaz), yığın satır numarası atılıyor mu, hassas sorgu parametreleri maskeleniyor mu |
| **Giriş denemeleri** | `Integration/Panel/PanelLoginAttemptTests.cs` | §7 madde **34**: kimlik maskeli mi, ham kullanıcı adı CSV'ye sızıyor mu; 5 hatalı giriş → **5 kayıt + kilit + şüpheli işareti** (madde 35'in uçtan uca kanıtı); `unknown_user` ile `bad_password` ayrılıyor mu; ekran matris dışında mı; geçersiz IP süzgeci **sessizce yok sayılmıyor** mu |
| **Şüphe kuralları / kimlik maskeleme** | `Unit/Application/Security/` | Saf mantık, container'sız: R1–R4'ün sınırları, kural **önceliği** (R2 > R1, R4 > R3), R1 eşiğinin `PanelLockoutPolicy` ile eşitliği, maskelemenin **determinizmi** ve "sıradan giriş asla şüpheli değildir" |
| **Bildirim gönderimleri** | `Integration/Panel/PanelPushCampaignTests.cs` | §7 madde **37–39**: hedeflemenin tek sahibi mi (önizleme ↔ gönderim aynı sayı), bildirim tercihi manuel gönderimde de uygulanıyor mu, sayaçlar artımlı mı ve ikinci koşuda **artmıyor** mu, kampanya gerçekten **tamamlanıyor** mu, iptal yalnız gönderilmemişe dokunuyor mu, ekran matris dışında mı, istemciden gelmeyen ama panelde basılan metin **kaçırılıyor** mu |
| **Kampanya durumu** | `Unit/Application/Notifications/PushCampaignStatusTests.cs` | Saf mantık, container'sız: durum önceliği (iptal > boş > tamamlandı > gönderiliyor > kuyrukta), bekleyen sayısının negatife düşmemesi |
| **Kesinti mahalle referansı** | `Integration/Panel/PanelPowerOutageNeighborhoodTests.cs` | §7 madde **40–42**: mahalle adı formdan değil **sözlükten** yazılıyor mu, kesinti bildirimi duyuru üretip **yalnız o mahalleye** yazıyor mu, güncelleme **ikinci bildirim üretmiyor** mu, silme duyuru+bildirimleri götürüyor mu, FK'sız kayıt bildirim gönderemiyor mu, önizleme ↔ gerçek alıcı sayısı **aynı** mı, geri doldurma idempotent ve var olan bağı **ezmiyor** mu, uç hâlâ **düz dizi** mi (#1) |
| **Etkinlik konumu (il/ilçe)** | `Integration/Panel/PanelEventDistrictTests.cs` | §7 madde **43–45**: `IsLocal` formdan değil **ilçeden** türetiliyor mu (güncellemede de), ilçesiz kayıt **reddediliyor** mu, `locationLabel` her kapsamda doğru mu, **liste ile detay aynı** konum alanlarını mı döndürüyor, kapsam süzgeçleri (`local`/`province`/`nearby`) doğru mu, **bilinmeyen kapsam listeyi boşaltmıyor** mu, panel/CSV aynı etiketi mi yazıyor, form ilçeleri `<optgroup>` ile mi grupluyor, **ev ilçesi yeniden adlandırılamıyor** mu |
| **Ulaşım alan modeli** | `Integration/Panel/PanelTransportFieldModelTests.cs` | §7 madde **46–48**: gün seçilmeden eklenen sefer **her gün** mü (göç eden satırların davranışı korunuyor mu), seçilen günler mobile **kod olarak** mı düşüyor, uç seferleri güne göre **elemiyor** mu, gün seçilmeyen düzenleme **reddedilip sebebini söylüyor** mu ve kaydı **ezmiyor** mu, sefer **satır kimliği korunarak** düzenlenebiliyor mu, araç tipi kanonik mi ve bilinmeyen süzgeç değeri **listeyi boşaltmıyor** mu, ham `bus`/`minibus` panelde görünüyor mu, pasif kalkış noktası **reddedilip** var olan kayıtta **seçili kalıyor** mu, **liste ile detay aynı alanları** mı döndürüyor, araç şeridi **mevcut süzgeci koruyor** mu |
| **Sefer günleri / araç tipi** | `Unit/Application/Transport/` | Saf mantık, container'sız: **Pazar=0 kayması** (`DayOfWeek.Sunday` biti Pazartesi'ye çakışmıyor mu), `0` maskesinin geçersizliği, gün kodlarının gidiş-dönüşü ve **kontrat sırası** (Pazartesi'den), bilinmeyen kod/bitin yok sayılması, "sıradaki sefer"in hafta sonunu **doğru sarması**; araç tipinde kayıt yolu (varsayılana düşer) ile süzgeç yolunun (**süzmez**) ayrı olması |
| **Konum etiketi / kapsam** | `Unit/Application/Events/` | Saf mantık, container'sız: etiket kuralının üç dalı ("Kadirli" · "Osmaniye / Merkez" · "Adana"), Türkçe `İ`'ye rağmen ev ilçesinin tanınması (madde 21), il+ilçe slug'ının çakışmaması (her ilin bir "Merkez"i var), kapsam değerlerinin gidiş-dönüşü ve **bilinmeyen değerin varsayılana düşmesi** |
| **Mahalle eşleştirme / bildirim metni** | `Unit/Application/PowerOutages/` | Saf mantık, container'sız: "X Mahallesi" → sözlükteki "X" (ek kırpma), Türkçe `İ` (madde 21), eşleşmenin **tam** olması (yanlış mahalleye bağlamak hiç bağlamamaktan kötü); duyuru gövdesinde saatin **TR yerel** yazılması ve gün aşan kesintide bitiş **tarihinin** de yazılması |
| **Haber alımı (davranış)** | `Integration/News/NewsSyncTests.cs` | §7 madde **54–57**, gerçek Postgres + **sahte kaynak** (`FakeNewsSource`): boş veritabanında ilk koşu **arşive** düşüyor mu, ikinci koşu **mükerrer üretmiyor** ve `Skipped` sayıyor mu, kaynakta değişen başlık geliyor mu, **elle yazılmış override senkrondan sonra yerinde mi**, mutabakat `gone`/`published` iki yönü de çalışıyor mu, kaynak **boş liste** döndürdüğünde iş **hiçbir şeyi işaretlemiyor** mu, gövde temizlenmiş kaydediliyor mu, aynı görsel **tek dosyaya** aynalanıp göreli URL dönüyor mu, görsel inmese de haber iniyor mu, sayfa hatası koşuyu düşürmeyip **imleci ilerletmiyor** mu, **kategori hatası da sayaca yazılıyor** mu, kolon tavanını aşan tek bir başlık **partiyi düşürmüyor** mu, derinlik büyütülünce arşiv **kaldığı yerden** devam ediyor mu. 🔑 Sahte kaynak bilinçli: gerçek siteye bağlansaydı **kaynağın kesintisinde bizim testlerimiz** kırmızıya dönerdi |
| **Haber uçları (kontrat)** | `Integration/News/NewsEndpointTests.cs` | Görünürlüğün üç koşulu (arşiv · `gone` · dışlanmış kategori), gizli kayda **404**, gövdenin **listede olmayıp detayda olması**, sayfalama şekli, kategori sayacının **bizdeki görünür sayı** olması, kategori süzgecinin sunucuda uygulanması |
| **Haber iki sahip (yapısal)** | `Integration/Architecture/NewsSourceOwnershipTests.cs` | §7 madde **55**: `Source*` ve `*Override` alanları `init` mi — ⚠️ **kaynak taraması değil YANSIMA** (`modreq(IsExternalInit)`), yani alan listesi **tipin kendisinden** türer ve yeni kolon kendiliğinden kapsanır. Ayrıca `Features/News/` altında **`Approve*.cs` olmaması** kilitli: o ad `ModerationSingleOwnerTests`'in türetmesini bozar ve bu modülde karşılığı olmayan beş moderasyon kuralını zorunlu kılar |
| **Haberler paneli** | `Integration/Panel/PanelNewsTests.cs` | §7 madde **58–60**, gerçek Postgres: moderatör listeyi görüyor ama **senkron ekranını görmüyor** mu, `Unarchive` **`approve`** iznine mi düşüyor (ve yalnız `update` yetkisi olan moderatör reddediliyor mu), Düzenle formunda görünürlük anahtarı **yok** mu, gerekçesiz kaldırma kaydı **ezmiyor** mu, override senkron sonrası **yerinde** ve "kaynağı güncellenmiş" sayacı 0→1 çıkıyor mu, "kaynağa dön" kaydı **deterministik** olarak kaynağa döndürüyor mu, dışlama **çoklu kategorili** haberi de düşürüyor ve önizleme **gerçek sayıyı** veriyor mu (iki yönde de), ikinci koşu **açılamıyor** mu ve servis bunu `Blocked` diye mi bildiriyor, arama sorgusu **`lower(...) LIKE`** üretip trigram indeksine ulaşabiliyor mu, CSV **BOM + `;`** ve **ekrandaki süzgeçle** mi iniyor, rozetlerde **ham İngilizce** var mı |
| **Gövde görselleri (12.14)** | `Unit/Application/News/NewsBodyImagesTests.cs` + `Integration/News/NewsSyncTests.cs` | §7 madde **63**: dış adresler bulunuyor ve **aynalanmışlar atlanıyor** mu, yeniden yazma **idempotent** mi, indirilemeyen görsel gövdede **kalıyor** mu, sağlama aynalamadan **etkilenmiyor** mu (ikinci koşu `Updated=0`), aynı görsel iki haberde **tek dosya** mı, bayrak kapalıyken gövdeye **hiç dokunulmuyor** mu; geri doldurma **idempotent**, **tur tavanlı** ve **sağlamaya dokunmuyor** mu (sonraki senkron göreli adresi geri ezmiyor mu). ⚠️ Temizleyicinin `srcset`'i attığı ayrıca kilitli: kalsaydı aynalanan görsel **hiç kullanılmazdı** |
| **Okuma boyutu (mobil)** | `mobile/test/features/news/news_text_scale_test.dart` | Tercihin **kalıcı** olması, tanınmayan değerin **varsayılana düşmesi**, sistem ölçeğiyle **çarpılması** ve 1.4 sistem + en büyük tercihte **tavanda kalması** (tavansız 1.82 olurdu) |
| **Haber saf kuralları** | `Unit/Application/News/` | Container'sız: **arama deseninin** joker kaçışı ve en az uzunluğu (`NewsSearchTests`), **durum türetmesinin** önceliği — `gone` > `archived` — ve override bayatlama kuralının iki yüzü (`NewsStatesTests`); `modified_after`'ın **yönü** (pencere daralırsa 3 saatlik haber sessizce atlanır), görsel zincirinin `large`/`medium_large`'a **bağlanmaması** ve tema boyutunun ilk sırada olmaması, sağlamanın kategori sırasından **etkilenmemesi**, okuma süresinin en az 1 dk olması, bayatlık eşiklerinin sıralı olması; varlığın geçişleri: `ApplySourceSnapshot` override'a **dokunmuyor**, `SetOverrides` kaynağa **dokunmuyor**, boş override = override yok, `MarkSourceGone` idempotent |
| **Sosyal giriş doğrulaması (saf)** | `Unit/Infrastructure/SocialTokenVerifierTests.cs` | §7 madde **68**, container'sız ve **ağsız**: **gerçek RSA anahtarıyla imzalanmış gerçek biçimli** jetonlar sahte bir JWKS üzerinden doğrulanır. Yanlış `aud` reddediliyor mu — **ve aynı jeton `aud` listesine eklenince kabul ediliyor mu** (iki yönlü kilit) · yanlış `iss` · süresi dolmuş · **JWKS'te olmayan anahtarla** imzalanmış · **HS256** · `sub`'sız jeton · **anahtar sunucusu erişilemezken jeton reddediliyor mu** (fail-closed) · tanınmayan `kid`'de anahtarlar **tam bir kez** tazeleniyor mu · client id'si olmayan sağlayıcı **kapalı** mı |
| **Jeton türü ayrımı (saf)** | `Unit/Infrastructure/JwtProviderSocialTokenTests.cs` | §7 madde **70**: sosyal kayıt jetonu telefonlu kayıt jetonunun **yerine geçemiyor** (geçseydi kayıt OTP'siz tamamlanırdı) ve tersi; refresh/access jetonu da sosyal jeton sayılmıyor; alanların gidiş-dönüşü |
| **Sosyal giriş (davranış)** | `Integration/Auth/SocialLoginTests.cs` | §7 madde **68–70**, gerçek Postgres + **gerçek doğrulayıcı** (yalnız anahtar sunucusu sahte): yeni kullanıcı oturum **almıyor** taşıyıcı alıyor mu, sosyal jeton tek başına kayıt **tamamlayamıyor** mu, kayıttan sonra kimlik bağlanıp ikinci giriş **tek dokunuş** mu, başka uygulamaya kesilen jeton **uçta** reddediliyor mu, reddedilen deneme **panele düşüyor** mu, **eşleşen e-posta hesabı bağlamıyor** mu, banlı kullanıcı giremiyor mu, kapalı sağlayıcı **sebebini söylüyor** mu, bağla/çöz çalışıyor ve **son bağlantı da çözülebiliyor** mu, başkasına bağlı kimlik **çalınamıyor** mu, hesap silinince kimlikler gidip **aynı hesapla yeniden kayıt** açılabiliyor mu |
| **Önbellek sözleşmesi** | `Unit/Application/Caching/CacheContractTests.cs` | Grup adları sabit mi, her grubun invalidator'ı var mı, anahtar filtreyle değişiyor mu |
| **Önbellek davranışı** | `Integration/Panel/CacheInvalidationTests.cs` | Gerçek Redis: önce **bayat veri döndüğü** gösterilir, sonra mutasyonun temizlediği |
| **Moderasyon** | `Integration/Panel/ModerationStateMachineTests.cs` | Vefat/etkinlik/kampanya/işletme onay-red geçişleri, soft-delete etkileşimi |
| **Arka plan işleri** | `Integration/Panel/BackgroundJobTests.cs` | Sınır tarihleri + "iki kez koşarsa mükerrer üretmez" |
| Mobil saf mantık | `mobile/test/core/**`, `features/*/…_test.dart` | `departure_times`, `paged_feed`, `AppDate`, `AppMoney`… |
| **Sefer günleri (mobil)** | `mobile/test/features/transport/operating_days_test.dart` | §7 madde **49**: kod ↔ maske gidiş-dönüşü ve **kontrat sırası**, tanınmayan kodun yok sayılması, **boş/eksik listenin "her gün" sayılması**, `daysUntilNext`'in hafta sonunu doğru sarması, ham İngilizce kodun arayüze sızmaması; ⚠️ **gün kayması** her yedi gün için tek tek (`1 << weekday` yazımı Pazar'ı Pazartesi'ye çakar) |
| **"Sıradaki sefer" (mobil)** | `mobile/test/features/transport/departure_times_test.dart` | Hafta içi seferinin **Cumartesi "Pzt" demesi** ("yarın" DEĞİL — vatandaşı Pazar günü durakta bekletirdi), yalnız bugün çalışan hattın saatleri geçtiyse **bir hafta sonrası** (ofset döngüsü 7'ye kadar), karışık maskelerde **en erken ulaşılabilir** seferin seçilmesi, maskesi boş bozuk seferin **elenmesi**, saat listesi alan eski API'nin davranışının **korunması** |
| **Ulaşım mobil ekranı** | `mobile/test/features/transport/transport_screen_test.dart` | §7 madde **49–50**: araç süzgecinin **uca** gitmesi ("Tümü"de parametre yok) ve **aramayı koruması**, süzgeç yüzünden boşalan listenin **sebebini söylemesi**, tanınmayan araç tipinde rozetin **çizilmemesi**, gün alanı hiç gelmeyen seferin **gizlenmemesi**, **"kalktı" çizgisinin yalnız bugün çalışan seferde** çıkması (iki yönlü), "bitti" ile "yok" cümlelerinin ayrılması, kalkış noktası girilmemişse "Yol tarifi"nin **hiç çizilmemesi** |
| **Haber gövdesi (mobil)** | `mobile/test/features/news/news_body_test.dart` | §7 madde **61**: bağlantıya dokunmak `url_launcher`'a **gidiyor** mu (ölü bağlantı yok), `href` boşken **çökmüyor** mu, gövde içi görsel **önbellekli** bileşenle mi çiziliyor, `src`'siz görsel **hiç yer kaplamıyor** mu, istemci sunucudan geleni **kırpmıyor** mu (`blockquote`/`ul`/`strong` duruyor mu — tek sahip sunucu) |
| **Haberler mobil ekranı** | `mobile/test/features/news/news_screen_test.dart` | Kategori süzgecinin **uca** gitmesi ve **aramayı koruması**, aynı chip'e ikinci dokunuşun süzgeci kaldırması, **2 karakter altındaki aramanın uca hiç gitmemesi** ve ekranın **sebebini söylemesi**, boş listenin "hiç haber yok" ile "bu filtrede yok"u ayırması, "Filtreleri temizle"nin arama kutusunu da temizlemesi, kategoriler alınamazsa şeridin **hiç çizilmemesi**, manşet şeridinin yalnız **süzgeçsiz** listede çıkması ve manşet hatasının **listeyi düşürmemesi**; "Kaydedilenler"in **ağa çıkmadan** çizilmesi ve bozuk tek satırın listeyi düşürmemesi (madde **62**) |
| **Haber detayı (mobil)** | `mobile/test/features/news/news_detail_screen_test.dart` | HTML gövdenin **ham etiket basmadan** çizilmesi, detayda **tüm** kategorilerin görünmesi, senkronun **saniyelik** farkının "Güncellendi" rozeti üretmemesi, gövde boşken **özete düşülmesi**, kaldırılmış haberde **"Tekrar dene" gösterilmemesi**, "Bu kategoriden" şeridinin **uçtan** gelmesi + okunan haberin **elenmesi** + kategorisiz haberde **sorgunun hiç atılmaması**, kaydetmenin sonucu **söylemesi**, 404 veren kayıtta **anlık görüntüden** "Kaynakta oku"nun çalışması |
| **Haber kartları (mobil)** | `mobile/test/features/news/news_card_test.dart` · `news_article_test.dart` | Başlık/özetin **kırpılması** (kart sınırsız büyümez), 1.4 ölçekte + uzun kategori adıyla **taşma yok**, "Kaydedildi"nin **metinle** de söylenmesi (renk tek başına anlam taşımaz); modelde çoklu kategoriden **ilkinin** seçilmesi, okuma süresinin **en az 1 dk** olması, `wasUpdated` eşiği |
| Mobil ekran | `mobile/test/features/*/…_screen_test.dart` | Boş/yükleniyor/hata durumları, filtre, taşma |
| Mobil **görsel regresyon** | `mobile/test/golden/` | Ortak bileşenler + liste kartları; 360 dp × (1.0 ve 1.4 ölçek) × açık/koyu |
| Mobil **erişilebilirlik** | `mobile/test/core/accessibility_test.dart` | WCAG AA kontrast, 48 dp dokunma hedefi, ekran okuyucu etiketi, 1.4 ölçekte taşma yok |
| Mobil **hareket** | `mobile/test/core/reduced_motion_test.dart` | "Hareketi azalt" ayarına saygı |
| Mobil **Türkçe sözleşmesi** | `mobile/test/core/turkish_ui_test.dart` | Her hata kodunun Türkçe karşılığı var, teknik/İngilizce mesaj sızmıyor |
| **Yayın yapılandırması** (Faz 11.16) | `mobile/test/release/release_config_test.dart` | Platform dosyaları (`AndroidManifest.xml`, `Info.plist`) — hataları `flutter run` ile **görünmeyen**, ilk kez mağazadan inen uygulamada çıkan sınıf. İzin gerektiren kullanım `lib/` **taranarak** bulunur (elle liste yok); dev rotalarının yayına sızmadığı da burada kilitli |
| **Tercih deposu (mobil)** | `mobile/test/core/preferences/app_preferences_test.dart` | §7 madde **85**, saf ve **iki yönlü**: depo patladığında `open()` **atmıyor** ve kullanılabilir (yazılabilir) bir depo dönüyor mu · bozulmanın **sebebi** taşınıyor mu (`main()` onu raporlayabilsin) · **sağlıklı açılışta hata alanları boş** mu. Son ayak olmadan *"her açılışta bozuk"* diyen bir gerçekleme de yeşil kalırdı ve kullanıcı her açılışta uyarı görürdü |
| **Yerel depoların kendisi (mobil)** | `mobile/test/features/{news/saved_news_store_test,ads/ad_draft_store_test,taxis/recent_taxi_calls_store_test}.dart` | §7 madde **62**'nin ve iki kardeşinin **davranış ayağı** (12.23'e kadar **hiç yoktu**): tavanlar (100 · 3), yaş sınırı (7 gün), gövdenin depoya **yazılmaması**, taksicinin **telefonunun saklanmaması**, "anlamlı taslak" kuralı ve **bozuk tek satırın listeyi düşürmemesi**. ⚠️ Anahtar `SavedNewsStore.prefsKey`'den okunur, **elle yazılmaz** — elle yazılsaydı anahtar değiştiğinde test yeşil kalır, kod bozulurdu |
| **Production ayar kapısı** (Faz 11.16) | `Unit/Api/ProductionReadinessGuardTests.cs` | `ProductionReadinessGuard` — Production'da güvensiz ayar varsa uygulama açılmaz. Kapının "yanmış JWT sırrı" listesi `appsettings.json` ile **eşitlenmiş** durumda (dosya değişip liste değişmezse koruma sessizce kaybolurdu) |

### Nasıl koşulur

```bash
# Backend (Docker gerekli — Testcontainers Postgres+Redis ayağa kaldırır)
dotnet test KadirliApp.Tests

# Yalnız hızlı birim testleri (container yok)
dotnet test KadirliApp.Tests --filter "FullyQualifiedName~Unit"

# Mobil
cd mobile && flutter analyze && flutter test

# Yalnız görsel regresyon / golden'ları yeniden üret
cd mobile && flutter test --tags golden
cd mobile && flutter test --update-goldens test/golden   # ⚠️ CI ASLA üretmez
```

### Yeni kod için hangi test yazılır

- **Yeni iş kuralı** → `Unit/Application/` altında birim testi. Kuralı geçici olarak
  bozup testin **gerçekten kırmızı olduğunu** gör; olmuyorsa test kuralı kilitlemiyor.
- **Yeni uç** → yetki testi kendiliğinden kapsar; ayrıca görünürlük ve "mutlu yol" testi.
- **Yeni görünmez bağımlılık** → §7 tablosuna satır + `InvisibleContractsTests`'e test.
- **Mobil yeni ekran** → en az: boş durum, hata durumu, ana etkileşim.
- **Mobil yeni ortak bileşen / liste kartı** → `mobile/test/golden/` altına bir golden
  senaryosu (**uzun Türkçe metinle**; kısa örnek hiçbir düzen hatası göstermez) ve
  gerekiyorsa `accessibility_test.dart`'a dokunma hedefi/etiket iddiası.

### Bilinen test tuzakları

**Backend**
- Testcontainers → **Docker açık olmalı**, ilk koşu imaj indirir.
- **Panel testleri** (`Integration/Panel/`): `extern alias WebPanel` **şart** — Api ve Web'in
  ikisi de global namespace'te `Program` üretir. Tüm panel sınıfları `[Collection("panel")]`
  ile **tek** container çiftini paylaşır; kendi `IClassFixture`'ını açan sınıf süiti dakikalarca
  uzatır.
- `WebApplicationFactory.CreateClient()` bir **örnek metottur** — aynı adla uzantı metodu
  yazarsanız hiç çağrılmaz (yönlendirmeler sessizce izlenir). Panelde `CreatePanelClient()`.
- `ConfigureAppConfiguration` ile verilen ayar, `Program.cs`'te **erken** (`builder.Build()`
  öncesi) okunan değerlere **yetişmez** — hız sınırı gibi. Onlar ortam değişkeniyle verilir.
  (Bağlantı dizeleri yetişiyor çünkü DbContext çözülürken, yani Build sonrası okunuyor.)
- Panelde model/ViewBag'den gelen Türkçe metin **HTML varlığına çevrilir**
  (`hatalı` → `hatal&#x131;`); gövdeyi `ReadDecodedBodyAsync()` ile okuyun.
- `audit_logs.details` **jsonb** — LINQ'te `.Contains()` yazmak `like_escape(jsonb, unknown)`
  hatası verir; süzmeyi belleğe alın.
- Hangfire işleri yalnız `KadirliApp.Api`'de kayıtlı → panel scope'unda
  `ActivatorUtilities.CreateInstance` ile kurulur.
- Test veritabanı yalnız `DbSeeder`'ın **lookup** verisiyle gelir (kategori, mahalle,
  mezarlık, admin). Modül kayıtları **yok** → testin kendi verisini kurması ve
  temizlemesi gerekir (`IAsyncLifetime` + benzersiz marker deseni).
- `IgnoreQueryFilters()` yalnız gerçek EF sağlayıcısında çalışır; mock'lanmış
  `IQueryable`'da **no-op**'tur.

**Mobil**
- Varsayılan widget-test yüzeyi **800×600** → uzun ekranlarda `tap` "off-screen" diye
  reddedilir. `tester.view.physicalSize` ile gerçek telefon yüzeyi ver.
- `pumpAndSettle` **`Timer`'ı ilerletmez** (debounce testinde süreyi elle pump et) ve
  **sonsuz animasyonda kilitlenir** (shimmer, splash spinner → `settleApp()` yardımcısı).
- `apiRetry` 5xx'i **geçici** sayar → "liste gelmezse" testlerinde **kalıcı** hata (404)
  kullan, yoksa "pending timer" hatası alırsın.
- Yatay `ListView` **tembeldir** — ekran dışı chip hiç kurulmaz; şeritlerde
  `SingleChildScrollView + Row` kullan.
- Provider testlerinde sabit `Future.delayed` **flaky**; `waitUntil(condition)` kullan.
- Tarih fixture'larında `DateTime.now().toUtc()` **yalnız geceleri** patlar →
  `AppDate.nowInTurkey`.
- **Golden'da göreli tarih**: "3 saat önce" yazan bir kart gerçek saate bakıyorsa referans
  görüntü **her gün** kırılır ve insan `--update-goldens`'ı refleks hâline getirir — testin
  değeri sıfırlanır. Tarih gösteren her karta `now` enjekte edilebilmeli
  (`EventCard`/`AnnouncementTile`/`ComplaintCard` deseni) ve golden senaryosunda sabitlenmeli.

---

## 9. Çalıştırma ve ortam

```bash
# 1) Dış servisler
docker compose up -d              # Postgres 5432 · Redis 6379 · Seq 8081

# 2) API
dotnet run --project KadirliApp.Api          # http://localhost:5005 (Swagger: /swagger)

# 3) Panel
dotnet run --project KadirliApp.Web

# 3b) Panel varlıkları — YALNIZ .cshtml/.cs içindeki Tailwind sınıflarını ya da
#     üçüncü taraf sürümünü değiştirdiyseniz gerekir. Çıktılar depoda olduğu için
#     depoyu klonlayan biri bu adımı ATLAYABİLİR; CI sürüklenmeyi zaten denetliyor.
cd KadirliApp.Web && npm install && npm run build   # → wwwroot/css/panel.css + wwwroot/lib/*

# 4) Mobil
cd mobile && flutter pub get && flutter run
```

**Base URL kuralı (mobil):** Android emülatörü `10.0.2.2:5005`, iOS simülatörü
`localhost:5005`, gerçek cihaz `--dart-define=API_BASE_URL=http://<LAN-IP>:5005`.

**Yapılandırma anahtarları (yayın öncesi kontrol listesi):**

| Anahtar | Geliştirme | Yayın |
|---|---|---|
| `Otp:DevMode` | `true` (kod yanıtta döner) | **`false`** + gerçek SMS sağlayıcısı — *yalnız telefon girişi açıkken anlamlı (Y18)* |
| `Auth:Phone:Enabled` *(Y18)* | `true` (`appsettings.Development.json` — mobil Google girişi Y19'a kadar) | **`false`** (KARAR 1). Kapalıyken SMS/`Otp:DevMode` engelleri **devre dışı**; telefon **ve** sosyal kapalıysa guard açılışı **durdurur** |
| `Auth:Social:Enabled` + `Auth:Social:Google:ClientIds` *(Y18/Y20)* | kapalı | **açık** + web client id (`.env`: `GOOGLE_WEB_CLIENT_ID`) |
| `AppVersion:{Android,Ios}:MinSupportedBuild` *(Y10)* | `0` | `0` = kimse engellenmez. Yükseltmek bir **dağıtım kararıdır**: o build mağazada **yayında olmadan** yükseltilirse herkes *"Güncelleme gerekli"* ekranında kilitlenir |
| `Fcm:Provider` | `Firebase` (service-account bağlı) | `Firebase` + iOS için APNs `.p8` |
| `FileStorage:BaseUrl` | boş (göreli URL) | **boş kalır** — görünmez sözleşme #9 (mobil göreli URL'yi kendi köküne ekler); `ProductionReadinessGuard` dolu değeri **engeller** (11.16 ölçümü · Y16 düzeltmesi, 1 Ara 2026) |
| Hangfire dashboard | loopback serbest | temel kimlik doğrulama |
| `uploads/` | yerel klasör | kalıcı Docker volume |
| `Cors:Origins` | serbest | yalnız gerçek origin'ler |
| **Panel varlıkları (12.9)** | depodan gelir | `wwwroot/{css/panel.css,js/panel.js,lib/*}` dağıtıma **dâhil** olmalı — eksikse `PanelAssetGuard` uygulamayı **açmaz** |

### Üretim yığını (Faz 12.21)

```bash
cp .env.prod.example .env                              # ← doldurun; .env git'e GİRMEZ
docker compose -f docker-compose.prod.yml build
docker compose -f docker-compose.prod.yml up -d
```

| Parça | Nerede |
|---|---|
| `KadirliApp.Api/Dockerfile` · `KadirliApp.Web/Dockerfile` | Çok aşamalı (`sdk` → `aspnet`), **non-root** (`app`, uid 1654), `EXPOSE 8080`, `HEALTHCHECK` → `/health/ready`. ⚠️ Bağlam **çözüm köküdür**, proje klasörü değil. ⚠️ `aspnet:8.0` içinde **`curl` yoktur** — kurulmazsa HEALTHCHECK hiç koşmaz ve konteyner, uygulama gayet iyi çalışırken **"unhealthy"** damgası yer (ölçüldü) |
| `.dockerignore` | 🔴 `secrets/` ve `uploads/` **dışlanır** (imaja giren sır, imajı çeken herkeste olur; imaja gömülen görsel her dağıtımda eski hâline "geri alınır"). ⚠️ `wwwroot` **dışlanmaz** — panel varlıkları türetilmiş ama commit edilmiştir (12.9) ve imajda `npm` adımı yoktur |
| `docker-compose.prod.yml` | api + web + postgres + redis + seq + **caddy** (TLS, Gün 3). 🔴 **Dışarıya yalnız Caddy açılır** (80/443); api, panel ve Seq yalnız `127.0.0.1`'e bağlanır — panel internete **hiç** açılmaz (SSH tüneli / Tailscale) · ağ alt ağı **sabit** (`STACK_SUBNET`, varsayılan `172.30.0.0/24`) ve güvenilen vekil ağı varsayılan olarak **onun aynısı** (Y4 — §7 madde 92) · e-posta ayarları **tek çapadan** (`x-email`) iki servise · FCM yalnız api'ye, anahtar dizini salt-okunur (`FCM_SECRETS_DIR/service-account.json`) · panelin Data Protection anahtarları `dpkeys` volume'ünde (12.24d). 🔴 `uploads` **adlandırılmış volume** (iki host **aynı** volume'ü paylaşır) · Postgres portu **dışarı açılmaz** · Seq **kimlik doğrulamalı** (yereldeki `NOAUTHENTICATION` burada yok: Seq'e giden satırlar PII taşır, §7 madde 33'ün maskelemesi yalnız `error_logs` içindir) · 🐛 `name: kadirliapp-prod` **şart**: proje adı verilmezse compose onu **dizin adından** türetir ve `pgdata` volume'ü geliştirme yığınınınkiyle **aynı isme** düşer |
| `.env.prod.example` | Sırların şablonu. Doldurulmuş `.env` **git'e girmez**. ⚠️ Şablonla compose **her değişkende anlaşmak zorunda** (iki yönlü — `ProductionStackTests`) |
| `deploy/Caddyfile` | TLS vekili: `API_DOMAIN` için Let's Encrypt sertifikasını Caddy kendisi alır/yeniler, `reverse_proxy api:8080`. 🔴 Panel burada **yok** ve olmamalı. Yerel deneme: `API_DOMAIN=localhost` → Caddy'nin iç CA'sı |
| `backup` servisi + `deploy/backup/` | 🔴 **Yedek (Gün 4)**: açılışta bir kez, sonra her `BACKUP_INTERVAL_HOURS` (24) saatte `pg_dump` + `uploads` arşivi → `BACKUP_DIR` (host dizini), her yedek karalama bir veritabanına **geri yüklenerek** doğrulanır, son `BACKUP_KEEP` (14) tutulur, başarısızlık **unhealthy**. 🔴 `BACKUP_DIR`'i **sunucu dışına** kopyalamak bir **kurulum adımıdır** (aynı diskteki yedek diskle ölür) — `deploy/backup/README.md`. ⚠️ İmaj `postgres` servisininkiyle **aynı** (pg_dump eski ana sürümse reddeder). ⚠️ `backups/` `.dockerignore` + `.gitignore`'da |
| `deploy/Caddyfile` → `SITE_DOMAIN` | **Y8 (Gün 4)**: kök alan adında **yalnız** `/gizlilik` ve `/hesap-silme` API'ye geçer, gerisi 404. Adres mobilde derlemeye gömülü (`Env.privacyPolicyUrl`) — dört dosyada aynı (§7 madde 96) |
| `.github/workflows/dotnet.yml` | **CI** (adı artık yaptığı işi söylüyor). 12.21b'de gereksiz `services:` blokları, `dotnet-ef` kurulumu ve migration adımı **kaldırıldı** (Testcontainers zaten kendi kabını kaldırıyor); yerine **üretim imajlarının derlendiği** bir kapı eklendi |
| `.github/workflows/release.yml` | **Teslim**: `main`'e push'ta iki imajı `ghcr.io`'ya basar. 🔴 Etiket **commit SHA**, `latest` **değil** — `latest` hangi sürümün canlıda olduğunu söyleyemez ve geri alma yolunu kapatır. ⚠️ Kapsam bilinçli olarak dar: **dağıtmaz**; hangi sunucuya gideceği kod değil **karardır** |

✅ **API `Production`'da AÇILIR** (Y18, 1 Ara 2026 — 12.21'deki *"açılamaz"* blokajı kalktı):
KARAR 1 bileşimi `AUTH_PHONE_ENABLED=false` + `AUTH_SOCIAL_ENABLED=true` + `GOOGLE_WEB_CLIENT_ID`.
İki giriş yolu da kapalıysa `ProductionReadinessGuard` açılışı durdurur. Panel de
`Production`'da `DataProtection:KeysPath` olmadan **açılmaz** (imaj varsayılanı `/app/dpkeys`).
🧪 Yığının bütünü **3 Ara 2026'da yerelde gerçekten ayağa kaldırılıp ölçüldü** (TLS üzerinden
`/health/ready` 200 · gerçek istemci IP'si vekilden geçiyor · panel konteyneri yeniden
yaratılınca eski antiforgery jetonu hâlâ geçerli · Hangfire sunucusu yalnız API'de) — ölçüm
reçetesi `Memory_Bank/Progress.md` → *"PLAY GÜN 3"*.

**Sırlar:** `secrets/` klasörü `.gitignore`'da; `secrets/README.md` (commit edilir) neyin
nasıl edinileceğini ve sızarsa ne yapılacağını anlatır. Mobil tarafta
`mobile/android/app/google-services.json` ve `mobile/ios/Runner/GoogleService-Info.plist`
de commit edilmez.

---

## 10. Değişmez kurallar

1. **Katman yönü** — `Domain ← Application ← Infrastructure ← Api/Web`. İhlal derlenmez.
2. **Kontrat additive** — DTO'ya alan eklemek serbest, silmek/yeniden adlandırmak sürüm
   planı gerektirir.
3. **Public uç yalnız yayınlanmış içerik döndürür** — onaylı + aktif + silinmemiş + süresi
   geçmemiş. Filtreyi controller'da zorla.
4. **Panel uçları `AdminApiControllerBase`'den türer** ve `[RequirePermission]` taşır.
5. **"İşlevsiz buton yok"** — mobilde her buton bir uca ya da bir ekrana gider;
   `app_modules_test.dart` bunu denetler.
6. **Arayüz Türkçe**, kod ve kimlikler İngilizce; kullanıcıya teknik/İngilizce mesaj
   gösterilmez.
7. **Her alt-faz sonunda** `dotnet test` + `flutter analyze` + `flutter test` yeşil,
   Memory Bank güncel, commit atılmış.
8. **Bu dosya modül tablosunu gerçekle uyumlu tutar** — uyumsuzluk `dotnet test`'i kırar.
