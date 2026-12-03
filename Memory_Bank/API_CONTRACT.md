# KadirliApp — API Kontratı (Flutter El Kitabı)

> **Amaç:** Flutter mobil istemcisinin tek referansı. Zarf şeması, hata kodları, auth akışı, sayfalama, tarih/görsel kuralları ve public uç envanteri.
> **Makine-okur şema:** `docs/openapi.json` (OpenAPI 3.0; `openapi_generator`/`dio` ile kod üretimi için). Bu doküman insan rehberi, openapi.json kesin şema — **çeliştiğinde openapi.json + mevcut kod kazanır.**
> Son gözden geçirme: **13 Ağustos 2026 (Faz 12.15b)** — **additive:** `notificationPreferences`
> nesnesine **`news`** alanı eklendi (`GET /v1/users/me` yanıtında ve
> `PATCH /v1/users/me/notifications` gövdesinde; varsayılan `true`, kısmi güncelleme kuralı aynı).
> Hiçbir alan silinmedi. ⚠️ Mağazadaki **eski sürümler** alanı tanımaz ve yok sayar — ayar
> ekranlarında satır çıkmaz, tercih `true` kalır ve haber bildirimi almaya devam ederler;
> bu **doğru** davranış (alan eklenmeden önceki hâl buydu).
> 🔴 Alanın davranışsal karşılığı: bildirim tercihi artık **kaynağa göre** uygulanıyor —
> `news` kaynaklı gönderim bu alana, `announcement`/`power_outage`/`manual` ise
> `announcements` alanına bakar. Yani *"Duyurular"ı kapatmak artık haberleri kapatmıyor* ve
> tersi de doğru.
> Önceki (Faz 12.15): **public yüzeyde değişiklik YOK**, ama
> **üretilen veride bir yenilik var:** push `data.relatedType` artık **`"news"`** değerini de
> taşıyabiliyor (`relatedId` = haber kimliği → mobilde `/haberler/:id`). Yeni uç eklenmedi,
> hiçbir DTO değişmedi.
> ⚠️ Görünmez sözleşme #18'in **kabul edilmiş sınırı burada devreye giriyor:** mağazadaki
> **12.14 öncesi** sürümler bu türü tanımaz → bildirimi listede **okur**, dokununca **hiçbir
> yere gitmez** ve hata da almaz. Eşleme mobilde 12.14'te yazıldı (bilinçli olarak bir sürüm
> önce). 🔑 Bu yüzden push **gövdesi kendi kendine yeterli** üretiliyor (başlık + haberin ilk
> cümlesi, `NewsNotificationText`): gezinemeyen kullanıcı da **bilgiyi almış** olmalı.
> Önceki: **9 Ağustos 2026 (Faz 12.4)** — **etkinlik uçları additive olarak genişledi.**
> `EventResponseDto`'ya dört alan (`districtId` · `districtName` · `provinceName` · **`locationLabel`**),
> `GET /v1/events`'e üç süzgeç (`districtId` · **`locationScope`** · `onlyLocal`) eklendi.
> **Hiçbir alan silinmedi/yeniden adlandırılmadı** → mağazadaki eski sürümler tek satır değişmeden
> çalışır; yalnız `isLocal` artık **doğru** değeri taşıyor (12.4 öncesinde her kayıtta `false`'tu).
> 🔑 `locationLabel` **sunucuda** üretilir ve `districts` için public bir lookup ucu **bilinçli olarak
> eklenmedi**: istemcinin ilçe listesine ihtiyacı yok, etiket zaten DTO'da hazır geliyor.
> Önceki: **6 Ağustos 2026 (Faz 12.2b)** — public yüzeyde **değişiklik yok.**
> 12.2b bildirim *gönderimini* panele taşıdı ama kampanya bir **panel kavramı**: yeni public uç
> eklenmedi, `NotificationDto`'ya `campaignId` **bilinçli olarak konmadı** (istemcinin gönderim
> tarihçesiyle işi yok) ve `GET /v1/notifications` şekli aynı kaldı — yani mağazadaki eski
> sürümler tek satır değişmeden çalışmaya devam ediyor. Aynı sebeple manuel gönderimde
> `relatedType`/`relatedId` **boştur**: uydurma bir tür, görünmez sözleşme #18 gereği mobilde
> zaten gezinmeyi iptal ederdi.
> Önceki içerik güncellemesi: 5 Ağustos 2026 (Faz 12.1 — `POST /v1/client-errors`).
>
> Son güncelleme: 4 Ağustos 2026 (Faz 11.17). Kapsam: 10.1–10.12'nin public yüzeyi + mobil fazlarının
> additive eklemeleri (11.10 `?sort=date_asc` · **11.18 `?sort=` duyuru/vefat/kampanya uçlarında ve etkinlikte yeni anahtarlar — hepsi isteğe bağlı, verilmezse eski sıra birebir korunur** · 11.11 `/v1/places/categories` · 11.15c bildirimlerde
> "hedefi yaşayan" süzgeci ve `/v1/ads`'in public'te yok sayılan `?status=` parametresi ·
> **11.17 `schedules[].isActive`**). 11.17 **yeni public uç eklemedi** (denetim izi ve çöp kutusu
> yalnız paneldedir); uç sayısı **136**'da kaldı, `docs/openapi.json` bu oturumda yenilendi.

---

## 1. Temel Bilgiler

| Konu | Değer |
|---|---|
| Base URL (dev) | `http://localhost:5005` |
| API prefix | Tüm uçlar `/v1/...` |
| İçerik tipi | `application/json` (dosya yükleme hariç → `multipart/form-data`) |
| Path biçimi | **Tamamen küçük-harf / kebab-case** (`/v1/power-outages`, `/v1/users/me`). Routing case-insensitive ama kanonik biçim kebab'dır — codegen bunu kullanmalı. |
| Kimlik | `Authorization: Bearer <accessToken>` (JWT) |

---

## 2. Yanıt Zarfı

**Her** yanıt aynı zarfla döner (`ApiResponseWrapperFilter` + `ExceptionMiddleware`).

### Başarılı
```json
{
  "success": true,
  "data": { /* uç-özel gövde; liste, nesne, Guid, bool veya null olabilir */ },
  "meta": {
    "timestamp": "2026-07-25T09:12:33.4210000Z",
    "path": "/v1/neighborhoods",
    "traceId": "00-abc123...-def456-01"
  }
}
```
- **`meta` TÜM başarılı yanıtlarda vardır** (Faz 10.13'te tutarlılık sağlandı — eskiden bazı uçlarda null'dı).
- `meta.traceId`: destek/hata ayıklamada sunucu loglarıyla (Seq) eşleşir. Kullanıcıya hata gösterirken traceId'yi de iletmek destek için faydalıdır.

### Hatalı
```json
{
  "success": false,
  "error": { "code": "NOT_FOUND", "message": "İlan bulunamadı." },
  "meta": { "timestamp": "...", "path": "...", "traceId": "..." }
}
```
- `message` **Türkçe ve kullanıcıya gösterilebilir** metindir; yine de istemci `code`'a göre dallanmalı (mesaj metni değişebilir).

---

## 3. Hata Kodları Sözlüğü

| HTTP | code | Anlamı / ne zaman |
|---|---|---|
| 400 | `VALIDATION_ERROR` | Girdi doğrulaması başarısız (FluentValidation + handler kuralları). En yaygın hata. |
| 400 | `INVALID_OTP` | OTP yanlış/süresi geçmiş/deneme aşıldı. |
| 400 | `PHONE_LOGIN_DISABLED` | *(Y18, 1 Ara 2026)* Telefonla giriş kapalı (`Auth:Phone:Enabled=false`) — `login`/`verify-otp`/telefon jetonlu `register`. İstemci Google ile girişe yönlendirmeli. |
| 400 | `INVALID_PASSWORD` | Mevcut şifre yanlış (şifre değiştirme). |
| 400 | `INVALID_ROLE` | Geçersiz rol ataması (panel/staff). |
| 400 | `USERNAME_CHANGE_LIMIT` | Kullanıcı adı 30 günde bir değişebilir; ihlal. |
| 400 | `NEIGHBORHOOD_CHANGE_LIMIT` | Birincil mahalle 30 günde bir değişebilir; ihlal. |
| 400 | `SELF_DELETE_FORBIDDEN` | Admin/staff kendi hesabını `/users/me`'den silemez (yalnız Role=User). |
| 400 | `DUPLICATE` | Benzersizlik ihlali (bazı akışlarda; çoğu yerde `CONFLICT`). |
| 401 | `UNAUTHORIZED` | Token yok/geçersiz/süresi geçmiş/iptal edilmiş. → refresh dene, olmazsa login. |
| 403 | `FORBIDDEN` | Yetki yok (başkasının kaynağı, admin ucu vb.). |
| 404 | `NOT_FOUND` | Kayıt yok VEYA görünürlük gereği gizli (pending/pasif kayıt public'e 404). |
| 409 | `CONFLICT` | Çakışma (ör. uzatma hakkı doldu, benzersiz alan çakışması, FK bağımlılığı). |
| 429 | `RATE_LIMITED` | Hız limiti aşıldı. `Retry-After` header'ına bak. |
| 500 | `INTERNAL_ERROR` | Beklenmeyen sunucu hatası. `traceId` ile bildir. |

> **⚠️ Bilinen istisna:** `GET /v1/announcements/{id}` bulunamayınca mevcut kontrat gereği **HTTP 200 + `success:false` + `error.code=NOT_FOUND`** döner (diğer uçlar gerçek 404 verir). İstemci announcements detayında `success` alanını da kontrol etmeli. (Davranış geriye-uyumluluk için korundu.)

---

## 4. Kimlik Doğrulama Akışı

> 🔴 **1 Ara 2026 — KARAR 1 / Y18:** vatandaş girişi **Google ile** (§4b). Telefon + OTP yolu **silinmedi,
> bayrakla kapandı** (`Auth:Phone:Enabled`, üretimde `false`): kapalıyken `login` · `verify-otp` · telefon jetonlu
> `register` → **400 `PHONE_LOGIN_DISABLED`**. Aşağıdaki 1–3a adımları yalnız bayrak açıkken geçerlidir.

Telefon + OTP tabanlı (bayrak açıkken). Üç token türü: **access** (kısa ömür, `Authorization` header'ında), **refresh** (uzun ömür, yenileme için), **temp** (yalnız yeni kullanıcı kaydı için, 30 dk).

```
1) POST /v1/auth/login        { "phone": "+9050..." }
   → { "message": "OTP gönderildi", "expiresIn": 300, "retryAfter": 60, "otp": "123456" }
     // OTP SMS ile gider. "otp" alanı YALNIZ Otp:DevMode=true iken YANITA EKLENİR
     // (prod'da alan hiç yoktur, null değil).
     // ⚠️ DÜZELTME (30 Tem 2026): bu doküman önceden `expiresInSeconds` /
     // `retryAfterSeconds` / `devOtp` yazıyordu; AuthController.Login gerçekte
     // yukarıdaki adları döndürüyor (canlı curl ile doğrulandı, Faz 11.3).

2) POST /v1/auth/verify-otp   { "phone": "+9050...", "otp": "123456" }
   → KAYITLI:      { "isNewUser": false, "accessToken": "..", "refreshToken": "..", "expiresIn": 86400 }
   → YENİ KULLANICI:{ "isNewUser": true,  "tempToken": ".." }    // henüz hesap YOK

3a) (yalnız yeni) POST /v1/auth/register
    { "tempToken": "..", "username": "ahmet", "primaryNeighborhoodId": "<guid>", "age": 30,
      "socialToken": ".." }   // ← Y18: tempToken VEYA socialToken (en az biri); ikisi de yoksa 401
    → { "accessToken": "..", "refreshToken": "..", "expiresIn": 86400 }

4) POST /v1/auth/refresh      { "refreshToken": ".." }
   → { "accessToken": "..", "refreshToken": ".." }   // jti ROTASYONU: eski refresh iptal olur, YENİSİNİ sakla

5) POST /v1/auth/logout       [Authorize] { "refreshToken": ".." }
   → refresh iptal + cihaz FcmToken'ı temizlenir
```

**Kurallar:**
- `accessToken` süresi dolunca (401 `UNAUTHORIZED`) → `refresh` ile yenile; refresh de reddedilirse (401) → login akışına dön.
- Refresh **tek kullanımlık** (rotasyon): her yenilemede dönen yeni refresh saklanmalı, eskisi çalışmaz.
- `tempToken` ve `refreshToken` ayrı imzalı → `[Authorize]` uçlarında access token yerine kullanılamaz.
- Login/verify-otp/register/refresh **anonim**; logout `[Authorize]`.

### 4b. Sosyal giriş (Faz 12.7) — Google / Apple

```
S1) POST /v1/auth/social      { "provider": "google" | "apple", "idToken": ".." }   // anonim
    → KAYITLI:       { "isNewUser": false, "accessToken": "..", "refreshToken": "..", "expiresIn": 86400 }
    → YENİ KULLANICI:{ "isNewUser": true,
                       "socialToken": "..",                       // ⚠️ TELEFON TAŞIMAZ
                       "prefill": { "provider": "google", "email": "..", "displayName": ".." } }

S2) POST /v1/auth/register   { "socialToken": "..", "username": "..", "primaryNeighborhoodId": "<guid>",
                               "age": 30, "consents": [...] }      // tempToken YOK (Y18)
    → oturum + sosyal kimlik hesaba BAĞLANIR (aynı işlemde); hesabın telefonu NULL
```

🔄 **Y18 (1 Ara 2026, KARAR 1) — 12.7'nin "sosyal giriş OTP'yi atlamaz" kuralı BİLEREK kaldırıldı.**
Yeni kullanıcı **telefonsuz** kayıt olur; `GET /v1/users/me` yanıtında **`phone: null`** gelebilir
(alan kontratta durur — §5; istemci onu **nullable** okumalı). Erişim jetonunda `phone` claim'i
o zaman **hiç yoktur**. Telefon jetonu (`tempToken`) yalnız telefon girişi açıkken kabul edilir.

**Bağla / çöz (oturum sahibinin kendi hesabı):**
- `POST /v1/users/me/identities` `[A]` — `{ "provider": "google", "idToken": ".." }`
  → `{ "provider", "email", "emailVerified", "linkedAt", "lastUsedAt" }`
- `DELETE /v1/users/me/identities/{provider}` `[A]` → `{ "removed": true|false }`
  (zaten bağlı değilse `removed:false` **ve 200** — iki kez basılan düğme hata göstermez)
- `GET /v1/users/me` yanıtına **`linkedIdentities[]`** eklendi (additive — §5).

**Kurallar:**
- 🔴 **E-posta eşleşmesiyle otomatik bağlama YOKTUR.** Eşleştirmenin tek ölçütü sağlayıcının
  `sub`'ıdır. Bağlamanın tek meşru yolu oturum sahibinin kendi ucudur.
- 🔴 Bir sosyal hesap **tek** KadirliApp hesabına bağlanabilir; başkasına bağlıysa `409 CONFLICT`.
  Bir kullanıcı bir sağlayıcıdan **tek** hesap bağlayabilir (çözme ucu sağlayıcı adıyla adresliyor).
- **Son bağlantı** yalnız hesabın **telefonu varsa** çözülebilir. Telefonsuz hesapta son giriş yolunu çözmek
  **`409 CONFLICT`** döner (çözülseydi hesap kalıcı olarak kilitlenirdi — Y18).
- Sağlayıcı yapılandırılmamışsa uç `400 SOCIAL_PROVIDER_DISABLED` döner (*"geçersiz jeton"*
  demez — yapılandırma hatası bir güvenlik hatası gibi görünmemeli).
- Geçersiz jeton `401`; tanınmayan sağlayıcı `400 VALIDATION_ERROR`.
- Uç `auth-signup` hız sınırına tabidir (30/dk/IP — Y12). Jetonun imzası · `iss` · **`aud`** · süresi **sunucuda**
  doğrulanır; `aud` bizim OAuth client id'lerimizden biri olmak zorundadır.
- Hesap silinince (`DELETE /v1/users/me`) sosyal bağlantılar **tamamen silinir** → aynı
  Google/Apple hesabıyla yeniden kayıt açılabilir.
- FCM: giriş sonrası `POST /v1/notifications/fcm-token { token }` ile cihaz token'ı kaydedilmeli (push için).

### 4c. E-posta + kod ile giriş (3 Aralık 2026)

Google hesabı kullanmak istemeyen vatandaş için **ikinci kapı**. Akış telefon OTP'sinin şekli,
sonucu Google girişinin şekli:

```
POST /v1/auth/email/request  { "email": "ali@ornek.com" }
  → 200 { message, expiresIn: 300, retryAfter: 60 }        (dev'de + "otp": "123456")
POST /v1/auth/email/verify   { "email": "ali@ornek.com", "code": "482913" }
  → 200 yeni kullanıcı:  { isNewUser: true,  socialToken, prefill: { provider: "email", email, displayName: null } }
  → 200 kayıtlı:         { isNewUser: false, accessToken, refreshToken, expiresIn }
```
Yeni kullanıcıda kayıt **§4b ile aynı**: `POST /v1/auth/register { socialToken, username, primaryNeighborhoodId, age?, consents? }`.

**Kurallar:**
- Adres sunucuda **kırpılıp küçük harfe** çevrilir (`Ali@Gmail.com` = `ali@gmail.com` → **tek** hesap).
  Gmail nokta/artı takma adları **birleştirilmez**.
- Kayıtlı ve kayıtsız adres `request`'te **aynı** yanıtı alır (hesap avcılığına kapalı).
- Kod 6 hane, 5 dk geçerli; adres başına saatlik tavan + 3 hatalı denemede **5 dk blok** (`429`).
  Yanlış/süresi dolmuş kod `401`, geçersiz adres `400 VALIDATION_ERROR`.
- Bayrak `Auth:Email:Enabled` kapalıyken iki uç da `400 EMAIL_LOGIN_DISABLED`. Mobilde düğme
  `--dart-define=EMAIL_LOGIN=true` (prod varsayılanı kapalı) ile çizilir — ikisi **birlikte** açılır.
- E-posta kimliği bir Google hesabına **otomatik bağlanmaz** (aynı adres olsa bile ayrı kimlik).
- Yasaklı / pasif / silinmiş hesap Google'la **aynı** cevapları alır (`403`).

### 4d. Misafir gezinme YOK (KARAR 3 — 3 Aralık 2026, istemci kararı)

Uygulama oturumsuz kullanıcıya **yalnız** giriş akışını ve hukuki metinleri (`/v1/legal/*`) açar.
⚠️ **Sunucu tarafında kontrat DEĞİŞMEDİ:** public uçlar anonim kalır (eski/test sürümleri ve
`/gizlilik` sayfası onlara dayanır). Sebep: misafir push alamıyordu (alıcılar kullanıcı tablosundan).

---

## 5. Sayfalama

Sayfalı uçlar `data` içinde şu zarfı döner (`PagedResult<T>`):
```json
{
  "items": [ /* ... */ ],
  "totalCount": 137,
  "pageSize": 20,
  "currentPage": 1,
  "totalPages": 7
}
```
- Query parametreleri: `?page=1&limit=20`.
- **Limit clamp'i:** public uçlarda en fazla **50**, admin uçlarında 200. Aşan değer sessizce sınıra çekilir (`items`/`pageSize` gerçek değeri raporlar).
- İstisna: `GET /v1/notifications` sayfalıdır AMA toplam okunmamış sayısı `data.unreadCount` olarak zarf İÇİNDE ek taşınır (meta değil).
  "Filtre-bağımsız" demek **`?unreadOnly=` ve sayfadan bağımsız** demektir — `unreadCount` her zaman kullanıcının
  tüm okunmamışlarını sayar. ⚠️ Ama 11.15c'den beri **"hedefi yaşayan" süzgecine tabidir** (bkz. §Bildirimler):
  liste ile sayaç aynı sorgudan türer, bu yüzden ayrışmaları mümkün değil.

---

## 6. Tarih / Saat

- Tüm tarih-saat alanları **UTC, ISO-8601** (`2026-07-25T09:12:33Z`). İstemci yerel saate (Europe/Istanbul, UTC+3) çevirmeli.
- Yalnız-saat alanları (ulaşım kalkış saatleri) `"HH:mm"` biçiminde string.
- Nöbetçi eczane "bugün" hesabı sunucuda Türkiye saatine göre yapılır.

---

## 7. Görsel / Dosya URL'leri

- Görsel URL'leri **göreli** döner: `"/uploads/<guid>_<ad>.png"`.
- **Kural:** istemci başına **API origin'ini ekler** → `http://localhost:5005/uploads/...`.
- Prod'da mutlak CDN/domain isteniyorsa sunucuda `FileStorage:BaseUrl` ayarlanır (ör. `https://cdn.kadirli.app`) → URL'ler mutlak döner; istemci kuralı bozulmaz (mutlaksa olduğu gibi kullan).
- Yükleme: `POST /v1/files/upload` (`multipart/form-data`, alan adı `file`), `[Authorize]`, ≤10 MB, jpeg/png/webp/**gif** (magic-byte doğrulanır; GIF 1 Ara 2026'da **additive** olarak eklendi — kapı artık panel ve haber aynasıyla ortak, `LocalFileStorageService`). Yanıt dosya kaydını (id + url) döner; id'ler ilgili create/update uçlarına verilir. Ret kodları değişmedi: `FILE_REQUIRED` · `FILE_TOO_LARGE` · `UNSUPPORTED_FILE_TYPE`. 📌 Diskteki dosya adı istemcinin verdiği addan **türetilmez** (beyaz liste + tespit edilen uzantı) — istemci URL'yi yanıttan okumalı, tahmin etmemeli.
- `/uploads/*` yalnız görsel uzantılarını servis eder (`.html`/`.svg`/`.txt` → **404**) ve `X-Content-Type-Options: nosniff` + `Content-Security-Policy: default-src 'none'; sandbox` taşır. API'nin her yanıtı ayrıca `X-Frame-Options: DENY` ve `Referrer-Policy: no-referrer` taşır (12.24d/B5).

---

## 8. Hız Limitleri (Rate Limiting)

| Kapsam | Limit | Uçlar |
|---|---|---|
| Global | 300/dk/IP | Tüm uçlar (varsayılan) |
| Auth | 5/dk/IP | **Kimlik denemesi:** `auth/login`, `auth/verify-otp` |
| Auth-signup | 30/dk/IP | `auth/social`, `auth/register` *(Y12, 1 Ara 2026 — aynı Wi-Fi / operatör CGNAT'ı arkasında toplu kayıt anı 429 yemesin)* |
| Auth-session | 60/dk/IP | `auth/refresh`, `auth/logout` *(Y12 — oturum yenileme artık kimlik denemesi kovasını paylaşmıyor)* |
| Public-write | 15/dk/IP | Anonim/hafif yazma: complaints/ads POST, track-phone/whatsapp, files/upload |

429'da `Retry-After` (saniye) header'ı döner. İstemci backoff uygulamalı.

---

## 9. CORS

Mobil **native istemci CORS kullanmaz** (bu bölüm yalnız Flutter WEB / tarayıcı hedefi içindir). İzinli origin'ler sunucuda `Cors:Origins`'ten okunur; liste boşsa hiçbir tarayıcı-origin'ine izin verilmez.

---

## 10. Public Uç Envanteri

> `[A]` = `Authorization: Bearer` gerekir. İşaretsiz = anonim. Tam istek/yanıt şeması için `docs/openapi.json`.

### Auth
- `POST /v1/auth/login`, `/verify-otp`, `/register`, `/refresh` — anonim
- `POST /v1/auth/social` — anonim *(Faz 12.7; oturum açmak için oturum istenemez)*
- `POST /v1/auth/email/request`, `POST /v1/auth/email/verify` — anonim *(3 Ara 2026, §4c; bayraklı)*
- `POST /v1/auth/logout` `[A]`

### Kullanıcı (me)
- `GET|PATCH|DELETE /v1/users/me` `[A]` (DELETE: yalnız Role=User)
- `GET /v1/users/me/ads` `[A]`, `GET /v1/users/me/favorites` `[A]`, `PATCH /v1/users/me/notifications` `[A]`
- `POST /v1/users/me/identities` `[A]`, `DELETE /v1/users/me/identities/{provider}` `[A]` *(Faz 12.7)*

### İlanlar (Ads)
- `GET /v1/ads`, `GET /v1/ads/{id}`, `GET /v1/ads/categories`, `GET /v1/ads/categories/{id}/properties` — anonim
  - ⚠️ **Faz 11.15c:** şemada (`openapi.json`) bir **`?status=`** parametresi görünür ama **public uçta YOK SAYILIR**
    (yalnız panelin onay kuyruğu içindir; `/v1/events`'teki `status` ile aynı durum). Public liste her zaman
    yalnız `approved` **ve süresi geçmemiş** ilanları döner. Mobil bu parametreyi **göndermemeli** — gönderirse
    hata almaz, sessizce yok sayılır ve yanlış beklenti oluşur.
- `POST /v1/ads` `[A]`, `PUT|DELETE /v1/ads/{id}` `[A]`, `POST /v1/ads/{id}/extend` `[A]`, `POST|DELETE /v1/ads/{id}/favorite` `[A]`
- `POST /v1/ads/{id}/track-phone`, `/track-whatsapp` — anonim (sayaç)

### Bildirimler
- `GET /v1/notifications` `[A]`, `PATCH /v1/notifications/{id}/read` `[A]`, `POST /v1/notifications/read-all` `[A]`, `POST /v1/notifications/fcm-token` `[A]`
- 🔑 **Faz 11.15c — "hedefi yaşayan" süzgeci (DAVRANIŞ DEĞİŞİKLİĞİ, mobilde görünür):**
  Hedefi artık **yayında olmayan** bildirim listede **hiç dönmez**. Bir bildirim şu üç durumda kaybolur:
  duyuru silinir · duyuru `draft`a çekilir · duyurunun `visibleUntil`'i geçer.
  **Neden:** aksi hâlde kullanıcı bildirimi görüyor, dokunuyor ve `GET /v1/announcements/{id}` `NOT_FOUND`
  döndüğü için boş sayfaya düşüyordu (canlı kanıtlı: silinen duyurunun 9 bildirimi ayakta kalmıştı).
  ⚠️ **`unreadCount` AYNI süzgeçten geçer** — rozet ile liste asla ayrışmaz.
  📌 Mobil tarafta yapılacak bir şey yok: liste kısalır, deep-link zaten çalışan hedeflere gider.
  📌 **3 Ara 2026:** vefat · etkinlik · kampanya da bildirim üretiyor (yayına çıktığında, kayıt başına
  **bir kez**, `relatedType` = `death` · `event` · `campaign` — mobilin deep-link eşlemesinde 11.13'ten beri
  vardı) ve üçünün de süzgeç dalı yazıldı: kampanya **süresi bitince**, vefat/etkinlik **yayından kalkınca**
  bildirim listeden düşer. Tercih eksenleri: `deaths` · `events` · `campaigns`
  (`PATCH /v1/users/me/notifications`). ⚠️ `pharmacy` ve `ads` alanları DTO'da **durur** ama arkalarında
  gönderim **yok** — mobil onları çizmiyor.

### Duyurular / Kesintiler
- `GET /v1/announcements` (sayfalı, `?typeId=`, **`?sort=created_desc|created_asc|title_asc|title_desc`** — 11.18, varsayılan `created_desc`, bilinmeyen değer varsayılana düşer), `GET /v1/announcements/types`, `GET /v1/announcements/{id}` (⚠️ 200+success:false quirk)
- `POST /v1/announcements/{id}/view`, `/click` — anonim (sayaç)
- `GET /v1/power-outages`, `GET /v1/power-outages/{id}`
  - ⚠️ **Sayfasız, düz dizi** (görünmez sözleşme #1) — Faz 12.3'te alan eklendi, **şekil değişmedi**.
  - 🆕 **Faz 12.3 (additive):** `neighborhoodId` (Guid?), `areaDetail` (string?), `announcementId` (Guid?).
  - 🔴 `neighborhood` alanı **aynen duruyor ve adı değişmedi**, ama artık `neighborhoodId`
    doluyken **sözlükten türetiliyor**: değer `neighborhoods.name` ile birebir aynıdır.
    Eski sürümler etkilenmez — üstelik ad üzerinden yaptıkları eşleşme artık yazım farkı
    olmadığı için **daha güvenilir** çalışır ("Cengiz Topel Mahallesi" → "Cengiz Topel").
    FK'sı olmayan (12.3 öncesinden kalan, geri doldurmada eşleşmemiş) kayıtlarda alan hâlâ
    serbest metindir ve `neighborhoodId` **`null`** gelir.
  - `areaDetail` = mahallenin hangi kısmı ("Atatürk Caddesi ve çevresi"). Önce mahalle
    metnine sıkıştırılıyordu; ayrılmasının sebebi sözlük eşleşmesini mümkün kılmaktı.
  - `announcementId` dolu ⇒ bu kesinti için **bildirim gönderilmiş**. Kesinti bildirimi ayrı
    bir tür değil, **bir duyurudur**: push `data.relatedType` yine **`announcement`** taşır ve
    deep-link `/duyurular/:id`'ye gider → **mobilde değişiklik gerekmez**, mağazadaki eski
    sürümler de kesinti bildirimini alır (görünmez sözleşme #18 korunur).
  - ⚠️ Kesinti silinirse duyurusu ve **onun bildirimleri de silinir** (#24'ün uzantısı).

### Etkinlik / Kampanya / İşletme
- `GET /v1/events` (sayfalı; `?search=` başlık+mekan, `?categoryId=`, `?startDate=`/`?endDate=` (`yyyy-MM-dd`, gün dahil), `?isFree=`, **`?sort=date_asc|date_desc|title_asc|title_desc`** — varsayılan `date_desc`, bilinmeyen değer varsayılana düşer; `title_*` Faz 11.18'de panel sütun sıralaması için eklendi). ⚠️ **Yalnız `approved` döner** (`status` parametresi public uçta yok sayılır); `eventDate` "TR günü 00:00 UTC", `eventTime` ayrı `"HH:mm:ss"` alanı → **saat dilimi kaydırılmaz**.
- `GET /v1/events/{id}`, `/events/categories` (sayfasız `{id,name,slug}` listesi), `/events/calendar?year=&month=` (sayfasız, o ayın onaylı etkinlikleri — ince DTO)
- **Faz 12.4 — konum (additive, hem listede hem detayda):** `districtId` · `districtName` ("Kadirli", "Merkez") · `provinceName` ("Osmaniye", "Adana") · **`locationLabel`** — kullanıcıya gösterilecek **hazır** metin: `"Kadirli"` · `"Osmaniye / Merkez"` · `"Adana"`.
  🔴 **Etiketi istemci kurmaz**, sunucuda tek yerde üretilir (`DistrictLabel`); ayrı kurulsaydı panel ile mobil aynı etkinliği farklı yazardı ve kimse hata almazdı (görünmez sözleşme #43). Konumu bilinmeyen kayıtta dördü de `null` — istemci rozeti **hiç çizmez**.
  `isLocal` alanı 10.x'ten beri vardı ama panel hiç yazmıyordu (her kayıtta `false`); 12.4'ten beri **türetiliyor**: "ilçesi Kadirli mi" (#44). Alan adı ve tipi **değişmedi** → eski sürümler kırılmaz, yalnız değer artık doğru.
- **Faz 12.4 — konum süzgeçleri:** `?districtId=` (tek ilçe) · **`?locationScope=local|province|nearby|away`** · `?onlyLocal=true|false` (kısayol, aynı enum'a çevrilir).
  `local` = Kadirli · `province` = Osmaniye'nin tamamı (Kadirli dâhil) · `nearby` = **Osmaniye dışı** · `away` = Kadirli dışı.
  🔴 **"Çevre iller" bir SUNUCU tanımıdır** — istemci yalnız `nearby` der, kümeyi kendisi hesaplamaz: sözlüğe yarın eklenen bir Osmaniye ilçesini eski sürümler çevre il sayardı. ⚠️ Bilinmeyen değer **varsayılana düşer** (liste boşalmaz, 400 gelmez).
- `GET /v1/campaigns` (sayfalı; `?search=` kampanya başlığı + işletme adı, **`?sort=created_desc|created_asc|title_asc|title_desc|end_asc|end_desc`** — 11.18, varsayılan `created_desc`). ⚠️ Public uç **yalnız onaylı VE tarihi geçerli** kampanyaları döner (`OnlyActive` sabit) → süresi dolan kampanya listede de detayda da yok (`{id}` **404**). ⚠️ `discountCode` gövdede geliyor ama mobil onu göstermez; kod `view-code` ile açılır (sayaç esnafın ölçümü).
- `GET /v1/campaigns/{id}`; `POST /v1/campaigns/{id}/view-code` `[A]` → `{code, viewedAt}`; aynı kullanıcı ikinci kez isterse **aynı kayıt** döner (sayaç artmaz), **kodsuz kampanyada 400 VALIDATION_ERROR**

### Vefat / Eczane / Taksi / Mekan / Rehber / Ulaşım
- `GET /v1/deaths` (**`?sort=funeral_desc|funeral_asc|name_asc|name_desc`** — 11.18, varsayılan `funeral_desc`), `/deaths/{id}`, `/deaths/cemeteries`, `/deaths/mosques`. ~~`POST /v1/deaths`~~ **KALDIRILDI** (Y21 / KARAR 2, 1 Ara 2026): vefat ilanını yalnız yönetim yayınlar (`POST /v1/admin/deaths`, doğrudan onaylı). Mağazada bu ucu kullanan sürüm hiç olmadığı için kontrat açısından **kırıcı değil**; istek artık **405** döner
- `GET /v1/pharmacies`, `/pharmacies/{id}`, `/pharmacies/on-duty?date=`, `/pharmacies/schedule?year=&month=`
- `GET /v1/taxis/drivers`, `/taxis/drivers/{id}`; `POST /v1/taxis/drivers/{id}/call` `[A]` (telefon döner)
  - ⚠️ Arama parametresi **`searchTerm`** (diğer modüllerde `search`) — ad **ve plakada** arar; yanlış ad sessizce yok sayılır.
- `GET /v1/places`, `/places/categories` (11.11'de eklendi — `{id,name,slug}`), `/places/{id}`
  - ⚠️ `place.amenities` DB'de `jsonb` ama DTO'da `string` → yanıtta **JSON içeren metin** gelir (`"{\"WC\":true,\"Wi-Fi\":false}"`), nesne değil. Anahtarda **olmayan** olanak "belirtilmemiş" demektir, "yok" değil.
  - ⚠️ Liste **ada göre** sıralı (başka sıralama seçeneği yok); arama yalnız **adda** koşar.
- `GET /v1/guide/categories`, `/guide/categories/{id}`, `/guide/items`, `/guide/items/{id}`
- `GET /v1/transport/intercity-routes`, `/transport/intracity-routes` — **sayfalı**; yalnız aktif hatlar (ve şehirlerarasında yalnız aktif seferler)
  - ⚠️ Arama parametresi **`searchTerm`** (taksi gibi; `search` sessizce yok sayılır). Şehirlerarası: hedef + firma; şehir içi: hat adı + numara.
  - ⚠️ **Detay ucu YOK** — kalkış saatleri (`schedules[].departureTime`) ve duraklar (`stops[]`, `stopOrder` sıralı) **liste gövdesinde** gelir.
  - ⚠️ Saat biçimleri **farklı**: şehirlerarası `departureTime` **`"07:00"`**, şehir içi `firstDeparture`/`lastDeparture` `TimeSpan` → **`"06:30:00"`**. İkisi de **tarihsiz duvar saati** → saat dilimi kaydırılmaz.
  - 🆕 **Faz 11.17 (additive):** `schedules[].isActive` eklendi. Bu uçta **her zaman `true`**'dur
    (liste sorgusu zaten yalnız aktif seferleri döndürür); alan panelin tek-kayıt sorgusu için var,
    orada pasif seferler de dönüp bu bayrakla işaretleniyor. **Mobil bu alanı okumak zorunda değil.**
  - 📌 **Faz 11.17'de bu hatlar panelden yönetilebilir oldu** (şehirlerarası hat + kalkış saati +
    şehir içi durak). Uç davranışı **değişmedi**; yalnız içeriğin kaynağı artık `psql` değil panel.
  - 🆕 **Faz 12.5 (additive) — şehirlerarası hatta beş, sefere iki yeni alan:**

    | Alan | Tip | Not |
    |---|---|---|
    | `vehicleType` | `"bus"` \| `"minibus"` | 12.5 öncesi satırlar **`"bus"`** ile göç etti. Türkçe karşılığı istemcide üretilir. |
    | `departurePointId` | `guid?` | `null` = kalkış noktası **girilmemiş** (12.5 öncesinden kalma). |
    | `departurePointName` | `string?` | Sözlükten gelir, hatta yazılmaz. |
    | `departurePointAddress` | `string?` | Koordinat yoksa harita araması bununla yapılır. |
    | `departurePointLatitude` / `…Longitude` | `decimal?` | Mobildeki "Yol tarifi" butonunun kaynağı (12.6). |
    | `schedules[].days` | `["mon","tue","wed","thu","fri","sat","sun"]` | Sefer hangi günler çalışıyor; sıra **Pazartesi'den** başlar. |
    | `schedules[].runsDaily` | `bool` | "7 günün hepsi" kısayolu; 12.5 öncesi seferlerde **`true`**. |

    🔴 **Uç seferleri günlere göre ELEMEZ**, yalnız bildirir. Mağazadaki eski sürümler `days`'i
    tanımadığı için Pazar günü de tüm saatleri gösterir — bu **bugünkü doğruluk seviyesinin
    aynısıdır, regresyon değildir**. Sunucuda elenseydi eski sürümler için liste *sebepsiz*
    boşalırdı.
    ⚠️ `days` kodları **kontrattır**: değişirlerse eski sürümler günü tanımaz. Kod ↔ bit
    dönüşümünün tek sahibi sunucudaki `OperatingDays` (Pazartesi=1 … Pazar=64) —
    .NET `DayOfWeek` **Pazar=0**'dan başladığı için istemcide ikinci bir eşleme yazılırsa
    **"Salı seferi Pazartesi görünür"** ve kimse hata almaz.
  - 🆕 **Faz 12.5: `?vehicleType=bus|minibus` süzgeci.** ⚠️ Bilinmeyen değer **süzmez**
    (400 gelmez, liste boşalmaz) — 12.4'te `locationScope` için verilen aynı karar.
  - ⚠️ **Kalkış noktasının public sözlük ucu YOK** (ilçelerdeki karar): hattın ihtiyacı olan
    ad/adres/koordinat zaten hat gövdesinde geliyor.
  - 🆕 **Faz 12.6 — istemci tarafı (sunucuda değişiklik YOK).** 12.5'in alanları artık mobilde
    okunuyor: araç rozeti + `?vehicleType` süzgeci, kalkış noktası + "Yol tarifi", gün rozetleri
    ve **günü hesaba katan "sıradaki sefer"**.
    - 🔴 **`days` boş ya da hiç gelmemişse istemci "HER GÜN" varsayar** (`OperatingDays.fromCodes`).
      "Hiçbir gün" saymak, 12.5 öncesi kayıtları (alan yok) ve tanınmayan kod taşıyan kayıtları
      ekrandan **sessizce silerdi** — sunucunun `runsDaily` varsayılanı zaten `true`. Şüphede
      kalınca **göstermek** doğru yön; uç de zaten elemiyor.
    - 🔴 **İstemci de günlere göre ELEMİYOR:** hafta içi seferi Pazar günü de listede duruyor,
      yalnız rozeti soluk ve "sıradaki sefer" onu atlıyor. Süzseydi bir hafta içi hattının kartı
      Pazar günü **boş** görünürdü.
    - ⚠️ Gün ↔ bit dönüşümünün **mobildeki tek sahibi** `features/transport/application/operating_days.dart`.
      Dart'ın `DateTime.weekday`'i Pazartesi=1 … Pazar=7 olduğu için maskeyle *tesadüfen* hizalı —
      tam bu yüzden `1 << weekday` gibi bir ikinci eşleme derlenir, çalışır ve **günü bir kaydırır**.
    - ⚠️ Araç süzgecinde istemci **üç** seçenek sunuyor (`Tümü` / `bus` / `minibus`); "Tümü"de
      parametre **hiç gönderilmiyor**. İkili bir süzgeç olsaydı sunucuya yarın eklenecek üçüncü
      bir tip mağazadaki eski sürümlerde **hiçbir süzgeçte görünmezdi**.

### Haberler (Faz 12.12)

> 🔑 **Mobil WordPress'e ASLA bağlanmaz.** Zincir tek yönlü:
> `WordPress → (Hangfire senkron, 15 dk) → bizim Postgres → /v1/news → mobil`.
> Kaynağa bağlansaydık override, kategori görünürlüğü, bildirim, arama ve önbellek imkânsız
> olurdu; üstelik uygulama **başka birinin çalışma süresine** bağımlı olurdu.

- `GET /v1/news` — **sayfalı** (`{items,totalCount,pageSize,currentPage,totalPages}`).
  Süzgeçler: `?search=` (başlık + gövde metni; ⚠️ **`search`**, `searchTerm` değil — #4) ·
  `?categoryId=` · `?featured=true|false`. Varsayılan sıralama **`publishedAt desc`** (+ `ThenBy(Id)`).
  - ⚠️ **`search` en az 2 karakter** ister; altındaki değer **süzgeci hiç uygulamaz** (400 değil —
    §5: bir yazım hatası listeyi boşaltmaz).
  - ➕ **Faz 12.13 (additive):** `?featured=false` artık **"öne çıkmayanlar"** demek. 12.12'de
    sessizce yok sayılıyordu, yani süzdüğünü sanan çağıran **tüm listeyi** alıyordu. Eski
    sürümler bu parametreyi hiç göndermiyor → kırıcı değil.
- `GET /v1/news/{id}` — bulunamayan/gizlenen kayıt **404**.
- `GET /v1/news/categories` — sayfasız; `{id,name,slug,articleCount,showInFilterStrip,displayOrder}`.

**DTO alanları:** `id · title · excerpt · contentHtml · imageUrl · imageWidth · imageHeight ·
sourceUrl · publishedAt · modifiedAt · readingMinutes · isFeatured · categories[{id,name,slug}]`

- 🔴 **`contentHtml` YALNIZ detayda dolu, listede `null`.** 27k kayıtlık bir modülde sayfa
  başına 20 gövde taşımak hiç okunmayacak ~40 KB demek. Liste kartı `excerpt` kullanır.
- 🔴 **`title`/`excerpt`/`imageUrl` "etkin" değerdir**: yönetici bir override yazdıysa o, yoksa
  kaynağınki. **İstemci iki alanı birleştirmez** — birleştirseydi mağazadaki eski sürümler
  panel düzeltmesini hiç görmezdi.
- `imageUrl` **göreli**dir (`/uploads/…`, görünmez sözleşme #9): kapak görseli kaynaktan
  **indirilip aynalanır**. Kaynak görselinin `full` boyutu bile **650×368** (40 haberin 39'unda
  ölçüldü) → istemci "büyük görsel" beklememeli; yöneticinin koyduğu kapak varsa `imageWidth`/
  `imageHeight` **`null`** gelir (boyutu istemci ölçer).
- `contentHtml` **alım anında sunucuda temizlenmiştir** (beyaz liste:
  `p br strong em a figure figcaption img ul ol li blockquote h2 h3 h4`) → istemci **ikinci bir
  beyaz liste yazmaz**. ⚠️ Metin arası görseller **aynalanmaz** (hotlink; %9'u süreli `fbcdn`
  linki) → açılmayanı **zarifçe gizle**.
- `readingMinutes` sunucuda üretilir (200 kelime/dk, en az 1) — istemcide hesaplanmaz; liste
  ucu gövdeyi zaten taşımıyor.
- **Görünürlük:** arşivlenmemiş **ve** kaynağı yayında (`gone` değil) **ve** dışlanmış
  kategorisi olmayan kayıtlar. `articleCount` kaynağınki değil, **bizde görünen** sayıdır.

**İstemcinin bu uçları nasıl kullandığı (Faz 12.14):**

- Liste `?search=` · `?categoryId=` **tek filtre nesnesinde** taşınır (`NewsFilter`) —
  ayrı tutulsalardı şeride dokunmak aramayı sessizce düşürürdü.
- 🔴 **İstemci 2 karakterin altında `search` GÖNDERMEZ.** Sunucu o değeri süzgeç
  uygulamadan yok sayıyor (400 değil); istemci yine de gönderseydi kullanıcı **tüm listeyi**
  görüp süzülmüş sanırdı. Ekran o durumda "sonuç yok" değil *"Arama için en az 2 harf yazın"* der.
- **Manşet** şeridi `?featured=true` ile ayrı bir çağrıdır ve yalnız **süzgeçsiz** listede
  çizilir; alınamazsa **sessizce hiç çizilmez** (ana liste aynı haberleri zaten taşıyor).
- **"Bu kategoriden"** (detay altı) yeni bir uç değil, `?categoryId=` ile aynı sorgudur;
  okunan haber istemcide **elenir** ve bu yüzden tavandan **bir fazlası** istenir.
- 🔴 **`contentHtml` istemcide İKİNCİ KEZ TEMİZLENMEZ** — temizliğin tek sahibi sunucu
  (§7 madde 61). İstemci yalnız stil verir; `<a>` `url_launcher`'a bağlıdır, `<img>`
  önbelleklenir ve **açılmazsa hiç yer kaplamaz** (metin arası görseller aynalanmıyor).
- Kategori sayacı **0 olan** kategori de şeritte durur: sayı bir anlık görüntüdür ve
  sunucunun döndürdüğü bir kategoriyi istemcinin gizlemesi "şüphede kalınca gizle" olurdu.
- 📌 **"Kaydedilenler" tümüyle istemci tarafıdır** (uç yok, `SharedPreferences`): kaydın
  bir **anlık görüntüsü** saklanır, böylece kaynakta yayından kalkan haberde bile başlık ve
  "Kaynakta oku" elde kalır (§7 madde 62). ⚠️ **12.23'ten beri liste cihaz değiştirince de
  gitmiyor** (Android yedeklemesi kapatıldı, §7 madde 86) — *"tek cihaza bağlıdır"* sınırı
  artık yalnız yazılı değil, **uygulanıyor**. Sunucu tarafını etkilemez: uç yok.

### Hukuki metinler / KVKK rızası (Faz 12.16)

> 🔑 **Modelin merkezinde SÜRÜM var, "onaylandı" bayrağı değil.** Metin panelden
> değiştirilebildiği için rıza kaydı, metnin **hangi hâline** verildiğini bilmek zorunda;
> aksi hâlde elimizde *"5.000 kişi onayladı"* diyen bir kayıt kalır ve **o metin artık
> ortada olmaz**.

- `GET /v1/legal/documents` — **anonim**. Yayında olan belgeler, **metinleriyle birlikte**
  (ikinci bir istek gerekmesin diye). `?registrationOnly=true` → yalnız kayıt ekranında
  sorulacaklar (varsayılan `false`: ayarlar ekranı hepsini okuyabilmeli).
  - Alanlar: `id` · `type` · `title` · **`versionId`** · `versionNumber` · `summary` ·
    `body` (HTML) · `isMandatory` · `showAtRegistration` · `sortOrder` · `effectiveFrom` ·
    `requiresReconsent`.
  - 🔴 **`versionId` rızanın bağlanacağı kimliktir** (§7 madde 71) — istemci onu geri gönderir.
  - ⚠️ **Yayında sürümü olmayan belge listede HİÇ görünmez** (taslak da, pasif de).
  - ⚠️ Uç **önbelleklenmiyor** (bilinçli): önbellek burada "yürürlükten kalkmış metne rıza"
    üretirdi.
- `GET /v1/legal/documents/{type}` — **anonim**, tek belge. `type` değerleri **kontrattır**:
  `kvkk_aydinlatma` · `acik_riza` · `kullanim_kosullari` · `gizlilik_politikasi` ·
  `ticari_ileti`. ⚠️ Tanınmayan tür **varsayılana düşmez**, **404** olur.
- `GET /v1/legal/versions/{versionId}` — **anonim** (Faz 12.17 eki): **belirli bir sürümün**
  metni, yani *"ben neyi onaylamıştım?"*.
  - Alanlar: `id` · `documentType` · `documentTitle` · `versionNumber` · `summary` ·
    `body` (HTML) · `effectiveFrom` · `publishedAt` · **`isLive`** · `supersededAt`.
  - 🔑 **Neden var:** rıza sürüme bağlı (§7 madde 71) ve `GET /v1/users/me/consents`
    `consentedVersionId`'yi söylüyor — ama 12.17 öncesinde o kimlikten **metne** giden bir yol
    **yoktu**: yeni sürüm yayınlandığı an vatandaş kabul ettiği metni bir daha göremiyordu.
  - 🔴 **Taslak sürüm 404** (`publishedAt == null`); **yürürlükten kalkmış sürüm DÖNER**
    (`isLive: false` + `supersededAt` dolu) — ucun bütün amacı zaten eski metni okuyabilmek.
  - ⚠️ Belgenin `isActive`'ine **bakılmaz** (kardeş uçların tersi): kanıt, yöneticinin bir
    panel anahtarıyla kaybolamamalı.
  - ⚠️ `isLive` **veriyle gelir**; istemci onu `supersededAt`'ten türetmez (§7 madde 77).
- `POST /v1/auth/register` — gövdeye **additive** `consents: [{versionId, granted}]` eklendi.
  - 🔴 Zorunlu belgelerin **hepsi** `granted=true` gelmeden kayıt **tamamlanmaz**:
    **400 `MISSING_CONSENT`** ve mesaj **hangi belgenin** eksik olduğunu **söyler**.
  - ⚠️ `granted=false` da **kaydedilir** — *"sormadık"* ile *"sorduk, hayır dedi"* farklıdır.
  - ⚠️ Yayında **olmayan** bir `versionId` gönderilirse o karar **yok sayılır** (ve zorunluysa
    kayıt reddedilir): kullanıcı formu doldururken yeni sürüm yayınlandıysa ekranı tazelemeli.
  - ⚠️ Zorunluluğun kendisi bir **yapılandırma kapısına** bağlı (`Legal:RequireConsentAtRegistration`,
    varsayılan `true`) — ama kapı açıkken bile *yayında sürümü olan zorunlu bir belge* yoksa
    davranış **birebir eskisi gibidir** (taze kurulumda metin seed edilmez).
  - 🔴 Kayıt bağlamı (**IP · tarayıcı**) **sunucuda** doldurulur; gövdeden geleni **ezer**.
- `GET /v1/users/me/consents` — yayında olan **her** belge + kullanıcının kararı.
  Alanlar: `type` · `title` · `isMandatory` · `currentVersionId` · `currentVersionNumber` ·
  `consentedVersionId` (hiç karar vermemişse **`null`**) · `consentedVersionNumber` ·
  `granted` · `decidedAt` · `revokedAt` · **`needsReconsent`** (sunucuda türetilir).
  - ⚠️ Hiç sorulmamış izinler de listede **durur** — yoksa kullanıcı onları verecek bir yol bulamaz.
- `POST /v1/users/me/consents` — `{consents: [{versionId, granted}], isReconsent?: bool}`.
  - 🔴 **Zorunlu rıza buradan geri ALINAMAZ**: `MANDATORY_CONSENT` döner ve mesaj karşılığın
    **hesap silme** (`DELETE /v1/users/me`) olduğunu söyler.
  - ⚠️ Kaynak (`registration`/`settings`/`reconsent`) **sunucuda** sabitlenir.

### Şikayet / Dosya / Lookup
- `POST /v1/complaints` — **anonim gönderim açık**; oturum varsa sunucu `user_id` claim'ini kendisi bağlar (istemci kullanıcı kimliği yollamaz). Yanıt: oluşan kaydın **Guid**'i. Gövde: `{subject, message, type?, relatedModule?, relatedId?}`.
  - ⚠️ **Sunucuda doğrulayıcı YOK** → zorunlu alan denetimi istemcide.
  - ⚠️ `type` **serbest metin** (sözlük ucu yok). Mobilin kullandığı değerler: `complaint | request | suggestion | content | app | other`; tanınmayan değer ham gösterilir.
- `GET /v1/complaints/my` `[A]` — sayfalı, **filtre parametresi yok**. ⚠️ Anonim gönderimlerde `user_id` NULL kaldığı için **hiçbir kullanıcının listesinde görünmez**. `status`: `pending | in_progress | resolved | rejected` (panelin kullandığı sabitler); `adminNotes` = kullanıcıya dönen **yanıt**.
- `POST /v1/files/upload` `[A]`, `DELETE /v1/files/{id}` `[A]`
- `GET /v1/neighborhoods`

---


### Uygulama sürüm kapısı (Play 🚀 0 / Y10 — 1 Aralık 2026)

- `GET /v1/app/version` — **anonim** (oturum açılamayacak kadar eski sürümde de çalışmalı).

```json
{ "success": true, "data": {
    "android": { "minSupportedBuild": 0, "storeUrl": "https://play.google.com/store/apps/details?id=app.kadirli" },
    "ios":     { "minSupportedBuild": 0, "storeUrl": null } } }
```

- İstemci kendi **build numarası** (`pubspec` `+N`) `minSupportedBuild`'den **küçükse** bloklayan *"Güncelleme gerekli"*
  ekranını gösterir; `storeUrl` `null` ise buton çizilmez.
- 🔴 **Fail-open:** uç erişilemezse, şekil tanınmazsa ya da build okunamazsa istemci **engellemez**.
- `0` = kimse engellenmez (varsayılan). Değer **yapılandırmadadır** (`AppVersion:{Android,Ios}:MinSupportedBuild`), panelde değil.
- Kontrat additive: `minSupportedBuild`'in anlamı değişmez; alan eklenebilir.

## Hata bildirimi (Faz 12.1)

- `POST /v1/client-errors` — **anonim serbest**, `public-write` hız sınırına tabi (15/dk/IP).
  Gövde: `{code, message, level?, stackTrace?, path?, appVersion?, platform?, osVersion?}`.
  Yanıt her zaman **`202 Accepted`** + `{accepted: bool}`.

  🔑 **`source` alanı YOKTUR ve gönderilmemelidir** — sunucuda `mobile` olarak sabitlenir.
  İstemci `api` diyebilseydi kendi çökmesini sunucu hatası gibi gösterirdi.
  Aynı sebeple `traceId`, IP ve kullanıcı kimliği de gövdeden değil **bağlamdan** alınır
  (oturum varsa JWT'den).

  ⚠️ **Neden anonim:** çökme çoğu zaman oturum açılmadan önce olur (açılış ekranı, giriş
  akışı); `[Authorize]` konsaydı raporlanamayan hatalar tam da en kritik olanlar olurdu.

  ⚠️ **Tavanlar aşılırsa istek REDDEDİLİR, kırpılmaz:** `message` 2.000, `stackTrace` 16.000
  karakter. Sunucu kırpsaydı kesilen yığın farklı bir parmak izi üretir ve aynı hata iki ayrı
  kayda düşerdi (tekilleştirme sessizce bozulur). İstemci kendi tarafında kırpar.

  ⚠️ **İstemci bu ucu yeniden DENEMEZ** (`retry: apiRetry` bilinçli olarak yok) ve yanıtı
  beklemez: hata raporu yeniden denenirse zaten sorunlu olan sistem daha çok yorulur.
  Yanıtın `202` olması da bundan — istemci raporun akıbetiyle ilgilenmemeli.

  📌 Sunucu aynı hatayı **parmak izine göre tekilleştirir**: aynı çökme yüz kez gönderilse
  bile panelde tek satır, adet 100 olur. İstemcinin kusursuz bir kuyruk tutması gerekmez.

## 11. Görünürlük Kuralları (mobilin bilmesi gerekenler)

- Public listelerde yalnız **onaylı/aktif + süresi geçmemiş** kayıtlar döner. Pending/pasif/süresi geçmiş kayıt public'e **404** (varlık sızıntısı yok).
- Kullanıcı kendi ilanını `GET /v1/users/me/ads` ile her statüde görür (pending/rejected dahil; `rejectedReason` red gerekçesini taşır).
- Kullanıcı düzenlemesi (`PUT /v1/ads/{id}`) ilanı **yeniden moderasyona** düşürür (status=pending).
