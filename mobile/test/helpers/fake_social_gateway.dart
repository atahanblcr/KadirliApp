import 'package:kadirli_app/features/auth/data/social_sign_in_gateway.dart';

/// Testlerde Google SDK'sının yerine geçen geçit (Y19).
///
/// Varsayılan: kullanıcı hesabı seçer ve [idToken] döner. [cancel] → kullanıcı
/// vazgeçer (`null`); [failure] → sağlayıcı hatası.
class FakeSocialSignInGateway implements SocialSignInGateway {
  FakeSocialSignInGateway({
    this.idToken = 'GOOGLE_ID_TOKEN',
    this.cancel = false,
    this.failure,
    this.isGoogleConfigured = true,
  });

  final String idToken;
  final bool cancel;
  final SocialSignInException? failure;

  @override
  final bool isGoogleConfigured;

  /// Kaç kez hesap seçici açıldı.
  int calls = 0;

  @override
  Future<String?> googleIdToken() async {
    calls++;
    if (failure != null) throw failure!;
    return cancel ? null : idToken;
  }
}
