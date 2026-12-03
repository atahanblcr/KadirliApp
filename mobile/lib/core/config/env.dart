import 'dart:io' show Platform;

import 'package:flutter/foundation.dart';

/// Uygulama ortamı (flavor). Derleme zamanında `--dart-define` ile seçilir:
/// `flutter run --dart-define=FLAVOR=prod`
enum AppFlavor { dev, prod }

/// Ortam yapılandırması — base URL, flavor, dev kolaylıkları.
///
/// ⚠️ Android emülatöründe `localhost` cihazın kendisidir; makinenin
/// localhost'una `10.0.2.2` ile erişilir. iOS simülatörü ise host ağını
/// paylaşır → `localhost` çalışır. Gerçek cihazda makinenin LAN IP'si
/// gerekir → `--dart-define=API_BASE_URL=http://192.168.x.x:5005`.
abstract final class Env {
  static const String _flavorName = String.fromEnvironment('FLAVOR', defaultValue: 'dev');

  /// `--dart-define=API_BASE_URL=...` verilirse her şeyi ezer (gerçek cihaz testi).
  static const String _baseUrlOverride = String.fromEnvironment('API_BASE_URL');

  /// Prod API kökü. Domain netleşince (11.15) burası güncellenir.
  static const String _prodBaseUrl = 'https://api.kadirli.app';

  static const int apiPort = 5005;

  /// Gizlilik politikası adresi — **mağaza zorunluluğu**.
  ///
  /// Hem Play Console hem App Store Connect yayın formunda bu bağlantıyı ister,
  /// ayrıca uygulamanın **içinden** de erişilebilir olmalı (Ayarlar → Hakkında).
  /// ⚠️ Faz 11.16: adres burada tek yerde tutuluyor; yayından önce sayfanın
  /// gerçekten yayında olduğu doğrulanmalı — 404 veren bir politika bağlantısı
  /// inceleme reddi sebebidir.
  static const String privacyPolicyUrl = 'https://kadirli.app/gizlilik';

  /// Google ile giriş için **web** OAuth istemci kimliği (Play 🚀 0 / Y19).
  ///
  /// Android'de kimlik jetonunun `aud`'u bu değer olur ve sunucu onu
  /// `Auth:Social:Google:ClientIds` listesinde arar (§7 madde 68) — Android
  /// istemcisinin kendi kimliği DEĞİL. Boşsa Google girişi bu derlemede
  /// yapılandırılmamıştır; 🔴 prod app bundle'ı onsuz **derlenmez**
  /// (`android/app/build.gradle.kts`): telefon girişi prod'da kapalı olduğu için
  /// o derlemede **hiçbir giriş yolu** kalmazdı ve bunu yalnız kullanıcı görürdü.
  static const String googleServerClientId = String.fromEnvironment('GOOGLE_SERVER_CLIENT_ID');

  /// iOS istemci kimliği. ⚠️ iOS'ta Google SDK'sı `Info.plist`'te URL şeması
  /// eksikse **yerel bir istisnayla çöker** (Dart'tan yakalanamaz) → bu değer
  /// yoksa iOS'ta Google girişi hiç başlatılmaz. (iOS bugün kapsam dışı — Apple
  /// hesabı yok; açılırken Apple ile giriş de zorunlu, App Store 4.8.)
  static const String googleIosClientId = String.fromEnvironment('GOOGLE_IOS_CLIENT_ID');

  static const String _phoneLoginOverride = String.fromEnvironment('PHONE_LOGIN');

  static const String _emailLoginOverride = String.fromEnvironment('EMAIL_LOGIN');

  /// E-posta + kod ile giriş bu derlemede görünür mü (3 Ara 2026).
  ///
  /// Telefon bayrağının aynası: **dev'de açık, prod'da kapalı**; prod'da
  /// `--dart-define=EMAIL_LOGIN=true` ile açılır. Sunucudaki `Auth:Email:Enabled`'ın
  /// istemci aynasıdır — üretimde ikisi birlikte, alan adı + SPF/DKIM + SMTP hazır
  /// olduğunda açılır (yoksa kodlar ulaşmaz; sunucu kapalıyken ekran
  /// `EMAIL_LOGIN_DISABLED` alır).
  static bool get emailLoginEnabled =>
      resolvePhoneLogin(flavorName: _flavorName, override: _emailLoginOverride);

  /// Telefon + OTP girişi bu derlemede görünür mü (KARAR 1 · Y19).
  ///
  /// Varsayılan: **dev'de açık, prod'da kapalı**. Dev'de açık olmasının sebebi
  /// pratik: Google girişi OAuth istemcileri (Y20) açılmadan çalışmaz ve
  /// emülatörde başka giriş yolu kalmazdı. Prod'da yalnız
  /// `--dart-define=PHONE_LOGIN=true` ile açılır — sunucudaki
  /// `Auth:Phone:Enabled` bayrağının istemci aynası (ikisi birlikte açılmalı;
  /// sunucu kapalıyken açılan ekran `PHONE_LOGIN_DISABLED` alır).
  static bool get phoneLoginEnabled =>
      resolvePhoneLogin(flavorName: _flavorName, override: _phoneLoginOverride);

  /// [phoneLoginEnabled]'ın saf çekirdeği — testte iki yönü de ölçülebilsin diye.
  @visibleForTesting
  static bool resolvePhoneLogin({required String flavorName, required String override}) {
    if (override == 'true') return true;
    if (override == 'false') return false;
    return flavorName != 'prod';
  }

  static AppFlavor get flavor => _flavorName == 'prod' ? AppFlavor.prod : AppFlavor.dev;

  static bool get isDev => flavor == AppFlavor.dev;
  static bool get isProd => flavor == AppFlavor.prod;

  /// API kökü — sonunda `/` YOK. Tüm uçlar `/v1/...` ile başlar
  /// (API_CONTRACT §1) ve görsel URL'leri de bu köke eklenir (§7).
  static String get apiBaseUrl {
    if (_baseUrlOverride.isNotEmpty) return _stripTrailingSlash(_baseUrlOverride);
    if (isProd) return _prodBaseUrl;
    return _devBaseUrl;
  }

  static String get _devBaseUrl {
    // kIsWeb: Flutter Web hedefi opsiyonel; tarayıcı host'un localhost'unu görür.
    if (kIsWeb) return 'http://localhost:$apiPort';
    if (Platform.isAndroid) return 'http://10.0.2.2:$apiPort';
    return 'http://localhost:$apiPort';
  }

  /// Ağ isteklerini logla (yalnız dev + debug build).
  static bool get enableNetworkLogs => isDev && kDebugMode;

  /// Dev araçları (tasarım önizleme ekranı, OTP otomatik doldurma vb.).
  static bool get showDevTools => isDev && kDebugMode;

  static String _stripTrailingSlash(String url) =>
      url.endsWith('/') ? url.substring(0, url.length - 1) : url;
}
