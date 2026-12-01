/// Play 🚀 0 / Y10 (1 Ara 2026) — **zorunlu güncelleme kararının tek sahibi** (saf).
///
/// 🔴 **Neden v1'de olmak zorunda:** kapı yalnız onu taşıyan sürümde çalışır. v1 kapısız
/// yayınlanırsa v1 kurulu telefonlara bir güvenlik/KVKK düzeltmesi için **hiçbir zaman**
/// "güncelle" denemez.
///
/// 🔑 **Fail-open:** sunucuya ulaşılamazsa, cevap bozuksa ya da kendi build numaramız
/// okunamazsa (widget testleri, platform kanalı yok) karar **"engelleme"**dir. Kapının
/// bozulması uygulamayı kilitlememeli — çevrimdışı mod (kaydedilen haberler) sunucuya hiç
/// değmeden çalışmak zorunda.
library;

/// Sunucunun bir platform için söylediği.
class PlatformUpdatePolicy {
  const PlatformUpdatePolicy({required this.minSupportedBuild, this.storeUrl});

  final int minSupportedBuild;
  final String? storeUrl;

  /// `GET /v1/app/version` → `data` içinden ilgili platform. Şekil tanınmazsa `null`
  /// (→ fail-open).
  static PlatformUpdatePolicy? fromEnvelopeData(Object? data, {required bool isIos}) {
    if (data is! Map) return null;
    final platform = data[isIos ? 'ios' : 'android'];
    if (platform is! Map) return null;
    final min = platform['minSupportedBuild'];
    if (min is! int) return null;
    final store = platform['storeUrl'];
    return PlatformUpdatePolicy(
      minSupportedBuild: min,
      storeUrl: store is String && store.trim().isNotEmpty ? store : null,
    );
  }
}

/// Karar: güncelleme zorunlu mu?
class UpdateRequirement {
  const UpdateRequirement._({required this.required, this.storeUrl});

  /// Kapı kapalı — uygulama normal açılır.
  static const none = UpdateRequirement._(required: false);

  const UpdateRequirement.required({String? storeUrl}) : this._(required: true, storeUrl: storeUrl);

  final bool required;
  final String? storeUrl;

  /// 🔑 Tek kural: build numaramız **biliniyor** ve asgariden **küçükse** engelle.
  /// Eşitlik engellemez (asgari = o build'in kendisi desteklenir).
  static UpdateRequirement decide({required String? currentBuild, required PlatformUpdatePolicy? policy}) {
    if (policy == null) return none;
    final build = int.tryParse(currentBuild?.trim() ?? '');
    if (build == null) return none;
    if (build >= policy.minSupportedBuild) return none;
    return UpdateRequirement.required(storeUrl: policy.storeUrl);
  }
}
