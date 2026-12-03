import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/push/push_messaging.dart';
import 'package:kadirli_app/core/router/app_router.dart';
import 'package:kadirli_app/core/router/app_routes.dart';
import 'package:kadirli_app/features/notifications/application/notification_soft_ask.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/fake_push_messaging.dart';
import '../../helpers/pump_app.dart';

/// Açıklamalı bildirim izni — giriş sonrası kapı (3 Ara 2026, 4. oturum).
///
/// Kural: izin **yalnız** açıklama ekranındaki "Bildirimleri aç" ile istenir;
/// soru kullanıcı başına **bir kez** sorulur; reddedince uygulama çalışır.
void main() {
  const title = 'Kesinti olunca haber verelim mi?';

  group('shouldShowNotificationSoftAsk (saf karar)', () {
    test('sorulmamış + izin yok → göster (Android hiç sorulmamışta da denied der)', () {
      expect(
        shouldShowNotificationSoftAsk(alreadyShown: false, permission: PushPermission.denied),
        isTrue,
      );
      expect(
        shouldShowNotificationSoftAsk(alreadyShown: false, permission: PushPermission.notDetermined),
        isTrue,
      );
    });

    test('sorulduysa, izin varsa ya da push yoksa → GÖSTERME', () {
      expect(
        shouldShowNotificationSoftAsk(alreadyShown: true, permission: PushPermission.denied),
        isFalse,
      );
      expect(
        shouldShowNotificationSoftAsk(alreadyShown: false, permission: PushPermission.granted),
        isFalse,
      );
      expect(
        shouldShowNotificationSoftAsk(alreadyShown: false, permission: PushPermission.unavailable),
        isFalse,
        reason: 'Firebase yoksa "Bildirimleri aç" işlevsiz bir düğme olurdu',
      );
    });
  });

  group('giriş sonrası kapı', () {
    FakeHttpAdapter adapter() => routedAdapter({
      ...homeStubs(),
      '/v1/notifications/fcm-token': (_) async =>
          jsonResponse(successEnvelope({'message': 'ok'})),
    });

    testWidgets('izin yoksa bir kez sorulur; "Bildirimleri aç" → izin + jeton', (tester) async {
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..permissionAfterRequest = PushPermission.granted;
      final http = adapter();
      await pumpApp(tester, adapter: http, signedIn: true, pushMessaging: messaging);
      await tester.pumpAndSettle();

      expect(find.text(title), findsOneWidget);
      expect(messaging.requestPermissionCalls, 0, reason: 'sistem diyaloğu yalnız düğmeyle');

      await tester.tap(find.text('Bildirimleri aç'));
      await tester.pumpAndSettle();

      expect(messaging.requestPermissionCalls, 1);
      expect(http.countOf('/v1/notifications/fcm-token'), 1);
      expect(find.text(title), findsNothing);
      final prefs = await SharedPreferences.getInstance();
      expect(prefs.getBool(NotificationSoftAskShown.prefsKey), isTrue);
    });

    testWidgets('"Şimdi değil" → izin istenmez, jeton gitmez, uygulama çalışır', (tester) async {
      final messaging = FakePushMessaging(permission: PushPermission.denied);
      final http = adapter();
      await pumpApp(tester, adapter: http, signedIn: true, pushMessaging: messaging);
      await tester.pumpAndSettle();

      await tester.tap(find.text('Şimdi değil'));
      await tester.pumpAndSettle();

      expect(messaging.requestPermissionCalls, 0);
      expect(http.countOf('/v1/notifications/fcm-token'), 0);
      expect(find.text(title), findsNothing);
      expect(find.text('Ana Sayfa'), findsWidgets, reason: 'kabuk kullanılabilir');
    });

    testWidgets('daha önce sorulduysa bir daha SORULMAZ', (tester) async {
      await pumpApp(
        tester,
        adapter: adapter(),
        signedIn: true,
        pushMessaging: FakePushMessaging(permission: PushPermission.denied),
        prefs: {NotificationSoftAskShown.prefsKey: true},
      );
      await tester.pumpAndSettle();

      expect(find.text(title), findsNothing);
    });

    testWidgets('izin zaten verilmişse sorulmaz', (tester) async {
      await pumpApp(
        tester,
        adapter: adapter(),
        signedIn: true,
        pushMessaging: FakePushMessaging(),
      );
      await tester.pumpAndSettle();

      expect(find.text(title), findsNothing);
    });
  });

  group('Bildirimler sekmesindeki şerit (reddedenin geri dönüş yolu)', () {
    testWidgets('"Bildirimlere izin ver" → izin + jeton HEMEN sunucuya', (tester) async {
      // 🐛 3 Ara 2026: şerit eskiden yalnız izin istiyordu — jeton hiç gitmiyordu.
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..permissionAfterRequest = PushPermission.granted;
      final http = routedAdapter({
        ...homeStubs(),
        '/v1/notifications/fcm-token': (_) async =>
            jsonResponse(successEnvelope({'message': 'ok'})),
      });
      final container = await pumpApp(
        tester,
        adapter: http,
        signedIn: true,
        pushMessaging: messaging,
        prefs: {NotificationSoftAskShown.prefsKey: true},
      );
      container.read(routerProvider).go(AppRoutes.notifications);
      await tester.pumpAndSettle();

      await tester.tap(find.text('Bildirimlere izin ver'));
      await tester.pumpAndSettle();

      expect(messaging.requestPermissionCalls, 1);
      expect(http.countOf('/v1/notifications/fcm-token'), 1);
    });
  });
}
