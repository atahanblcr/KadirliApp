import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/network/network.dart';
import 'package:kadirli_app/features/auth/data/models/notification_preferences.dart';

import '../../core/network/fake_http_adapter.dart';
import '../../helpers/profile_fixtures.dart';
import '../../helpers/pump_app.dart';

/// Ayarlar/Kontrol ekranı: bölümlerin doğru kullanıcıya görünmesi ve
/// bildirim anahtarlarının uca yazması.
void main() {
  Future<FakeHttpAdapter> openSettings(
    WidgetTester tester, {
    bool signedIn = true,
    Map<String, dynamic>? profile,
    bool preferencesDegraded = false,
  }) async {
    final adapter = routedAdapter({
      ...homeStubs(),
      '/v1/users/me': (_) async =>
          jsonResponse(successEnvelope(profile ?? profileBody())),
      '/v1/users/me/notifications': (_) async => jsonResponse(
        successEnvelope(const {
          'announcements': false,
          'deaths': true,
          'pharmacy': true,
          'events': true,
          'ads': false,
          'campaigns': false,
        }),
      ),
    });

    await pumpApp(
      tester,
      tokenStore: signedIn
          ? InMemoryTokenStore(accessToken: 'A', refreshToken: 'R')
          : InMemoryTokenStore(),
      adapter: adapter,
      preferencesDegraded: preferencesDegraded,
    );

    await tester.tap(find.byTooltip('Ayarlar'));
    await tester.pumpAndSettle();
    return adapter;
  }

  testWidgets('oturum açıkken hesap özeti + bütün bildirim anahtarları görünür', (
    tester,
  ) async {
    await openSettings(tester);

    expect(find.text('ahmetk'), findsOneWidget);
    expect(find.text('Profili düzenle'), findsOneWidget);

    for (final topic in NotificationTopic.values) {
      expect(find.text(topic.label), findsOneWidget, reason: topic.key);
    }
    // ⚠️ Sayı ELLE yazılmaz, listeden TÜRETİLİR: 12.15b'de yedinci anahtar (`news`)
    // eklendiğinde elle tutulan "6" bu testi ilgisiz bir sebeple kırdı. İddia "altı
    // anahtar var" değil, "listedeki HER anahtarın ekranda bir karşılığı var".
    expect(
      find.byType(SwitchListTile),
      findsNWidgets(NotificationTopic.values.length),
    );
  });

  testWidgets('anahtar kapatılınca yalnız o anahtar uca yazılır', (tester) async {
    final adapter = await openSettings(tester);

    await tester.tap(find.byType(SwitchListTile).first);
    await tester.pumpAndSettle();

    expect(adapter.lastOf('/v1/users/me/notifications')!.data, {
      'announcements': false,
    });
  });

  testWidgets('hesap işlemleri bölümünde çıkış ve hesap silme var', (tester) async {
    await openSettings(tester);

    await tester.scrollUntilVisible(find.text('Hesabı sil'), 200);
    await tester.pumpAndSettle();

    expect(find.text('Çıkış yap'), findsOneWidget);
    expect(find.text('Hesabı sil'), findsOneWidget);
    // Sürüm satırı her zaman var (test ortamında platform kanalı yok → "—").
    expect(find.textContaining('Sürüm'), findsOneWidget);
  });

  testWidgets('yasal metinler bağlantısı OTURUMSUZ da açılır (Giriş ekranı)', (tester) async {
    // Mağaza zorunluluğu (Faz 11.16): politikaya uygulamanın içinden
    // erişilebilmeli. ⚠️ Bilinçli olarak **misafir** oturumla test ediliyor:
    // bağlantı yanlışlıkla "Hesap işlemleri" gibi oturum gerektiren bir bloğa
    // konursa giriş yapmamış kullanıcı politikayı hiç göremez — ki mağazanın
    // istediği tam olarak o kullanıcının da görebilmesi.
    //
    // 🔑 12.17: hedef artık uygulama **içi** ekran (`/yasal`). Etiket
    // değiştiği için bu testin kırılması **doğruydu** — kilit bağlantının
    // varlığını değil, *misafirin ona ulaşabildiğini* tutuyor.
    // 🔴 KARAR 3: oturumsuz kullanıcı Ayarlar'a ulaşamaz → kilit Giriş
    // ekranına taşındı (oturum açmamış birinin görebildiği tek ekran) ve
    // bağlantının gerçekten AÇILDIĞI da ölçülür (`/yasal` izin listesinde).
    await pumpApp(
      tester,
      adapter: routedAdapter({
        ...homeStubs(),
        '/v1/legal/documents': (_) async => jsonResponse(successEnvelope(const [])),
      }),
    );

    await tester.scrollUntilVisible(find.text('Yasal metinler'), 200);
    await tester.tap(find.text('Yasal metinler'));
    await tester.pumpAndSettle();

    expect(find.text('Hesabınızla giriş yapın'), findsNothing);
  });

  testWidgets('Y9: "resmî değildir" ibaresi OTURUMSUZ da görünür (Giriş ekranı)', (tester) async {
    // Play *Misleading Claims*: kamu bilgisi ileten ve adı "Kadirli" olan bir
    // uygulama kurumla bağı olmadığını söylemeli. Misafirle test ediliyor —
    // ibare oturum gerektiren bir bloğa taşınırsa mağaza incelemecisi
    // (giriş yapmadan gezen) onu hiç göremez.
    // 🔴 KARAR 3: ibare Giriş ekranında (oturum açmamış incelemecinin
    // gördüğü tek ekran) ve Ayarlar'da — burada ilki ölçülür.
    await pumpApp(tester, adapter: routedAdapter(homeStubs()));

    final notice = find.textContaining('resmî bir belediye ya da kamu kurumu uygulaması değildir');
    await tester.scrollUntilVisible(notice, 200);
    await tester.pumpAndSettle();

    expect(notice, findsOneWidget);
  });

  group('tercih deposu bozuk (Faz 12.23)', () {
    testWidgets('depo açılamadıysa ekran BUNU SÖYLER', (tester) async {
      await openSettings(tester, preferencesDegraded: true);

      // 🔴 Sessiz kalınması hasarın kendisiydi: bellek içi depoda yazma
      // BAŞARILI GÖRÜNÜR. Kullanıcı bir haberi kaydeder, yer imi dolar,
      // ertesi gün liste boştur ve hiçbir ekran sebebini söylemez.
      expect(find.text('Tercihleriniz kaydedilemiyor'), findsOneWidget);
      expect(
        find.textContaining('kapatınca kaybolur'),
        findsOneWidget,
        reason: 'Mesaj SONUCU söylemeli — "bir hata oluştu" hiçbir işe yaramaz.',
      );
    });

    testWidgets('depo SAĞLAMKEN uyarı ÇIKMAZ (iki yönlü kilit)', (tester) async {
      await openSettings(tester);

      // Tek yön yazılsaydı, HER açılışta uyaran bir gerçekleme de yeşil
      // kalırdı — ve uyarı görülmeye alışıldığı an anlamını yitirirdi.
      expect(find.text('Tercihleriniz kaydedilemiyor'), findsNothing);
    });
  });
}
