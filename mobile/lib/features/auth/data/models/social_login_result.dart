import 'package:freezed_annotation/freezed_annotation.dart';

import 'auth_tokens.dart';

part 'social_login_result.freezed.dart';
part 'social_login_result.g.dart';

/// `POST /v1/auth/social` yanıtı (API_CONTRACT §4b) — Play 🚀 0 / Y19.
///
/// İki gövde tek şemada gelir (verify-otp'nin aynası):
/// - kayıtlı kullanıcı → `{isNewUser:false, accessToken, refreshToken, expiresIn}`
/// - yeni kullanıcı → `{isNewUser:true, socialToken, prefill{provider,email,displayName}}`
///   (**hesap henüz YOK**; kayıt `POST /v1/auth/register` ile `socialToken`'la tamamlanır)
@freezed
abstract class SocialLoginResult with _$SocialLoginResult {
  const factory SocialLoginResult({
    @Default(false) bool isNewUser,

    /// Yalnız yeni kullanıcıda: kayıt jetonu. **Saklanmaz** — kayıt ekranı
    /// bitene kadar bellekte taşınır (tempToken'ın kuralı).
    String? socialToken,
    SocialPrefill? prefill,
    String? accessToken,
    String? refreshToken,
    int? expiresIn,
  }) = _SocialLoginResult;

  const SocialLoginResult._();

  factory SocialLoginResult.fromJson(Map<String, dynamic> json) =>
      _$SocialLoginResultFromJson(json);

  /// Kayıtlı kullanıcının token çifti; yeni kullanıcıda null.
  AuthTokens? get tokens =>
      (accessToken != null && refreshToken != null && !isNewUser)
      ? AuthTokens(
          accessToken: accessToken!,
          refreshToken: refreshToken!,
          expiresIn: expiresIn,
        )
      : null;
}

/// Sağlayıcının söylediği — yalnız kayıt ekranında **gösterim** içindir.
/// ⚠️ E-posta sunucuda hesabı eşleştirmek için KULLANILMAZ (§4b: e-posta
/// eşleşmesiyle otomatik bağlama yoktur); burada da bir karar girdisi değildir.
@freezed
abstract class SocialPrefill with _$SocialPrefill {
  const factory SocialPrefill({
    String? provider,
    String? email,
    String? displayName,
  }) = _SocialPrefill;

  factory SocialPrefill.fromJson(Map<String, dynamic> json) =>
      _$SocialPrefillFromJson(json);
}
