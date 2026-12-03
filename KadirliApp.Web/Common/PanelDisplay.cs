using System.Globalization;
using KadirliApp.Application.Features.News;
using KadirliApp.Domain.Enums;

namespace KadirliApp.Web.Common;

/// <summary>
/// Faz 11.15c — **panelin ortak görsel dili: durum → Türkçe etiket + renk + ikon, ve para biçimi.**
///
/// Neden var: 11.15c canlı denetiminde panelin *modül modül* iyi ama **ekranların arası**
/// zayıf olduğu görüldü. Somut kanıt: yedi ayrı Index görünümü <c>approved</c>/<c>pending</c>
/// için elle Türkçe yazıyor, **geri kalan her değeri gri rozetle HAM basıyordu** —
/// yönetici <c>expired</c>, <c>archived</c>, <c>SuperAdmin</c> görüyordu
/// (CLAUDE.md Değişmez Kural #6 ihlali: "Arayüz Türkçe").
///
/// Mobilde bunun karşılığı istemcinin kendi durum sözlüğüdür (11.10) — panelde eşi hiç
/// yazılmamıştı. ⚠️ Buradaki anahtarların ham değerleri
/// <see cref="KadirliApp.Domain.Enums.ModerationStatuses"/> ailesinde yaşıyor (12.19c);
/// bu satır 12.19c'ye kadar <c>AdStatus</c> adlı, **hiçbir yerde kullanılmayan ölü bir
/// enum'a** atıf yapıyordu.
/// Burada tek yerde toplanınca **yeni modül unutamaz**: bilinmeyen bir durum
/// <see cref="Status"/>'a düştüğünde <c>PanelDisplayTests</c> kırmızıya döner.
///
/// ⚠️ Bu sınıf <c>KadirliApp.Web</c> içinde durur, <c>Application</c>'a taşınmaz:
/// sunum kararı (renk/ikon) iş katmanına sızmamalı. Mobil kendi karşılığını kullanır.
/// </summary>
public sealed record PanelBadge(string Label, string Css, string Icon);

public static class PanelDisplay
{
    // ── Para ────────────────────────────────────────────────────────────────────
    //
    // ⚠️ Panel Program.cs'te bilinçli olarak InvariantCulture'a sabitlenmiştir
    // (form ondalıklarının "1.5" gibi okunabilmesi için). Bunun yan etkisi:
    // decimal.ToString("C2") para birimi simgesini bilemez ve JENERİK "¤" basar
    // → canlıda "¤750,000.00" görüldü. Bu yüzden para biçimi "C" formatına
    // BIRAKILMAZ, aşağıdaki tek yardımcıdan geçer.

    /// <summary>Türk Lirası biçimi: <c>₺750.000,00</c>. Değer yoksa "Belirtilmemiş".</summary>
    public static string TL(decimal? value, string emptyText = "Belirtilmemiş") =>
        value.HasValue ? TL(value.Value) : emptyText;

    /// <summary>Türk Lirası biçimi: <c>₺750.000,00</c> (binlik nokta, ondalık virgül).</summary>
    public static string TL(decimal value) =>
        "₺" + value.ToString("N2", TurkishNumbers);

    /// <summary>
    /// Yalnız SAYI biçimi için tr-TR; uygulamanın geri kalanı InvariantCulture'da kalır.
    /// (Simgeyi elle yazıyoruz çünkü tr-TR'de "₺" konumu/boşluğu .NET sürümüne göre değişebiliyor.)
    /// </summary>
    private static readonly CultureInfo TurkishNumbers = CultureInfo.GetCultureInfo("tr-TR");

    // ── Durum rozetleri ─────────────────────────────────────────────────────────

    private static readonly Dictionary<string, PanelBadge> Statuses = new(StringComparer.OrdinalIgnoreCase)
    {
        // Onay akışı — ilan / vefat / etkinlik / kampanya / işletme
        ["pending"] = new("Bekliyor", "bg-yellow-100 text-yellow-800", "fa-clock"),
        ["approved"] = new("Onaylandı", "bg-green-100 text-green-800", "fa-check-circle"),
        ["rejected"] = new("Reddedildi", "bg-red-100 text-red-800", "fa-times-circle"),

        // İlan yaşam döngüsü (ExpireAdsJob)
        ["expired"] = new("Süresi Doldu", "bg-orange-100 text-orange-800", "fa-hourglass-end"),

        // Vefat arşivi (ArchiveDeathsJob)
        ["archived"] = new("Arşivlendi", "bg-slate-200 text-slate-700", "fa-box-archive"),

        // Duyuru yayın durumu
        ["draft"] = new("Taslak", "bg-gray-200 text-gray-700", "fa-pen-to-square"),
        ["scheduled"] = new("Zamanlandı", "bg-amber-100 text-amber-800", "fa-clock"),
        ["active"] = new("Yayında", "bg-green-100 text-green-800", "fa-circle-check"),

        // Şikayet/istek akışı
        ["in_progress"] = new("İşlemde", "bg-blue-100 text-blue-800", "fa-spinner"),
        ["resolved"] = new("Çözüldü", "bg-green-100 text-green-800", "fa-circle-check"),
    };

    /// <summary>
    /// Ham durum değerini panelde gösterilecek rozete çevirir.
    /// Bilinmeyen değer <b>ham geçmez</b>: "Bilinmiyor (ham)" olarak işaretlenir ki
    /// yöneticiye anlamsız İngilizce sızmasın, ama sorun da gizlenmesin.
    /// </summary>
    public static PanelBadge Status(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new PanelBadge("—", "bg-gray-100 text-gray-500", "fa-minus");

        return Statuses.TryGetValue(raw, out var badge)
            ? badge
            : new PanelBadge($"Bilinmeyen durum ({raw})", "bg-red-50 text-red-700", "fa-triangle-exclamation");
    }

    /// <summary>Testlerin "her bilinen durum eşlenmiş mi" sorusunu sorabilmesi için.</summary>
    public static IReadOnlyCollection<string> KnownStatuses => Statuses.Keys;

    // ── Rol rozetleri ───────────────────────────────────────────────────────────

    private static readonly Dictionary<UserRole, PanelBadge> Roles = new()
    {
        [UserRole.User] = new("Vatandaş", "bg-gray-100 text-gray-700", "fa-user"),
        [UserRole.Moderator] = new("Moderatör", "bg-blue-100 text-blue-800", "fa-user-pen"),
        [UserRole.Admin] = new("Yönetici", "bg-indigo-100 text-indigo-800", "fa-user-gear"),
        [UserRole.SuperAdmin] = new("Süper Yönetici", "bg-purple-100 text-purple-800", "fa-user-shield"),
    };

    public static PanelBadge Role(UserRole role) =>
        Roles.TryGetValue(role, out var badge)
            ? badge
            : new PanelBadge($"Bilinmeyen rol ({role})", "bg-red-50 text-red-700", "fa-triangle-exclamation");

    /// <summary>Rolün string karşılığından (JWT/DTO biçimi: <c>super_admin</c>) rozet.</summary>
    public static PanelBadge Role(string? raw) =>
        Enum.TryParse<UserRole>((raw ?? string.Empty).Replace("_", string.Empty), ignoreCase: true, out var role)
            ? Role(role)
            : new PanelBadge($"Bilinmeyen rol ({raw})", "bg-red-50 text-red-700", "fa-triangle-exclamation");

    // ── İzin modülü etiketleri ──────────────────────────────────────────────────

    /// <summary>
    /// Faz 12.1 — <b>izin matrisinde olmayan ama denetim izinde geçen</b> modül anahtarları.
    ///
    /// Yalnız-admin ekranların menü satırında <c>Module</c> <c>null</c>'dır (izin matrisinde
    /// karşılığı olmayan yetki belirmesin diye), ama komutları <c>AuditModule</c> yazmak
    /// zorunda. O anahtar burada karşılanmazsa denetim izi ekranı <b>ham İngilizce</b> basar
    /// (Değişmez Kural #6) — durum rozetleriyle birebir aynı hata sınıfı.
    /// </summary>
    private static readonly Dictionary<string, string> NonMatrixModules = new(StringComparer.Ordinal)
    {
        ["error-logs"] = "Hata Kayıtları",
        // Faz 12.2b — bildirim gönderimleri. Yalnız-admin ekran (menüde Module=null), ama
        // SendPushCampaignCommand/CancelPushCampaignCommand AuditModule yazmak zorunda.
        ["push-campaigns"] = "Bildirim Gönderimleri",
        // Faz 12.2 — "staff" menüden matris dışına alındı (Module=null). Personel
        // komutları (CreateStaff, SetStaffPermissions, ResetStaffPassword…) hâlâ
        // AuditModule = "staff" yazıyor; bu satır olmasaydı denetim izi ekranı o
        // kayıtlarda MODÜL SÜTUNUNU ham İngilizce basmaya başlardı. Yani tutarsızlığın
        // düzeltilmesi, düzeltilmemiş hâlinde OLMAYAN yeni bir hatayı doğurabilirdi.
        ["staff"] = "Personel",
        // 📌 12.12'nin geçici ["news"] satırı 12.13'te SİLİNDİ: modülün artık menüde bir satırı
        // var (`PanelMenu.Items` → "news") ve `ModuleLabel` önce menüye baktığı için burası
        // ölü koda dönmüştü. Planın kendi uyarısının uygulanması.
        //
        // Faz 12.13 — haber senkronu. Yalnız-admin ekran (menüde Module=null) ama
        // `TriggerNewsSyncCommand` `AuditModule = "news-sync"` yazıyor.
        ["news-sync"] = "Haber Senkronu",
        // Faz 12.19a — örnek veri basma. Ekranı YOK (iniş sayfasındaki bir buton) ama
        // `SeedMockDataCommand` artık `AuditModule = "system"` yazıyor: 12.19a'ya kadar
        // canlıda sahte içerik basabilen tek aksiyonun denetim izi HİÇ düşmüyordu.
        ["system"] = "Sistem",
        // Faz 12.22a — performans panosu. Yalnız-admin ekran (menüde Module=null) ama
        // `ResetRequestMetricsCommand` `AuditModule = "performance"` yazıyor.
        [Application.Features.Performance.PerformanceAudit.Module] = "Performans"
    };

    /// <summary>
    /// İzin matrisi anahtarını (<c>deaths</c>) Türkçe modül adına çevirir.
    /// Kaynak <see cref="PanelMenu.Items"/> — ikinci bir liste tutulmaz, ayrışamaz.
    /// (11.15c: StaffAdmin izin rozetleri ham anahtar basıyordu.)
    /// Matris dışı anahtarlar için <see cref="NonMatrixModules"/>'a düşer.
    /// </summary>
    public static string ModuleLabel(string moduleKey) =>
        PanelMenu.Items.FirstOrDefault(i => i.Module == moduleKey)?.Label
        ?? (NonMatrixModules.TryGetValue(moduleKey, out var label) ? label : moduleKey);

    /// <summary>
    /// İzin modülü anahtarını panel controller adına çevirir (<c>deaths</c> → <c>DeathsAdmin</c>).
    /// Faz 11.16b: global arama sonucundan kaydın düzenleme ekranına bağlantı kurmak için.
    /// Kaynak yine <see cref="PanelMenu.Items"/> — eşleme ikinci bir yerde tutulmaz.
    /// </summary>
    public static string? ModuleController(string moduleKey) =>
        PanelMenu.Items.FirstOrDefault(i => i.Module == moduleKey)?.Controller;

    // ── Konum etiketi (Faz 12.4) ────────────────────────────────────────────────

    /// <summary>
    /// İlçenin kullanıcıya gösterilen konum adı ("Kadirli" · "Osmaniye / Merkez" · "Adana").
    /// </summary>
    /// <remarks>
    /// 🔴 <b>Kendi kuralını yazmaz</b>, <see cref="Application.Features.Lookups.DistrictLabel"/>'a
    /// delege eder — mobil de aynı metni <c>locationLabel</c> alanından okuyor. Panelde ikinci
    /// bir gerçekleme yazılsaydı aynı etkinlik panelde bir şey, mobilde başka bir şey yazardı
    /// ve <b>kimse hata almazdı</b> (görünmez sözleşme #23'ün sınıfı).
    /// </remarks>
    public static string DistrictLabel(string? name, string? provinceName, bool isCenter)
        => Application.Features.Lookups.DistrictLabel.For(name, provinceName, isCenter) ?? "—";

    public static string DistrictLabel(Application.Features.Lookups.DistrictAdminDto district)
        => DistrictLabel(district.Name, district.ProvinceName, district.IsCenter);

    // ── Ulaşım: araç tipi ve sefer günleri (Faz 12.5) ────────────────────────────
    //
    // İkisi de DB'de İngilizce/sayısal sabit ("bus"/"minibus" · 7 bitlik maske) — ekrana ham
    // basılamaz (Değişmez Kural #6). Durum rozetleriyle aynı kural, aynı gerekçe.

    private static readonly Dictionary<string, PanelBadge> VehicleTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [TransportVehicleTypes.Bus] = new("Otobüs", "bg-indigo-100 text-indigo-800", "fa-bus"),
        [TransportVehicleTypes.Minibus] = new("Minibüs", "bg-teal-100 text-teal-800", "fa-van-shuttle")
    };

    /// <summary>Araç tipi rozeti. Bilinmeyen değer ham geçmez, işaretlenir.</summary>
    public static PanelBadge VehicleType(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new PanelBadge("Belirtilmemiş", "bg-gray-100 text-gray-600", "fa-question");

        return VehicleTypes.TryGetValue(raw, out var badge)
            ? badge
            : new PanelBadge($"Bilinmeyen araç tipi ({raw})", "bg-red-50 text-red-700", "fa-triangle-exclamation");
    }

    public static IReadOnlyCollection<string> KnownVehicleTypes => VehicleTypes.Keys;

    /// <summary>Kısa gün adları — <b>maske sırasıyla</b> (Pazartesi'den başlar, Pazar=0 değil).</summary>
    private static readonly (int Bit, string Short)[] DayLabels =
    {
        (OperatingDays.Monday, "Pzt"),
        (OperatingDays.Tuesday, "Sal"),
        (OperatingDays.Wednesday, "Çar"),
        (OperatingDays.Thursday, "Per"),
        (OperatingDays.Friday, "Cum"),
        (OperatingDays.Saturday, "Cmt"),
        (OperatingDays.Sunday, "Paz")
    };

    /// <summary>Panel formundaki 7 onay kutusunun kaynağı (bit + Türkçe kısa ad).</summary>
    public static IReadOnlyList<(int Bit, string Label)> DayCheckboxes =>
        DayLabels.Select(d => (d.Bit, d.Short)).ToList();

    /// <summary>
    /// Gün maskesinin Türkçe karşılığı: "Her gün" · "Hafta içi" · "Hafta sonu" · "Pzt · Çar · Cum".
    /// </summary>
    /// <remarks>
    /// 🔴 Maskeyi <b>kendi</b> çözmez: bit sırasını <see cref="OperatingDays"/> tanımlar.
    /// .NET <c>DayOfWeek</c> Pazar=0'dan başlıyor, maske Pazartesi'den — panelde ikinci bir
    /// çözüm yazılsaydı "Salı seferi Pazartesi görünürdü" ve kimse hata almazdı.
    /// </remarks>
    public static string OperatingDaysLabel(int mask)
    {
        var days = new OperatingDays(mask);

        if (!days.IsValid) return "Hiçbir gün — mobilde görünmez";
        if (days.RunsDaily) return "Her gün";
        if (days.RunsWeekdaysOnly) return "Hafta içi";
        if (days.RunsWeekendOnly) return "Hafta sonu";

        return string.Join(" · ", DayLabels.Where(d => (mask & d.Bit) != 0).Select(d => d.Short));
    }

    /// <summary>Modülün menüdeki ikonu (arama sonuçlarını gruplarken kullanılıyor).</summary>
    public static string ModuleIcon(string moduleKey) =>
        PanelMenu.Items.FirstOrDefault(i => i.Module == moduleKey)?.Icon ?? "fa-circle";

    // ── Denetim izi eylemleri (Faz 11.17) ───────────────────────────────────────
    //
    // audit_logs.action ham değerleri komutların IAuditableCommand.AuditAction'ından gelir
    // ("approve", "delete-schedule", "set-permissions"…). Ekrana ham basılırsa panel yine
    // İngilizce konuşur (Değişmez Kural #6) — durum rozetleriyle aynı sebep, aynı çözüm.
    //
    // ⚠️ Bu sözlük komutlardaki değerlerle **birebir** olmalı; yeni bir IAuditableCommand
    // eklendiğinde buraya satır atılmazsa PanelDisplayTests kırmızıya döner (kaynak taranır).

    private static readonly Dictionary<string, PanelBadge> AuditActions = new(StringComparer.OrdinalIgnoreCase)
    {
        // Moderasyon
        ["approve"] = new("Onayladı", "bg-green-100 text-green-800", "fa-check-circle"),
        ["reject"] = new("Reddetti", "bg-red-100 text-red-800", "fa-times-circle"),
        ["resolve"] = new("Sonuçlandırdı", "bg-green-100 text-green-800", "fa-circle-check"),
        ["verify"] = new("Doğruladı", "bg-blue-100 text-blue-800", "fa-badge-check"),
        ["unverify"] = new("Doğrulamayı kaldırdı", "bg-gray-200 text-gray-700", "fa-ban"),
        ["ban"] = new("Yasakladı", "bg-red-100 text-red-800", "fa-user-slash"),
        ["unban"] = new("Yasağı kaldırdı", "bg-green-100 text-green-800", "fa-user-check"),
        // Faz 12.7: yönetici bir kullanıcının sosyal hesap bağlantısını kaldırdı.
        // ⚠️ Kullanıcının KENDİ kaldırması ize düşmez — o tablo yönetici defteridir.
        ["unlink_identity"] = new("Bağlantıyı kaldırdı", "bg-gray-200 text-gray-700", "fa-link-slash"),
        // Faz 12.10: arşivleme de bir moderasyon kararı — kaydı public listeden düşürür.
        ["archive"] = new("Arşivledi", "bg-gray-200 text-gray-700", "fa-box-archive"),

        // Genel CRUD
        ["create"] = new("Oluşturdu", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update"] = new("Güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["delete"] = new("Sildi", "bg-red-100 text-red-800", "fa-trash"),
        ["restore"] = new("Geri getirdi", "bg-green-100 text-green-800", "fa-trash-arrow-up"),

        // Personel / güvenlik
        ["set-permissions"] = new("İzinleri değiştirdi", "bg-purple-100 text-purple-800", "fa-user-shield"),
        ["change-password"] = new("Parola değiştirdi", "bg-purple-100 text-purple-800", "fa-key"),
        ["reset-password"] = new("Parola sıfırladı", "bg-purple-100 text-purple-800", "fa-key"),

        // Eczane nöbeti
        ["assign-duty"] = new("Nöbet atadı", "bg-indigo-100 text-indigo-800", "fa-calendar-plus"),
        ["delete-duty"] = new("Nöbet sildi", "bg-red-100 text-red-800", "fa-calendar-xmark"),

        // Alt kayıtlar (kategori / özellik / seçenek / sözlükler / ulaşım)
        ["create-category"] = new("Kategori ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-category"] = new("Kategori güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["delete-category"] = new("Kategori sildi", "bg-red-100 text-red-800", "fa-trash"),
        ["create-property"] = new("Özellik ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-property"] = new("Özellik güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["delete-property"] = new("Özellik sildi", "bg-red-100 text-red-800", "fa-trash"),
        ["create-option"] = new("Seçenek ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["delete-option"] = new("Seçenek sildi", "bg-red-100 text-red-800", "fa-trash"),
        ["create-neighborhood"] = new("Mahalle ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-neighborhood"] = new("Mahalle güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-district"] = new("İlçe ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-district"] = new("İlçe güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-cemetery"] = new("Mezarlık ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-cemetery"] = new("Mezarlık güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-mosque"] = new("Cami ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-mosque"] = new("Cami güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-event-category"] = new("Etkinlik kategorisi ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-event-category"] = new("Etkinlik kategorisi güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-place-category"] = new("Mekan kategorisi ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-place-category"] = new("Mekan kategorisi güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["delete-schedule"] = new("Kalkış saati sildi", "bg-red-100 text-red-800", "fa-trash"),
        ["delete-stop"] = new("Durak sildi", "bg-red-100 text-red-800", "fa-trash"),

        // Ulaşım alan modeli (Faz 12.5)
        ["create-schedule"] = new("Kalkış saati ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-schedule"] = new("Kalkış saatini güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),
        ["create-departure-point"] = new("Kalkış noktası ekledi", "bg-indigo-100 text-indigo-800", "fa-plus"),
        ["update-departure-point"] = new("Kalkış noktası güncelledi", "bg-amber-100 text-amber-800", "fa-pen"),

        // Sistem (Faz 12.19a). 🔴 Rozet KIRMIZI ve bu bilinçli: bu satırın denetim izinde
        // görünmesi, veritabanına **sahte içerik** yazılmış olması demektir. Aksiyon artık
        // yalnız geliştirmede koşabiliyor, ama iz tam da "koşulamaz sandığımız yerde
        // koşulduğunu" göstermek için var — sakin bir gri rozet o soruyu gizlerdi.
        ["seed"] = new("Örnek veri bastı", "bg-red-100 text-red-800", "fa-database"),

        // Hata kayıtları (Faz 12.1)
        ["resolve-error"] = new("Hatayı çözdü", "bg-green-100 text-green-800", "fa-circle-check"),
        ["reopen-error"] = new("Hatayı yeniden açtı", "bg-amber-100 text-amber-800", "fa-rotate-left"),

        // Bildirim gönderimleri (Faz 12.2b)
        ["send-push"] = new("Bildirim gönderdi", "bg-indigo-100 text-indigo-800", "fa-paper-plane"),
        ["cancel-push"] = new("Gönderimi iptal etti", "bg-orange-100 text-orange-800", "fa-rotate-left"),

        // Haberler (Faz 12.12). ⚠️ "archive" zaten yukarıda (moderasyon) — haber modülünde
        // arşivleme bir moderasyon kararı DEĞİL, geri alınabilir bir gizleme; etiketi aynı
        // olduğu için ikinci bir satır yazılmıyor.
        ["unarchive"] = new("Yayına aldı", "bg-green-100 text-green-800", "fa-box-open"),
        ["feature"] = new("Öne çıkardı", "bg-amber-100 text-amber-800", "fa-star"),
        ["sync"] = new("Senkron başlattı", "bg-indigo-100 text-indigo-800", "fa-rotate"),

        // Faz 12.22a — performans sayaçlarının sıfırlanması. 🔴 Kırmızı ton bilinçli:
        // eylem GERİ ALINAMAZ ve bir taban çizgisini yok eder. "dün p95 şuydu" diyen
        // birine "kim sıfırladı?" sorusunun cevabı bu satırdır.
        // 🐛 Bu satır UNUTULDU ve `PanelAuditLogTests.AuditAction_HasTurkishLabel_ForEveryActionInSource`
        //    ilk koşusunda yakaladı: denetim izi "Bilinmeyen işlem (reset)" basıyordu
        //    (Değişmez Kural #6). Kapsamını KAYNAKTAN türeten bir testin değeri tam olarak bu.
        ["reset"] = new("Ölçüm sayaçlarını sıfırladı", "bg-red-100 text-red-800", "fa-eraser"),

        // Faz 12.15. ⚠️ "send-push"tan ayrı bir satır: o, gidilecek kaydı olmayan tek
        // seferlik gönderim; bu, bir habere bağlı ve **geri alınamaz** olan gönderim.
        // Denetim izinde ikisi karışsaydı "kim şehre haber duyurdu?" sorusu cevapsız kalırdı.
        ["send-notification"] = new("Haber bildirimi gönderdi", "bg-sky-100 text-sky-800", "fa-paper-plane"),

        // Hukuki metinler (Faz 12.16). 🔑 Üçü AYRI satır çünkü üçü ayrı ağırlıkta:
        // taslak açmak geri alınabilir, ayar değiştirmek geri alınabilir, **yayınlamak
        // geri alınamaz** — o andan sonra vatandaş o metne rıza vermeye başlar. Denetim
        // izinde tek etiket altında toplansaydı "bu metni kim yayına aldı?" sorusunun
        // cevabı gürültüye karışırdı.
        ["create_legal_version"] = new("Hukuki metin taslağı açtı", "bg-slate-100 text-slate-800", "fa-file-lines"),
        ["update_legal_version"] = new("Hukuki metin taslağını düzenledi", "bg-blue-100 text-blue-800", "fa-pen-to-square"),
        ["publish_legal_version"] = new("Hukuki metni YAYINLADI", "bg-red-100 text-red-800", "fa-file-contract"),
        ["update_legal_document"] = new("Hukuki belge ayarlarını değiştirdi", "bg-blue-100 text-blue-800", "fa-sliders"),
    };

    // ── Hata kayıtları (Faz 12.1) ───────────────────────────────────────────────
    //
    // Kaynak ve seviye DB'de İngilizce sabit (api/web/mobile · error/fatal) — ekrana ham
    // basılamaz. Durum rozetleriyle aynı kural, aynı gerekçe: panel Türkçe konuşur.

    private static readonly Dictionary<string, PanelBadge> ErrorSources = new(StringComparer.OrdinalIgnoreCase)
    {
        ["api"] = new("Sunucu (API)", "bg-indigo-100 text-indigo-800", "fa-server"),
        ["web"] = new("Panel", "bg-purple-100 text-purple-800", "fa-desktop"),
        ["mobile"] = new("Mobil", "bg-teal-100 text-teal-800", "fa-mobile-screen")
    };

    private static readonly Dictionary<string, PanelBadge> ErrorLevels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["error"] = new("Hata", "bg-red-100 text-red-800", "fa-circle-exclamation"),
        ["fatal"] = new("Çökme", "bg-red-200 text-red-900", "fa-skull-crossbones")
    };

    // ── Giriş denemeleri (Faz 12.2) ─────────────────────────────────────────────
    //
    // Kanal, başarısızlık sebebi ve şüphe kuralı DB'de İngilizce sabit
    // (panel/mobile_otp · bad_password · R1…). Ekrana ham basılamaz — hata
    // rozetleriyle aynı kural, aynı gerekçe.
    //
    // ⚠️ Kural etiketleri `SecurityAlertJob.RuleTitle` ile AYNI anlamı taşımalı:
    // e-posta "Aynı IP'den çok sayıda hesaba deneme" derken panel başka bir şey
    // yazarsa yönetici hangi uyarının hangi satır olduğunu bulamaz.

    private static readonly Dictionary<string, PanelBadge> LoginChannelBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["panel"] = new("Panel", "bg-purple-100 text-purple-800", "fa-desktop"),
        ["mobile_otp"] = new("Mobil (OTP)", "bg-teal-100 text-teal-800", "fa-mobile-screen"),
        // Faz 12.7: sosyal giriş ayrı bir kanal — "bu hesaba hangi yoldan girildi?" sorusunun
        // cevabı OTP ile karışmamalı.
        ["social"] = new("Sosyal giriş", "bg-blue-100 text-blue-800", "fa-right-to-bracket"),
        // 3 Ara 2026 — e-posta + kod ile giriş.
        ["email"] = new("E-posta (kod)", "bg-yellow-100 text-yellow-800", "fa-envelope")
    };

    private static readonly Dictionary<string, PanelBadge> LoginFailureReasons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bad_password"] = new("Hatalı parola", "bg-red-100 text-red-800", "fa-key"),
        ["bad_otp"] = new("Hatalı kod", "bg-red-100 text-red-800", "fa-hashtag"),
        ["unknown_user"] = new("Kullanıcı yok", "bg-gray-200 text-gray-700", "fa-user-slash"),
        ["locked_out"] = new("Hesap kilitli", "bg-orange-100 text-orange-800", "fa-lock"),
        ["otp_blocked"] = new("Kod bloğu", "bg-orange-100 text-orange-800", "fa-ban"),
        ["banned"] = new("Engelli hesap", "bg-red-100 text-red-800", "fa-user-slash"),
        ["inactive"] = new("Pasif hesap", "bg-slate-200 text-slate-700", "fa-user-clock"),
        ["role_denied"] = new("Yetkisiz rol", "bg-amber-100 text-amber-800", "fa-user-lock"),
        // Faz 12.2: hız sınırı denemeyi controller'a hiç ulaştırmadan reddetti.
        // Bu satırlar "kısma çalıştı" demek — yokluğu ise tablonun yalan söylemesi demekti.
        ["rate_limited"] = new("Hız sınırı", "bg-orange-100 text-orange-800", "fa-gauge-high"),
        // Faz 12.7: sosyal giriş jetonu doğrulanamadı. 🔑 Bu satırların BİRİKMESİ asıl sinyal:
        // yanlış `aud`'lu jeton denemesi = başka bir uygulamanın jetonuyla giriş girişimi.
        ["bad_social_token"] = new("Geçersiz sosyal jeton", "bg-red-100 text-red-800", "fa-id-badge")
    };

    /// <summary>
    /// Faz 12.7 — sosyal sağlayıcı rozetleri. ⚠️ Ham <c>google</c>/<c>apple</c> ekrana
    /// basılmaz (Değişmez Kural #6): marka adları İngilizce ama <b>ham veri değil</b>,
    /// ve bilinmeyen bir değer sessizce geçmez.
    /// </summary>
    private static readonly Dictionary<string, PanelBadge> SocialProviderBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["google"] = new("Google", "bg-red-100 text-red-800", "fa-google"),
        ["apple"] = new("Apple", "bg-gray-200 text-gray-800", "fa-apple"),
        // 3 Ara 2026 — sosyal değil ama aynı kimlik tablosunda (`EmailIdentity.Provider`).
        ["email"] = new("E-posta", "bg-yellow-100 text-yellow-800", "fa-envelope")
    };

    private static readonly Dictionary<string, PanelBadge> SuspicionRuleBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["R1"] = new("Aynı hesaba yoğun deneme", "bg-red-100 text-red-800", "fa-repeat"),
        ["R2"] = new("Aynı IP'den çok hesap", "bg-red-200 text-red-900", "fa-network-wired"),
        ["R3"] = new("Yeni IP'den panel girişi", "bg-amber-100 text-amber-800", "fa-location-dot"),
        ["R4"] = new("Kilit sonrası başarılı giriş", "bg-red-200 text-red-900", "fa-unlock")
    };

    // ── Bildirim gönderimleri (Faz 12.2b) ───────────────────────────────────────
    //
    // Kaynak, hedef ve durum DB'de İngilizce sabit (announcement/manual · all/neighborhood ·
    // queued/sending/completed…). Ekrana ham basılamaz — aynı kural, aynı gerekçe.
    //
    // ⚠️ Durum TÜRETİLMİŞ bir alandır (`PushCampaignStatus.Of`); burada yalnız Türkçeleşir.
    // Ayrı bir durum kolonu tutulsaydı sayaçlarla ayrışabilirdi.

    private static readonly Dictionary<string, PanelBadge> PushSources = new(StringComparer.OrdinalIgnoreCase)
    {
        ["announcement"] = new("Duyuru", "bg-indigo-100 text-indigo-800", "fa-bell"),
        ["power_outage"] = new("Elektrik kesintisi", "bg-amber-100 text-amber-800", "fa-bolt"),
        ["manual"] = new("Elle gönderim", "bg-purple-100 text-purple-800", "fa-paper-plane"),
        // Faz 12.15 — "Elle gönderim"den ayrı bir satır olmak zorunda: ikisi de yönetici
        // tetikliyor ama haber bildiriminin gidilecek bir kaydı var (deep-link) ve panoda
        // o satırdan habere geri bağlantı çiziliyor.
        ["news"] = new("Haber", "bg-sky-100 text-sky-800", "fa-newspaper"),
        // Bildirim tercihleri turu (3 Ara 2026) — yayın anında kendiliğinden giden üç kaynak.
        ["death"] = new("Vefat", "bg-gray-100 text-gray-800", "fa-dove"),
        ["event"] = new("Etkinlik", "bg-orange-100 text-orange-800", "fa-calendar-day"),
        ["campaign"] = new("Kampanya", "bg-emerald-100 text-emerald-800", "fa-tag")
    };

    private static readonly Dictionary<string, PanelBadge> PushTargets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["all"] = new("Tüm kullanıcılar", "bg-slate-200 text-slate-700", "fa-users"),
        ["neighborhood"] = new("Seçili mahalleler", "bg-teal-100 text-teal-800", "fa-map-location-dot")
    };

    private static readonly Dictionary<string, PanelBadge> PushStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        // "Alıcı yok" bir hata değil bir CEVAP: hedeflemeye uyan kimse çıkmamış.
        // Yeşil/kırmızı yerine nötr — yönetici "gitmedi mi?" diye değil "kime gidecekti?"
        // diye sorsun.
        ["empty"] = new("Alıcı yok", "bg-gray-200 text-gray-700", "fa-user-slash"),
        ["queued"] = new("Kuyrukta", "bg-slate-200 text-slate-700", "fa-clock"),
        ["sending"] = new("Gönderiliyor", "bg-blue-100 text-blue-800", "fa-paper-plane"),
        ["completed"] = new("Tamamlandı", "bg-green-100 text-green-800", "fa-circle-check"),
        ["cancelled"] = new("İptal edildi", "bg-orange-100 text-orange-800", "fa-rotate-left")
    };

    /// <summary>Gönderimi doğuran olayı Türkçe rozete çevirir.</summary>
    public static PanelBadge PushSource(string? raw) => Lookup(PushSources, raw, "kaynak");

    /// <summary>Hedef kitleyi Türkçe rozete çevirir.</summary>
    public static PanelBadge PushTarget(string? raw) => Lookup(PushTargets, raw, "hedef");

    /// <summary>Kampanya durumunu Türkçe rozete çevirir.</summary>
    public static PanelBadge PushStatus(string? raw) => Lookup(PushStatuses, raw, "durum");

    public static IReadOnlyCollection<string> KnownPushSources => PushSources.Keys;
    public static IReadOnlyCollection<string> KnownPushTargets => PushTargets.Keys;
    public static IReadOnlyCollection<string> KnownPushStatuses => PushStatuses.Keys;

    // ── Haberler (Faz 12.13) ────────────────────────────────────────────────────

    /// <summary>
    /// Haberin panel durumu. ⚠️ <b>Üç değerin de anlamı "vatandaş bunu görüyor mu?"</b> —
    /// bir moderasyon adımı değil (bu modülde moderasyon yok).
    /// </summary>
    private static readonly Dictionary<string, PanelBadge> NewsStateBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["published"] = new("Yayında", "bg-green-100 text-green-800", "fa-circle-check"),
        // "Yayından kaldırıldı" — "silindi" DEĞİL: geri alınabilir olduğu metinden anlaşılmalı.
        ["archived"] = new("Yayından kaldırıldı", "bg-orange-100 text-orange-800", "fa-eye-slash"),
        // 🔑 Bu rozet bir SEBEP: kaynakta yok. Yönetici "Geri al"a basıp hiçbir şeyin
        // değişmediğini görmesin diye ayrı bir durum (UnarchiveNewsArticleCommand'ın notu).
        ["gone"] = new("Kaynakta yok", "bg-red-100 text-red-800", "fa-link-slash")
    };

    private static readonly Dictionary<string, PanelBadge> NewsSyncModeBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["incremental"] = new("Artımlı", "bg-blue-100 text-blue-800", "fa-arrow-right-long"),
        ["archive"] = new("Arşiv derinleştirme", "bg-purple-100 text-purple-800", "fa-clock-rotate-left"),
        ["reconcile"] = new("Mutabakat", "bg-teal-100 text-teal-800", "fa-list-check")
    };

    private static readonly Dictionary<string, PanelBadge> NewsSyncStatusBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["running"] = new("Çalışıyor", "bg-blue-100 text-blue-800", "fa-spinner"),
        ["completed"] = new("Tamamlandı", "bg-green-100 text-green-800", "fa-circle-check"),
        ["failed"] = new("Başarısız", "bg-red-100 text-red-800", "fa-triangle-exclamation"),
        // 🔑 "Atlandı" bir hata değil: kilit çalıştı, ikinci koşu hiç açılmadı. Kırmızı
        // basılsaydı yönetici olmayan bir arızayı kovalardı.
        ["skipped"] = new("Atlandı (kilit)", "bg-slate-200 text-slate-700", "fa-lock")
    };

    private static readonly Dictionary<string, PanelBadge> NewsSyncTriggerBadges = new(StringComparer.OrdinalIgnoreCase)
    {
        ["schedule"] = new("Zamanlanmış", "bg-slate-200 text-slate-700", "fa-calendar-check"),
        ["manual"] = new("Elle", "bg-amber-100 text-amber-800", "fa-hand-pointer")
    };

    /// <summary>Haberin görünürlük durumunu Türkçe rozete çevirir.</summary>
    public static PanelBadge NewsState(string? raw) => Lookup(NewsStateBadges, raw, "durum");

    public static PanelBadge NewsSyncMode(string? raw) => Lookup(NewsSyncModeBadges, raw, "koşu türü");
    public static PanelBadge NewsSyncStatus(string? raw) => Lookup(NewsSyncStatusBadges, raw, "koşu durumu");
    public static PanelBadge NewsSyncTrigger(string? raw) => Lookup(NewsSyncTriggerBadges, raw, "tetikleyici");

    /// <summary>
    /// Senkron tazeliğini rozete çevirir — <b>eşikler burada DEĞİL</b>
    /// (<c>NewsSyncHealth</c>). Panel yalnız renk/etiket verir.
    /// </summary>
    /// <remarks>
    /// 🔴 Eşiği burada yeniden yazmak §7 madde 35'in sınıfı olurdu: pano "taze" derken
    /// ileride eklenecek bir uyarı "durdu" der ve ikisi de hata vermez.
    /// </remarks>
    public static PanelBadge NewsFreshness(NewsSyncFreshness freshness) => freshness switch
    {
        NewsSyncFreshness.Fresh => new PanelBadge("Taze", "bg-green-100 text-green-800", "fa-circle-check"),
        NewsSyncFreshness.Stale => new PanelBadge("Gecikmiş", "bg-amber-100 text-amber-800", "fa-clock"),
        NewsSyncFreshness.Stalled => new PanelBadge("Durmuş", "bg-red-100 text-red-800", "fa-triangle-exclamation"),
        _ => new PanelBadge("Hiç koşmadı", "bg-slate-200 text-slate-700", "fa-hourglass-start")
    };

    public static IReadOnlyCollection<string> KnownNewsStates => NewsStateBadges.Keys;
    public static IReadOnlyCollection<string> KnownNewsSyncModes => NewsSyncModeBadges.Keys;
    public static IReadOnlyCollection<string> KnownNewsSyncStatuses => NewsSyncStatusBadges.Keys;
    public static IReadOnlyCollection<string> KnownNewsSyncTriggers => NewsSyncTriggerBadges.Keys;

    /// <summary>Giriş kanalını Türkçe rozete çevirir. Bilinmeyen değer <b>ham geçmez</b>.</summary>
    public static PanelBadge LoginChannel(string? raw) => Lookup(LoginChannelBadges, raw, "kanal");

    /// <summary>Başarısızlık sebebini Türkçe rozete çevirir.</summary>
    public static PanelBadge LoginFailureReason(string? raw) => Lookup(LoginFailureReasons, raw, "sebep");

    /// <summary>Şüphe kuralını Türkçe rozete çevirir.</summary>
    public static PanelBadge SuspicionRule(string? raw) => Lookup(SuspicionRuleBadges, raw, "kural");

    /// <summary>Faz 12.7 — sosyal sağlayıcıyı rozete çevirir. Bilinmeyen değer <b>ham geçmez</b>.</summary>
    public static PanelBadge SocialProvider(string? raw) => Lookup(SocialProviderBadges, raw, "sağlayıcı");

    public static IReadOnlyCollection<string> KnownSocialProviders => SocialProviderBadges.Keys;

    public static IReadOnlyCollection<string> KnownLoginChannels => LoginChannelBadges.Keys;
    public static IReadOnlyCollection<string> KnownLoginFailureReasons => LoginFailureReasons.Keys;
    public static IReadOnlyCollection<string> KnownSuspicionRules => SuspicionRuleBadges.Keys;

    /// <summary>Hata kaynağını Türkçe rozete çevirir. Bilinmeyen değer <b>ham geçmez</b>.</summary>
    public static PanelBadge ErrorSource(string? raw) => Lookup(ErrorSources, raw, "kaynak");

    /// <summary>Hata seviyesini Türkçe rozete çevirir. Bilinmeyen değer <b>ham geçmez</b>.</summary>
    public static PanelBadge ErrorLevel(string? raw) => Lookup(ErrorLevels, raw, "seviye");

    public static IReadOnlyCollection<string> KnownErrorSources => ErrorSources.Keys;
    public static IReadOnlyCollection<string> KnownErrorLevels => ErrorLevels.Keys;

    private static PanelBadge Lookup(Dictionary<string, PanelBadge> map, string? raw, string what)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new PanelBadge("—", "bg-gray-100 text-gray-500", "fa-minus");

        return map.TryGetValue(raw, out var badge)
            ? badge
            // Sorun gizlenmez ama İngilizce de sızmaz — AuditAction'daki aynı karar.
            : new PanelBadge($"Bilinmeyen {what} ({raw})", "bg-red-50 text-red-700", "fa-triangle-exclamation");
    }

    // ── Rıza kaynağı (Faz 12.16) ────────────────────────────────────────────────
    //
    // `user_consents.source` DB'de İngilizce sabit (registration/settings/reconsent) —
    // ekrana ham basılamaz (Değişmez Kural #6). Rıza defteri "nasıl alındı?" sorusunu
    // cevaplıyor ve o cevabın Türkçe olması gerekiyor.

    private static readonly Dictionary<string, PanelBadge> ConsentSources = new(StringComparer.OrdinalIgnoreCase)
    {
        [Domain.Enums.ConsentSources.Registration] = new("Kayıt sırasında", "bg-blue-100 text-blue-800", "fa-user-plus"),
        [Domain.Enums.ConsentSources.Settings] = new("Ayarlardan", "bg-gray-100 text-gray-700", "fa-sliders"),
        [Domain.Enums.ConsentSources.Reconsent] = new("Yeniden onay", "bg-amber-100 text-amber-800", "fa-rotate")
    };

    /// <summary>
    /// Rızanın alındığı ekranı Türkçe rozete çevirir. Bilinmeyen değer <b>ham geçmez</b>.
    /// </summary>
    public static PanelBadge ConsentSource(string? raw) => Lookup(ConsentSources, raw, "kaynak");

    public static IReadOnlyCollection<string> KnownConsentSources => ConsentSources.Keys;

    /// <summary>
    /// Denetim izi eylemini Türkçe rozete çevirir. Bilinmeyen eylem <b>ham geçmez</b> —
    /// durum rozetiyle aynı karar: sorun gizlenmez ama İngilizce de sızmaz.
    /// </summary>
    public static PanelBadge AuditAction(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new PanelBadge("—", "bg-gray-100 text-gray-500", "fa-minus");

        return AuditActions.TryGetValue(raw, out var badge)
            ? badge
            : new PanelBadge($"Bilinmeyen işlem ({raw})", "bg-red-50 text-red-700", "fa-triangle-exclamation");
    }

    /// <summary>Testlerin "kodun ürettiği her eylem eşlenmiş mi" sorusunu sorabilmesi için.</summary>
    public static IReadOnlyCollection<string> KnownAuditActions => AuditActions.Keys;

    /// <summary>
    /// Denetim izinde geçen entity tipini (<c>Ad</c>, <c>IntercitySchedule</c>) Türkçeleştirir.
    /// Eşleşmeyen tip ham geçer — bu bilinçli: yeni bir entity izi kaybolmasın, sadece
    /// İngilizce görünsün (rozet değil, yardımcı bilgi).
    /// </summary>
    public static string AffectedTypeLabel(string? raw) => raw switch
    {
        null or "" => "—",
        "Ad" => "İlan",
        "AdCategory" => "İlan kategorisi",
        "AdCategoryProperty" => "Kategori özelliği",
        "Announcement" => "Duyuru",
        "Business" => "İşletme",
        "Campaign" => "Kampanya",
        "Complaint" => "Şikayet",
        "Death" => "Vefat ilanı",
        "Event" => "Etkinlik",
        "EventCategory" => "Etkinlik kategorisi",
        "GuideItem" => "Rehber kaydı",
        "GuideCategory" => "Rehber kategorisi",
        "Pharmacy" => "Eczane",
        "PharmacyDuty" => "Eczane nöbeti",
        "Place" => "Mekan",
        "PlaceCategory" => "Mekan kategorisi",
        "PowerOutage" => "Elektrik kesintisi",
        "TaxiDriver" => "Taksici",
        "Neighborhood" => "Mahalle",
        "Cemetery" => "Mezarlık",
        "Mosque" => "Cami",
        "User" => "Kullanıcı",
        "ErrorLog" => "Hata kaydı",
        "PushCampaign" => "Bildirim gönderimi",
        // Faz 12.16 — ikisi ayrı: belge "kimlik" (başlık/zorunluluk), sürüm "metnin kendisi".
        "LegalDocument" => "Hukuki belge",
        "LegalDocumentVersion" => "Hukuki metin sürümü",
        "IntercityRoute" => "Şehirlerarası hat",
        "IntercitySchedule" => "Kalkış saati",
        "IntracityRoute" => "Şehir içi hat",
        "IntracityStop" => "Durak",
        _ => raw
    };
}
