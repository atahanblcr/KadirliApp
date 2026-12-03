import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/network/network.dart';
import 'package:kadirli_app/core/push/push_messaging.dart';
import 'package:kadirli_app/features/notifications/application/push_controller.dart';
import 'package:kadirli_app/features/notifications/data/fcm_token_service.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/fake_push_messaging.dart';
import '../../helpers/pump_app.dart';

void main() {
  const guid = '3f0d0a1e-6a4c-4c7e-9f1a-2b3c4d5e6f70';

  ProviderContainer makeContainer(
    FakePushMessaging messaging,
    FakeHttpAdapter adapter, {
    bool signedIn = true,
  }) {
    final store = signedIn
        ? InMemoryTokenStore(accessToken: 'ACCESS', refreshToken: 'REFRESH')
        : InMemoryTokenStore();
    final container = ProviderContainer(
      overrides: [
        pushMessagingProvider.overrideWithValue(messaging),
        tokenStoreProvider.overrideWithValue(store),
        dioProvider.overrideWith(
          (ref) => DioClient.create(
            tokenStore: store,
            adapter: adapter,
            onSessionExpired: () {},
          ),
        ),
      ],
    );
    addTearDown(container.dispose);
    addTearDown(messaging.dispose);
    return container;
  }

  FakeHttpAdapter okAdapter() => routedAdapter({
    '/v1/notifications/fcm-token': (_) async =>
        jsonResponse(successEnvelope({'message': 'ok'})),
    '/v1/notifications': (_) async => jsonResponse(
      successEnvelope({
        'unreadCount': 0,
        'items': <Object>[],
        'totalCount': 0,
        'pageSize': 20,
        'currentPage': 1,
        'totalPages': 0,
      }),
    ),
  });

  group('deviceFcmTokenProvider — 3 Ara 2026: izin İSTEMEZ, yalnız bakar', () {
    test('izin zaten verilmişse token döner ve izin diyaloğu AÇILMAZ', () async {
      final messaging = FakePushMessaging();
      final container = makeContainer(messaging, okAdapter());

      final token = await container.read(deviceFcmTokenProvider)();

      expect(token, 'FAKE-TOKEN');
      expect(
        messaging.requestPermissionCalls,
        0,
        reason: 'girişte bağlamsız izin istemek Android 13+ iki ret kuralını yakar',
      );
    });

    test('izin verilmemişse ne izin istenir ne token okunur', () async {
      final messaging = FakePushMessaging(permission: PushPermission.denied);
      final container = makeContainer(messaging, okAdapter());

      expect(await container.read(deviceFcmTokenProvider)(), isNull);
      expect(messaging.requestPermissionCalls, 0);
      expect(messaging.getTokenCalls, 0, reason: 'izinsiz token almanın anlamı yok');
    });

    test('sağlayıcı yoksa izin bile istenmez (no-op derleme)', () async {
      final messaging = FakePushMessaging(available: false);
      final container = makeContainer(messaging, okAdapter());

      expect(await container.read(deviceFcmTokenProvider)(), isNull);
      expect(messaging.requestPermissionCalls, 0);
    });
  });

  group('PushCoordinator.enableNotifications — "Bildirimleri aç"ın tek yolu', () {
    test('izin verilirse oturum açıkken jeton HEMEN sunucuya gider', () async {
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..permissionAfterRequest = PushPermission.granted;
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      final result = await container
          .read(pushCoordinatorProvider)
          .enableNotifications(registerToken: true);

      expect(result, PushPermission.granted);
      expect(messaging.requestPermissionCalls, 1);
      expect(container.read(pushPermissionProvider), PushPermission.granted);
      final request = adapter.lastOf('/v1/notifications/fcm-token');
      expect(
        request,
        isNotNull,
        reason: 'şeritten izin veren kullanıcının jetonu eskiden HİÇ gönderilmiyordu',
      );
      expect((request!.data as Map)['token'], 'FAKE-TOKEN');
    });

    test('oturum yokken (tanıtım) izin istenir ama jeton gönderilmez', () async {
      final messaging = FakePushMessaging(permission: PushPermission.denied)
        ..permissionAfterRequest = PushPermission.granted;
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter, signedIn: false);

      await container
          .read(pushCoordinatorProvider)
          .enableNotifications(registerToken: false);

      expect(messaging.requestPermissionCalls, 1);
      expect(adapter.countOf('/v1/notifications/fcm-token'), 0);

      // …ve girişte (oturum kaydedildikten sonra — `_startSession` sırası)
      // `registerAfterLogin` verilmiş izni görüp jetonu yollar.
      await container
          .read(tokenStoreProvider)
          .save(accessToken: 'ACCESS', refreshToken: 'REFRESH');
      await container.read(fcmTokenServiceProvider).registerAfterLogin();
      expect(adapter.countOf('/v1/notifications/fcm-token'), 1);
    });

    test('reddedilirse jeton gönderilmez ve hata fırlamaz', () async {
      final messaging = FakePushMessaging(permission: PushPermission.denied);
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      final result = await container
          .read(pushCoordinatorProvider)
          .enableNotifications(registerToken: true);

      expect(result, PushPermission.denied);
      expect(messaging.getTokenCalls, 0);
      expect(adapter.countOf('/v1/notifications/fcm-token'), 0);
    });
  });

  group('FcmTokenService', () {
    test('izin verilmemişken giriş jeton GÖNDERMEZ ve izin İSTEMEZ', () async {
      final messaging = FakePushMessaging(permission: PushPermission.denied);
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      await container.read(fcmTokenServiceProvider).registerAfterLogin();

      expect(adapter.countOf('/v1/notifications/fcm-token'), 0);
      expect(messaging.requestPermissionCalls, 0);
    });

    test('oturum YOKKEN jeton yenilemesi sunucuya gitmez (canlı 401 bulgusu)', () async {
      final messaging = FakePushMessaging();
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter, signedIn: false);

      await container.read(pushCoordinatorProvider).start();
      messaging.tokenRefresh.add('ILK-TOKEN');
      await container.read(fcmTokenServiceProvider).registerToken('ILK-TOKEN');

      expect(adapter.countOf('/v1/notifications/fcm-token'), 0);
    });

    test('token varsa uca gönderilir', () async {
      final messaging = FakePushMessaging();
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      await container.read(fcmTokenServiceProvider).registerAfterLogin();

      final request = adapter.lastOf('/v1/notifications/fcm-token');
      expect(request, isNotNull);
      expect((request!.data as Map)['token'], 'FAKE-TOKEN');
    });

    test('token yoksa hiç istek atılmaz', () async {
      final messaging = FakePushMessaging(token: null);
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      await container.read(fcmTokenServiceProvider).registerAfterLogin();

      expect(adapter.countOf('/v1/notifications/fcm-token'), 0);
    });

    test('uç hata verse bile oturum bozulmaz (hata yutulur)', () async {
      final messaging = FakePushMessaging();
      final adapter = routedAdapter({
        '/v1/notifications/fcm-token': (_) async => jsonResponse(
          {
            'success': false,
            'error': {'code': 'NOT_FOUND', 'message': 'Yok.'},
          },
          statusCode: 404,
        ),
      });
      final container = makeContainer(messaging, adapter);

      await expectLater(
        container.read(fcmTokenServiceProvider).registerAfterLogin(),
        completes,
      );
    });
  });

  group('PushCoordinator', () {
    test('başlangıçta izin durumunu yayınlar', () async {
      final messaging = FakePushMessaging(
        permission: PushPermission.notDetermined,
      );
      final container = makeContainer(messaging, okAdapter());

      await container.read(pushCoordinatorProvider).start();

      expect(
        container.read(pushPermissionProvider),
        PushPermission.notDetermined,
      );
    });

    test('token yenilenince sunucudaki kayıt tazelenir', () async {
      final messaging = FakePushMessaging();
      final adapter = okAdapter();
      final container = makeContainer(messaging, adapter);

      await container.read(pushCoordinatorProvider).start();
      messaging.tokenRefresh.add('YENI-TOKEN');
      // ⚠️ Sabit `Future.delayed` provider testlerinde flaky (11.8 dersi):
      // akış olayı + POST birkaç mikro-göreve yayılıyor.
      await waitUntil(
        () => adapter.countOf('/v1/notifications/fcm-token') > 0,
        reason: 'token yenilemesi uca gitmedi',
      );

      final request = adapter.lastOf('/v1/notifications/fcm-token');
      expect(request, isNotNull);
      expect((request!.data as Map)['token'], 'YENI-TOKEN');
    });

    test('ön plan mesajı şeride düşer', () async {
      final messaging = FakePushMessaging();
      final container = makeContainer(messaging, okAdapter());

      await container.read(pushCoordinatorProvider).start();
      const payload = PushPayload(
        notificationId: guid,
        title: 'Duyuru',
        body: 'Gövde',
      );
      messaging.foreground.add(payload);
      await waitUntil(() => container.read(foregroundPushProvider) != null);

      expect(container.read(foregroundPushProvider), payload);
    });

    test('bildirim kimliği varsa okundu işaretlenir', () async {
      final messaging = FakePushMessaging();
      final adapter = routedAdapter({
        '/v1/notifications/$guid/read': (_) async =>
            jsonResponse(successEnvelope({'message': 'ok'})),
        '/v1/notifications': (_) async => jsonResponse(
          successEnvelope({
            'unreadCount': 0,
            'items': <Object>[],
            'totalCount': 0,
            'pageSize': 20,
            'currentPage': 1,
            'totalPages': 0,
          }),
        ),
      });
      final container = makeContainer(messaging, adapter);

      await container
          .read(pushCoordinatorProvider)
          .openNotification(notificationId: guid);
      await waitUntil(
        () => adapter.countOf('/v1/notifications/$guid/read') > 0,
        reason: 'okundu işaretlemesi uca gitmedi',
      );

      expect(adapter.countOf('/v1/notifications/$guid/read'), 1);
    });

    test('okundu işaretleme hatası akışı kesmez', () async {
      final messaging = FakePushMessaging();
      final adapter = routedAdapter({
        '/v1/notifications/$guid/read': (_) async => jsonResponse(
          {
            'success': false,
            'error': {'code': 'NOT_FOUND', 'message': 'Yok.'},
          },
          statusCode: 404,
        ),
      });
      final container = makeContainer(messaging, adapter);

      await expectLater(
        container
            .read(pushCoordinatorProvider)
            .openNotification(notificationId: guid),
        completes,
      );
    });
  });

  group('NoopPushMessaging (yapılandırılmamış derleme)', () {
    test('hiçbir şey yapmaz ama çökmez', () async {
      const messaging = NoopPushMessaging();

      expect(messaging.isAvailable, isFalse);
      expect(await messaging.getToken(), isNull);
      expect(await messaging.requestPermission(), PushPermission.unavailable);
      expect(await messaging.initialMessage(), isNull);
      expect(await messaging.onForegroundMessage.toList(), isEmpty);
      expect(await messaging.onTokenRefresh.toList(), isEmpty);
    });
  });
}
