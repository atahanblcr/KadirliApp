import 'dart:async';

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/push/push_messaging.dart';
import 'package:kadirli_app/core/router/app_router.dart';
import 'package:kadirli_app/core/router/app_routes.dart';
import 'package:kadirli_app/features/notifications/application/notification_soft_ask.dart';
import 'package:kadirli_app/features/onboarding/application/onboarding_controller.dart';
import 'package:kadirli_app/features/onboarding/presentation/onboarding_screen.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:shared_preferences_platform_interface/shared_preferences_platform_interface.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/fake_push_messaging.dart';
import '../../helpers/fake_social_gateway.dart';
import '../../helpers/pump_app.dart';

/// Karşılama ekranları (3 Ara 2026, 4. oturum) — gerçek router üstünde.
///
/// Kilitler **iki yönlü**: ilk açılışta tanıtım VAR · görüldükten sonra YOK.
/// Tek yönlü bir kilit "tanıtımı hiç gösterme" gerçeklemesini de yeşil bırakırdı.
void main() {
  String location(ProviderContainer container) =>
      container.read(routerProvider).routerDelegate.currentConfiguration.uri.path;

  Future<void> tapText(WidgetTester tester, String text) async {
    final finder = find.text(text);
    await tester.ensureVisible(finder);
    await tester.pumpAndSettle();
    await tester.tap(finder);
    await tester.pumpAndSettle();
  }

  group('yönlendirme', () {
    testWidgets('ilk açılış (oturum yok, görülmemiş) → /tanitim', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
      );

      expect(location(container), AppRoutes.onboarding);
      expect(find.text('Kadirli cebinizde'), findsOneWidget);
    });

    testWidgets('görüldükten sonra açılış → doğrudan Giriş (tanıtım YOK)', (tester) async {
      final container = await pumpApp(tester, adapter: routedAdapter(homeStubs()));

      expect(location(container), AppRoutes.login);
      expect(find.text('Kadirli cebinizde'), findsNothing);
    });

    testWidgets('"Atla" → Giriş ve işaret KALICI yazılır', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
      );

      await tapText(tester, OnboardingScreen.skipLabel);

      expect(location(container), AppRoutes.login);
      final prefs = await SharedPreferences.getInstance();
      expect(prefs.getBool(OnboardingSeen.prefsKey), isTrue);
    });

    testWidgets('görülmemişken bile hukuki metinler açılır (mağaza + KVKK)', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
      );

      container.read(routerProvider).go(AppRoutes.legal);
      await settleApp(tester);

      expect(location(container), AppRoutes.legal);
    });

    testWidgets('oturum açıkken /tanitim → Ana Sayfa', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        signedIn: true,
        onboardingSeen: false,
      );

      expect(location(container), AppRoutes.home, reason: 'oturumlu kullanıcı tanıtım görmez');
      container.read(routerProvider).go(AppRoutes.onboarding);
      await settleApp(tester);
      expect(location(container), AppRoutes.home);
    });
  });

  group('bozuk tercih deposu (§7 madde 85)', () {
    testWidgets('yazma patlasa da "Atla" döngüye GİRMEZ (oturum başına bir kez)', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
      );
      // Bundan sonra diske her yazma hata fırlatır (`SharedPreferences`
      // platform deposunu her çağrıda yeniden okur).
      SharedPreferencesStorePlatform.instance = _ThrowingStore();

      await tapText(tester, OnboardingScreen.skipLabel);
      expect(location(container), AppRoutes.login);
      expect(container.read(onboardingSeenProvider), isTrue);

      // Oturumsuz biri başka bir adrese giderse Giriş'e döner — tanıtıma DEĞİL.
      container.read(routerProvider).go(AppRoutes.home);
      await settleApp(tester);
      expect(location(container), AppRoutes.login);
    });
  });

  group('giriş sayfası (3. sayfa)', () {
    testWidgets('Google ile devam → işaret + oturum → Ana Sayfa', (tester) async {
      final gateway = FakeSocialSignInGateway(idToken: 'GOOGLE_ID');
      final adapter = routedAdapter({
        ...homeStubs(),
        '/v1/auth/social': (_) async => jsonResponse(
          successEnvelope({
            'isNewUser': false,
            'accessToken': 'ACCESS',
            'refreshToken': 'REFRESH',
            'expiresIn': 86400,
          }),
        ),
      });
      final container = await pumpApp(
        tester,
        adapter: withSignedInProfile(adapter),
        socialGateway: gateway,
        onboardingSeen: false,
      );

      // No-op push → bildirim sayfası yok: 1. sayfa → İleri → giriş sayfası.
      await tapText(tester, OnboardingScreen.nextLabel);
      await tapText(tester, 'Google ile devam et');
      await settleApp(tester);

      expect(gateway.calls, 1);
      expect(container.read(onboardingSeenProvider), isTrue);
      expect(location(container), AppRoutes.home);
    });
  });

  group('bildirim sayfası (Adım 2 — soft-ask)', () {
    testWidgets('izin gerekiyorsa sayfa VAR; "Bildirimleri aç" izin ister, jeton GÖNDERMEZ', (
      tester,
    ) async {
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..permissionAfterRequest = PushPermission.granted;
      final adapter = routedAdapter({
        ...homeStubs(),
        '/v1/notifications/fcm-token': (_) async => jsonResponse(successEnvelope({'message': 'ok'})),
      });
      final container = await pumpApp(
        tester,
        adapter: adapter,
        onboardingSeen: false,
        pushMessaging: messaging,
      );

      await tapText(tester, OnboardingScreen.nextLabel);
      expect(find.text('Kesinti olunca haber verelim mi?'), findsOneWidget);

      await tapText(tester, 'Bildirimleri aç');

      expect(messaging.requestPermissionCalls, 1);
      expect(adapter.countOf('/v1/notifications/fcm-token'), 0, reason: 'oturum yok');
      expect(container.read(notificationSoftAskShownProvider), isTrue);
      expect(find.text('Hesabınızla başlayın'), findsOneWidget, reason: 'sonraki sayfaya geçilir');
    });

    testWidgets('"Şimdi değil" izin İSTEMEZ ama soruyu işaretler', (tester) async {
      final messaging = FakePushMessaging(permission: PushPermission.denied);
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
        pushMessaging: messaging,
      );

      await tapText(tester, OnboardingScreen.nextLabel);
      await tapText(tester, 'Şimdi değil');

      expect(messaging.requestPermissionCalls, 0);
      expect(container.read(notificationSoftAskShownProvider), isTrue);
    });

    testWidgets('izin durumu GEÇ okunsa da sayfa atlanmaz (açılış yarışı)', (tester) async {
      final gate = Completer<void>();
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..currentPermissionGate = gate;
      await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
        pushMessaging: messaging,
      );

      // Tanıtım çizildi, işletim sistemi henüz cevap vermedi.
      gate.complete();
      await tester.pumpAndSettle();

      await tapText(tester, OnboardingScreen.nextLabel);
      expect(find.text('Kesinti olunca haber verelim mi?'), findsOneWidget);
    });

    testWidgets('izin VERİLMİŞ ama geç okunmuşsa gereksiz sayfa kalkar (yarışın ters yönü)', (
      tester,
    ) async {
      final gate = Completer<void>();
      final messaging = FakePushMessaging()..currentPermissionGate = gate;
      await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
        pushMessaging: messaging,
      );

      gate.complete();
      await tester.pumpAndSettle();

      await tapText(tester, OnboardingScreen.nextLabel);
      expect(find.text('Kesinti olunca haber verelim mi?'), findsNothing);
      expect(find.text('Hesabınızla başlayın'), findsOneWidget);
    });

    testWidgets('izin zaten verilmişse sayfa YOK (işlevsiz düğme çizilmez)', (tester) async {
      final messaging = FakePushMessaging();
      await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        onboardingSeen: false,
        pushMessaging: messaging,
      );

      await tapText(tester, OnboardingScreen.nextLabel);
      expect(find.text('Kesinti olunca haber verelim mi?'), findsNothing);
      expect(find.text('Hesabınızla başlayın'), findsOneWidget);
    });
  });
}

class _ThrowingStore extends InMemorySharedPreferencesStore {
  _ThrowingStore() : super.empty();

  @override
  Future<bool> setValue(String valueType, String key, Object value) =>
      Future.error(StateError('disk dolu'));
}
