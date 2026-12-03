import '../data/models/current_user.dart';

/// Oturum durumu (MOBILE_UX_PLAN §8.3).
///
/// **Freezed kullanılmadı, bilinçli:** JSON'a çevrilmeyen, dört haldik bir
/// durum makinesi için Dart 3'ün `sealed class`'ı yeterli — kod üretimine
/// bağımlılık eklemeden `switch` ile tam kapsamlı eşleştirme yapılabiliyor.
/// (Freezed yalnız kontrat modellerinde: orada `fromJson` üretimi gerçek kazanç.)
sealed class AuthState {
  const AuthState();

  /// Açılışta henüz karar verilmedi (splash) — yönlendirme yapılmaz.
  const factory AuthState.unknown() = AuthUnknown;

  /// Oturum yok. KARAR 3: misafir gezinme yok — router yalnız giriş akışını ve
  /// hukuki metinleri açar.
  const factory AuthState.anonymous() = AuthAnonymous;

  /// Kimlik doğrulandı ama hesap **henüz yok** — kayıt ekranı tamamlanmalı.
  /// Kayıt jetonu yalnız bellekte taşınır (güvenli depoya YAZILMAZ).
  ///
  /// İki giriş kapısı var (Y19): telefon + OTP → [AuthRegistering.tempToken],
  /// Google → [AuthRegistering.socialToken]. Tam olarak biri doludur.
  const factory AuthState.registering({
    String? phone,
    String? tempToken,
    String? socialToken,
    String? email,
    String? provider,
  }) = AuthRegistering;

  /// Oturum açık.
  const factory AuthState.authenticated(CurrentUser user) = AuthAuthenticated;

  bool get isUnknown => this is AuthUnknown;
  bool get isAuthenticated => this is AuthAuthenticated;
  bool get isRegistering => this is AuthRegistering;
  bool get isAnonymous => this is AuthAnonymous;

  /// Oturum açıksa kullanıcı, değilse null.
  CurrentUser? get user => switch (this) {
    AuthAuthenticated(:final user) => user,
    _ => null,
  };
}

final class AuthUnknown extends AuthState {
  const AuthUnknown();
}

final class AuthAnonymous extends AuthState {
  const AuthAnonymous();
}

final class AuthRegistering extends AuthState {
  const AuthRegistering({
    this.phone,
    this.tempToken,
    this.socialToken,
    this.email,
    this.provider,
  })
    : assert(
        (tempToken == null) != (socialToken == null),
        'kayıt jetonu tam olarak bir kaynaktan gelir (telefon YA DA sosyal)',
      );

  /// Yalnız telefon akışında: doğrulanan numara (E.164).
  final String? phone;

  /// Telefon akışının kayıt jetonu.
  final String? tempToken;

  /// Sosyal girişin kayıt jetonu — **telefon taşımaz** (§4b).
  final String? socialToken;

  /// Yalnız sosyal akışta: sağlayıcının bildirdiği e-posta (gösterim için).
  final String? email;

  /// Kimliği kanıtlayan kapı (`google` · `apple` · `email`) — ekran "neyiniz
  /// doğrulandı" cümlesini buna göre kurar (3 Ara 2026).
  final String? provider;

  bool get isSocial => socialToken != null;

  bool get isEmail => provider == 'email';
}

final class AuthAuthenticated extends AuthState {
  const AuthAuthenticated(this.user);

  @override
  final CurrentUser user;
}
