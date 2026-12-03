import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/config/env.dart';
import '../../../core/network/network.dart';
import '../data/auth_repository.dart';
import '../data/social_sign_in_gateway.dart';
import 'auth_controller.dart';

/// Telefon + OTP girişi bu derlemede açık mı (KARAR 1 · Y19).
///
/// Ekran **ve** router bu sağlayıcıya bakar: ekran bağlantıyı çizmez, router
/// telefon/kod adresine doğrudan gelen isteği `/giris`'e geri çevirir
/// (fail-closed — bir derin bağlantı ya da eski bir yığın kapalı ekranı açamaz).
/// Sağlayıcı olmasının tek sebebi testlerin iki yönü de ölçebilmesi.
final phoneLoginEnabledProvider = Provider<bool>((ref) => Env.phoneLoginEnabled);

/// Google ile giriş butonunun durumu.
class SocialSignInState {
  const SocialSignInState({this.busy = false, this.error});

  final bool busy;

  /// Kullanıcıya gösterilecek Türkçe mesaj. **Vazgeçmede null kalır.**
  final String? error;
}

final socialSignInProvider = NotifierProvider<SocialSignInController, SocialSignInState>(
  SocialSignInController.new,
);

/// Google ile giriş akışının tek sahibi (Y19): sağlayıcıdan jeton al →
/// `POST /v1/auth/social` → oturumu [AuthController]'a devret.
///
/// Yönlendirme burada YAPILMAZ: durum `registering`/`authenticated` olunca
/// router kendisi taşır (telefon akışıyla aynı kural).
class SocialSignInController extends Notifier<SocialSignInState> {
  @override
  SocialSignInState build() => const SocialSignInState();

  Future<void> signInWithGoogle() async {
    if (state.busy) return; // çift dokunuş tek istek
    state = const SocialSignInState(busy: true);

    try {
      final idToken = await ref.read(socialSignInGatewayProvider).googleIdToken();
      if (idToken == null) {
        // 🔑 Vazgeçmek hata değildir: mesaj yok, istek yok.
        state = const SocialSignInState();
        return;
      }

      final result = await ref
          .read(authRepositoryProvider)
          .socialSignIn(provider: 'google', idToken: idToken);
      await ref.read(authControllerProvider.notifier).completeSocialSignIn(result);
      state = const SocialSignInState();
    } on SocialSignInException catch (error) {
      state = SocialSignInState(error: error.message);
    } on ApiException catch (error) {
      state = SocialSignInState(error: error.message);
    }
  }

  void clearError() {
    if (state.error != null) state = const SocialSignInState();
  }
}
