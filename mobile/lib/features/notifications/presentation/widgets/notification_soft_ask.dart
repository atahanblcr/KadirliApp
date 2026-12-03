import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/theme/app_colors.dart';
import '../../../../core/theme/app_spacing.dart';
import '../../../../core/widgets/widgets.dart';
import '../../../auth/application/auth_controller.dart';
import '../../application/notification_soft_ask.dart';
import '../../application/push_controller.dart';

/// Açıklamalı bildirim izni metni — tanıtım ve giriş sonrası sayfa **aynı**
/// cümleleri söyler (tek kaynak).
abstract final class NotificationSoftAskCopy {
  static const title = 'Kesinti olunca haber verelim mi?';

  /// ⚠️ Yalnız **arkasında gönderim olan** kaynakları sayar (3 Ara 2026, 3.
  /// oturum: eczane ve ilan bildirimi YOK — burada vaat edilirse yalan olur).
  static const body =
      'Mahallenizde planlı elektrik kesintisi olduğunda, önemli duyurularda ve '
      'yeni vefat ilanı, etkinlik ya da kampanya yayınlandığında telefonunuza '
      'bildirim gönderelim. Hangilerini alacağınızı Ayarlar\'dan istediğiniz '
      'zaman değiştirebilirsiniz.';

  static const enable = 'Bildirimleri aç';
  static const later = 'Şimdi değil';
}

/// Açıklama + iki düğme. Ne olacağına çağıran karar verir (tanıtımda oturum
/// yok → jeton gönderilmez; giriş sonrası sayfada gönderilir).
class NotificationSoftAskPanel extends StatelessWidget {
  const NotificationSoftAskPanel({
    super.key,
    required this.onEnable,
    required this.onLater,
    this.busy = false,
  });

  final VoidCallback? onEnable;
  final VoidCallback? onLater;
  final bool busy;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Column(
      mainAxisSize: MainAxisSize.min,
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Icon(
          Icons.notifications_active_rounded,
          size: 56,
          color: theme.colorScheme.primary,
        ),
        AppSpacing.gapLg,
        Text(
          NotificationSoftAskCopy.title,
          style: theme.textTheme.titleLarge,
          textAlign: TextAlign.center,
        ),
        AppSpacing.gapSm,
        Text(
          NotificationSoftAskCopy.body,
          style: theme.textTheme.bodyMedium?.copyWith(
            color: theme.palette.muted,
          ),
          textAlign: TextAlign.center,
        ),
        AppSpacing.gapXl,
        AppButton(
          label: NotificationSoftAskCopy.enable,
          icon: Icons.notifications_active_outlined,
          expand: true,
          loading: busy,
          onPressed: onEnable,
        ),
        AppSpacing.gapSm,
        AppButton.ghost(
          label: NotificationSoftAskCopy.later,
          expand: true,
          onPressed: busy ? null : onLater,
        ),
      ],
    );
  }
}

/// Sekme kabuğunu saran **giriş sonrası açıklama kapısı** (3 Ara 2026, 4. oturum).
///
/// Tanıtımı görmemiş ya da 2. sayfasını geçmiş kullanıcıya girişten sonra
/// **bir kez** sorar. `ReconsentGate` ile aynı desen ve aynı gerekçe: izin
/// durumu eşzamansız (işletim sistemine sorulur), `GoRouter.redirect` ise
/// eşzamanlı → kapı router'da değil kabukta.
///
/// 🔴 Soru **bir kez** sorulur (işaret `notifications.softAskShown`) ve cevap
/// "Şimdi değil" olsa da işaretlenir: her açılışta soran bir ekran, Android'in
/// "iki ret" kuralından daha hızlı kullanıcıyı kaybeder. Geri dönüş yolu
/// Bildirimler sekmesindeki şerittir.
class NotificationSoftAskGate extends ConsumerStatefulWidget {
  const NotificationSoftAskGate({super.key, required this.child});

  final Widget child;

  @override
  ConsumerState<NotificationSoftAskGate> createState() =>
      _NotificationSoftAskGateState();
}

class _NotificationSoftAskGateState
    extends ConsumerState<NotificationSoftAskGate> {
  bool _opening = false;

  @override
  Widget build(BuildContext context) {
    final signedIn = ref.watch(currentUserProvider) != null;
    final shown = ref.watch(notificationSoftAskShownProvider);
    final permission = ref.watch(pushPermissionProvider);

    if (signedIn &&
        !_opening &&
        shouldShowNotificationSoftAsk(
          alreadyShown: shown,
          permission: permission,
        )) {
      _opening = true;
      // ⚠️ `addPostFrameCallback` içinde: build sırasında sayfa açmak yasak.
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (!mounted) return;
        // İşaret SAYFA AÇILMADAN önce: kullanıcı geri tuşuyla kapatırsa da
        // soru sorulmuş sayılır (aksi hâlde her sekme değişiminde geri gelirdi).
        ref.read(notificationSoftAskShownProvider.notifier).markShown();
        showModalBottomSheet<void>(
          context: context,
          isScrollControlled: true,
          showDragHandle: true,
          builder: (_) => const _SoftAskSheet(),
        );
      });
    }

    return widget.child;
  }
}

class _SoftAskSheet extends ConsumerStatefulWidget {
  const _SoftAskSheet();

  @override
  ConsumerState<_SoftAskSheet> createState() => _SoftAskSheetState();
}

class _SoftAskSheetState extends ConsumerState<_SoftAskSheet> {
  bool _busy = false;

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: SingleChildScrollView(
        padding: const EdgeInsets.fromLTRB(
          AppSpacing.xl,
          0,
          AppSpacing.xl,
          AppSpacing.xl,
        ),
        child: NotificationSoftAskPanel(
          busy: _busy,
          onEnable: _enable,
          onLater: () => Navigator.of(context).pop(),
        ),
      ),
    );
  }

  Future<void> _enable() async {
    setState(() => _busy = true);
    // Oturum açık → izin verilirse jeton hemen sunucuya.
    await ref
        .read(pushCoordinatorProvider)
        .enableNotifications(registerToken: true);
    if (!mounted) return;
    Navigator.of(context).pop();
  }
}
