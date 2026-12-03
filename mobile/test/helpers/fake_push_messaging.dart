import 'dart:async';

import 'package:kadirli_app/core/push/push_messaging.dart';

/// Push borusu (11.13): izin → token kaydı → mesaj yönlendirmesi.
///
/// 🔑 Firebase'e hiç dokunulmuyor: tüm mantık [PushMessaging] arayüzüne bağlı
/// olduğu için sahte bir sağlayıcıyla test edilebiliyor. **11.14'ün dersi
/// (bayrakla kapatılmış kod yolu = test edilmemiş kod yolu) burada bilinçli
/// olarak uygulandı** — `FcmPushService` sunucuda tam bu yüzden bozuk kalmıştı.
class FakePushMessaging implements PushMessaging {
  FakePushMessaging({
    this.available = true,
    this.permission = PushPermission.granted,
    this.token = 'FAKE-TOKEN',
    this.initial,
  });

  final bool available;
  PushPermission permission;
  String? token;
  PushPayload? initial;

  int requestPermissionCalls = 0;
  int getTokenCalls = 0;
  bool initialConsumed = false;

  final foreground = StreamController<PushPayload>.broadcast();
  final opened = StreamController<PushPayload>.broadcast();
  final tokenRefresh = StreamController<String>.broadcast();

  @override
  bool get isAvailable => available;

  /// İzin diyaloğunda kullanıcının vereceği cevap (`null` = [permission] aynen).
  PushPermission? permissionAfterRequest;

  @override
  Future<PushPermission> requestPermission() async {
    requestPermissionCalls++;
    if (permissionAfterRequest != null) permission = permissionAfterRequest!;
    return permission;
  }

  /// Verilirse `currentPermission()` bu tamamlanana kadar bekler — işletim
  /// sisteminin geç cevap verdiği açılışı taklit eder.
  Completer<void>? currentPermissionGate;

  @override
  Future<PushPermission> currentPermission() async {
    await currentPermissionGate?.future;
    return permission;
  }

  @override
  Future<String?> getToken() async {
    getTokenCalls++;
    return token;
  }

  @override
  Stream<PushPayload> get onForegroundMessage => foreground.stream;

  @override
  Stream<PushPayload> get onMessageOpenedApp => opened.stream;

  @override
  Stream<String> get onTokenRefresh => tokenRefresh.stream;

  @override
  Future<PushPayload?> initialMessage() async {
    if (initialConsumed) return null;
    initialConsumed = true;
    return initial;
  }

  void dispose() {
    foreground.close();
    opened.close();
    tokenRefresh.close();
  }
}

