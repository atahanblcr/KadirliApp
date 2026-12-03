import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/network.dart';
import '../../../core/push/push_messaging.dart';
import '../application/push_controller.dart';

/// Cihazın push token'ını okuyan kaynak.
///
/// 11.3'te bilinçli olarak `null` dönüyordu (firebase_messaging kurulu değildi);
/// 11.13'te gerçeklendi.
///
/// 🔴 **3 Ara 2026 (4. oturum) — bu kaynak artık İZİN İSTEMEZ, yalnız bakar.**
/// 11.13'ten beri izin girişin hemen ardından, **bağlamsız** isteniyordu:
/// kullanıcı Google hesabını seçer seçmez önüne "Kadirli bildirim göndermek
/// istiyor" diyaloğu çıkıyordu. Android 13+'ta iki retten sonra sistem **bir
/// daha sormaz** → kesinti bildirimi o kullanıcıya bir daha hiç gelmez ve bunu
/// hiçbir log söylemez. İzin artık yalnız açıklamalı bir ekrandaki
/// "Bildirimleri aç" ile istenir ([PushCoordinator.enableNotifications]); giriş
/// sonrası kayıt yalnız izin **zaten verilmişse** jetonu okur.
///
/// Sıra hâlâ önemli: izinsiz `getToken()` Android 13+ ve iOS'ta ya boş döner ya
/// da bildirim cihaza hiç düşmez → izin `granted` değilse jeton istenmez.
final deviceFcmTokenProvider = Provider<Future<String?> Function()>((ref) {
  return () async {
    final messaging = ref.read(pushMessagingProvider);
    if (!messaging.isAvailable) return null;

    final permission = await messaging.currentPermission();
    if (permission != PushPermission.granted) return null;

    return messaging.getToken();
  };
});

/// `POST /v1/notifications/fcm-token` — cihaz token'ını oturuma bağlar.
///
/// Sunucu aynı token'ı başka kullanıcıdan temizliyor (cihaz hesap değiştirme
/// senaryosu, Faz 10.3) → istemcinin ekstra bir şey yapması gerekmez.
class FcmTokenService {
  FcmTokenService({
    required this.api,
    required this.readDeviceToken,
    required this.tokenStore,
  });

  final ApiClient api;
  final TokenStore tokenStore;
  final Future<String?> Function() readDeviceToken;

  /// Giriş/kayıt başarısından sonra — ve izin açıklama ekranında verildiğinde —
  /// çağrılır. Token yoksa (izin **henüz** verilmedi ya da Firebase
  /// yapılandırılmamış) sessizce çıkar; **izin istemez** (yukarıdaki gerekçe).
  Future<void> registerAfterLogin() async {
    await registerToken(await readDeviceToken());
  }

  /// Token yenilendiğinde de aynı yol kullanılır — FCM token'ı zaman zaman
  /// kendiliğinden değişir ve yenisi kaydedilmezse **push sessizce kesilir**.
  ///
  /// **Hata yutulur:** push kaydı başarısız olsa da oturum açılmıştır,
  /// kullanıcıya hata göstermek yanıltıcı olur.
  ///
  /// 🐛 **Oturum yoksa istek atılmaz** (3 Ara 2026, 4. oturum — canlı
  /// emülatörde yakalandı): tanıtımda izin verildiği an FCM ilk jetonu üretip
  /// `onTokenRefresh` yayıyor ve bu yol oturumsuz kullanıcı adına
  /// `POST /v1/notifications/fcm-token` → **401** üretiyordu. Kural burada,
  /// tek sahipte: çağıran kim olursa olsun (yenileme, giriş, açıklama sayfası).
  /// Jeton kaybolmaz — girişte `registerAfterLogin` onu yeniden okur.
  Future<void> registerToken(String? token) async {
    if (token == null || token.isEmpty) return;
    if (!await tokenStore.hasSession()) return;
    try {
      await api.post('/v1/notifications/fcm-token', body: {'token': token});
    } on ApiException catch (error) {
      debugPrint('FCM token kaydı atlandı: ${error.code}');
    }
  }
}

final fcmTokenServiceProvider = Provider<FcmTokenService>(
  (ref) => FcmTokenService(
    api: ref.watch(apiClientProvider),
    readDeviceToken: ref.watch(deviceFcmTokenProvider),
    tokenStore: ref.watch(tokenStoreProvider),
  ),
);
