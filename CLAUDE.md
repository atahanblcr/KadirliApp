# KadirliApp — 30 saniyelik giriş

**Ne bu proje?** Kadirli (Osmaniye) için şehir uygulaması: duyurular, nöbetçi eczane,
ilanlar, vefat, etkinlik, kampanya, taksi, ulaşım, elektrik kesintisi, şehir rehberi,
mekanlar, şikayet/istek. Üç parça: **.NET 8 API** + **Razor admin paneli** + **Flutter mobil**.

**Durum:** **Faz 11 bitti.** Backend + panel + mobil ayakta: 13 mobil modülün tamamı gerçek,
push canlı, golden + erişilebilirlik testleri var; panel gerçek bir yönetim paneli
(denetim izi · çöp kutusu · toplu işlem · sütun sıralaması · CSV dışa aktarma · global arama)
ve güvenlik kapanışı yapılmış (oturum iptali · zorunlu parola değişimi · parola politikası ·
hesap kilidi). Yayın hazırlığının Apple gerektirmeyen kısmı tamam.

**Şimdi Faz 12** — gözlem, alan modeli ve giriş kolaylığı (+ plan dışı **Haberler** bloğu,
12.12–12.15 — **kapandı**); **hepsi additive**
(hiçbir DTO alanı silinmiyor, hiçbir tablo düşürülmüyor). **12.1 bitti:** hata günlüğü modülü
(`ErrorLogsAdmin`). **12.2 bitti:** şüpheli giriş günlüğü — "kim, nereden, ne zaman girmeye
çalıştı?" artık panelden görülüyor (`LoginAttemptsAdmin`), `super_admin`'e kısılmış e-posta
uyarısı gidiyor, `ForwardedHeaders` kuruldu ve `StaffAdmin` izin tutarsızlığı düzeltildi.
**12.2b bitti:** bildirim teslim panosu — "duyuruyu yayınladım, gitti mi?" artık panelde
(`PushCampaignsAdmin`), duyuru oluşturmadan **tek seferlik push** atılabiliyor ve hedefleme
tek sahibe (`INotificationDispatcher`) çekildi.
**12.3 bitti:** kesinti artık sözlükteki mahalleye bağlı (`neighborhood_id` + `area_detail`,
idempotent geri doldurma) ve **kendiliğinden bildirim gönderiyor** — kesinti bildirimi bir
*duyurudur*, yani mobilde tek satır değişmeden mağazadaki eski sürümler de alıyor.
Ayrıca **12.2'den devralınan mobil çökmenin kök nedeni bulundu ve kilitlendi**
(kabuk rotasına `push` → mükerrer sayfa anahtarı; tek sahip `core/router/app_nav.dart`).
**12.4 bitti:** etkinlik artık sözlükteki bir **ilçeye** bağlı (`districts` + `Event.DistrictId`,
idempotent geri doldurma); `IsLocal` o bağdan **türetiliyor** ve `locationLabel` **sunucuda tek
yerde** üretiliyor. Mobilde kartta konum rozeti + **Kadirli · Osmaniye · Çevre iller** şeridi var —
"çevre iller" bir *sunucu* tanımı, istemci yalnız `?locationScope=nearby` diyor.
**12.5 bitti:** ulaşım alan modeli — hat artık bir **araç tipine** (`bus`/`minibus`) ve sözlükteki
bir **kalkış noktasına** bağlı, sefer de **hangi günler çalıştığını** söylüyor
(`OperatingDays`, Pazartesi=1 … Pazar=64). 🔴 Uç seferleri günlere göre **elemiyor**, yalnız
bildiriyor — mağazadaki eski sürümler için liste sebepsiz boşalmasın diye; migration mevcut
satırlara `bus` + `127` yazdı, yani **davranış birebir korundu**.
**12.6 bitti:** 12.5'in mobil karşılığı — liste **Tümü / Otobüs / Minibüs** olarak (sunucuda)
süzülüyor, kartta kalkış noktası + **"Yol tarifi"**, saatlerin altında **gün rozeti** var ve
"sıradaki sefer" **haftanın gününü** hesaba katıyor ("Bugün sefer yok · Cmt 06:30").
🔴 İstemci de seferleri günlere göre **elemiyor** ve `days` boş/eksikse **"her gün"** sayıyor —
ikisi de "12.5 öncesi kaydı sessizce gizleme" kuralının sonucu. Gün ↔ bit dönüşümünün mobildeki
tek sahibi `features/transport/application/operating_days.dart`.
**12.9 bitti (12.7/12.8'den ÖNCE — bilinçli sıra değişikliği):** panelin dört CDN bağımlılığı
yerelleştirildi ve **nonce'lu CSP** kuruldu. Panel artık **internetsiz çalışıyor**; en işlevsel
kazanç harita seçici — `unpkg` erişilemediğinde **10 formda** yönetici boş bir kutu görüyor ve
**hiçbir hata mesajı çıkmıyordu**. 🔴 Bedeli `script-src`'ta `'unsafe-inline'` **açmamak** oldu:
nonce yalnız `<script>` bloklarını kapsadığı için **47 satır içi `on*=` işleyicisi** delege
dinleyicilere taşındı (`wwwroot/js/panel.js`). Tailwind derleniyor (`npm run build`), çıktı
**commit ediliyor** ve CI sürüklenmeyi denetliyor. ⚠️ `tailwind.config.js`'in `content` listesi
`Views/**` ile sınırlı **değil** — rozet renkleri üç `.cs` dosyasında yaşıyor.
**12.10 bitti:** moderasyon geçişinin **tek sahibi** — bir kaydın durumunu değiştirmenin tek
yolu artık Onayla/Reddet(/Arşivle). Panelin **Düzenle formundaki durum menüsü** ikinci bir
yoldu ve **üç kuralı birden** atlıyordu, üçü de sessizce: iş kuralı (süresi dolmuş ilan
"onaylanıp" mobilde hiç görünmüyordu), **yetki** (`Edit` → `update` iznine düştüğü için yalnız
düzenleme yetkisi olan moderatör moderasyon kararı verebiliyordu) ve **denetim izi** (karar ya
hiç ya da `update` olarak düşüyordu). Kapı `ModerationStatusGuard`'da.
**12.11 bitti:** 12.10'un korumasının **kendisi delik çıktı** — dış analiz (Gemini) "anemik domain
bir tercih değil, zafiyet" dedi; kanıtı bayattı (alıntıladığı hata 12.10'da düzeltilmişti) ama
**iddiası doğruydu** ve denetim somut deliği buldu: `ExtendMyAdCommand` ham `ad.Status = "approved"`
yazıyordu ve 12.10'un yapısal testi onu **hiç taramıyordu** (test modül listesini türetiyor ama
taradığı **dosya adı desenini** elle tutuyordu → 12.9'un dersinin birebir tekrarı). Hasar yoktu,
**koruma tesadüfen çalışıyordu.** Çözüm testi genişletmek değil, korumayı taramanın erişemeyeceği
yere taşımak oldu: moderasyon alanları dört varlıkta **`init`**, geçişler **varlığın metotlarında**
(`Ad.Approve/Reject/Resubmit/Extend` · `Campaign` · `DeathNotice` · `Event`). `entity.Status = …`
artık **CS8852 derleme hatası**. 🔴 Kapsam bilinçli olarak dar: bu **genel bir "zengin domain"
kararı değil** — 50 varlık dokunulmadı, yalnız canlı hasar üretmiş tek değişmez kapatıldı.
🔴 Alan **DTO'dan silinmedi** (§5) ama **sessizce de yutulmuyor**: farklı değer gelirse komut
**reddedip sebebini söylüyor**. ➕ Vefatta durum menüsü aynı zamanda **reddetmenin ve
arşivlemenin tek yoluydu** → iki komut plan dışı olarak **yazıldı** (yoksa hata düzeltilirken
iki işlev silinirdi).
**12.12 bitti (plan dışı blok — kullanıcı isteği): Haberler modülünün alım çekirdeği.**
`silagazetesi.com.tr` (WordPress) artık **bizim veritabanımıza** iniyor; zincir tek yönlü:
`WordPress → (Hangfire, 15 dk) → Postgres → /v1/news → mobil`. Projedeki **ilk dış içerik
entegrasyonu** ve üç yeni hasar sınıfı: kaynak **sessizce susabilir** (→ bayatlık damgası),
kaynak **panelin yaptığını ezebilir** (→ `Source*` / `*Override` ayrımı, ikisi de `init`,
ihlal **CS8852**) ve `modified_after` **silmeyi hiç bildirmez** (→ gecelik `ReconcileNewsJob`;
kayıt silinmez, `gone` olur). 🔴 `modified_after` **site-yerel saatte** (ölçüldü) — imleç UTC
saklanır, sorguya çevrilerek + 30 dk payla gider; ters yön her koşuda **3 saatlik haberi
sessizce atlar**. Tek sahip `WordPressTimeWindow`. ⚠️ Bu modülde **moderasyon YOK** ve
`Approve*` dosya adı **yasak** (`ModerationSingleOwnerTests` modül kümesini o addan türetiyor)
— gizleme geri alınabilir bir **arşivlemedir**. Canlı: 50 haber + 15 kategori, 50/50 görsel
aynalandı, ikinci koşu 0 mükerrer.
**12.13 bitti (plan dışı blok, devam): Haberler paneli + denetimin kalan 8 bulgusu.**
Haberler artık **yönetilebiliyor**: başlık/özet/kapak **override**'ı (senkron ezemez — `init`),
**geri alınabilir gizleme** (silme YOK: kaynak yayındayken silinen kayıt bir sonraki senkronda
geri gelirdi), öne çıkarma, **kategori görünürlüğü** (semantik **dışlama**: dışlanmış tek bir
kategorisi olan haber görünmez — OR semantiğinde "E-Gazete"yi kapatmak *hiçbir işe yaramazdı*)
ve **senkronun sustuğunu gösteren bir yer** (Dashboard + pano, eşikler `NewsSyncHealth`).
🔴 En önemli karar: eşzamanlılık kilidi (**kısmi unique indeks**, Redis değil — o fail-open)
**kurtarmasıyla birlikte** yazıldı; yalnız kilit, süreç öldüğünde **bütün gelecek koşuları**
sessizce engelleyen kalıcı bir kilide dönerdi. Buton koşuyu istek içinde çalıştırmaz, **kuyruğa
atar**. 🔬 Denetimin "arama `strpos` üretiyor" bulgusu **ölçümle çürüdü** (Npgsql `Contains`'i de
`LIKE` yapıyor) ama **sonucu doğruydu**: btree `LIKE '%x%'`'i karşılayamaz → asıl düzeltme
**GIN/trigram** indeksleri. 🐛 Bozma turunda **bir test yeşil kaldı** (ham SQL'e bakıyordu,
bizim sorgumuza değil) → iki ayağa çıkarıldı.
**12.14 bitti (plan dışı blok, devam): Haberler mobil — 13. modül.**
Haberler artık **uygulamada**: ızgarada 13. kart, kategori şeridi (süzme **sunucuda**),
`flutter_html` ile biçimli gövde, "Kaynakta oku", paylaş. 🔴 Gövde istemcide **ikinci kez
temizlenmiyor** — temizliğin tek sahibi sunucu (12.12); ikinci bir beyaz liste, gazetenin
yarın kullanacağı bir etiketi **sessizce yutardı**. Metin arası görseller aynalanmadığı için
(%9'u süreli `fbcdn`) açılmayan görsel **yer tutucu bile göstermeden gizleniyor**.
➕ **Plan dışı üç ek:** **manşet şeridi** (`?featured=true` — panelin "öne çıkar" anahtarının
mobil karşılığı **yoktu**, yani yönetici anahtarı çeviriyor hiçbir şey olmuyordu),
**"Bu kategoriden"** (yeni uç gerektirmedi) ve **çevrimdışı çalışan "Kaydedilenler"**
(kaydın **anlık görüntüsü** saklanır — yalnız `id` saklansaydı kaynakta kalkan haber listede
*"bulunamadı"* satırına dönerdi). 🐛 Bozma turunda **bir taşma testi yeşil kaldı**: kartın asıl
riski taşma değil **sınırsız büyüme**ymiş → `maxLines` doğrudan iddia edildi.
➕ **12.14b (aynı oturum): iki borç kapatıldı.** **Metin arası görseller artık aynalanıyor** —
borcun son kullanma tarihi vardı (%9'u imzalı/süreli `fbcdn` linki → mutlaka 403 olacaklardı ve
istemci onları zarifçe gizlediği için **hiç kimse hata almayacaktı**). 🔴 Sağlama **aynalamadan
ÖNCE** hesaplanır; sonrasıyla hesaplansaydı her koşu haberi "değişmiş" sayıp sonsuza kadar
yeniden yazardı. 🔴 Yeniden deneme **yok** (imzalı adresin hatası kalıcı). 12.14 öncesi kayıtlar
`MirrorNewsBodyImagesJob` ile onarılıyor. Ayrıca **okuma boyutu** ayarı (çarpım **tavanlı**).
**12.15 bitti — Haberler bloğu (12.12–12.15) KAPANDI.** Yönetici bir haberi panelden **tek
tıkla** şehre duyurabiliyor; `relatedType="news"` mobilde `/haberler/:id`'ye gidiyor (eşleme
12.14'te yazıldığı için **mobilde tek satır değişmedi**). 🔴 Gönderim **terminal** ve kural
**üç katmanda**: buton · komut · **kısmi unique indeks** — ilk ikisi yarışı yakalayamaz
(gönderim ile işaretleme aynı `SaveChanges`'te değil, kampanya kimliği sonra doğuyor →
**şehre iki push**). 🔴 **Planın koşulu eksikti:** görünmezliğin üç ekseni var, plan ikisini
sayıyordu — **dışlanmış kategorideki** haber panelde "Yayında" görünür ama uygulamada
**yoktur**; bildirimi gönderilseydi vatandaş boş sayfaya düşerdi. 🔴 12.12'nin
`announcement_id` kolonu **düşürüldü**: reddedilmiş bir tasarımı anlatıyordu ve hiç
yazılmamıştı (56/56 `NULL`, ölçüldü). 🔑 Gövde **kendi kendine yeterli** — eski sürümler
`news` türünü tanımıyor, dokununca hiçbir yere gitmiyor; "Detay için dokunun" diyen bir
bildirim onlara **yalan söylerdi**. ➕ Plan dışı: **gönderim önizlemesi** · **"bildirimi
gönderilmemiş" süzgeci** · **panodan habere geri bağlantı**.
🐛 EF, yeni indeksi eskisinin **üstüne yazdı** (aynı kolon kümesi = aynı indeks) ve üretilen
migration duyuru idempotency indeksini **DROP** ediyordu — yakalayan test değil, **üretilen
SQL'i okuma** kuralıydı.

➕ **12.15b (aynı oturum): 12.15'in bıraktığı tercih deliği.** Dispatcher **her kaynağı**
`Announcements`'a bağlıyordu ve `news` ekseni yoktu → "Duyurular"ı kapatan haberleri de
kaybediyor, haber istemeyenin **tek çıkışı** duyuruyu kapatmak — o da **kesinti bildirimini**
öldürüyordu. Tercih artık **kaynağa göre** (`PushPreferenceTopics`; kesinti bilerek duyuru
ekseninde kaldı). 🔬 **Bir varsayım ölçümle çürüdü:** `= true` yazılmasına rağmen **EF'in JSON
materyalizasyonu varsayılan başlatıcıyı çalıştırmıyor** (anahtarsız JSON `false` okunuyor,
canlıda 13/13) → geri doldurma migration'ı **zorunluydu**; test silinmedi, ölçüm belgeye
çevrildi.

**12.7 bitti — sosyal giriş: backend.** `POST /v1/auth/social` (Google + Apple),
`user_identities` tablosu, bağla/çöz uçları ve panelde "Bağlı hesaplar".
🔑 **Telefon çıpa olarak kaldı:** sosyal kayıt jetonu **telefon taşımaz**, kayıt yine
OTP'den geçer ve `register` **iki jetonu birden** ister — tek jetona indirgenseydi Google
hesabı olan herkes OTP'siz hesap açar ve moderasyonun dayandığı varsayım **sessizce**
çökerdi. 🔴 **Plandan bilinçli sapma:** `GoogleJsonWebSignature.ValidateAsync` **statik ve
gerçek Google anahtarlarına bağlı** olduğu için fazın bir numaralı kuralını (`aud`)
testle kilitleyemezdik → iki sağlayıcı için **tek** `JwksSocialTokenVerifier` yazıldı
(ikisi de OIDC/RS256; fark yalnız `iss`/`aud`/JWKS = **veri**, kod değil). `aud` kilidi
**iki yönlü**: aynı jeton `aud` listesine eklenince **kabul ediliyor** — yoksa "hiçbir
jetonu kabul etme" gerçeklemesi de yeşil kalırdı. 🔴 **E-posta eşleşmesiyle otomatik
bağlama YOK** (`User.Email` panelden elle giriliyor ve doğrulanmıyor). 🔴 Hesap silinince
kimlik satırları **fiziksel** silinir (kişisel veri + benzersizlik: kalsaydı o kişi aynı
Google hesabıyla **bir daha asla** kayıt olamazdı). 🐛 Bulunan gerçek hata: yapılandırma
**DI kaydında** okunuyordu → kod doğruydu ama **kendi testinden erişilemiyordu**.

**✅ 12.16 bitti — KVKK belge yönetimi + rıza kaydı.** Üç tablo (`legal_documents` ·
`legal_document_versions` · `user_consents`), iki **anonim** uç (`/v1/legal/documents`,
`.../{type}`), `register` gövdesinde **additive** `consents`, `GET/POST /v1/users/me/consents`,
panelde **Hukuki Metinler** (matriste) + **Rıza Defteri** (yalnız admin).
🔑 Modelin merkezinde **sürüm** var, "onaylandı" bayrağı değil: yayınlanmış metin
**değiştirilemez** (`init` → **CS8852** + varlığın kapısı + panelde form hiç çizilmez),
değişiklik **yeni sürümdür** ve aynı anda **en fazla bir yayında sürüm** olabilir (kısmi
unique indeks). 🔴 **Metin SEED EDİLMEZ** — yalnız belgenin kabuğu açılır; seed edilmiş bir
"örnek KVKK metni" er ya da geç yayına çıkar. Sonucu: taze kurulumda zorunlu belge yok, yani
kayıt akışı **birebir eskisi gibi**. 🔴 **Yayında sürümü olmayan belge ZORUNLU OLAMAZ**
(planda yoktu): olsaydı uygulama **hiç yeni kullanıcı alamazdı** ve sebep hiçbir ekranda
yazmazdı. 🔴 Hesap silinince rıza **KALIR** (12.7'nin `user_identities` kararının bilinçli
tersi: kimlik *kişisel veri*, rıza *kanıt*). ➕ `IUnitOfWork.ExecuteInTransactionAsync`
eklendi (aşağıdaki hataya bakın).
🐛 **Bozma turu PLANDA OLMAYAN GERÇEK BİR HATA buldu:** "eskiyi yürürlükten kaldır + yeniyi
yayınla" tek `SaveChanges`'teydi ve testler **üç kez yeşil** koştu; ölçüldüğünde **8 koşudan
5'i** `23505` ile düşüyordu. Kısmi unique indeks **deyim başına** denetlenir, EF ise
UPDATE'leri **birincil anahtar sırasına** (yani `gen_random_uuid()` → **rastgele**) gönderir.
🔑 **Ders: rastgeleliğe bağlı bir hata, tek koşuluk bir testle kilitlenemez** (`LegalPublishTests`
10 tur koşar).

**✅ 12.17 bitti — KVKK mobil. KVKK bloğu (12.16–12.17) KAPANDI.** Yeni mobil modül
`features/legal/`: dört ekran (`/yasal` · `/yasal/:type` · `/yasal-surum/:id` ·
`/yasal-onay`), kayıt akışında **ön işaretsiz** rıza adımı, ayarlarda *"Onayınız: v2"* +
isteğe bağlı izni verme/geri alma, sekme kabuğunu saran **yeniden onay kapısı**.
🔴 **Metin gösterilemiyorken kayıt AÇILMAZ** — projedeki *"şüphede kalınca göster"*
kuralının (§5, §7 madde 49) **bilinçli tersi** ve tersliği yazılmak zorundaydı: metni
gösteremiyorken rıza almak **rıza almamaktır**. `AsyncLoading` dalı da kapalı.
🔴 **Kararın tek sahibi `ConsentSelection`** (saf; `initial` **boş** kümeyle başlar). Ön
işaretli kutu KVKK'da rıza sayılmaz ve kural **tek karakterle** bozulabiliyor — bozulduğunda
hiçbir şey hata vermez, kayıt **hızlanır** bile, yalnız toplanan bütün rızalar **geçersiz**
olur. Kilit hem saf hem davranış ayaklı.
🔴 **Hukuki metin ekranları yönlendirme istisnası** (`AppRoutes.isLegalReading`): *"kayıt
yarım kaldıysa tek çıkış kayıt ekranıdır"* kuralı onları da kapatıyordu → "oku" bağlantısı
kullanıcıyı geri fırlatır ve geriye **okumadan onaylamaktan başka seçenek kalmazdı**.
➕ **Plan dışı ek: `GET /v1/legal/versions/{id}`** — 12.16 rızayı sürüme bağladı ve
`consentedVersionId`'yi söylüyordu ama o kimlikten **metne** giden yol **yoktu**: yeni sürüm
yayınlandığı an vatandaş kabul ettiği metni bir daha göremiyordu. Kanıt bizdeydi, **sahibinde**
değildi. Taslak **404**, yürürlükten kalkmış sürüm **döner**, belgenin `IsActive`'ine
**bakılmaz**. ➕ `core/widgets/rich_html_body.dart` (HTML gövde çiziminin ortak çekirdeği;
`NewsBody` sahipliğini korur, çizimi delege eder).
🐛 **CANLI DOĞRULAMA GERÇEK BİR HATA BULDU ve hata 12.16'daydı: panelden yeni sürüm açmak
HİÇ ÇALIŞMIYORDU** (`<input type="date">` → `Kind=Unspecified` → Npgsql `timestamptz`'i
reddediyor → 500). Yani *"metni değiştirmenin tek yolu yeni sürümdür"* kuralının **tek yolu
kapalıydı**; testler görmedi çünkü hepsi `DateTime.UtcNow` veriyordu. Tek sahip
`LegalDates.FromPanel` (saat **kaydırılmaz, etiketlenir**). 🔑 **Ders: bir alanı test ederken,
o alana GERÇEKTE ne geldiğini ölç.** 🐛 Widget testi ilk koşuşunda `ConsentCheckTile`'da
**gerçek bir taşma** buldu (taşma sınıfının 8. tekrarı). Bozma turu: **9 kilit, 9 kırmızı**.

**✅ 12.19 bitti — üçüncü dış analiz denetiminin bulduğu üç delik.** (a) `/Dashboard/Seed`
Production'da **açıktı**, `[HttpGet]` olduğu için `AutoValidateAntiforgeryToken` onu
**kapsamıyordu** ve `AppDbContext`'i doğrudan alarak MediatR'ı atlıyordu (→ **denetim izi hiç
düşmüyordu**). Üçünün bileşimi somut bir zafiyetti: yöneticinin gezdiği kötü niyetli bir
sayfadaki tek bir `<img src="…/Dashboard/Seed">`, **onun oturumuyla** canlıda boş kalan her
tabloya sahte içerik — sahte ilan, uydurma telefon, **sahte vefat ilanı** — yazdırırdı.
🔴 **Kapı bilinçli olarak controller'da DEĞİL**: `IDevelopmentOnlyCommand` + boru hattının
**en başındaki** `DevelopmentOnlyBehavior` (kapsam **tipten türer**, yarınki ikinci bakım
aksiyonu kendiliğinden korunur; sıra da kuralın parçası — `AuditBehavior` izi handler
*döndükten sonra* yazar). 🔴 **Kapının yönü "izin ver"**: `!IsProduction()` yazan bir kapı
`Staging`/`Test` eklendiği gün **sessizce açılır**, `IsDevelopment()` sessizce *kapanır*.
(b) `User.cs`'in yorumu **ölçümün tersini** söylüyordu ve **var olmayan bir teste** atıf
yapıyordu — o ölçüm `BackfillNewsNotificationPreference` migration'ının **bütün varlık
sebebi**. ➕ `CommentReferenceTests` (test adı · `<see cref>` · **dosya yolu**) yazıldı ve
**ilk koşusunda ikinci bir gerçek çürük buldu**. 🔬 *"`<see cref>`'i derleyici denetler"*
varsayımı **ölçümle çürüdü**: XML belge üretimi hiçbir projede açık değil, kırık cref
**uyarı bile üretmiyor**. ⚠️ Bu kilit bilinçli olarak **eksik ve bunu kendisi yazıyor**
(sarkan işaretçiyi yakalar, **yanlış iddiayı yakalayamaz** — denetimdeki tek 🟠).
(c) Dört **ölü** durum enum'u silindi (0 kullanım, ölçüldü), geçişler
`AdStatuses.Approved` gibi **`const string`** sabitlerine bağlandı — **enum değil**: değer
DB'de `varchar` ve DTO'da mobile çıkıyor (§5). Kolon değeri **birebir aynı**, migration
**yok**. ➕ **Plan dışı:** aksiyonun mesajı artık *ne olduğunu* söylüyor (eskiden dolu bir
veritabanında da "başarıyla eklendi" diyordu) · panelde **ortam rozeti** (panel şehir ölçekli
ve geri alınamaz işlerin yeri ama *"burası hangi kurulum?"*un cevabı hiçbir yerde yoktu;
🔴 rozet **canlı olmayanı** işaretler — "CANLI" yazan bir rozet unutulduğunda canlıyı
*güvenli* gösterirdi) · `MockDataSeeder`'a host'tan doğrudan erişimi yasaklayan yapısal test.
🐛 Bozma turu **15 kilit, 15 kırmızı — biri ikinci denemede**: jenerik bir kırık cref
(`Foo{T,U}.OlmayanUye`) yeşil kaldı, çünkü desen `{…}`'ye uymuyor *ve* jenerik `Type.Name`
arite soneki taşıyordu. 🔑 **Ders: kapsam doğru olabilir ama DESEN dar olabilir.**

**✅ 12.20 bitti — iskele kalıntıları + iki kilidin eksik yönü.** `dotnet new mvc`'den kalan
`/Home/Index` ve `/Home/Privacy` silindi (ikisi de **kimliksiz 200** dönüyordu; ikincisi
*tahmin edilebilir bir gizlilik metni adresinde* İngilizce bir yer tutucuydu) ve
`wwwroot/lib/bootstrap` (**7,2 MB · 0 referans**) düştü.
🔴 **Asıl kazanç plan dışı: panel artık FAIL-CLOSED.** Bulgunun kök nedeni o sınıf değil,
`FallbackPolicy`'nin **yokluğuydu** — öznitelik yoksa aksiyon anonim doğuyordu. Kapı
`Program.cs`'e kuruldu (`RequireAuthenticatedUser`), koruma bir **taramadan framework
davranışına** taşındı; yapısal test **ikinci hat** oldu ve muafiyeti **controller değil
AKSİYON** granülaritesinde. Anonim kalması gereken üç yer bunu artık açıkça söylüyor:
giriş akışı · hata sayfaları · **`/health/*` probe'ları** (sonuncusu unutulsaydı orkestratör
302 alır, konteyner "sağlıksız" damgası yer ve **sebep hiçbir logda görünmezdi**).
🔴 Ölçülmüş bedeli kabul edildi: fallback **hiçbir uca eşleşmeyen** isteklere de uygulanıyor →
oturumsuz ziyaretçi olmayan bir adreste markalı 404 yerine **302 → giriş** alıyor (markalı 404
oturumluda korunuyor, canlı doğrulandı). 🐛 `[Authorize]`'a refleksle yazılan **rol listesi**
bir yalandı ve `PanelModeratorPermissionTests` anında yakaladı: rol listesi *"bu bir modül
ekranıdır"* demektir, burası panelin **hata yüzeyi** → rolsüz `[Authorize]`.
➕ **Madde 51'in ikinci yönü yazıldı** (*"diskteki her varlığa başvuran var mı?"*) ve kilit
yazılır yazılmaz **iki kalıntı daha** düştü (`site.js` · `site.css` · `_Layout.cshtml.css`) —
üstelik denetimin *"`site.js` yaşıyor ve kullanılıyor"* hükmü **ölçümle çürüdü**.
🔑 **Ders: tek yönlü kilitler ölü kod biriktirir ve biriktirdiklerini hiçbir zaman söylemez.**
🧪 Bozma turu **4/4 kırmızı — biri ikinci denemede**: öznitelik**siz** aksiyon
`HomeController`'a eklendiğinde kapalı çıkıyordu ama **sınıftaki `[Authorize]` yüzünden**;
ölçüm öznitelik taşımayan **yeni bir controller** ile yeniden kuruldu (fallback açıkken 302,
kapalıyken **200**). 🐛 `CommentReferenceTests` (madde 80) **kendi yazdığım testin yorumundaki**
sarkan dosya yollarını yakaladı — yani madde 80 onu yazan kişiyi bir faz sonra yakaladı.

**✅ 12.21 bitti — YAYIN HATTI.** İki `Dockerfile` (çok aşamalı · **non-root** · `HEALTHCHECK`),
`.dockerignore` (🔴 `secrets/` + `uploads/` dışlandı, **`wwwroot` bilerek dışlanmadı**),
`docker-compose.prod.yml` (paylaşılan `uploads` volume'ü · Postgres portu kapalı · Seq
**kimlik doğrulamalı** · 🐛 `name:` şart, yoksa geliştirme volume'ünü devralıyor),
`.env.prod.example` (🔴 `.env` `.gitignore`'da **değildi**), CI temizliği + adı **`.NET CI`**
ve ayrı bir **`release.yml`** (→ `ghcr.io`, etiket **commit SHA**, `latest` **değil**).
🔴 **KARAR — migration yarışı: Postgres advisory lock** (§7 madde 82; Redis fail-open olduğu
için değil — §7 madde 60'ın aynısı). Kapsam yalnız `Migrate()` değil **seed'in tamamı**;
kilit **kendi bağlantısında** (EF havuzdakini bırakır → kilit sessizce düşerdi).
🔬 **PLANIN ÖNCÜLÜ ÖLÇÜMLE ÇÜRÜDÜ:** API `Production`'da **hiçbir `Sms:Provider` değeriyle
açılmıyor** — `Dev` readiness kapısına takılıyor, başka bir ad DI'da patlıyor (gerçeklenmiş
başka sağlayıcı yok). Blokaj **doğru**, eksik olan **dürüstlüktü**; kapının mesajı artık ne
yapılacağını söylüyor (`SmsProviders`) ve `SmsProviderAgreementTests` uyumu **iki yönlü**
kilitliyor. 🐛 Bunu hiçbir test söylemiyordu çünkü test de aynı hatayı yapıyordu:
*"sağlıklı üretim"* olarak **var olmayan** `"Netgsm"` veriliyordu.
🐛 **`uploads/`'ın %92'si test çöpüydü** (1208 dosya ↔ 95 DB satırı): test fabrikaları
`FileStorage:UploadDirectory`'yi ezmiyordu → düzeltildi (**ortam değişkeniyle**; klasör
`builder.Build()`'den önce okunuyor), 1124 yetim karantinaya alındı.
🐛 `aspnet:8.0`'da **`curl` yok** → HEALTHCHECK hiç koşmaz, konteyner boşuna "unhealthy".
🧪 Bozma turu **5/5 kırmızı** (biri ikinci denemede: `SetEnvironmentVariable` süreç geneli).

**✅ 12.22 bitti — PERFORMANS / ÖLÇEK.** Fazın başarı ölçütü bir hız değil bir **cümleydi**
ve cümle artık var: **en sıcak altı public ucun p95'i 14–19 ms, hata oranı %0,00**
(50 eşzamanlı kullanıcı, 2 dk). Sayılar + ölçüm koşulları + *ölçümün nasıl yalan
söyleyebileceği*: **`Memory_Bank/Performance_Baseline.md`**. Teslim: `PerformanceBehavior<,>`
(kapsam **tipten türer**) · `RequestHistogram` (saf, sabit kovalı, **birleştirilebilir**) ·
Redis'te süreçler arası toplama · panelde **Performans** ekranı · `perf/baseline.js` (k6).
🔴 **KARAR: ölçüm halkası `CachingBehavior`'ı SARAR** — ölçülen şey *"handler ne kadar
sürdü"* değil **"çağıran ne kadar bekledi"**; içine konsaydı sıcak uçların p95'i
**sistematik olarak iyi** görünürdü. 🔴 **KARAR: histogram, ham örnek değil** — API ve panel
**ayrı süreçlerdir** ve kovalar toplanarak birleşir; bedeli yüzdeliklerin **yaklaşık** olması
ve **gerçeğin üstünü** söylemesi (yönü sözleşmenin parçası: altını söyleyen bir ölçer
yavaşlığı *gizler*). 🔴 **Sıcak uçlar ölçülmüş gerekçeyle CACHE'SİZ bırakıldı.**
🐛 **İki trigram indeksi Haziran 2026'dan beri ÖLÜYDÜ** (`ix_ads_title_trgm` ·
`ix_places_name_trgm`): ham kolon üzerineydiler, oysa her arama `lower(kolon) LIKE` üretiyor
→ 20.005 satırda `Seq Scan` **29,2 ms** → `BitmapOr` **0,75 ms (39×)**. Hasarın ikinci
katmanı daha sinsi: indeks **vardı**, yani *"indeks var mı?"* sorusunun cevabı **yanlış bir
'var'**dı. ⚠️ Tek indeks yetmezdi — `A OR B` için `BitmapOr` **her iki tarafta** indeks ister.
🐛 **Yük testi ilk koşusunda uygulamayı değil HIZ LİMİTİNİ ölçtü** (300/60 sn, tek IP) ve
429 hızlı döndüğü için tablo **çok iyi** göründü (p95 1,7 ms) — ölçümün yalan söylemesinin
en sinsi biçimi *iyi* bir sayıdır. 🐛 Betiğin kendisi de 2 dk koşup **boş tablo** üretti ve
**başarılı** göründü (k6 metrikleri yalnız init bağlamında). 🐛 Panel, API'nin ölçümlerini
sürüm farkı yüzünden **sessizce** düşürüyordu → artık sayıyor ve **söylüyor**.
🔬 `/v1/power-outages` **ölçüldü, karar VERİLMEDİ**: gövde doğrusal büyüyor (20k satır →
**7,5 MB**) ama sunucu 31 ms → çözüm cache **olamaz**, tarih penceresi olur; o da mobil
geçmiş kesintileri gösterdiği için bir **kontrat** kararıdır. 🔬 Haber senkronu ölçüldü:
tam arşiv **~8,9 GB görsel** (dokümandaki ~1,6 GB değil — 12.14b metin arası görselleri de
aynalıyor). 📌 Tüm arşiv **bilerek çekilmedi**; yerelde 78 → 180 haber, ayar 50'de kaldı.

**✅ 12.23 bitti — SHAREDPREFERENCES SERTLEŞTİRMESİ.** Kullanıcının *"kullanımımız başarılı
mı, abim sorun yaşıyor"* sorusundan doğdu; önce denetim koşuldu, altı bulgudan **beşi
kapatıldı**. 🔑 Envanterin en önemli bulgusu bir **yokluk** ve olumluydu: **jetonlar prefs'te
değil** (`flutter_secure_storage`), yani sınıfın en tehlikeli hasarı bu projede hiç yok.
🔴 **KARAR 1: tercih deposu AÇILIŞI ÖLDÜREMEZ** — `main()` çıplak bir `getInstance()`
bekliyordu; patlarsa belirti **siyah ekran**, sebep **hiçbir yerde** (yakalayıcılar 20 satır
sonra bağlanıyor). Artık `PreferencesBootstrap.open()` bellek içine düşüyor ve sebebi
**sonradan** raporluyor (`FirebasePushMessaging.tryInitialize`ın aynası). Düşmenin güvenli
olduğu **ölçüldü** (yedi anahtarın yokluğu tek tek sayıldı) ama **sessiz değil**: bellek içi
yazma *başarılı görünür* → Ayarlar ekranı bunu **yazıyor**.
🔴 **KARAR 2: Android yedeklemesi kapalı, İKİ YÖNDEN.** Manifest hiçbir şey demiyordu →
Auto Backup **varsayılan AÇIK**: düz metin profil buluta gidiyor **ve**
`EncryptedSharedPreferences` yedekten dönen cihazda **çözülemiyordu** (Flutter'da en sık
bildirilen *"oturum bozuldu"* vakası — **suçlusu Android**). 🔴 `allowBackup="false"` **tek
başına yetmiyor** (ölçüldü: Android belgesi API 31+'te *"cihazdan cihaza aktarımı
kapatmaz"* diyor) → `dataExtractionRules` de yazıldı; tek satır **12.22'nin ölü trigram
indeksiyle aynı hasarı** üretirdi (*koruma var görünürken yok*).
➕ **S3** `_writeCachedUser` `Future`'ı yere düşürüyordu → açık `unawaited`. ➕ **S4**
`AdDraftStore`'un yorumu **dört fazdır yanlıştı** (*"her değişiklikte"* diyor ama arka plan
kancası **hiç yoktu** → saydığı senaryo tam olarak kapsanmayandı); kanca eklendi, yorum
hizalandı. ➕ **S5** üç deponun birim testi **hiç yoktu** (28 test; anahtar artık
`SavedNewsStore.prefsKey`'den okunuyor, ham string değil).
🔬 **S6 `SharedPreferencesAsync` geçişi İNCELENDİ, YAPILMADI** — tetikleyici koşulu ve nasıl
yapılacağı `Progress.md` panosunda (bölüm B). 🧪 Bozma turu **14/14 kırmızı**.
🔑 **Ders: bir yorum SIKLIK iddia ediyorsa madde 80'in kapsamındadır ama
`CommentReferenceTests` onu YAKALAYAMAZ** (sarkan işaretçi değil, yanlış iddia) — çağrı
yerlerini **saymaktan** başka yolu yok.

**✅ 12.24a + PLAY GÜN 1 bitti (1 Ara 2026, ikinci oturum).** 🔴 **Kritik dosya yükleme açığı
KAPANDI:** kural çağırandan (`FilesController`) **diske yazmanın tek sahibine** indi —
`LocalFileStorageService` + saf `UploadPolicy` (tür **içerikten**, ad beyaz listeden, yol kökün
altında, 10 MB); panelde ret 500 değil Türkçe mesaj (`FileRejectedExceptionFilter`); `/uploads`
yalnız görsel + `nosniff` + `sandbox` (`UploadsStaticFiles`, API+panel **tek tanım**); konteynerde
yayın ağacı artık **root'un** (ölçüldü: `panel.js` yazılamıyor). Kapsam **yansımayla türer**
(`FileStorageGateTests` her `IFileStorageService` gerçeklemesini dener). Aynı oturumda: **B5** API
güvenlik başlıkları · **Y2** flavorsuz AAB **derlenmez** (Gradle, base64 `dart-defines`) · **Y11**
jeton yenilemede 429/5xx oturumu **düşürmez** · **Y10** zorunlu güncelleme kapısı
(`GET /v1/app/version` **anonim**, istemci **fail-open**, `lib/core/update/`) · **Y15** · **Y16**.
Bozma turu **13/13 kırmızı**. ⚠️ `MinSupportedBuild`'i yükseltmeden önce o build mağazada **yayında** olmalı.

**✅ PLAY GÜN 2 (Y21 · Y12 · Y18) bitti (1 Ara 2026, üçüncü oturum).** **Y21** vatandaşın vefat
gönderimi kalktı (`POST /v1/deaths` → 405; mobilde `/vefat-bildir` yok) · **Y12** auth hız sınırı üç kovada
(`auth` · `auth-signup` · `auth-session`, aksiyon düzeyinde, yansımayla kilitli) · **Y18 telefonsuz kayıt:**
`Auth:Phone:Enabled` (üretimde **false**) kapalıyken telefon yolu **fail-closed** (`PHONE_LOGIN_DISABLED`,
kayıt arka kapısı dahil), sosyal kayıt `users.phone = NULL` ile tamamlanıyor, guard'ın SMS engeli yalnız
telefon açıkken → 🔑 **API artık `Production`'da AÇILABİLİYOR** (telefon kapalı + Google açık + client id).
§7 madde 70 **bilerek tersine döndü**. 🐛 Plan dışı: telefonsuz hesabın **son giriş yolu çözülebiliyordu**
(kalıcı kilit — 12.7'nin "telefon çıpa" gerekçesi çökmüştü) → 409; panelde telefonsuz kullanıcı
düzenlenemiyordu / ikincisi benzersiz indekste patlardı → boş = NULL.

**✅ PLAY GÜN 3 (Y19 · yığının kodu · Y9) bitti (3 Ara 2026).** **Y19** mobil Google girişi: `/giris` Google öncelikli,
telefon+OTP **yalnız dev'de** (prod'da bağlantı yok **ve** router kapalı), prod AAB `GOOGLE_SERVER_CLIENT_ID`'siz
**derlenmez**; canlı Google girişi Y20'yi bekliyor. 🐛 **Gerçek hata:** Hangfire **iki süreçte** koşuyordu → panelde
`Email:Provider=Dev` iken şüpheli giriş uyarısı **kalıcı olarak kayboluyordu** → işler artık **yalnız API**'de
(`AddInfrastructure(runsBackgroundJobs)`); düzeltmenin panel sağlığını 503'e düşürdüğünü **canlı yığın** yakaladı
(`HangfireClientInitializer`). Yığın: Caddy TLS · sabit alt ağ = güvenilen vekil ağı (Y4) · FCM (Y3) · SMTP çapası (Y14) ·
panel DataProtection anahtarları kalıcı (12.24d) · yönetim yüzeyleri loopback — **yerelde ayağa kaldırılıp iki yönlü ölçüldü**.

**✅ PLAY GÜN 4 bitti (3 Ara 2026, ikinci oturum) — koddaki son üç kalem.** 🔴 **Yedek** (`deploy/backup/` + compose
`backup` servisi): her yedek karalama bir veritabanına **geri yüklenerek** doğrulanır, geri yüklemenin tek sahibi `restore.sh`,
başarısızlık **unhealthy**; canlı tatbikatta boş Postgres'e geri yüklenip API üstünde açıldı → **61 tablo aynı**. 🐛 İlk taslak
`if run_once` yüzünden bozuk yedeği **başarılı** sayıyordu (bash `set -e` tuzağı, ölçüldü). 🔴 **12.24b**: rıza defteri silinmiş
hesabın satırını artık gösteriyor (`IgnoreQueryFilters`); 🔬 EF'in "15 uyarı"sı eksik — bağımlı başına tek uyarı, gerçekte
**19** riskli ilişki, tasnif **modelden** türeyen testte. 🟠 **Y8** `/gizlilik` + `/hesap-silme` **API'de** (betiksiz CSP, destek
adresi guard'da zorunlu, Caddy kök alan adında yalnız iki yol). → **Kod tarafında Play iç testine kadar açık 🔴/🟠 yok.**

**✅ 3 Ara 2026 (üçüncü oturum) — KARAR 3 + bildirim tercihleri + e-posta girişi.** 🔴 **KARAR 3 (kullanıcı): misafir
gezinme YOK** — oturumsuz kullanıcı yalnız giriş akışını ve hukuki metinleri görür; router bir **izin listesi** tutar
(§7 madde 99). Gerekçe ölçüldü: misafir **hiç push alamıyordu** (alıcılar `users`'tan, FCM jetonu girişten sonra) → kesinti
bildirimi şehrin bir kısmına sessizce gitmezdi. Y9 ibaresi + "Yasal metinler" artık **giriş ekranında** da (`kUnofficialNotice`).
🔴 **Bildirim tercihleri:** ayarlardaki 7 anahtarın **5'inin arkasında hiç gönderim yoktu**. Ürün kararı: Eczane + İlan →
**ekrandan kalktı** (DTO alanları kontrat gereği duruyor); Vefat · Etkinlik · Kampanya → **yayına çıkınca** kendi ekseninde,
kayıt başına **bir kez** bildirim (`PublicationNotifier`; tetikleyici onay **ve** doğrudan yayınlı oluşturma — vefatın tek yolu
ikincisi; kural kısmi unique indekste; §7 madde 97). Bildirim listesinin "hedefi yaşayan" süzgecine üç yeni dal yazıldı
(yorumu 11.15c'den beri bunu istiyordu). 🔑 **E-posta + kod ile giriş** (`/v1/auth/email/*`, §7 madde 98): kimlik
`user_identities`'e `provider="email"` olarak girer, oturum/kayıt Google'la **aynı** tek sahipten (`IdentitySignIn` —
`SocialLoginCommandHandler`'dan çıkarıldı), kod çekirdeği telefonla **ortak** (`RedisOneTimeCodeStore`). Bayrak
`Auth:Email:Enabled` + mobilde `EMAIL_LOGIN` — **ikisi de prod'da kapalı**; alan adı + SPF/DKIM + SMTP hazır olunca açılır
(guard Production'da Dev posta / DevMode ile açılışı durdurur). 🐛 `ProductionStackTests`'in e-posta çapası kontrolü düz
`"Email__"` arıyordu ve giriş bayrağını (`Auth__Email__Enabled`) yanlışlıkla yakaladı → anahtar **başına** bakacak şekilde
daraltıldı ve gerçek ihlali hâlâ yakaladığı ölçüldü.

**✅ 3 Ara 2026 (dördüncü oturum) — karşılama ekranları + açıklamalı bildirim izni.** Oturumsuz + tanıtımı görmemiş
kullanıcı artık `/tanitim`'e gider (`features/onboarding/`: ne işe yarar · *"Kesinti olunca haber verelim mi?"* · Google/e-posta
ile devam). 🔴 **İzin istemek ≠ jeton okumak:** giriş sonrası kayıt izni artık **istemiyor, yalnız bakıyor**; izin yalnız
açıklamalı ekrandaki "Bildirimleri aç" ile isteniyor (`PushCoordinator.enableNotifications` — tek yol) ve tanıtımda sorulmamış
kullanıcıya girişten sonra **bir kez** soruluyor (`NotificationSoftAskGate`). "Görüldü"/"soruldu" işaretleri **önce bellek içinde**
(bozuk depoda döngü yok, §7 madde 85). 🐛 Üç gerçek hata: Bildirimler şeridinden izin veren kullanıcının jetonu **hiç
gönderilmiyordu** · tanıtım izin durumu okunmadan çizilirse bildirim sayfası **sessizce atlanırdı** (yarış) · 🐛 **canlı emülatör**:
izin verildiği an FCM ilk jetonu yayıyor ve oturumsuz `POST /fcm-token` → **401** (artık `FcmTokenService` oturum yoksa istek
atmıyor). Bozma turu **12/12 — ikisi eksik test eklendikten sonra** (şerit hiç kilitli değildi; yarış testi yanlış savunmayı
ölçüyordu). Görünmez sözleşme **99 → 100**.

**✅ 4 Ara 2026 — 12.24c push kuyruğu + openapi kilidi.** 🔴 Elektrik kesintisi bildirimi artık **sıranın önünde** (öncelik
kampanyanın **kaynağından** türer, kolon yok) ve koşu kuyruğu **parti parti** boşaltıyor (dakikada 500 sert tavan → en fazla
20.000; her parti **yeniden sorgulanır**, yani 20.000'lik duyurunun ortasında yazılan kesinti saniyeler içinde gider). Tek sahip
`PushQueuePolicy` — iş (API) ve pano (panel) **aynı** değeri okur. Panoda kuyruk kartı: jetonlu bekleyen · acil · en eski
satırın yaşı · tahmini boşalma · **"kuyruk ilerlemiyor"** uyarısı (tahmin tek başına "~1 dk" deyip dururdu; duruşu söyleyen
ölçülmüş **yaş**). 🔬 Kısmi indeks **ölçülüp eklenmedi** (1 M + 20 k satırda 17,5 → 9,4 ms; dakikada bir koşan iş için ihmal
edilebilir). Canlı: 2001 satır, gerçek FCM, **5 parti / 6,5 sn**, kesinti **ilk partide**. ➕ `docs/openapi.json` iki uç geriydi →
yenilendi ve **`OpenApiDocTests`** ile kilitlendi (canlı Swagger üretecine yapısal karşılaştırma; farkı adıyla söyler).
🐛 Bozma turunun **ölçüm düzeneği** yalan söyledi (geri yüklenen dosyanın damgası eski → MSBuild bayat ikiliyi kullandı) —
"imkânsız" kırmızılardan yakalandı, tur düzeltilip baştan koşuldu: **11/11 + 2/2**. Görünmez sözleşme **100 → 101**.


**✅ 4 Ara 2026 (ikinci oturum) — 12.24e kalıntılar + ileri tarihli kampanya başlarken bildirim.** API kökü (`Hello KadirliApp`) silindi,
`/v1` dışındaki API uçları **sayılı** (uç tablosundan türeyen kilit) · depo kökünde betik yok (üç ölü betik silindi) · `CS0114` + bütün
controller'ları tarayan gizleme kilidi · panel doğrulama mesajları Türkçe (`PanelValidationMessages`; tarama konum kayıtlarındaki dört mesajı
da buldu). Kampanya başlarken bildirim: `NotifyStartedCampaignsJob` (yalnız API) → `PublicationNotifier.NotifyStartedCampaignsAsync`; panelin
tarihi **TR 03:00** olduğu için **sessiz saatler** (21–09) + 24 sa pencere. 🐛🔴 **Canlı doğrulama gerçek bir hata buldu:** `PublicationNotifier`
`tr-TR` arıyordu, API `InvariantGlobalization` ile koşuyor → sınıf API sürecinde **hiç başlatılamıyordu**; testler kültürlü süreçte koştuğu için
görmedi. Metin kültürden ayrıldı, `CultureIndependenceTests` kilitliyor. 🆕 Düzeltilmeyen bulgu: kampanya **bitişi** de TR 03:00 → "Son gün!" yalan.
⏭️ **Sırada → `Memory_Bank/Progress.md` panosunun en üstündeki `⏭️ SONRAKİ OTURUMUN PLANI`** (kampanya bitiş günü · Y17a .NET 10).

**1504 backend + 969 mobil test, 101 görünmez sözleşme.**

🚀 **AKTİF HEDEF (1 Ara 2026): GOOGLE PLAY TEST YAYINI** *(3 Ara: Gün 4 ile koddaki 🔴/🟠 kalemler bitti — kalan insan işi)* — Apple hâlâ yok, yalnız Play'den teste
çıkılacak. **Kritik yol:** `Memory_Bank/Progress.md` → 🚦 pano → **`🚀 0`** (Y1–Y17 + mevcut
maddelerin önceliği + Play Console taslağı + gün gün sıra). 🔑 **Aynı gün iki ürün kararı:**
**KARAR 1** — SMS'li giriş **kapanıyor**, vatandaş girişi **Google ile** (iOS'ta + Apple; 12.7'nin
*"telefon çıpa"* kararı bilerek geri alındı, §7 madde 70 tersine döner; backend OTP'si **silinmez,
bayrakla kapanır**) · **KARAR 2** — vefat ilanını **yalnız yönetim** yayınlar, vatandaşın
`/vefat-bildir` → `POST /v1/deaths` yolu kalkar. 🔴 Önce (✅ 12.24a · Y2 · Y3 · Y4 · Y9 · Y10 · Y11 · Y12 · Y14 · Y18 · Y19 · Y21 · TLS kodu · DataProtection · **yedek · Y8 · 12.24b** kapandı):
**Y1** `kadirli.app` alan adı **kayıtlı değil** · **Y6** gerçek mahalle listesi · **Y20** OAuth + **üç SHA-1** ·
sunucu + DNS (+ `SITE_DOMAIN`) · `SUPPORT_EMAIL` · yedeğin **sunucu dışı** kopyası (✅ yedek · Y8 · 12.24b **Gün 4'te kapandı**).
Ayrıca **12.25** (cihaz saati, 31 Ağu) açık — ölçüldü, karar bekliyor.

**⏭️ Sırada (Play hedefinden sonra — 12.8'in Google ayağı artık Play hedefinin içinde, Y19):** 12.8 sosyal
giriş mobil (🔴 Apple aboneliği bekliyor, **Google ayağı bugün yazılabilir**) · **12.18 adayı**
kategori bazlı bildirim aboneliği (⚠️ ikinci bir dispatcher **yazılmaz**, var olan tek sahip
genişletilir).
✅ **12.21'in "yayının tek gerçek blokajı" (SMS sağlayıcısı yok → API `Production`'da açılmıyor)
Y18 ile KALKTI (1 Ara 2026):** telefon girişi kapalıyken SMS engeli devre dışı; açılış için
`Auth__Social__Enabled=true` + `Auth__Social__Google__ClientIds__0` yeter. SMS satırı pano D'de.
🆕 **12.20'nin açtığı tek karar maddesi:** `/Home/Privacy` silindi ve panelde artık **hiç**
gizlilik metni adresi yok — mağazalar yayında **herkese açık bir URL istiyor**, metin bugün
yalnız mobil uygulamanın içinde okunabiliyor. Altyapı hazır (anonim
`GET /v1/legal/documents/{type}`), eksik olan **karar**: panelde anonim bir sayfa açmak
12.20a'nın az önce kapattığı yüzeyi yeniden açmak demek.
📌 **KVKK'da açık kalan tek madde kod işi DEĞİL:** hukuki metinlerin **gerçek içeriği** bir
**insan/hukukçu** tarafından yazılmalı — bugün yayında olanlar test metnidir ve kod metni
**seed etmiyor** (bilinçli).
🐛 **12.7'nin bozma turu koşuldu ve BİR DELİK BULDU:** madde 70'in testi doğru davranışı
ölçüyordu ama **yanlış sebepten** geçiyordu (sosyal jetonun `phone` claim'i zaten yok →
`token_type` kontrolü silinse de `null` dönüyor). İki bağımsız sebep koruyordu ama biri
**tesadüfi**. İddia elle üretilen bir jetonla (sosyal türde **ama telefon taşıyan**) gerçek
değişmeze çevrildi. 🔑 **Ders: iki bağımsız sebep koruyorsa, testin HANGİSİNİ tuttuğunu ölç.**
🐛 **12.16'nın bozma turu koşuldu ve GERÇEK BİR HATA BULDU** (yukarıda). Ayrıca projenin
kendi korumaları iki hatamı yakaladı: `data-confirm` **butona** yazılmıştı (dinleyici
**formun** özniteliğine bakıyor → onay penceresi sessizce hiç açılmazdı) ve bir **Razor
yorumunda** geçen açı parantezli betik etiketi CSP taramasını kırdı.
⚠️ `?featured=false` ve aramanın **en az 2 karakter** kuralı kontrata girdi (`API_CONTRACT.md`).
⚠️ Yeni bir `Un…` aksiyonu yazarsan (ya da `SendNotification` gibi hiçbir önekle eşleşmeyen
bir moderasyon aksiyonu) önekini `PanelPermissionFilter.ActionFor`'a **elle ekle**:
`Archive` öneki `Unarchive`'ı yakalamaz ve aksiyon sessizce `update` iznine düşer
(bu tuzak 7 kez tekrarladı: 11.18 · 12.10 · 12.13 · 12.15 · Faz 0'da iki kez · **12.16 `Publish`**).
⚠️ Aynı kolon kümesine **ikinci bir EF indeksi** eklerken adlı aşırı yükleme + `HasDatabaseName`
kullan; yoksa EF öncekini **sessizce ezer** ve migration onu `DROP` eder (12.15 bulgusu).
⚠️ JSON kolonda (`OwnsOne(...).ToJson()`) saklanan bir nesneye alan eklerken **varsayılan
başlatıcıya güvenme**: EF onu materyalizasyonda çalıştırmıyor, eksik anahtar `false` okunuyor
→ **geri doldurma migration'ı** şart (12.15b bulgusu). Ve `ExecuteSqlRaw` gövdesine JSON
literali yazma — `{` yer tutucu sanılıyor.
⚠️ **Veritabanına toplu yazan ya da yalnız geliştirmeye ait bir aksiyon** yazacaksan ortam
kontrolünü **controller'a yazma**: komut `IDevelopmentOnlyCommand`'i uygulasın, kapıyı
`DevelopmentOnlyBehavior` tutsun (12.19a). Aksiyon ayrıca **`[HttpPost]`** olmak zorunda —
`AutoValidateAntiforgeryToken` global filtresi yalnız POST/PUT/DELETE doğrular, yani bir
`[HttpGet]` aksiyon CSRF korumasının **tamamen dışındadır**.
⚠️ **Panelde yeni bir controller/aksiyon yazarken** artık varsayılan **REDDET**'tir
(`FallbackPolicy`, 12.20a): `[Authorize]` yazmayı unutan aksiyon anonim değil **kapalı** doğar.
Gerçekten anonim olması gerekiyorsa `[AllowAnonymous]` **ve** `PanelAuthenticationTests`'in
`AnonymousActions` listesine **gerekçeli** bir satır şart. ⚠️ `[Authorize]`'a **rol listesi**
yazmak *"bu bir modül ekranıdır"* demektir → `[PanelPermission]` + menü satırı + matris anahtarı
gerekir; modül değilse **rolsüz** `[Authorize]` yaz.
⚠️ **Mobilde yeni bir ekran/rota eklerken** (KARAR 3): oturumsuz kullanıcıya açılması gerekiyorsa
`app_router.dart`'taki **izin listesine** gerekçeyle ekle — liste bilerek dar (giriş akışı + hukuki metinler);
eklemezsen ekran oturumsuzken **kapalı** doğar (doğru varsayılan). Ekran testleri artık `pumpApp(signedIn: true)` ile koşar.
`/tanitim` de listede (oturumsuz + tanıtım görülmemişse ilk ekran); `pumpApp` tanıtımı varsayılan olarak **görülmüş** sayar —
ilk açılışı ölçen test `onboardingSeen: false` verir.
⚠️ **Bildirim iznini başka bir yerden istemek gerekirse** `PushCoordinator.enableNotifications`'ı çağır (§7 madde 100) —
`requestPermission`'ı doğrudan çağıran düğme izni alır ama oturum varken **jetonu göndermez** (12.24 öncesi şeridin hatası).
Girişte izin **istenmez**. Tercih deposuna "bir kez göster" türünde yeni bir işaret yazarsan durumu **önce bellek içinde** tut
(`OnboardingSeen` deseni) — diskten türetilen işaret bozuk depoda döngü üretir.
⚠️ **Yeni bir bildirim kaynağı ya da tercih anahtarı eklerken** üç yer birlikte değişir: `PushPreferenceTopics` (eksen) ·
mobil `NotificationTopic` (anahtar yalnız arkasında gönderim varsa çizilir) · `GetMyNotificationsQuery`'nin "hedefi yaşayan"
süzgecine **dal** (yoksa bildirim ölü bağlantı olarak listede kalır). Yayın anında giden bir kaynaksa `PublicationNotifier`'a ekle ve
`PushCampaignSources.Publication` + kısmi unique indeksin filtresini **birlikte** genişlet (test ikisini karşılaştırıyor).
⚠️ **Push kuyruğunun sırasını/tavanını değiştirecek ya da yeni bir ACİL kaynak ekleyeceksen** tek yer `PushQueuePolicy`
(§7 madde 101) — `UrgentSources` bilerek dar (yalnız kesinti); her şey acil olursa hiçbir şey acil değildir. Önceliği bir kolona
**taşıma**: kaynakla ayrışır ve kesinti sessizce yine arkaya düşer. İkinci bir gönderim işi/dispatcher **yazılmaz**.
⚠️ **Yeni bir API ucu ya da DTO alanı eklediysen `docs/openapi.json`'ı yenile** — `OpenApiDocTests` canlı Swagger üretecini
dosyayla karşılaştırır ve eksik/fazla/değişen uç ve şemayı **adıyla** söyler (yenileme komutu sınıf yorumunda).
⚠️ **API `InvariantGlobalization=true` ile koşar** (`KadirliApp.Api.csproj`): Domain/Application/Infrastructure/Api'de adla kültür araması
(`CultureInfo.GetCultureInfo("tr-TR")`) **yazma** — API'de `CultureNotFoundException` fırlatır, panel ve testler kültürlü olduğu için **hiçbir test
görmez** (4 Ara 2026: yayın bildirimleri API'de hiç çalışmıyordu). Türkçe tarih/sayı gerekiyorsa `PublicationNotifier.DayMonth`/`Number` deseni;
`CultureIndependenceTests` kilitliyor. Panel (`KadirliApp.Web`) kültürlüdür, kapsam dışı.
⚠️ **Panelden gelen `type="date"` alanı UTC gece yarısı = TR 03:00 demektir** — "o gün" anlamına gelen bir karşılaştırma ya da o anda tetiklenen bir
gönderim yazıyorsan bunu hesaba kat (kampanya başlangıcı → sessiz saatler; bitişi → açık bulgu).
⚠️ **Doğrulanmış bir kimlikten oturum açan yeni bir yol yazarsan** (Apple, başka bir sağlayıcı) `IdentitySignIn`'i çağır —
yasak/pasif/silinmiş denetimlerinin ikinci bir kopyası yazılmaz.
⚠️ **Arka plan işi (Hangfire) yalnız API sürecinde koşar** (§7 madde 91): panel yalnız **kuyruğa atar**. Yeni bir iş bir
ayara (e-posta, push, dış servis) dayanıyorsa o ayar **API'ye** geçmeli; panele de gerekiyorsa (panelden senkron
kullanım) compose'da **çapa** ile ikisine birden. ⚠️ `JobStorage.Current` **statiktir** — onu okuyan bir davranışı test
sürecinde ölçemezsin, aynı süreçteki API fabrikası onu zaten kurmuştur.
⚠️ **Bir varlığa soft-delete süzgeci ya da süzgeçli bir varlığa zorunlu ilişki eklersen** `QueryFilterRelationshipTests`
kırmızıya döner — bilerek: bağımlıdan asıla gezinen her sorgu silinmiş asılın satırlarını **sessizce** eler. Kararı tabloya yaz;
kanıt/istatistikse o gezintiyi yazan sorgu `IgnoreQueryFilters()` kullanmalı (12.24b: KVKK rıza kanıtı böyle kayboluyordu).
⚠️ EF'in açılış uyarısına **güvenme** — bağımlı başına yalnız ilk gezintiyi söylüyor (15 uyarı, 19 ilişki).
⚠️ **Kabuk betiği yazarken** (`deploy/`): `if f` / `f || …` bağlamında çağrılan fonksiyonun içinde `set -e` **çalışmaz** —
başarısız adım sessizce geçer ve son komutun başarısı sonucu belirler. Hata yönü önemli bir koşuyu **ayrı bir süreçte** çağır.
⚠️ **`.env.prod.example`'a bir değişken eklerken compose'un onu konteynere geçirdiğini doğrula** (ya da tersi) —
`ProductionStackTests` iki yönü de kilitliyor; compose `.env`'i yalnız **yerine koyma** için okur (Y14).
⚠️ **Açılışta çalışan bir iş** (göç, seed, ısınma) yazarsan kilidi **veritabanına** koy
(`SchemaMigrationLock` deseni) — konteynerleşince iki replika aynı anda açılır ve iki
eşzamanlı `Migrate()`'in belirtisi hata değil **bozuk şemadır**.
⚠️ **Kullanıcıdan/dışarıdan gelen bir dosyayı diske yazacaksan `IFileStorageService`'ten geçir**
(§7 madde 87): tür, ad, yol ve boyut kapısı **orada** — çağıranda değil. Kendi `File.Write`'ını yazan
yol 12.24a'nın bulgusunu birebir tekrarlar (*koruma bir çağıranda yaşıyordu, ikinci çağıran unuttu*).
Yeni bir **görsel türü** gerekiyorsa `UploadPolicy.DetectImage` **ve** `UploadsStaticFiles`'ın uzantı
listesi **birlikte** genişler — yoksa dosya yazılır ama **404** ile servis edilir.
⚠️ **Bir ayarı REDDEDEN kapı** yazarken kabul edeceği bir değerin **gerçekten var olduğunu
ölç** (12.21b): iki kapı ayrı ayrı doğru olup birlikte geçilemez olabilir.
⚠️ **`wwwroot`'a dosya eklerken** en az bir yerden başvurulmalı — `wwwroot/lib` altındaki her
**dizin** ve `wwwroot/{css,js}` altındaki her **dosya** artık iki yönlü kilitli (12.20b).
⚠️ **Cihazda kalıcı bir şey saklarken üç soruyu sor** (§7 madde 85–86): kişisel veri/jeton
`shared_preferences`'a **yazılmaz** (`flutter_secure_storage`) · listeye **tavan** koy ·
🔴 **platform onu yedekliyor mu?** Android Auto Backup manifest sessizse **AÇIKTIR** ve
`allowBackup="false"` **tek başına** API 31+'te cihazdan cihaza aktarımı kapatmaz —
`dataExtractionRules` de şart, yoksa koruma **var görünür, yoktur**.
⚠️ **`main()`'e açılışta beklenen yeni bir adım eklerken** (depo · yapılandırma · ısınma)
adım **düşülebilir** olmalı: patlarsa belirti **siyah ekran** ve hata yakalayıcıları henüz
bağlı olmadığı için **tek rapor bile düşmez**. Sessizce düşmek de yetmez — düşüşün hem
**raporu** hem ekranda bir **cümlesi** olmalı, ve kilit **iki yönlü** yazılmalı (yoksa
*"her zaman bozuk de"* diyen gerçekleme de yeşil kalır).
⚠️ **Bir yorumda *"her değişiklikte / otomatik olarak"* gibi bir SIKLIK iddiası varsa çağrı
yerlerini SAY** (§7 madde 80'in yakalayamadığı yüz): `AdDraftStore`'un yorumu dört faz
boyunca kapsamadığı senaryoyu gerekçe olarak saydı.
⚠️ **Yeni bir `gin_trgm_ops` indeksi yazarken ifadeyi `lower(...)` yaz** (§7 madde 84):
projedeki her arama `ToLower().Contains(...)` üretiyor ve ifade indeksinde ifade **birebir**
eşleşmek zorunda — `title` ≠ `lower(title)`, indeks **sessizce** kullanılmaz. `A OR B` biçimli
bir aramada **her iki kolona da** indeks gerekir, yoksa `BitmapOr` kurulamaz ve tek indeks
hiçbir işe yaramaz. `TrigramIndexTests` kapsamı **`pg_indexes`'ten türetir**.
⚠️ **Yük ölçerken API'yi hız limiti kaldırılmış başlat**
(`RateLimiting__Global__PermitLimit=…`): yük üreticisi tek IP'dir, limit ilk saniyede dolar
ve **429 hızlı döndüğü için tablo ÇOK İYİ görünür**. `perf/baseline.js` bunu kırmızıya
düşürür ama sebebi bilmek gerekir.
⚠️ Moderasyon durumu yazarken ham literal (`"approved"`) **kullanma**, `AdStatuses.Approved`
gibi sabitleri kullan (§7 madde 79) — `ModerationSingleOwnerTests` yasak kelime dağarcığını
`*Statuses` sınıflarından **yansımayla** türetiyor.
⚠️ Yorumda bir **test adı**, **`Tip.Üye`** ya da **dosya yolu** anarsan gerçek olmak zorunda
(§7 madde 80) — ⚠️ `<see cref>`'i **derleyici denetlemiyor** (XML belge üretimi kapalı).
⚠️ Moderasyon alanına yazarken `CS8852` alırsan **çözüm alanı `set`'e açmak değil**, geçişi
varlığın bir metoduna taşımaktır (§7 madde 53 — açarsan test kırılır, bilerek). Ayrıca daha önce
kullanılmamış bir Tailwind sınıfı yazdıysan `npm run build` çalıştır — yoksa buton
**beyaz üstüne beyaz** çizilir (12.10 canlı bulgusu).
📋 **Görünmez sözleşme denetiminin Faz 0'ı (tasnif) ve
bulduğu yedi deliğin kapatılması (B1–B7) bitti:** çıktı `Memory_Bank/Contract_Audit.md` —
67 maddenin her birinin **kilit cinsi · risk · kilidi taşıyan dosya**. 67'sinin de testi
vardı; sorun **iddiası zayıf testler** (beş fazda beş kez patladı). Kapatılanlar: 6 · 15 ·
16 · 17 · 19 · 21 · 26; yedisinin de **bozma turu koşuldu**. 🔑 En değerlisi **madde 19**:
adı hiçbir önekle eşleşmeyen bir panel yazma aksiyonu artık sessizce `update` iznine değil
**kırmızıya** düşüyor (kapsam yansımayla türetiliyor) — o test ilk koşusunda **iki gerçek
vaka** buldu. ✅ **T1/T2 ve Faz A da bitti — DENETİM KAPANDI.** Faz A'da **beş delik daha** bulunup
kapatıldı (27 · 30 · 51 · 52 · 61); dördü **kapsam** deliğiydi ve dördü de kapsamı
**türeterek** (dizinden/tipten/yansımayla) kapatıldı. 🔑 En önemlisi **52**: 12.11 korumayı
derleyiciye taşımıştı ama **taramanın kendisi** hâlâ `Update*.cs` deseni tutuyordu — aynı
delik, aynı dosyada. **67 maddenin tamamı bugün 🟢/🟢🟢.**
🧹 Ardından **doküman bakım borçları kapatıldı**: `openapi.json` yenilendi (tek gerçek fark
`news` alanıydı — "üç alt-faz geride" teşhisi **ölçümle çürüdü**), `ARCHITECTURE.md` §4 adım 8
düzeltildi (`permissions`/`role_permissions` **çalışma anında hiç okunmuyor**), Progress.md'nin
**22 bayat kutusu** hizalandı, `Class1.cs` silindi. ➕ `Feature` aksiyonu artık `approve`
iznine tabi (manşet şeridi = §7 madde 19'un 5. tekrarı).
Plan: `Memory_Bank/Progress.md` → "FAZ 12".

> 🔑 **Panel süper admin parolası** `secrets/panel-admin.json`'dadır (git'e girmez; biçim ve
> davranış: `secrets/README.md`). Dosya varsa açılışta parola ona **hizalanır** — "parola neydi?"
> sorusu artık kaynağa değil o dosyaya sorulur.

## Çalıştır

```bash
docker compose up -d                          # Postgres · Redis · Seq
dotnet run --project KadirliApp.Api           # http://localhost:5005  (Swagger: /swagger)
dotnet run --project KadirliApp.Web           # admin paneli
# Panel varlıkları (YALNIZ Tailwind sınıflarını / 3. taraf sürümünü değiştirdiyseniz):
cd KadirliApp.Web && npm install && npm run build   # → wwwroot/css/panel.css + wwwroot/lib/*
cd mobile && flutter pub get && flutter run   # mobil (Android emülatörü / iOS simülatörü)

# Üretim yığını (Faz 12.21) — imajlar + bağımlılıklar birlikte:
cp .env.prod.example .env                                  # doldurun; .env git'e GİRMEZ
docker compose -f docker-compose.prod.yml up -d --build     # panel :8081, api :8080
```
API `Production`'da yalnız **bir giriş yolu açıksa** açılır (Y18): KARAR 1 bileşimi `AUTH_PHONE_ENABLED=false`
+ `AUTH_SOCIAL_ENABLED=true` + `GOOGLE_WEB_CLIENT_ID` (`.env.prod.example`). İkisi de kapalıysa guard durdurur.

Mobil base URL: Android emülatörü `10.0.2.2:5005`, iOS simülatörü `localhost:5005`,
gerçek cihaz `--dart-define=API_BASE_URL=http://<LAN-IP>:5005`.

## Denetle (her oturum sonunda yeşil olmalı)

```bash
dotnet test KadirliApp.Tests                  # Docker açık olmalı (Testcontainers)
cd mobile && flutter analyze && flutter test
```

Golden (görsel regresyon) testleri `flutter test` içinde koşar. Bilerek düzen
değiştirdiyseniz `flutter test --update-goldens test/golden` ile referansları
yenileyin ve **PNG farkını gözle inceleyin** — ayrıntı `mobile/README.md`.

## Hangi dokümanı ne zaman okumalı

| Soru | Dosya |
|---|---|
| **"Neyin nerede? Nasıl modül eklerim/değiştiririm/kaldırırım?"** | **`ARCHITECTURE.md`** ← harita, önce buraya bak |
| "Mobil istemci sunucuyla nasıl konuşuyor?" | `Memory_Bank/API_CONTRACT.md` |
| "Bu karar neden böyle verilmiş?" | `Memory_Bank/Progress.md` (faz faz) · `Memory_Bank/Active_Context.md` (son durum) |
| **"Ne kaldı, hangi faz açık?"** | **`Memory_Bank/Progress.md` → en üstteki 🚦 AÇIK MADDELER PANOSU** (yalnız açıklar; kapanan satır silinir) |
| **"Bu görünmez sözleşme gerçekten kilitli mi, kilidi nerede?"** | **`Memory_Bank/Contract_Audit.md`** (101 madde × kilit cinsi/risk/dosya) |
| "Bu .NET kalıbı ne demek?" | `DOTNET_MASTERCLASS.md` |
| "Mobil tasarım sistemi / UX kuralları?" | `Memory_Bank/MOBILE_UX_PLAN.md` |
| "Uçların makine-okur şeması?" | `docs/openapi.json` |
| "Mobil kurulum / canlı doğrulama komutları?" | `mobile/README.md` |
| "Kod review istiyorum, nelere dikkat edilmeli?" | `CODE_REVIEW_CHECKLIST.md` |

⚠️ **`ARCHITECTURE.md` §7 "Görünmez sözleşmeler"i okumadan backend'e dokunma.** Orada
listelenen 101 bağımlılık bozulduğunda kimse hata almaz — mobil sadece sessizce yanlış
davranır. Hepsi testle kilitli: 1–22 `InvisibleContractsTests.cs`, 23–26 `PanelBusinessRuleTests.cs`,
27 `PanelPowerOutageFilterTests.cs`, 28 `PanelTrashTests.cs`,
29 `PanelBulkActionTests.cs`, 30 `PanelSortingTests.cs`,
31–33 `PanelErrorLogTests.cs` + `Unit/Application/Observability/`,
34–36 `PanelLoginAttemptTests.cs` + `Unit/Application/Security/`,
37–39 `PanelPushCampaignTests.cs` + `Unit/Application/Notifications/`,
40–42 `PanelPowerOutageNeighborhoodTests.cs` + `Unit/Application/PowerOutages/`,
43–45 `PanelEventDistrictTests.cs` + `Unit/Application/Events/`,
46–48 `PanelTransportFieldModelTests.cs` + `Unit/Application/Transport/`,
**49–50 istemci tarafı** → `mobile/test/features/transport/`
(`operating_days_test.dart` · `departure_times_test.dart` · `transport_screen_test.dart`),
**51** → `Integration/Architecture/PanelExternalOriginTests.cs` (kaynak taraması) +
`Integration/Panel/PanelContentSecurityPolicyTests.cs` (canlı yanıt) +
`Unit/Web/PanelAssetGuardTests.cs` (yayın kapısı),
**52–53** → `Integration/Architecture/ModerationSingleOwnerTests.cs` (yapısal) +
`Integration/Panel/PanelModerationOwnershipTests.cs` (davranış) + `Unit/Application/Moderation/`,
**54–57** → `Unit/Application/News/` + `Integration/News/` +
`Integration/Architecture/NewsSourceOwnershipTests.cs` (yapısal — **kaynak taraması değil
yansıma**), **58–60** → `Integration/Panel/PanelNewsTests.cs` + `Unit/Application/News/`
(`NewsSearchTests` · `NewsStatesTests`), **61–62 istemci tarafı** →
`mobile/test/features/news/` (`news_body_test.dart` · `news_screen_test.dart` ·
`news_detail_screen_test.dart` · `news_card_test.dart`),
**71–74** → `Unit/Application/Legal/` + `Integration/Legal/`
(`LegalConsentTests` · `LegalPublishTests`) + `Integration/Panel/PanelLegalTests.cs` +
`Integration/Architecture/LegalImmutabilityStructureTests.cs` (**yansıma** — kaynak taraması değil),
**75–76 istemci tarafı** → `mobile/test/features/legal/`
(`consent_selection_test.dart` · `register_consent_test.dart` · `reconsent_test.dart` ·
`legal_documents_screen_test.dart`), **77** → `Integration/Legal/LegalVersionEndpointTests.cs`
(**iki yönlü**: taslak 404 *ve* yayınlanmış sürümün döndüğü),
**78–80** → `Unit/Application/Common/DevelopmentOnlyBehaviorTests.cs` (saf, **iki yönlü**) +
`Integration/Architecture/DevelopmentOnlyCommandTests.cs` (**yansıma** — boru hattı kaydı *ve
sırası*) + `Integration/Panel/PanelSeedActionTests.cs` (davranış; ⚠️ **sahte** `IMockDataSeeder`
ile — gerçeği paylaşılan panel veritabanına yazardı) +
`Integration/Dashboard/MockDataSeederTests.cs` (seeder'ın **kendi** veritabanı) +
`ModerationSingleOwnerTests`'in 12.19c ayağı + `Integration/Architecture/CommentReferenceTests.cs`,
**68–70** → `Unit/Infrastructure/SocialTokenVerifierTests.cs` +
`Unit/Infrastructure/JwtProviderSocialTokenTests.cs` +
`Unit/Application/Auth/SocialProvidersTests.cs` + `Integration/Auth/SocialLoginTests.cs` —
⚠️ **70 Y18'de tersine döndü** → yeni kilidi `Integration/Auth/PhonelessRegistrationTests.cs` (iki yönlü) +
`Unit/Api/ProductionReadinessGuardTests.cs` + `mobile/test/features/profile/current_user_model_test.dart`,
**81** → `Integration/Panel/PanelAuthenticationTests.cs` (**üç ayaklı**: `FallbackPolicy`'nin
varlığı **çalışan uygulamanın servislerinden** okunur · muafiyet **aksiyon** granülaritesinde ·
iskele adresleri **oturumlu** istemciyle 404 doğrulanır — anonim yanıt "silindi" ile
"korumalı"yı ayırt edemez, ikisi de 302'dir).,
**83** → `Unit/Application/Performance/` (`RequestHistogramTests` · `PerformanceBehaviorTests`) +
`Integration/Panel/PanelPerformanceTests.cs`,
**84** → `Integration/Architecture/TrigramIndexTests.cs` (**kapsam `pg_indexes`'ten türer**,
migration taramasından değil),
**85–86 istemci tarafı** → `mobile/test/core/preferences/app_preferences_test.dart` (**iki
yönlü**: bozulmada düşer *ve* sağlamda "bozuk" demez) +
`mobile/test/features/settings/settings_screen_widget_test.dart` (dürüstlük ayağı) +
`mobile/test/release/release_config_test.dart` (yedekleme kapısının **iki yönü**) +
`mobile/test/features/{news/saved_news_store_test,ads/ad_draft_store_test,taxis/recent_taxi_calls_store_test}.dart`
(madde **62**'nin 12.23'te yazılan davranış ayağı).,
**87** → `Unit/Application/Files/UploadPolicyTests.cs` (saf) + `Unit/Infrastructure/FileStorageGateTests.cs`
(**yansıma** — her `IFileStorageService` gerçeklemesi) + `Integration/Panel/PanelUploadSecurityTests.cs` +
`Integration/Security/ApiSecurityHeadersTests.cs`,
**88** → `Unit/Application/AppVersion/` + `Integration/AppVersion/AppVersionEndpointTests.cs` (**anonimlik**) +
`mobile/test/core/update/update_policy_test.dart` (iki yönlü + fail-open),
**89–90 istemci tarafı** → `mobile/test/core/network/api_client_test.dart` (429/5xx korur · 403 temizler) +
`mobile/test/release/release_config_test.dart` (flavor kapısı; Kotlin kapısını Dart çalıştıramaz — iki yön gerçek derlemeyle ölçüldü).
**91** → `Integration/Architecture/BackgroundJobOwnershipTests.cs` (işlerin tek sahibi API — **iki yönlü**),
**92** → `Unit/Deploy/ProductionStackTests.cs` (şablon ↔ compose **iki yönlü** + yığının dört kararı) +
`Unit/Web/PanelDataProtectionTests.cs`,
**93 istemci tarafı** → `mobile/test/features/auth/social_sign_in_test.dart` (Google girişi · telefon bayrağı **iki yönlü**) +
`mobile/test/release/release_config_test.dart` (client id kapısı),
**94** → `Integration/Deploy/BackupScriptTests.cs` (betiğin **kendisi**, gerçek `postgres:15`'te) + `Unit/Deploy/ProductionStackTests.cs`,
**95** → `Unit/Infrastructure/QueryFilterRelationshipTests.cs` (**kapsam EF modelinden**) + `Integration/Legal/LegalConsentTests.cs`,
**96** → `Integration/Legal/PublicPagesTests.cs` + `Unit/Deploy/ProductionStackTests.cs` (adres dört dosyada) + `Unit/Api/ProductionReadinessGuardTests.cs`,
**97** → `Integration/Panel/PublicationNotificationTests.cs` (MediatR üzerinden · `pg_indexes` · gelen kutusu süzgeci),
**98** → `Integration/Auth/EmailLoginTests.cs` + `Unit/Application/Auth/EmailAddressesTests.cs` + `Unit/Api/ProductionReadinessGuardTests.cs` + `mobile/test/features/auth/email_login_test.dart`,
**99 istemci tarafı** → `mobile/test/features/auth/login_flow_widget_test.dart` (**iki yönlü**: 10 adres → Giriş **ve** `/yasal` açık),
**100 istemci tarafı** → `mobile/test/features/onboarding/onboarding_test.dart` (**iki yönlü**: tanıtım var/yok + yarışın iki yönü) +
`mobile/test/features/notifications/{push_controller_test,notification_soft_ask_test}.dart`,
**101** → `Unit/Application/Notifications/PushQueuePolicyTests.cs` (saf, iki yönlü) + `Integration/Notifications/PushNotificationsJobTests.cs`
(öncelik · döngü · tavan · sıfır bütçe) + `Integration/Panel/PanelPushQueueTests.cs` (pano kartı).

## Değişmez kurallar

1. **Katman yönü** `Domain ← Application ← Infrastructure ← Api/Web`. Yanlış yön
   **derlenmez** (proje referanslarıyla zorlanmış) — disiplin meselesi değil.
2. **Kontrat additive.** DTO'ya alan eklemek serbest; alan silmek/yeniden adlandırmak
   mağazadaki eski sürümleri kırar → sürüm planı gerekir (`ARCHITECTURE.md` §5).
3. **Public uç yalnız yayınlanmış içerik döndürür**: onaylı + aktif + silinmemiş + süresi
   geçmemiş. Filtreyi controller'da zorla, DTO'dan gelene güvenme.
4. **Panel uçları** `AdminApiControllerBase`'den türer ve `[RequirePermission(modül, eylem)]`
   taşır. (Yapısal test bunu denetliyor.) **Razor panelinde** karşılığı
   `[Authorize(Roles = "admin,super_admin,moderator")]` + `[PanelPermission("<modül>")]` +
   `PanelMenu.Items` satırıdır — üçü aynı modül anahtarını kullanır.
   **Yalnız admin'e açık ekranda** (Personel, Denetim İzi, Çöp Kutusu, Hata Kayıtları,
   Giriş Denemeleri, Bildirim Gönderimleri) desen farklıdır: rol listesinde `moderator` **yok**, `[PanelPermission]`
   **yok**, menü satırının `Module`'ü **`null`** ve controller adı `AdminOnlyControllers`'ta —
   aksi hâlde izin matrisinde *karşılığı olmayan* bir yetki belirir (`ARCHITECTURE.md` §3).
   ✅ **12.2'de yapısal testle kilitlendi** (`AdminOnlyControllers_AreOutsideThePermissionMatrix`);
   `StaffAdmin`'in bilinen ihlali aynı fazda düzeltildi ve ölü izinler migration'la temizlendi.
5. **"İşlevsiz buton yok"** — mobilde her buton bir uca ya da bir ekrana gider.
   Modül kaydı tek yerde: `mobile/lib/core/navigation/app_modules.dart`.
6. **Arayüz Türkçe**, kod ve kimlikler İngilizce. Kullanıcıya teknik/İngilizce hata
   mesajı gösterilmez. **Panelde** durum/rol asla ham basılmaz — `PanelDisplay.Status()` /
   `.Role()` + `_StatusBadge` partial'ı kullanılır; para `PanelDisplay.TL()`'den geçer
   (panel `InvariantCulture`'a sabit olduğu için `ToString("C2")` `¤` basar).
7. **Sırlar commit edilmez**: `secrets/`, `google-services.json`, `GoogleService-Info.plist`
   `.gitignore`'da. `secrets/README.md` neyin nasıl edinileceğini anlatır.
8. **Oturum sonunda**: `dotnet test` + `flutter analyze` + `flutter test` yeşil,
   `Memory_Bank/Progress.md` ve `Active_Context.md` güncel, commit atılmış.

## Yeni bir modül mü ekleyeceksin?

`ARCHITECTURE.md` §4'teki 18 adımlı reçeteyi sırayla uygula. Son adımı atlamayın:
modülü **`ARCHITECTURE.md` tablosuna yazmadan** `dotnet test` yeşile dönmez
(`ArchitectureDocTests` dokümanı gerçekle karşılaştırıyor — doküman bilerek çürüyemiyor).
