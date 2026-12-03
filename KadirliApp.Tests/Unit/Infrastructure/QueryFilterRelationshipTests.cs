using FluentAssertions;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace KadirliApp.Tests.Unit.Infrastructure;

/// <summary>
/// 12.24b (Play Gün 4, 3 Ara 2026) — EF'in açılışta yazdığı <b>15 "required end of a relationship"</b>
/// uyarısının tasnifi, ve 16.'nın tasnifsiz doğamaması.
/// </summary>
/// <remarks>
/// <para>
/// <b>Uyarının anlamı:</b> asıl varlıkta soft-delete süzgeci var, bağımlıda yok ve ilişki zorunlu.
/// Bağımlıdan asıla <b>gezinen</b> her sorgu EF'te iç birleşime döner → asılı silinmiş satırlar
/// <b>sessizce</b> elenir. Bu bazen istenen şeydir (silinmiş ilanın görseli), bazen sessiz kayıptır.
/// </para>
/// <para>
/// 🐛 <b>Uyarılardan biri canlı bir hataydı</b> (<c>UserConsent → User</c>): hesabını silen
/// vatandaşın KVKK rıza kanıtı defterden düşüyor ve ekran <i>"Henüz hiç rıza kaydı yok"</i>
/// diyordu. Uyarı aylardır her açılışta yazılıyordu ve <b>hiç tasnif edilmemişti</b> — susturmak
/// çözüm değildi, hangisinin hata olduğu <b>ölçülmeden bilinemezdi</b>.
/// </para>
/// <para>
/// 🔬 <b>Ölçüm (3 Ara 2026, kaynak taraması — bağımlı tipten asıla her gezinti):</b> 15 ilişkinin
/// yalnız <b>üçünde</b> bugün gerçek bir gezinti var — <c>UserConsent</c> (hata, düzeltildi:
/// <c>GetConsentLedgerQuery</c> artık <c>IgnoreQueryFilters</c>) · <c>AdFavorite</c> (eleme
/// istenen, <c>GetMyFavoritesQuery</c> bunu yorumunda söylüyor) · <c>Notification</c> (push işi;
/// silinmiş hesaba push gitmemesi istenen). Diğer 12'si bugün hiçbir sorguda tetiklenmiyor.
/// </para>
/// <para>
/// 🔬 <b>EF'in uyarısı EKSİK SAYIYOR (ölçüldü):</b> uyarı bağımlı varlık başına yalnız <b>ilk</b>
/// gezintiyi raporlar. Aynı riski taşıyan <b>4 ilişki hiç uyarılmıyordu</b>: <c>AnnouncementView → User</c> ·
/// <c>CampaignCodeView → User</c> · <c>CampaignImage → File</c> · <c>TaxiCall → User</c> (yolcu). Kapsam
/// uyarı metninden alınsaydı tasnif de dar kalırdı — bu yüzden <b>modelden</b> türetiliyor: 19 ilişki.
/// (<c>NotificationPreferences</c> bağımlı tarafta gezintisi olmayan bir JSON sahipliğidir → elenemez, kapsam dışı.)
/// </para>
/// <para>
/// 🔑 Kapsam <b>EF modelinden türer</b>, elle tutulmaz: yarın yeni bir soft-delete süzgeci ya da yeni
/// bir zorunlu ilişki eklendiğinde (17. uyarı) bu test, kararı yazılana kadar kırmızıdır.
/// </para>
/// </remarks>
public class QueryFilterRelationshipTests
{
    private enum Decision
    {
        /// <summary>Asıl silinince bağımlının görünmemesi DOĞRU (silinmiş ilanın görseli, favorisi…).</summary>
        HiddenWithItsParent,

        /// <summary>
        /// 🔴 Bağımlı bir KANIT ya da İSTATİSTİK: asıl silinse de okunabilmeli. Bağımlıdan asıla
        /// gezinen her sorgu <c>IgnoreQueryFilters()</c> yazmak ZORUNDA (UserConsent'in hatası).
        /// </summary>
        EvidenceMustStayReadable,
    }

    /// <summary>(asıl, bağımlı) → karar. Gerekçesi satırda.</summary>
    private static readonly Dictionary<(string Principal, string Dependent), Decision> Classified = new()
    {
        // İlanın parçaları — ilan silinince görünmemeleri doğru.
        [("Ad", "AdImage")] = Decision.HiddenWithItsParent,
        [("Ad", "AdPropertyValue")] = Decision.HiddenWithItsParent,
        [("Ad", "AdExtension")] = Decision.HiddenWithItsParent,
        // GetMyFavoritesQuery bunu açıkça yazıyor (f.Ad.DeletedAt == null).
        [("Ad", "AdFavorite")] = Decision.HiddenWithItsParent,
        [("Campaign", "CampaignImage")] = Decision.HiddenWithItsParent,
        // EF bunu uyarmıyordu (bağımlı başına tek uyarı). Dosyası silinmiş görsel çizilmez.
        [("File", "CampaignImage")] = Decision.HiddenWithItsParent,
        [("Event", "EventImage")] = Decision.HiddenWithItsParent,
        // Dosya silinince mekanın o görseli de görünmez — kırık görsel yerine yokluk.
        [("File", "PlaceImage")] = Decision.HiddenWithItsParent,
        // Silinmiş personelin izinleri hiçbir şeyi açmaz (giriş zaten kapalı).
        [("User", "AdminPermission")] = Decision.HiddenWithItsParent,
        // Silinmiş hesaba push GİTMEMELİ (SendPushNotificationsJob bu elemeye dayanır; hesap silme
        // FCM jetonunu da siler — iki bağımsız sebep).
        [("User", "Notification")] = Decision.HiddenWithItsParent,
        // Hesap silinince satırlar zaten FİZİKSEL silinir (12.7).
        [("User", "UserIdentity")] = Decision.HiddenWithItsParent,
        // Silinmiş kullanıcı bir mahallenin kesinti bildirimini almamalı.
        [("User", "UserNeighborhood")] = Decision.HiddenWithItsParent,

        // 🔴 KVKK rıza kanıtı (§7 madde 74) — 12.24b'nin canlı hatası.
        [("User", "UserConsent")] = Decision.EvidenceMustStayReadable,
        // Etkileşim istatistikleri: kaynak silinse de "geçen ay kaç kez görüldü" geçmişi değişmemeli.
        [("Announcement", "AnnouncementView")] = Decision.EvidenceMustStayReadable,
        [("Campaign", "CampaignCodeView")] = Decision.EvidenceMustStayReadable,
        // Taksi çağrı geçmişi (şoför panelden silinse de çağrı sayısı geçmişi kalır).
        [("TaxiDriver", "TaxiCall")] = Decision.EvidenceMustStayReadable,
        // Aşağıdaki üçünü EF HİÇ uyarmıyordu — ilk gezinti diğer asıla ait olduğu için.
        // Hesabını silen vatandaşın görüntüleme/çağrı satırları istatistikten düşmemeli.
        [("User", "AnnouncementView")] = Decision.EvidenceMustStayReadable,
        [("User", "CampaignCodeView")] = Decision.EvidenceMustStayReadable,
        [("User", "TaxiCall")] = Decision.EvidenceMustStayReadable,
    };

    private static IModel Model()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=model-only;Database=none") // bağlantı AÇILMAZ — yalnız model kurulur
            .Options;
        using var db = new AppDbContext(options);
        return db.Model;
    }

    /// <summary>
    /// EF'in uyarı koşulu (zorunlu FK · asılda süzgeç var · bağımlıda yok · bağımlı tarafta gezinti var) —
    /// ama EF'in aksine bağımlı başına İLK ilişkiyle yetinmeden HEPSİ.
    /// </summary>
    private static HashSet<(string, string)> FilteredRequiredRelationships() =>
        Model().GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys())
            .Where(fk => fk.IsRequired
                && fk.PrincipalEntityType.GetQueryFilter() is not null
                && fk.DeclaringEntityType.GetQueryFilter() is null
                && fk.DependentToPrincipal is not null)
            .Select(fk => (fk.PrincipalEntityType.ClrType.Name, fk.DeclaringEntityType.ClrType.Name))
            .ToHashSet();

    [Fact]
    public void EveryFilteredRequiredRelationship_HasAWrittenDecision()
    {
        var actual = FilteredRequiredRelationships();

        actual.Except(Classified.Keys).Should().BeEmpty(
            "yeni bir 'required end of a relationship' uyarısı doğdu: bağımlıdan asıla gezinen bir sorgu " +
            "silinmiş asılın satırlarını SESSİZCE eler. Burada kararı yaz — kanıt/istatistikse " +
            "EvidenceMustStayReadable ve o gezintiyi yazan sorgu IgnoreQueryFilters() kullanmalı");
        Classified.Keys.Except(actual).Should().BeEmpty(
            "tasnifte artık modelde olmayan bir ilişki var — satırı sil (tek yönlü liste ölü karar biriktirir)");
    }

    /// <summary>
    /// Türetmenin kendisi doğru mu? EF açılışta 15 uyarı yazıyor, model 19 ilişki taşıyor; fark tam
    /// olarak bağımlı başına tek uyarının dışarıda bıraktığı dört ilişki (ölçüldü, 3 Ara 2026). Türetme
    /// bozulup boş küme dönerse yukarıdaki iki iddia <b>birlikte</b> yeşil kalmazdı ama sebebini
    /// söylemezdi; bu sayım söyler (boş küme üzerinde her iddia doğrudur — madde 84'ün dersi).
    /// </summary>
    [Fact]
    public void TheDerivation_FindsWhatEfWarnsAbout_AndWhatItDoesNot()
    {
        var all = FilteredRequiredRelationships();
        all.Should().HaveCount(19);
        // EF'in uyardığı kümeyle aynı: bağımlı başına bir satır → 15 farklı bağımlı.
        all.Select(r => r.Item2).Distinct().Should().HaveCount(15);
    }
}
