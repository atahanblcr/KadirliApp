/// Rota yolları tek yerde — string kopyalamak yok.
///
/// Faz 11 ilerledikçe burası büyür (11.13 push deep-link hedefleri).
abstract final class AppRoutes {
  // --- Alt sekmeler (11.4) ---
  /// Ana Sayfa (Hub) — 1. sekme.
  static const home = '/';
  static const ads = '/ilanlar';
  static const notifications = '/bildirimler';
  static const profile = '/profil';

  /// Sekme sırası — `StatefulShellRoute` dal indeksleriyle birebir.
  static const tabs = [home, ads, notifications, profile];

  // --- Kimlik doğrulama (11.3) ---
  /// Açılış: oturum kararı burada verilir, sonra yönlendirilir.
  static const splash = '/acilis';

  /// Giriş — Google öncelikli (Play 🚀 0 / Y19, KARAR 1).
  static const login = '/giris';

  /// Karşılama ekranları (3 Ara 2026, 4. oturum) — oturumsuz + tanıtımı
  /// görmemiş kullanıcının ilk ekranı. Oturum açıkken girilmez ([authFlow]).
  static const onboarding = '/tanitim';

  /// Telefon + OTP girişi — **yalnız** `phoneLoginEnabledProvider` açıkken
  /// (dev derleme ya da `PHONE_LOGIN=true`); kapalıyken router `/giris`'e çevirir.
  static const phoneLogin = '/giris/telefon';
  static const otpVerify = '/giris/kod';

  /// Telefon girişinin ekranları — bayrak kapalıyken **ikisi de** kapalıdır.
  static const phoneFlow = {phoneLogin, otpVerify};
  static const register = '/kayit';

  /// E-posta + kod ile giriş (3 Ara 2026) — tek ekran iki adım; yalnız bayrak açıkken.
  static const emailLogin = '/giris/eposta';

  // --- Ayarlar / Kontrol + Profil (11.5) ---
  static const settings = '/ayarlar';

  /// Profil düzenleme (`PATCH /v1/users/me`) — oturum zorunlu.
  static const profileEdit = '/profil/duzenle';

  /// Hesabı sil (`DELETE /v1/users/me`) — oturum zorunlu, mağaza şartı.
  static const accountDelete = '/ayarlar/hesabi-sil';

  // --- Hukuki metinler / KVKK (12.17) ---

  /// Yayında olan hukuki metinlerin listesi + kullanıcının rıza durumu.
  static const legal = '/yasal';

  /// Tek hukuki metin — `/yasal/<type>` (`kvkk_aydinlatma`, `acik_riza`…).
  ///
  /// ⚠️ [legal]'in **alt rotası değil, kardeşi** (11.7/11.9 dersi): go_router iç
  /// içe rotada üst ekranı da kurar → kayıt akışındaki bir kullanıcı metni
  /// okumak istediğinde arkada liste ekranı açılıp gereksiz istek atardı.
  static String legalDocument(String type) => '$legal/$type';

  /// **Onayladığınız sürümün** metni — `/yasal-surum/<versionId>` (12.17 eki).
  ///
  /// ⚠️ `/yasal/surum/:id` **yazılmadı**: `/yasal/:type` deseni `surum`
  /// sözcüğünü de bir belge türü sanardı (12.14'ün `kaydedilenler` tuzağının
  /// birebir aynısı).
  static const legalVersionPrefix = '/yasal-surum';

  static String legalVersion(String versionId) => '$legalVersionPrefix/$versionId';

  /// Yeniden onay ekranı — yeni sürüm `requiresReconsent` işaretliyse.
  static const reconsent = '/yasal-onay';

  /// 🔑 **Kayıt akışı yarım kalmışken açılabilen tek ekran kümesi.**
  ///
  /// Yönlendirme kuralı "kayıt yarım kaldıysa tek çıkış kayıt ekranıdır" diyor
  /// (bkz. `app_router._redirect`). Hukuki metin **istisna olmak zorunda**:
  /// onay kutusunun yanındaki "Oku" bağlantısı kullanıcıyı kayıt ekranına geri
  /// fırlatsaydı, **okumadan onaylamaktan başka seçenek kalmazdı** — yani bu
  /// bloğun tamamı boşa giderdi.
  static bool isLegalReading(String location) =>
      location == legal ||
      location.startsWith('$legal/') ||
      location.startsWith('$legalVersionPrefix/');

  // --- İlanlar Bölüm 2 (11.9) ---

  /// İlan verme formu (`POST /v1/ads`) — oturum zorunlu.
  ///
  /// Kabuğun **dışında** tam ekran: uzun ve odaklanmış bir görev, alt sekme
  /// çubuğu kullanıcıyı formun ortasında başka yere davet etmemeli.
  static const adCreate = '/ilan-ver';

  /// İlan düzenleme (`PUT /v1/ads/{id}`) — aynı form, kategori kilitli.
  ///
  /// ⚠️ Bilinçli olarak `/ilan-ver`in **alt rotası değil**: go_router iç içe
  /// rotada üst ekranı da kurar (11.7 tuzağı) → düzenlemeye girerken arkada
  /// "yeni ilan" formu açılıyor, kategori isteği atıyor ve taslak diyaloğunu
  /// düzenleme ekranının üstüne fırlatıyordu.
  static const adEditPrefix = '/ilan-duzenle';

  static String adEdit(String id) => '$adEditPrefix/$id';

  /// "İlanlarım" (`GET /v1/users/me/ads`) — Profil sekmesinin alt rotası.
  static const myAds = '/profil/ilanlarim';

  /// "Favorilerim" (`GET /v1/users/me/favorites`) — Profil sekmesinin alt rotası.
  static const myFavorites = '/profil/favorilerim';

  // --- Modül ekranları (11.6+ dolduracak; bugün "yakında" ekranı) ---
  static const announcements = '/duyurular';
  static const powerOutages = '/kesintiler';

  /// Duyuru detayı — `/duyurular/<id>`. **11.13 push deep-link hedefi**
  /// (bildirimin `data.relatedId`'si doğrudan buraya gider).
  static String announcementDetail(String id) => '$announcements/$id';

  /// Kesinti detayı — `/kesintiler/<id>`.
  static String powerOutageDetail(String id) => '$powerOutages/$id';

  /// İlan detayı — `/ilanlar/<id>` (11.8). İlanlar bir **sekme** olduğu için
  /// detay o dalın alt rotası: alt sekme çubuğu yerinde kalır, geri liste
  /// konumuna döner.
  static String adDetail(String id) => '$ads/$id';

  /// Eczane detayı — `/eczaneler/<id>` (11.7).
  static String pharmacyDetail(String id) => '$pharmacies/$id';

  /// Rehber kaydı detayı — `/rehber/<id>` (11.7).
  static String guideItemDetail(String id) => '$guide/$id';

  /// Etkinlik detayı — `/etkinlikler/<id>` (11.10).
  static String eventDetail(String id) => '$events/$id';

  /// Kampanya detayı — `/kampanyalar/<id>` (11.10).
  static String campaignDetail(String id) => '$campaigns/$id';

  /// Vefat ilanı detayı — `/vefat/<id>` (11.11).
  static String deathDetail(String id) => '$deaths/$id';

  /// Taksi sürücüsü detayı — `/taksi/<id>` (11.11).
  static String taxiDriverDetail(String id) => '$taxis/$id';

  /// Mekan detayı — `/mekanlar/<id>` (11.11).
  static String placeDetail(String id) => '$places/$id';

  /// Haber detayı — `/haberler/<id>` (12.14). **12.15 push deep-link hedefi**
  /// (`relatedType = "news"`).
  static String newsDetail(String id) => '$news/$id';

  /// "Kaydedilenler" — yerel yer imi listesi (12.14 eki).
  ///
  /// ⚠️ `/haberler`in **alt rotası değil, kardeşi**. İki sebep: go_router iç
  /// içe rotada üst ekranı da kurar (arka planda haber/kategori isteği atardı)
  /// ve `/haberler/:id` deseni `kaydedilenler` sözcüğünü de **kimlik sanardı**.
  static const savedNews = '/kaydedilen-haberler';

  static const pharmacies = '/eczaneler';
  static const guide = '/rehber';
  static const deaths = '/vefat';
  static const taxis = '/taksi';
  static const places = '/mekanlar';
  static const events = '/etkinlikler';
  static const campaigns = '/kampanyalar';
  static const transport = '/ulasim';
  static const complaints = '/sikayet';

  /// Haberler (12.14) — 13. modül.
  static const news = '/haberler';

  /// Şikayet/istek gönderme formu (`POST /v1/complaints`).
  ///
  /// ⚠️ `/sikayet`in **alt rotası değil, kardeşi** (11.9/11.11 dersi: go_router
  /// iç içe rotada üst ekranı da kurar → arkada "Bildirimlerim" açılıp
  /// gereksiz istek atardı).
  ///
  /// ⚠️ `protectedPrefixes`'e de **yazılmadı**: uç anonim gönderime açık
  /// (`[AllowAnonymous]`), kullanıcıyı Giriş'e atmak bildirimi engellerdi.
  static const complaintCreate = '/sikayet-bildir';

  /// Bir içeriği şikayet etme kısayolu (ilan detayı → "Şikayet et").
  /// Form türü/ilgili kaydı sorgu parametreleriyle önden doldurur.
  static String complaintForContent({
    required String module,
    required String id,
    String? title,
  }) {
    final query = <String, String>{
      'tur': 'content',
      'modul': module,
      'kayit': id,
      if (title != null && title.trim().isNotEmpty) 'baslik': title.trim(),
    };
    final encoded = query.entries
        .map(
          (entry) =>
              '${entry.key}=${Uri.encodeQueryComponent(entry.value)}',
        )
        .join('&');
    return '$complaintCreate?$encoded';
  }

  // --- Geliştirici (yalnız debug) ---
  static const designPreview = '/gelistirici/tasarim';
  static const networkProbe = '/gelistirici/ag';

  /// Giriş akışının ekranları — oturum açıkken buralara girilmez.
  static const authFlow = {
    onboarding,
    login,
    phoneLogin,
    otpVerify,
    emailLogin,
    register,
  };

  /// **Oturum zorunlu** rota önekleri. Anonim kullanıcı bunlara giderse
  /// `/giris`e yönlendirilir.
  ///
  /// ⚠️ **Sekmeler bilinçli olarak burada DEĞİL.** Bildirimler/Profil sekmesine
  /// dokunan misafir sert yönlendirmeyle sekme kabuğundan atılmaz; ekranın
  /// içinde nazik `SignInPrompt` daveti görür (MOBILE_UX_PLAN §7 + 11.3'ün
  /// "misafir gezinme birinci sınıf" kararı). Bu liste, sekme dışı **gerçek
  /// korumalı ekranlar** içindir (11.5 profil düzenleme / hesap silme,
  /// 11.9 "ilan ver" gibi).
  ///
  /// ⚠️ `startsWith` ile eşleşir → `/profil` (sekme) buraya TAKILMAZ, yalnız
  /// `/profil/duzenle` takılır.
  static const protectedPrefixes = <String>[
    profileEdit,
    accountDelete,
    // 11.9: ilan verme/düzenleme ve me-scoped listeler.
    adCreate,
    adEditPrefix,
    myAds,
    myFavorites,
    // 12.17: yeniden onay ekranı (`POST /v1/users/me/consents` `[A]`).
    // ⚠️ `legal` ve `legalVersionPrefix` bilerek **yok**: metinler anonim
    // okunabilir olmak zorunda (kayıt akışı henüz oturum açmamış kullanıcıyla
    // çalışıyor ve mağaza da uygulama içinden erişim istiyor).
    reconsent,
  ];

  static bool requiresAuth(String location) =>
      protectedPrefixes.any(location.startsWith);
}
