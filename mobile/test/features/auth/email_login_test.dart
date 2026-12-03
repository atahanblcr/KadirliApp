import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/config/env.dart';
import 'package:kadirli_app/core/network/network.dart';
import 'package:kadirli_app/core/router/app_router.dart';
import 'package:kadirli_app/core/router/app_routes.dart';
import 'package:kadirli_app/features/auth/presentation/email_login_screen.dart';
import 'package:kadirli_app/features/auth/presentation/login_screen.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/pump_app.dart';

/// 3 Ara 2026 — **e-posta + kod ile giriş** (§7 madde 98, istemci tarafı).
///
/// Doğrulama sonucu Google girişiyle AYNI yoldan geçer (`completeSocialSignIn`):
/// yeni kullanıcı kayıt ekranına, kayıtlı kullanıcı Ana Sayfa'ya.
void main() {
  const email = 'yeni@ornek.com';

  FakeHttpAdapter emailAdapter(Map<String, dynamic> verifyBody, {int verifyStatus = 200}) =>
      routedAdapter({
        ...homeStubs(),
        '/v1/auth/email/request': (_) async => jsonResponse(
          successEnvelope({'message': 'Kod gönderildi', 'expiresIn': 300, 'retryAfter': 60}),
        ),
        '/v1/auth/email/verify': (_) async => verifyStatus == 200
            ? jsonResponse(successEnvelope(verifyBody))
            : jsonResponse(
                errorEnvelope('UNAUTHORIZED', 'Kod hatalı ya da süresi dolmuş.'),
                statusCode: verifyStatus,
              ),
        '/v1/users/me': (_) async => jsonResponse(
          successEnvelope({
            'id': '11111111-1111-1111-1111-111111111111',
            'phone': null,
            'email': email,
            'username': 'epostali',
            'role': 'user',
            'primaryNeighborhoodName': 'Savrun',
          }),
        ),
        '/v1/neighborhoods': (_) async => jsonResponse(
          successEnvelope([
            {'id': '22222222-2222-2222-2222-222222222222', 'name': 'Savrun', 'slug': 'savrun'},
          ]),
        ),
      });

  Future<void> openEmailLogin(WidgetTester tester) async {
    final button = find.text(LoginScreen.emailButtonLabel);
    await tester.ensureVisible(button);
    await tester.pumpAndSettle();
    await tester.tap(button);
    await tester.pumpAndSettle();
  }

  Future<void> requestAndEnterCode(WidgetTester tester, String code) async {
    await tester.enterText(find.byType(TextField), email);
    await tester.tap(find.text('Kod gönder'));
    await settleApp(tester);
    expect(find.textContaining('adresine 6 haneli kodu gönderdik'), findsOneWidget);
    await tester.enterText(find.byType(TextField), code); // 6. hanede kendiliğinden doğrular
    await settleApp(tester);
  }

  testWidgets('yeni adres: kod → "E-posta adresiniz doğrulandı" kayıt ekranı', (tester) async {
    tester.view.physicalSize = const Size(1200, 3200);
    tester.view.devicePixelRatio = 3;
    addTearDown(tester.view.reset);

    final adapter = emailAdapter({
      'isNewUser': true,
      'socialToken': 'SOCIAL',
      'prefill': {'provider': 'email', 'email': email, 'displayName': null},
    });
    await pumpApp(tester, adapter: adapter);

    await openEmailLogin(tester);
    await requestAndEnterCode(tester, '123456');

    expect(adapter.lastOf('/v1/auth/email/request')!.data, {'email': email});
    expect(adapter.lastOf('/v1/auth/email/verify')!.data, {'email': email, 'code': '123456'});
    expect(find.text('E-posta adresiniz doğrulandı 🎉'), findsOneWidget);
    expect(find.text('Google hesabınız doğrulandı 🎉'), findsNothing);
    expect(find.text('$email için hesabınızı oluşturalım.'), findsOneWidget);
  });

  testWidgets('kayıtlı adres: kod → Ana Sayfa', (tester) async {
    final adapter = emailAdapter({
      'isNewUser': false,
      'accessToken': 'ACCESS',
      'refreshToken': 'REFRESH',
      'expiresIn': 86400,
    });
    final container = await pumpApp(tester, adapter: adapter);

    await openEmailLogin(tester);
    await requestAndEnterCode(tester, '123456');

    expect(find.textContaining('👋'), findsOneWidget);
    expect(await container.read(tokenStoreProvider).readAccessToken(), 'ACCESS');
  });

  testWidgets('hatalı kod: sunucunun mesajı görünür, kod adımında kalınır', (tester) async {
    final adapter = emailAdapter(const {}, verifyStatus: 401);
    await pumpApp(tester, adapter: adapter);

    await openEmailLogin(tester);
    await requestAndEnterCode(tester, '000000');

    expect(find.text('Kod hatalı ya da süresi dolmuş.'), findsOneWidget);
    expect(find.text('Doğrula'), findsOneWidget);
  });

  testWidgets('geçersiz adres sunucuya gitmez, alan altında uyarı çıkar', (tester) async {
    final adapter = emailAdapter(const {});
    await pumpApp(tester, adapter: adapter);

    await openEmailLogin(tester);
    await tester.enterText(find.byType(TextField), 'adres-degil');
    await tester.tap(find.text('Kod gönder'));
    await tester.pumpAndSettle();

    expect(find.text('Geçerli bir e-posta adresi girin.'), findsOneWidget);
    expect(adapter.countOf('/v1/auth/email/request'), 0);
  });

  // 🔴 Bayrak iki yönlü: kapalıyken bağlantı çizilmez VE adres kapalıdır (derin bağlantı).
  group('e-posta bayrağı — iki yönlü', () {
    testWidgets('KAPALI: düğme yok ve /giris/eposta → /giris', (tester) async {
      final container = await pumpApp(
        tester,
        adapter: emailAdapter(const {}),
        emailLoginEnabled: false,
      );

      expect(find.text(LoginScreen.emailButtonLabel), findsNothing);

      container.read(routerProvider).go(AppRoutes.emailLogin);
      await tester.pumpAndSettle();
      expect(find.byType(EmailLoginScreen), findsNothing);
      expect(find.byType(LoginScreen), findsOneWidget);
    });

    testWidgets('AÇIK: düğme çizilir ve ekran açılır', (tester) async {
      await pumpApp(tester, adapter: emailAdapter(const {}), emailLoginEnabled: true);

      await openEmailLogin(tester);
      expect(find.byType(EmailLoginScreen), findsOneWidget);
    });

    test('derleme bayrağı: dev açık, prod kapalı, override kazanır', () {
      expect(Env.resolvePhoneLogin(flavorName: 'dev', override: ''), isTrue);
      expect(Env.resolvePhoneLogin(flavorName: 'prod', override: ''), isFalse);
      expect(Env.resolvePhoneLogin(flavorName: 'prod', override: 'true'), isTrue);
    });
  });
}
