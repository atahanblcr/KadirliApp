import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:kadirli_app/core/config/app_info.dart';
import 'package:kadirli_app/core/update/update_gate.dart';
import 'package:kadirli_app/core/update/update_policy.dart';

/// Play 🚀 0 / Y10 — zorunlu güncelleme kapısı.
///
/// Kilit **iki yönlü**: eski build engellenir *ve* güncel build / erişilemeyen sunucu
/// engellenmez. Yalnız birinci yön iddia edilseydi "herkesi kilitle" gerçeklemesi de yeşil
/// kalırdı — ve o gerçekleme şehrin tamamını uygulamanın dışında bırakırdı.
void main() {
  const policy = PlatformUpdatePolicy(minSupportedBuild: 5, storeUrl: 'https://play.google.com/x');

  group('UpdateRequirement.decide', () {
    test('asgariden ESKİ build engellenir ve mağaza adresi taşınır', () {
      final r = UpdateRequirement.decide(currentBuild: '4', policy: policy);
      expect(r.required, isTrue);
      expect(r.storeUrl, 'https://play.google.com/x');
    });

    test('asgariye EŞİT ya da yeni build engellenmez', () {
      expect(UpdateRequirement.decide(currentBuild: '5', policy: policy).required, isFalse);
      expect(UpdateRequirement.decide(currentBuild: '12', policy: policy).required, isFalse);
    });

    test('fail-open: politika yok, build okunamadı ya da sayı değil → engellenmez', () {
      expect(UpdateRequirement.decide(currentBuild: '1', policy: null).required, isFalse);
      expect(UpdateRequirement.decide(currentBuild: '', policy: policy).required, isFalse);
      expect(UpdateRequirement.decide(currentBuild: null, policy: policy).required, isFalse);
      expect(UpdateRequirement.decide(currentBuild: 'abc', policy: policy).required, isFalse);
    });

    test('varsayılan sunucu değeri (0) kimseyi engellemez', () {
      const zero = PlatformUpdatePolicy(minSupportedBuild: 0);
      expect(UpdateRequirement.decide(currentBuild: '1', policy: zero).required, isFalse);
    });
  });

  group('PlatformUpdatePolicy.fromEnvelopeData', () {
    final data = {
      'android': {'minSupportedBuild': 7, 'storeUrl': 'https://play.google.com/store/apps/details?id=app.kadirli'},
      'ios': {'minSupportedBuild': 3, 'storeUrl': null},
    };

    test('platforma göre doğru dalı okur', () {
      expect(PlatformUpdatePolicy.fromEnvelopeData(data, isIos: false)!.minSupportedBuild, 7);
      final ios = PlatformUpdatePolicy.fromEnvelopeData(data, isIos: true)!;
      expect(ios.minSupportedBuild, 3);
      expect(ios.storeUrl, isNull);
    });

    test('tanınmayan şekil → null (fail-open)', () {
      expect(PlatformUpdatePolicy.fromEnvelopeData(null, isIos: false), isNull);
      expect(PlatformUpdatePolicy.fromEnvelopeData('x', isIos: false), isNull);
      expect(PlatformUpdatePolicy.fromEnvelopeData({'android': {'minSupportedBuild': '7'}}, isIos: false), isNull);
    });
  });

  group('UpdateGate', () {
    Widget app(List overrides) => ProviderScope(
          overrides: [...overrides],
          child: const MaterialApp(home: UpdateGate(child: Text('UYGULAMA'))),
        );

    testWidgets('eski build → uygulama yerine "Güncelleme gerekli" + mağaza butonu', (tester) async {
      await tester.pumpWidget(app([
        updatePolicyProvider.overrideWith((ref) async => policy),
        appInfoProvider.overrideWith((ref) async => const AppInfo(version: '1.0.0', buildNumber: '4')),
      ]));
      await tester.pumpAndSettle();

      expect(find.text('Güncelleme gerekli'), findsOneWidget);
      expect(find.text('Mağazada güncelle'), findsOneWidget);
      expect(find.text('UYGULAMA'), findsNothing, reason: 'kapı uygulamayı tümüyle örtmeli');
    });

    testWidgets('güncel build → uygulama açılır', (tester) async {
      await tester.pumpWidget(app([
        updatePolicyProvider.overrideWith((ref) async => policy),
        appInfoProvider.overrideWith((ref) async => const AppInfo(version: '1.0.0', buildNumber: '5')),
      ]));
      await tester.pumpAndSettle();

      expect(find.text('UYGULAMA'), findsOneWidget);
      expect(find.text('Güncelleme gerekli'), findsNothing);
    });

    testWidgets('sunucu erişilemez → uygulama açılır (fail-open)', (tester) async {
      await tester.pumpWidget(app([
        updatePolicyProvider.overrideWith((ref) async => null),
        appInfoProvider.overrideWith((ref) async => const AppInfo(version: '1.0.0', buildNumber: '1')),
      ]));
      await tester.pumpAndSettle();

      expect(find.text('UYGULAMA'), findsOneWidget);
    });

    testWidgets('mağaza adresi yoksa işlevsiz buton çizilmez (Kural 5)', (tester) async {
      await tester.pumpWidget(app([
        updatePolicyProvider.overrideWith((ref) async => const PlatformUpdatePolicy(minSupportedBuild: 9)),
        appInfoProvider.overrideWith((ref) async => const AppInfo(version: '1.0.0', buildNumber: '1')),
      ]));
      await tester.pumpAndSettle();

      expect(find.text('Güncelleme gerekli'), findsOneWidget);
      expect(find.text('Mağazada güncelle'), findsNothing);
    });
  });
}
