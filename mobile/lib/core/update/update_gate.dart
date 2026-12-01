import 'dart:io' show Platform;

import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../config/app_info.dart';
import '../network/network_providers.dart';
import '../theme/app_spacing.dart';
import '../utils/app_links.dart';
import '../widgets/app_button.dart';
import 'update_policy.dart';

/// Sunucunun güncelleme politikası (`GET /v1/app/version`, anonim). Hata → `null` (fail-open).
final updatePolicyProvider = FutureProvider<PlatformUpdatePolicy?>((ref) async {
  try {
    final data = await ref.read(apiClientProvider).get('/v1/app/version', skipAuth: true);
    final isIos = !kIsWeb && Platform.isIOS;
    return PlatformUpdatePolicy.fromEnvelopeData(data, isIos: isIos);
  } catch (error) {
    debugPrint('Güncelleme politikası okunamadı (kapı açık kalır): $error');
    return null;
  }
});

/// Açılış kararı. Yükleniyorken ya da hata verirse [UpdateRequirement.none]:
/// kapı ilk kareyi **bekletmez** (uygulama açılır, gerekirse bir an sonra kilitlenir).
final updateRequirementProvider = Provider<UpdateRequirement>((ref) {
  final policy = ref.watch(updatePolicyProvider).value;
  final info = ref.watch(appInfoProvider).value;
  return UpdateRequirement.decide(currentBuild: info?.buildNumber, policy: policy);
});

/// `MaterialApp.builder` içinde bütün uygulamayı saran kapı.
///
/// ⚠️ Rota değil **sarmalayıcı**: bir rota (`redirect`) derin bağlantı ya da bildirimle
/// başka bir ekrana gidilerek atlanabilirdi; sarmalayıcı Navigator'ın **üstünde** durur.
class UpdateGate extends ConsumerWidget {
  const UpdateGate({super.key, required this.child});

  final Widget child;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final requirement = ref.watch(updateRequirementProvider);
    if (!requirement.required) return child;
    return UpdateRequiredScreen(storeUrl: requirement.storeUrl);
  }
}

class UpdateRequiredScreen extends StatelessWidget {
  const UpdateRequiredScreen({super.key, this.storeUrl});

  final String? storeUrl;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final url = storeUrl;
    return Scaffold(
      body: SafeArea(
        child: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.all(AppSpacing.xl),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Icon(Icons.system_update_rounded, size: 64, color: theme.colorScheme.primary),
                const SizedBox(height: AppSpacing.lg),
                Text(
                  'Güncelleme gerekli',
                  style: theme.textTheme.headlineSmall,
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: AppSpacing.sm),
                Text(
                  'Kullandığınız sürüm artık desteklenmiyor. Uygulamayı kullanmaya devam '
                  'etmek için lütfen mağazadan son sürüme güncelleyin.',
                  style: theme.textTheme.bodyMedium,
                  textAlign: TextAlign.center,
                ),
                // "İşlevsiz buton yok" (Değişmez Kural 5): adres yoksa buton da çizilmez.
                if (url != null) ...[
                  const SizedBox(height: AppSpacing.xl),
                  AppButton(
                    label: 'Mağazada güncelle',
                    icon: Icons.open_in_new_rounded,
                    onPressed: () => AppLinks.web(url),
                  ),
                ],
              ],
            ),
          ),
        ),
      ),
    );
  }
}
