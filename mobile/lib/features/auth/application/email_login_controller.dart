import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/config/env.dart';
import '../../../core/network/network.dart';
import '../data/auth_repository.dart';
import '../data/models/otp_challenge.dart';
import 'auth_controller.dart';

/// E-posta + kod girişi bu derlemede açık mı (3 Ara 2026) — `Env.emailLoginEnabled`.
///
/// Sağlayıcı olmasının tek sebebi testlerin iki yönü de ölçebilmesi (telefon
/// bayrağının aynası). Kapalıyken router `/giris/eposta`'yı da kapatır.
final emailLoginEnabledProvider = Provider<bool>((ref) => Env.emailLoginEnabled);

/// E-posta + kod akışının durumu: adres → kod → (oturum | kayıt).
class EmailLoginState {
  const EmailLoginState({
    this.email,
    this.challenge,
    this.busy = false,
    this.error,
    this.resendAvailableAt,
  });

  /// Kodun gönderildiği adres (kullanıcının yazdığı biçimde — sunucu biçimlendirir).
  final String? email;
  final OtpChallenge? challenge;
  final bool busy;

  /// Kullanıcıya gösterilecek Türkçe mesaj (sunucunun `error.message`'ı).
  final String? error;
  final DateTime? resendAvailableAt;

  bool get codeSent => challenge != null;

  String? get devOtp => challenge?.hasDevOtp == true ? challenge!.otp : null;

  Duration get resendRemaining {
    final until = resendAvailableAt;
    if (until == null) return Duration.zero;
    final remaining = until.difference(DateTime.now());
    return remaining.isNegative ? Duration.zero : remaining;
  }
}

final emailLoginProvider = NotifierProvider<EmailLoginController, EmailLoginState>(
  EmailLoginController.new,
);

/// 🔑 Doğrulama sonrası **Google girişiyle aynı yol**: sonuç
/// `AuthController.completeSocialSignIn`'e verilir (yeni kullanıcı → kayıt ekranı,
/// kayıtlı → oturum). Sunucuda da tek sahip var (`IdentitySignIn`); istemcide ikinci
/// bir "oturum başlat" yolu yazılmadı.
class EmailLoginController extends Notifier<EmailLoginState> {
  @override
  EmailLoginState build() => const EmailLoginState();

  AuthRepository get _repository => ref.read(authRepositoryProvider);

  /// Yerel ön denetim — sunucu yine kesin karar verir (`EmailAddresses.Normalize`).
  static bool looksLikeEmail(String value) =>
      RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$').hasMatch(value.trim());

  Future<bool> requestCode(String email) async {
    final trimmed = email.trim();
    state = EmailLoginState(
      email: trimmed,
      challenge: state.challenge,
      busy: true,
      resendAvailableAt: state.resendAvailableAt,
    );
    try {
      final challenge = await _repository.requestEmailCode(trimmed);
      state = EmailLoginState(
        email: trimmed,
        challenge: challenge,
        resendAvailableAt: DateTime.now().add(challenge.resendCooldown),
      );
      return true;
    } on ApiException catch (error) {
      state = EmailLoginState(
        email: trimmed,
        challenge: state.challenge,
        error: error.message,
        resendAvailableAt: state.resendAvailableAt,
      );
      return false;
    }
  }

  Future<bool> verify(String code) async {
    final email = state.email;
    if (email == null) return false;
    state = EmailLoginState(
      email: email,
      challenge: state.challenge,
      busy: true,
      resendAvailableAt: state.resendAvailableAt,
    );
    try {
      final result = await _repository.verifyEmailCode(email: email, code: code.trim());
      await ref.read(authControllerProvider.notifier).completeSocialSignIn(result);
      state = const EmailLoginState(); // akış bitti
      return true;
    } on ApiException catch (error) {
      state = EmailLoginState(
        email: email,
        challenge: state.challenge,
        error: error.message,
        resendAvailableAt: state.resendAvailableAt,
      );
      return false;
    }
  }

  /// "Adresi değiştir" — kod adımından adres adımına döner.
  void changeEmail() => state = EmailLoginState(email: state.email);

  void clearError() => state = EmailLoginState(
    email: state.email,
    challenge: state.challenge,
    resendAvailableAt: state.resendAvailableAt,
  );
}
