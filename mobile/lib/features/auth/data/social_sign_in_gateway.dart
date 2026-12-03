import 'dart:io' show Platform;

import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:google_sign_in/google_sign_in.dart';

import '../../../core/config/env.dart';

/// Sağlayıcının (Google) kimlik jetonunu alan **tek** yer — Play 🚀 0 / Y19.
///
/// Uygulamanın geri kalanı Google SDK'sını hiç görmez: yalnız bir `idToken`
/// alır ve onu `POST /v1/auth/social`'a verir. Jetonun doğrulanması (imza ·
/// `iss` · `aud` · süre) **sunucunun** işidir (§7 madde 68) — istemcide jetonun
/// içine bakılmaz, bakmak bir güvenlik kararı gibi görünür ama değildir.
///
/// Sözleşme (testler bunu kilitler):
/// - jeton döndü → giriş sürer;
/// - **`null` → kullanıcı vazgeçti.** Bu bir HATA DEĞİLDİR: ekranda kırmızı bir
///   şey çıkmaz, sunucuya istek gitmez;
/// - [SocialSignInException] → gerçekten bir şey bozuldu; mesajı Türkçedir ve
///   olduğu gibi gösterilir.
abstract interface class SocialSignInGateway {
  /// Bu derlemede Google girişi başlatılabilir mi (yapılandırma var mı).
  bool get isGoogleConfigured;

  Future<String?> googleIdToken();
}

/// Kullanıcıya gösterilebilir bir giriş hatası.
class SocialSignInException implements Exception {
  const SocialSignInException(this.message, {this.cause});

  final String message;
  final Object? cause;

  @override
  String toString() => 'SocialSignInException($message, cause: $cause)';
}

final socialSignInGatewayProvider = Provider<SocialSignInGateway>(
  (ref) => GoogleSignInGateway(),
);

/// `google_sign_in` 7.x üzerinde gerçekleme (Android'de Credential Manager).
class GoogleSignInGateway implements SocialSignInGateway {
  GoogleSignInGateway({
    String serverClientId = Env.googleServerClientId,
    String iosClientId = Env.googleIosClientId,
  }) : _serverClientId = serverClientId, // ignore: prefer_initializing_formals
       _iosClientId = iosClientId; // ignore: prefer_initializing_formals

  final String _serverClientId;
  final String _iosClientId;
  Future<void>? _initialization;

  static const notConfiguredMessage =
      'Google ile giriş bu sürümde henüz etkin değil. Lütfen daha sonra tekrar deneyin.';
  static const failedMessage =
      'Google ile giriş tamamlanamadı. Lütfen tekrar deneyin.';

  @override
  bool get isGoogleConfigured {
    if (kIsWeb) return false;
    // iOS: istemci kimliği yoksa SDK URL şeması eksikliğinde yerel olarak
    // çöker → hiç başlatılmaz (bkz. Env.googleIosClientId).
    if (Platform.isIOS) return _iosClientId.isNotEmpty && _serverClientId.isNotEmpty;
    return _serverClientId.isNotEmpty;
  }

  @override
  Future<String?> googleIdToken() async {
    if (!isGoogleConfigured) throw const SocialSignInException(notConfiguredMessage);

    final google = GoogleSignIn.instance;
    try {
      // `initialize` uygulama ömründe BİR KEZ çağrılabilir (paket kuralı).
      await (_initialization ??= google.initialize(
        clientId: _iosClientId.isEmpty ? null : _iosClientId,
        serverClientId: _serverClientId,
      ));
      if (!google.supportsAuthenticate()) {
        throw const SocialSignInException(notConfiguredMessage);
      }

      final account = await google.authenticate();
      final idToken = account.authentication.idToken;
      if (idToken == null || idToken.isEmpty) {
        throw const SocialSignInException(failedMessage, cause: 'idToken boş geldi');
      }
      return idToken;
    } on GoogleSignInException catch (error) {
      if (error.code == GoogleSignInExceptionCode.canceled) return null;
      // Yapılandırma hatası (yanlış SHA-1, eksik istemci) kullanıcıya ayrıntı
      // olarak gösterilmez ama loga düşer — Y20'nin "debug'da çalışır,
      // mağazadan inende çalışmaz" tuzağının tek izi budur.
      debugPrint('Google ile giriş başarısız: ${error.code} ${error.description}');
      final isConfig = error.code == GoogleSignInExceptionCode.clientConfigurationError ||
          error.code == GoogleSignInExceptionCode.providerConfigurationError;
      throw SocialSignInException(isConfig ? notConfiguredMessage : failedMessage, cause: error);
    } on SocialSignInException {
      rethrow;
    } catch (error) {
      // Başarısız bir `initialize` önbellekte kalırsa her deneme aynı hatayı
      // alır → bir sonraki dokunuşta baştan denensin.
      _initialization = null;
      debugPrint('Google ile giriş beklenmeyen hata: $error');
      throw SocialSignInException(failedMessage, cause: error);
    }
  }
}
