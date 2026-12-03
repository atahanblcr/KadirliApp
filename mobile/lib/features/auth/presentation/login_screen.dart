import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../core/router/app_routes.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_spacing.dart';
import '../../../core/widgets/widgets.dart';
import '../application/auth_controller.dart';
import '../application/social_sign_in_controller.dart';
import 'widgets/brand_header.dart';
import 'widgets/google_sign_in_button.dart';

/// Giriş — Play 🚀 0 / Y19 (KARAR 1: vatandaş girişi **Google ile**).
///
/// Akış: Google hesabı seçilir → kimlik jetonu `POST /v1/auth/social`'a →
/// kayıtlı kullanıcı Ana Sayfa'ya, yeni kullanıcı kayıt ekranına (kullanıcı adı
/// + mahalle + **ön işaretsiz** rızalar — §7 madde 75). Yönlendirmeyi router
/// yapar; bu ekran hiçbir yere `go` demez (misafir seçimi hariç).
///
/// Telefon + OTP yolu **silinmedi**: `phoneLoginEnabledProvider` açıkken
/// (yalnız dev derlemede, ya da bilinçli `PHONE_LOGIN=true`) ikincil bir
/// bağlantı olarak görünür. Prod'da bağlantı çizilmez **ve** router o adresi
/// kapatır.
class LoginScreen extends ConsumerWidget {
  const LoginScreen({super.key});

  static const phoneLinkLabel = 'Telefon numarasıyla giriş (geliştirme)';

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final palette = theme.palette;
    final social = ref.watch(socialSignInProvider);
    final notice = ref.watch(authNoticeProvider);
    final phoneEnabled = ref.watch(phoneLoginEnabledProvider);

    return AppScaffold(
      body: ListView(
        padding: const EdgeInsets.fromLTRB(
          AppSpacing.xl,
          AppSpacing.xxl,
          AppSpacing.xl,
          AppSpacing.xxl,
        ),
        children: [
          const BrandHeader(),
          AppSpacing.gapXl,

          if (notice != null) ...[
            InfoBanner(
              message: notice,
              onClose: () => ref.read(authNoticeProvider.notifier).clear(),
            ),
            AppSpacing.gapLg,
          ],

          Text(
            'Hesabınızla giriş yapın',
            style: theme.textTheme.titleMedium,
            textAlign: TextAlign.center,
          ),
          AppSpacing.gapXs,
          Text(
            'İlk girişte kullanıcı adınızı ve mahallenizi seçip hesabınızı oluşturursunuz.',
            style: theme.textTheme.bodyMedium?.copyWith(color: palette.muted),
            textAlign: TextAlign.center,
          ),
          AppSpacing.gapXl,

          if (social.error != null) ...[
            InfoBanner(
              tone: InfoBannerTone.danger,
              message: social.error!,
              onClose: () => ref.read(socialSignInProvider.notifier).clearError(),
            ),
            AppSpacing.gapLg,
          ],

          GoogleSignInButton(
            loading: social.busy,
            onPressed: () => ref.read(socialSignInProvider.notifier).signInWithGoogle(),
          ),
          AppSpacing.gapMd,

          AppButton.ghost(
            label: 'Misafir olarak devam et',
            expand: true,
            onPressed: social.busy
                ? null
                : () async {
                    await ref.read(authControllerProvider.notifier).continueAsGuest();
                    if (context.mounted) context.go(AppRoutes.home);
                  },
          ),
          AppSpacing.gapLg,

          Text(
            'Duyuruları, nöbetçi eczaneyi ve ilanları girmeden de '
            'görebilirsiniz. Giriş yalnız ilan verme, favori ve bildirim gibi '
            'kişisel işlemler için gerekir.',
            style: theme.textTheme.bodySmall?.copyWith(color: palette.muted),
            textAlign: TextAlign.center,
          ),

          if (phoneEnabled) ...[
            AppSpacing.gapXl,
            TextButton.icon(
              onPressed: social.busy ? null : () => context.push(AppRoutes.phoneLogin),
              icon: const Icon(Icons.phone_iphone_rounded, size: 18),
              label: const Text(phoneLinkLabel),
            ),
          ],
        ],
      ),
    );
  }
}
