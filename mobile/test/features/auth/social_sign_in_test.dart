import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/config/env.dart';
import 'package:kadirli_app/core/network/network.dart';
import 'package:kadirli_app/core/router/app_router.dart';
import 'package:kadirli_app/core/router/app_routes.dart';
import 'package:kadirli_app/core/widgets/widgets.dart';
import 'package:kadirli_app/features/auth/data/auth_repository.dart';
import 'package:kadirli_app/features/auth/data/social_sign_in_gateway.dart';
import 'package:kadirli_app/features/auth/presentation/login_screen.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/fake_social_gateway.dart';
import '../../helpers/pump_app.dart';

/// Play 🚀 0 / Y19 (KARAR 1) — vatandaş girişi Google ile.
///
/// Kilitlenen sözleşmeler:
/// - jeton `POST /v1/auth/social`'a **olduğu gibi** gider (doğrulama sunucuda);
/// - yeni kullanıcı **telefonsuz** kayıt ekranına düşer, kayıt gövdesi
///   **yalnız** `socialToken` taşır;
/// - **vazgeçmek hata değildir** (istek yok, kırmızı mesaj yok);
/// - telefon girişi kapalıyken bağlantı çizilmez **ve** adresi kapalıdır —
///   iki yönlü (açıkken açık), yoksa "hep kapalı" bir gerçekleme de yeşil kalırdı.
void main() {
  const newUserSocial = {
    'isNewUser': true,
    'socialToken': 'SOCIAL',
    'prefill': {'provider': 'google', 'email': 'yeni@ornek.com', 'displayName': 'Yeni Komşu'},
  };
  const existingUserSocial = {
    'isNewUser': false,
    'accessToken': 'ACCESS',
    'refreshToken': 'REFRESH',
    'expiresIn': 86400,
  };

  Map<String, dynamic> meBody(String username) => {
    'id': '11111111-1111-1111-1111-111111111111',
    // Y18: Google ile açılan hesabın telefonu YOK.
    'phone': null,
    'email': 'yeni@ornek.com',
    'username': username,
    'role': 'user',
    'primaryNeighborhoodName': 'Savrun',
  };

  FakeHttpAdapter socialAdapter(Map<String, dynamic> socialBody, {String username = 'yenikomsu'}) =>
      routedAdapter({
        ...homeStubs(),
        '/v1/auth/social': (_) async => jsonResponse(successEnvelope(socialBody)),
        '/v1/auth/register': (_) async => jsonResponse(
          successEnvelope({'accessToken': 'ACCESS', 'refreshToken': 'REFRESH'}),
        ),
        '/v1/users/me': (_) async => jsonResponse(successEnvelope(meBody(username))),
        '/v1/neighborhoods': (_) async => jsonResponse(
          successEnvelope([
            {'id': '22222222-2222-2222-2222-222222222222', 'name': 'Savrun', 'slug': 'savrun'},
          ]),
        ),
      });

  group('AuthRepository — sosyal giriş kontratı (§4b)', () {
    test('jeton sağlayıcı adıyla gider, yeni kullanıcı gövdesi ayrıştırılır', () async {
      final adapter = socialAdapter(newUserSocial);
      final result = await AuthRepository(testApiClient(adapter))
          .socialSignIn(provider: 'google', idToken: 'ID');

      expect(adapter.lastOf('/v1/auth/social')!.data, {'provider': 'google', 'idToken': 'ID'});
      expect(result.isNewUser, isTrue);
      expect(result.socialToken, 'SOCIAL');
      expect(result.prefill?.email, 'yeni@ornek.com');
      expect(result.tokens, isNull, reason: 'yeni kullanıcıda oturum YOK');
    });

    test('kayıtlı kullanıcı gövdesi token çiftine dönüşür', () async {
      final adapter = socialAdapter(existingUserSocial);
      final result = await AuthRepository(testApiClient(adapter))
          .socialSignIn(provider: 'google', idToken: 'ID');

      expect(result.tokens?.accessToken, 'ACCESS');
      expect(result.tokens?.refreshToken, 'REFRESH');
    });

    test('kayıt gövdesi YALNIZ verilen jetonu taşır — iki yön', () async {
      final adapter = socialAdapter(newUserSocial);
      final repository = AuthRepository(testApiClient(adapter));

      await repository.register(socialToken: 'SOCIAL', username: 'a_b', primaryNeighborhoodId: 'n');
      final socialBody = adapter.lastOf('/v1/auth/register')!.data as Map;
      expect(socialBody['socialToken'], 'SOCIAL');
      expect(socialBody.containsKey('tempToken'), isFalse,
          reason: 'anahtar null olarak bile yazılmaz — sunucu "en az biri" der');

      await repository.register(tempToken: 'TEMP', username: 'a_b', primaryNeighborhoodId: 'n');
      final phoneBody = adapter.lastOf('/v1/auth/register')!.data as Map;
      expect(phoneBody['tempToken'], 'TEMP');
      expect(phoneBody.containsKey('socialToken'), isFalse);
    });
  });

  group('Giriş ekranı — Google ile', () {
    testWidgets('kayıtlı kullanıcı: Google → Ana Sayfa, token saklanır', (tester) async {
      final adapter = socialAdapter(existingUserSocial, username: 'ahmetk');
      final gateway = FakeSocialSignInGateway(idToken: 'GOOGLE_ID');
      final container = await pumpApp(tester, adapter: adapter, socialGateway: gateway);

      await tester.tap(find.text('Google ile devam et'));
      await settleApp(tester);

      expect(find.textContaining('ahmetk'), findsOneWidget);
      expect(adapter.countOf('/v1/auth/social'), 1);
      expect(adapter.lastOf('/v1/auth/social')!.data, {'provider': 'google', 'idToken': 'GOOGLE_ID'});
      expect(await container.read(tokenStoreProvider).readAccessToken(), 'ACCESS');
    });

    testWidgets('yeni kullanıcı: Google → telefonsuz kayıt ekranı → Ana Sayfa', (tester) async {
      tester.view.physicalSize = const Size(1200, 3200);
      tester.view.devicePixelRatio = 3;
      addTearDown(tester.view.reset);

      final adapter = socialAdapter(newUserSocial);
      await pumpApp(tester, adapter: adapter);

      await tester.tap(find.text('Google ile devam et'));
      await settleApp(tester);

      // Ekran hangi kapıdan gelindiğini söyler — "numaranız" DEMEZ.
      expect(find.text('Google hesabınız doğrulandı 🎉'), findsOneWidget);
      expect(find.text('Numaranız doğrulandı 🎉'), findsNothing);
      expect(find.text('yeni@ornek.com için hesabınızı oluşturalım.'), findsOneWidget);

      await tester.enterText(find.byType(TextField).first, 'yenikomsu');
      await tester.tap(find.byType(DropdownButtonFormField<String>));
      await tester.pumpAndSettle();
      await tester.tap(find.text('Savrun').last);
      await tester.pumpAndSettle();
      await tester.tap(find.text('Kaydı Tamamla'));
      await settleApp(tester);

      expect(find.textContaining('yenikomsu'), findsOneWidget);
      final body = adapter.lastOf('/v1/auth/register')!.data as Map;
      expect(body['socialToken'], 'SOCIAL');
      expect(body.containsKey('tempToken'), isFalse);
    });

    testWidgets('🔑 vazgeçmek hata DEĞİLDİR: istek yok, mesaj yok, ekran aynı', (tester) async {
      final adapter = socialAdapter(existingUserSocial);
      final gateway = FakeSocialSignInGateway(cancel: true);
      await pumpApp(tester, adapter: adapter, socialGateway: gateway);

      await tester.tap(find.text('Google ile devam et'));
      await settleApp(tester);

      expect(gateway.calls, 1, reason: 'hesap seçici açıldı');
      expect(adapter.countOf('/v1/auth/social'), 0);
      expect(find.byType(LoginScreen), findsOneWidget);
      expect(find.text(GoogleSignInGateway.failedMessage), findsNothing);
      expect(find.byType(InfoBanner), findsNothing);
    });

    testWidgets('sunucu reddi: mesaj gösterilir, oturum açılmaz', (tester) async {
      final adapter = routedAdapter({
        ...homeStubs(),
        '/v1/auth/social': (_) async => jsonResponse(
          errorEnvelope('SOCIAL_PROVIDER_DISABLED', 'Google ile giriş şu anda kapalı.'),
          statusCode: 400,
        ),
      });
      final container = await pumpApp(tester, adapter: adapter);

      await tester.tap(find.text('Google ile devam et'));
      await settleApp(tester);

      expect(find.text('Google ile giriş şu anda kapalı.'), findsOneWidget);
      expect(find.byType(LoginScreen), findsOneWidget);
      expect(await container.read(tokenStoreProvider).readAccessToken(), isNull);
    });

    testWidgets('sağlayıcı hatası Türkçe mesajla görünür, sunucuya gidilmez', (tester) async {
      final adapter = socialAdapter(existingUserSocial);
      await pumpApp(
        tester,
        adapter: adapter,
        socialGateway: FakeSocialSignInGateway(
          failure: const SocialSignInException(GoogleSignInGateway.failedMessage),
        ),
      );

      await tester.tap(find.text('Google ile devam et'));
      await settleApp(tester);

      expect(find.text(GoogleSignInGateway.failedMessage), findsOneWidget);
      expect(adapter.countOf('/v1/auth/social'), 0);
    });
  });

  group('🔴 Telefon girişi bayrağı (KARAR 1) — iki yönlü', () {
    testWidgets('KAPALI: bağlantı çizilmez ve /giris/telefon + /giris/kod /giris\'e döner', (
      tester,
    ) async {
      final container = await pumpApp(
        tester,
        adapter: routedAdapter(homeStubs()),
        phoneLoginEnabled: false,
      );

      expect(find.text(LoginScreen.phoneLinkLabel), findsNothing);

      for (final location in AppRoutes.phoneFlow) {
        container.read(routerProvider).go(location);
        await tester.pumpAndSettle();
        expect(find.text('Kod Gönder'), findsNothing, reason: '$location kapalı olmalı');
        expect(find.byType(LoginScreen), findsOneWidget, reason: '$location → /giris');
      }
    });

    testWidgets('AÇIK: bağlantı çizilir ve telefon ekranı açılır', (tester) async {
      await pumpApp(tester, adapter: routedAdapter(homeStubs()), phoneLoginEnabled: true);

      // Bağlantı listenin altında (Google · e-posta · yasal metinler sonrası) → önce kaydır.
      final link = find.text(LoginScreen.phoneLinkLabel);
      await tester.scrollUntilVisible(link, 200);
      expect(link, findsOneWidget);
      await openPhoneLogin(tester);
      expect(find.text('Kod Gönder'), findsOneWidget);
    });

    test('Env: prod varsayılanı KAPALI, dev varsayılanı açık, açık ayar ikisini de ezer', () {
      expect(Env.resolvePhoneLogin(flavorName: 'prod', override: ''), isFalse);
      expect(Env.resolvePhoneLogin(flavorName: 'dev', override: ''), isTrue);
      expect(Env.resolvePhoneLogin(flavorName: 'prod', override: 'true'), isTrue);
      expect(Env.resolvePhoneLogin(flavorName: 'dev', override: 'false'), isFalse);
    });
  });

  group('GoogleSignInGateway', () {
    test('istemci kimliği yoksa yapılandırılmamış sayılır ve SDK\'ya hiç gidilmez', () async {
      final gateway = GoogleSignInGateway(serverClientId: '', iosClientId: '');

      expect(gateway.isGoogleConfigured, isFalse);
      await expectLater(
        gateway.googleIdToken(),
        throwsA(isA<SocialSignInException>().having(
          (e) => e.message,
          'message',
          GoogleSignInGateway.notConfiguredMessage,
        )),
      );
    });
  });
}
