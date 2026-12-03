import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/config/env.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_spacing.dart';
import '../../../core/widgets/widgets.dart';
import '../application/email_login_controller.dart';

/// E-posta + kod ile giriş (3 Ara 2026) — `/giris/eposta`.
///
/// Tek ekran, iki adım: adres → 6 haneli kod. Doğrulanınca yönlendirmeyi router
/// yapar (yeni kullanıcı → `/kayit`, kayıtlı → Ana Sayfa) — Google girişiyle aynı.
/// ⚠️ Ekran yalnız `Env.emailLoginEnabled` açıkken erişilebilir; kapalıyken router
/// bu adresi de `/giris`'e çevirir (bağlantının çizilmemesi yetmez — derin bağlantı).
class EmailLoginScreen extends ConsumerStatefulWidget {
  const EmailLoginScreen({super.key});

  static const codeLength = 6;

  @override
  ConsumerState<EmailLoginScreen> createState() => _EmailLoginScreenState();
}

class _EmailLoginScreenState extends ConsumerState<EmailLoginScreen> {
  final _email = TextEditingController();
  final _code = TextEditingController();
  String? _localError;
  bool _devCodeFilled = false;

  @override
  void initState() {
    super.initState();
    _email.text = ref.read(emailLoginProvider).email ?? '';
  }

  @override
  void dispose() {
    _email.dispose();
    _code.dispose();
    super.dispose();
  }

  Future<void> _request() async {
    final value = _email.text.trim();
    if (!EmailLoginController.looksLikeEmail(value)) {
      setState(() => _localError = 'Geçerli bir e-posta adresi girin.');
      return;
    }
    setState(() => _localError = null);
    _code.clear();
    _devCodeFilled = false;
    await ref.read(emailLoginProvider.notifier).requestCode(value);
  }

  Future<void> _verify() async {
    if (_code.text.length != EmailLoginScreen.codeLength) return;
    await ref.read(emailLoginProvider.notifier).verify(_code.text);
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final palette = theme.palette;
    final flow = ref.watch(emailLoginProvider);

    // Geliştirme kolaylığı: dev derlemede sunucunun döndürdüğü kod alana dolar
    // (telefon akışındaki davranışın aynısı; prod'da sunucu kodu hiç döndürmez).
    final devOtp = flow.devOtp;
    if (Env.showDevTools && devOtp != null && !_devCodeFilled && _code.text.isEmpty) {
      _devCodeFilled = true;
      _code.text = devOtp;
    }

    return AppScaffold(
      title: 'E-posta ile giriş',
      body: ListView(
        padding: const EdgeInsets.fromLTRB(
          AppSpacing.xl,
          AppSpacing.lg,
          AppSpacing.xl,
          AppSpacing.xxl,
        ),
        children: [
          if (!flow.codeSent) ...[
            Text(
              'E-posta adresinizi yazın, size 6 haneli bir giriş kodu gönderelim. '
              'Hesabınız yoksa kod doğrulandıktan sonra oluşturursunuz.',
              style: theme.textTheme.bodyLarge,
            ),
            AppSpacing.gapXl,
            AppTextField(
              label: 'E-posta adresi',
              hint: 'ornek@eposta.com',
              controller: _email,
              keyboardType: TextInputType.emailAddress,
              textInputAction: TextInputAction.send,
              autofillHints: const [AutofillHints.email],
              autofocus: true,
              enabled: !flow.busy,
              errorText: _localError ?? flow.error,
              onChanged: (_) {
                if (_localError != null) setState(() => _localError = null);
                if (flow.error != null) ref.read(emailLoginProvider.notifier).clearError();
              },
              onSubmitted: (_) => _request(),
            ),
            AppSpacing.gapXl,
            AppButton(
              label: 'Kod gönder',
              icon: Icons.mark_email_unread_rounded,
              expand: true,
              loading: flow.busy,
              onPressed: flow.busy ? null : _request,
            ),
          ] else ...[
            Text(
              '${flow.email} adresine 6 haneli kodu gönderdik. Gelen kutunuzda '
              'yoksa istenmeyen (spam) klasörüne de bakın.',
              style: theme.textTheme.bodyLarge,
              textAlign: TextAlign.center,
            ),
            AppSpacing.gapXl,
            AppTextField(
              hint: '••••••',
              controller: _code,
              keyboardType: TextInputType.number,
              textInputAction: TextInputAction.done,
              autofocus: true,
              textAlign: TextAlign.center,
              letterSpacing: 10,
              maxLength: EmailLoginScreen.codeLength,
              inputFormatters: [FilteringTextInputFormatter.digitsOnly],
              autofillHints: const [AutofillHints.oneTimeCode],
              enabled: !flow.busy,
              errorText: flow.error,
              onChanged: (value) {
                if (value.length == EmailLoginScreen.codeLength) {
                  _verify();
                } else if (flow.error != null) {
                  ref.read(emailLoginProvider.notifier).clearError();
                }
                setState(() {});
              },
              onSubmitted: (_) => _verify(),
            ),
            AppSpacing.gapXl,
            AppButton(
              label: 'Doğrula',
              icon: Icons.verified_rounded,
              expand: true,
              loading: flow.busy,
              onPressed: flow.busy || _code.text.length != EmailLoginScreen.codeLength
                  ? null
                  : _verify,
            ),
            AppSpacing.gapLg,
            Center(
              child: flow.resendRemaining > Duration.zero
                  ? Text(
                      'Kodu tekrar göndermek için ${flow.resendRemaining.inSeconds} sn',
                      style: theme.textTheme.bodySmall?.copyWith(color: palette.muted),
                    )
                  : TextButton.icon(
                      onPressed: flow.busy ? null : _request,
                      icon: const Icon(Icons.refresh_rounded, size: 18),
                      label: const Text('Kodu tekrar gönder'),
                    ),
            ),
            Center(
              child: TextButton(
                onPressed: flow.busy
                    ? null
                    : () {
                        _code.clear();
                        ref.read(emailLoginProvider.notifier).changeEmail();
                      },
                child: const Text('Adresi değiştir'),
              ),
            ),
          ],
        ],
      ),
    );
  }
}
