import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/preferences/app_preferences.dart';
import '../../../core/push/push_messaging.dart';

/// Açıklamalı bildirim izni (soft-ask) **soruldu mu?** — tek sahip
/// (3 Ara 2026, 4. oturum).
///
/// Soru iki yerden birinde **bir kez** sorulur: tanıtımın 2. sayfasında ya da
/// (tanıtımı görmemiş/atlamış kullanıcı için) girişten sonra sekme kabuğunun
/// üstünde ([NotificationSoftAskGate]). Hangisi önce sorarsa işaretler; ikincisi
/// bir daha sormaz. Cevabın ne olduğu burada **tutulmaz** — "izin verildi mi?"
/// sorusunun tek sahibi işletim sistemidir (`PushMessaging.currentPermission`).
///
/// Bellek içi durum önce, disk sonra — gerekçesi `OnboardingSeen` ile aynı
/// (bozuk depoda soru döngüye girmesin; en kötü durumda oturum başına bir kez).
class NotificationSoftAskShown extends Notifier<bool> {
  static const prefsKey = 'notifications.softAskShown';

  @override
  bool build() =>
      ref.read(sharedPreferencesProvider).getBool(prefsKey) ?? false;

  Future<void> markShown() async {
    if (state) return;
    state = true;
    try {
      await ref.read(sharedPreferencesProvider).setBool(prefsKey, true);
    } catch (error) {
      debugPrint('Bildirim sorusu işareti kalıcı yazılamadı: $error');
    }
  }
}

final notificationSoftAskShownProvider =
    NotifierProvider<NotificationSoftAskShown, bool>(
      NotificationSoftAskShown.new,
    );

/// Girişten sonraki açıklama sayfası **şimdi** gösterilmeli mi? (saf karar)
///
/// - Soru daha önce sorulduysa → hayır (kullanıcıyı darlamayız).
/// - İzin zaten verildiyse → hayır (sorulacak bir şey yok).
/// - `unavailable` (bu derlemede Firebase yok) → hayır: düğme hiçbir şey
///   yapamaz, "işlevsiz buton yok" kuralı (CLAUDE.md §5).
/// - `denied` / `notDetermined` → evet. ⚠️ Android'de hiç sorulmamışken de
///   `denied` döner (11.13 canlı bulgusu) — bu yüzden ayrım yapılmaz.
bool shouldShowNotificationSoftAsk({
  required bool alreadyShown,
  required PushPermission permission,
}) =>
    !alreadyShown &&
    (permission == PushPermission.denied ||
        permission == PushPermission.notDetermined);
