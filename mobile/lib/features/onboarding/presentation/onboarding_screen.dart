import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../core/push/push_messaging.dart';
import '../../../core/router/app_routes.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_spacing.dart';
import '../../../core/widgets/widgets.dart';
import '../../auth/application/email_login_controller.dart';
import '../../auth/application/social_sign_in_controller.dart';
import '../../auth/presentation/widgets/google_sign_in_button.dart';
import '../../notifications/application/notification_soft_ask.dart';
import '../../notifications/application/push_controller.dart';
import '../../notifications/presentation/widgets/notification_soft_ask.dart';
import '../application/onboarding_controller.dart';

/// Karşılama ekranları — `/tanitim` (3 Ara 2026, 4. oturum).
///
/// Oturumsuz ve tanıtımı görmemiş kullanıcıyı router buraya getirir
/// (KARAR 3: oturumsuz birinin görebildiği ekranlar bir **izin listesi**dir,
/// `/tanitim` o listede). Üç sayfa:
///
/// 1. Uygulama ne işe yarar.
/// 2. Açıklamalı bildirim izni — **yalnız gerekiyorsa** (izin zaten verilmişse,
///    bu derlemede push yoksa ya da soru daha önce sorulduysa sayfa hiç
///    çizilmez: arkasında iş olmayan "Bildirimleri aç" düğmesi olmaz).
/// 3. Giriş — Google ile (ve bayrak açıksa e-posta ile) devam et.
///
/// 🔑 Tanıtım **hiçbir yere `go` demeden** biter: [OnboardingSeen.markSeen]
/// durumu değiştirir, router karar verir (oturum yönlendirmesinin tek yeri).
/// "Atla"nın tek istisnası `/giris`'e gitmektir — o da durumu önce işaretler.
class OnboardingScreen extends ConsumerStatefulWidget {
  const OnboardingScreen({super.key});

  static const skipLabel = 'Atla';
  static const nextLabel = 'İleri';

  @override
  ConsumerState<OnboardingScreen> createState() => _OnboardingScreenState();
}

class _OnboardingScreenState extends ConsumerState<OnboardingScreen> {
  final _controller = PageController();
  int _page = 0;
  bool _askingPermission = false;

  /// Bildirim sayfası bu tanıtımda gösterilecek mi.
  ///
  /// 🐛 Yarış (yazılırken yakalandı): izin durumunu `PushCoordinator.start()`
  /// açılıştan sonra **eşzamansız** okur; tanıtım ondan önce çizilirse
  /// [pushPermissionProvider] hâlâ varsayılan `unavailable`'dır ve sayfa
  /// sessizce atlanırdı. Bu yüzden ekran işletim sistemine kendisi de sorar
  /// ve karar kullanıcı 1. sayfadan ayrılana kadar güncellenebilir — sonra
  /// sabitlenir (yoksa izin verildiği an sayfa listeden düşer ve `PageView`
  /// kullanıcıyı bir sayfa kaydırırdı).
  late bool _includeSoftAsk = _needsSoftAsk(ref.read(pushPermissionProvider));

  bool _needsSoftAsk(PushPermission permission) {
    if (!ref.read(pushMessagingProvider).isAvailable) return false;
    if (ref.read(notificationSoftAskShownProvider)) return false;
    // `unavailable` burada "henüz okunmadı" demek: sağlayıcı var (yukarıda).
    return permission != PushPermission.granted;
  }

  @override
  void initState() {
    super.initState();
    ref.read(pushMessagingProvider).currentPermission().then((permission) {
      if (!mounted || _page != 0) return;
      setState(() => _includeSoftAsk = _needsSoftAsk(permission));
    });
  }

  int get _pageCount => _includeSoftAsk ? 3 : 2;

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  void _next() =>
      _controller.nextPage(duration: AppDurations.page, curve: Curves.easeOut);

  Future<void> _skip() async {
    await ref.read(onboardingSeenProvider.notifier).markSeen();
    if (mounted) context.go(AppRoutes.login);
  }

  Future<void> _enableNotifications() async {
    setState(() => _askingPermission = true);
    // Oturum YOK → jeton burada gönderilmez; girişte `registerAfterLogin`
    // iznin verilmiş olduğunu görür ve gönderir.
    await ref
        .read(pushCoordinatorProvider)
        .enableNotifications(registerToken: false);
    await ref.read(notificationSoftAskShownProvider.notifier).markShown();
    if (!mounted) return;
    setState(() => _askingPermission = false);
    _next();
  }

  Future<void> _notNow() async {
    await ref.read(notificationSoftAskShownProvider.notifier).markShown();
    if (mounted) _next();
  }

  @override
  Widget build(BuildContext context) {
    final isLast = _page == _pageCount - 1;
    final isSoftAskPage = _includeSoftAsk && _page == 1;

    final pages = <Widget>[
      const _PageFrame(
        child: OnboardingSlide(
          icon: Icons.location_city_rounded,
          title: 'Kadirli cebinizde',
          body:
              'Elektrik kesintileri, nöbetçi eczaneler, duyurular, ilanlar, '
              'etkinlikler ve şehir rehberi tek uygulamada.',
        ),
      ),
      if (_includeSoftAsk)
        _PageFrame(
          child: NotificationSoftAskPanel(
            busy: _askingPermission,
            onEnable: _enableNotifications,
            onLater: _notNow,
          ),
        ),
      const _SignInPage(),
    ];

    return AppScaffold(
      body: SafeArea(
        child: Column(
          children: [
            Align(
              alignment: AlignmentDirectional.centerEnd,
              child: Padding(
                padding: const EdgeInsets.all(AppSpacing.sm),
                // Son sayfada "Atla" anlamsız (giriş zaten orada).
                child: isLast
                    ? const SizedBox(height: 48)
                    : TextButton(
                        onPressed: _skip,
                        child: const Text(OnboardingScreen.skipLabel),
                      ),
              ),
            ),
            Expanded(
              child: PageView(
                controller: _controller,
                // Bildirim sayfası bir KARAR ister: kaydırarak geçilirse soru
                // cevapsız kalır ve kullanıcı girişten sonra ikinci kez sorulur.
                physics: isSoftAskPage
                    ? const NeverScrollableScrollPhysics()
                    : const PageScrollPhysics(),
                onPageChanged: (index) => setState(() => _page = index),
                children: pages,
              ),
            ),
            _PageDots(count: _pageCount, current: _page),
            Padding(
              padding: const EdgeInsets.fromLTRB(
                AppSpacing.xl,
                AppSpacing.md,
                AppSpacing.xl,
                AppSpacing.xl,
              ),
              // Bildirim sayfasının kendi iki düğmesi var; son sayfada giriş.
              child: isLast || isSoftAskPage
                  ? const SizedBox(height: 48)
                  : AppButton(
                      label: OnboardingScreen.nextLabel,
                      icon: Icons.arrow_forward_rounded,
                      expand: true,
                      onPressed: _next,
                    ),
            ),
          ],
        ),
      ),
    );
  }
}

/// Tanıtımın tek sayfasının içeriği: büyük simge + başlık + açıklama
/// (çerçevesiz — ortalama/kaydırma `_PageFrame`'in işi).
///
/// Public: golden testi bu bileşeni dar yüzeyde ve 1.4 yazı ölçeğinde çizer.
class OnboardingSlide extends StatelessWidget {
  const OnboardingSlide({
    super.key,
    required this.icon,
    required this.title,
    required this.body,
  });

  final IconData icon;
  final String title;
  final String body;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Column(
      mainAxisSize: MainAxisSize.min,
      children: [
        Container(
          height: 96,
          width: 96,
          decoration: BoxDecoration(
            color: theme.colorScheme.primaryContainer,
            shape: BoxShape.circle,
          ),
          child: Icon(icon, size: 48, color: theme.colorScheme.primary),
        ),
        AppSpacing.gapXl,
        Text(
          title,
          style: theme.textTheme.titleLarge,
          textAlign: TextAlign.center,
        ),
        AppSpacing.gapSm,
        Text(
          body,
          style: theme.textTheme.bodyMedium?.copyWith(
            color: theme.palette.muted,
          ),
          textAlign: TextAlign.center,
        ),
        AppSpacing.gapXl,
      ],
    );
  }
}

/// Sayfa içeriğini ortalar; küçük ekranda / büyük yazıda **kaydırılabilir**
/// (taşma sınıfının 9. tekrarı olmasın).
class _PageFrame extends StatelessWidget {
  const _PageFrame({required this.child});

  final Widget child;

  @override
  Widget build(BuildContext context) {
    return LayoutBuilder(
      builder: (context, constraints) => SingleChildScrollView(
        padding: const EdgeInsets.symmetric(horizontal: AppSpacing.xl),
        child: ConstrainedBox(
          constraints: BoxConstraints(minHeight: constraints.maxHeight),
          child: Center(child: child),
        ),
      ),
    );
  }
}

class _SignInPage extends ConsumerWidget {
  const _SignInPage();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final theme = Theme.of(context);
    final social = ref.watch(socialSignInProvider);
    final emailEnabled = ref.watch(emailLoginEnabledProvider);
    final onboarding = ref.read(onboardingSeenProvider.notifier);

    return _PageFrame(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          const OnboardingSlide(
            icon: Icons.verified_user_rounded,
            title: 'Hesabınızla başlayın',
            body:
                'İlk girişte kullanıcı adınızı ve mahallenizi seçersiniz; '
                'kesinti bildirimleri mahallenize göre gelir.',
          ),
          if (social.error != null) ...[
            InfoBanner(
              tone: InfoBannerTone.danger,
              message: social.error!,
              onClose: () =>
                  ref.read(socialSignInProvider.notifier).clearError(),
            ),
            AppSpacing.gapLg,
          ],
          GoogleSignInButton(
            loading: social.busy,
            onPressed: () async {
              // Önce işaret: giriş başarısız olsa da kullanıcı bir daha
              // tanıtıma değil Giriş'e döner (tanıtımı gördü).
              await onboarding.markSeen();
              await ref.read(socialSignInProvider.notifier).signInWithGoogle();
            },
          ),
          if (emailEnabled) ...[
            AppSpacing.gapMd,
            AppButton.ghost(
              label: 'E-posta ile devam et',
              icon: Icons.mail_outline_rounded,
              expand: true,
              onPressed: social.busy
                  ? null
                  : () async {
                      await onboarding.markSeen();
                      if (context.mounted) context.go(AppRoutes.emailLogin);
                    },
            ),
          ],
          AppSpacing.gapLg,
          Text(
            kUnofficialNotice,
            style: theme.textTheme.bodySmall?.copyWith(
              color: theme.palette.muted,
            ),
            textAlign: TextAlign.center,
          ),
        ],
      ),
    );
  }
}

class _PageDots extends StatelessWidget {
  const _PageDots({required this.count, required this.current});

  final int count;
  final int current;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Semantics(
      label: 'Sayfa ${current + 1} / $count',
      child: Row(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          for (var i = 0; i < count; i++)
            AnimatedContainer(
              duration: AppDurations.medium,
              margin: const EdgeInsets.symmetric(horizontal: 3),
              height: 8,
              width: i == current ? 20 : 8,
              decoration: BoxDecoration(
                color: i == current
                    ? theme.colorScheme.primary
                    : theme.palette.border,
                borderRadius: BorderRadius.circular(4),
              ),
            ),
        ],
      ),
    );
  }
}
