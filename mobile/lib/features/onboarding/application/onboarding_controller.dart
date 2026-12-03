import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/preferences/app_preferences.dart';

/// Karşılama ekranları (tanıtım) **görüldü mü?** — tek sahip (3 Ara 2026, 4. oturum).
///
/// Router bunu okur: oturumsuz + görülmemiş → `/tanitim`. Ekran bu durumu
/// yalnız [markSeen] ile değiştirir; başka hiçbir yer anahtara yazmaz.
///
/// 🔴 **Bellek içi durum önce, disk sonra.** [markSeen] durumu **eşzamanlı**
/// `true` yapar, diske yazmayı ardından dener. Sebep §7 madde 85: tercih deposu
/// bozuksa (bellek içi düşüş) yazma *başarılı görünür ama kalıcı değildir*.
/// Durumu diskten okuyarak türetseydik o hâlde bile bu oturumda çalışırdı —
/// ama yazma bir istisna fırlatırsa ya da tamamlanmadan router yeniden
/// değerlendirilirse kullanıcı **tanıtıma geri fırlatılırdı** ve "Atla" bir
/// döngüye dönerdi. Böylece en kötü durumda tanıtım **oturum başına bir kez**
/// görünür; açılışı asla kilitlemez.
class OnboardingSeen extends Notifier<bool> {
  /// Tercih deposundaki anahtar (`app_preferences.dart`'taki listeye bakın).
  static const prefsKey = 'onboarding.seen';

  @override
  bool build() =>
      ref.read(sharedPreferencesProvider).getBool(prefsKey) ?? false;

  /// Tanıtım görüldü (atlandı ya da sonuna kadar gelindi).
  Future<void> markSeen() async {
    if (state) return;
    state = true;
    try {
      await ref.read(sharedPreferencesProvider).setBool(prefsKey, true);
    } catch (error) {
      // Bu oturumda yine görüldü sayılır (yukarıdaki gerekçe); bir sonraki
      // açılışta tanıtım bir kez daha görünür — zararsız, döngü değil.
      debugPrint('Tanıtım işareti kalıcı yazılamadı: $error');
    }
  }
}

final onboardingSeenProvider = NotifierProvider<OnboardingSeen, bool>(
  OnboardingSeen.new,
);
