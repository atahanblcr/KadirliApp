import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../core/router/app_routes.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_spacing.dart';
import '../../../core/widgets/widgets.dart';
import '../application/auth_controller.dart';
import '../application/email_login_controller.dart';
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

  static const emailButtonLabel = 'E-posta ile devam et';

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final palette = theme.palette;
    final social = ref.watch(socialSignInProvider);
    final notice = ref.watch(authNoticeProvider);
    final phoneEnabled = ref.watch(phoneLoginEnabledProvider);
    final emailEnabled = ref.watch(emailLoginEnabledProvider);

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

          // 3 Ara 2026: Google hesabı kullanmak istemeyen için ikinci kapı (bayraklı).
          if (emailEnabled) ...[
            AppButton.ghost(
              label: emailButtonLabel,
              icon: Icons.mail_outline_rounded,
              expand: true,
              onPressed: social.busy ? null : () => context.push(AppRoutes.emailLogin),
            ),
            AppSpacing.gapMd,
          ],

          Text(
            'Uygulamayı kullanmak için giriş yapmanız gerekir. Böylece '
            'mahallenize özel kesinti ve duyuru bildirimlerini kaçırmazsınız.',
            style: theme.textTheme.bodySmall?.copyWith(color: palette.muted),
            textAlign: TextAlign.center,
          ),

          // 🔑 KARAR 3: oturumsuz birinin görebildiği TEK ekran burası → hukuki
          // metinler (Play gizlilik şartı + KVKK aydınlatma) ve Y9 ibaresi burada
          // da erişilebilir olmalı. `/yasal` router'ın izin listesinde.
          AppSpacing.gapLg,
          TextButton.icon(
            onPressed: () => context.push(AppRoutes.legal),
            icon: const Icon(Icons.gavel_rounded, size: 18),
            label: const Text('Yasal metinler'),
          ),
          AppSpacing.gapSm,
          Text(
            kUnofficialNotice,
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
