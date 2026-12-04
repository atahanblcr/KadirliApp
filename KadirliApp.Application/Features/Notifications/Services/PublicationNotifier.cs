using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KadirliApp.Application.Features.Notifications.Services;

/// <summary>
/// Bildirim tercihleri turu (3 Ara 2026) — <b>vefat · etkinlik · kampanya yayına çıktığında
/// giden bildirimin TEK sahibi.</b>
/// </summary>
/// <remarks>
/// 🔴 <b>Neden var:</b> Ayarlar ekranındaki "Vefat ilanları", "Etkinlikler" ve "Kampanyalar"
/// anahtarları 11.5'ten beri vardı ama arkalarında <b>hiçbir gönderim yoktu</b> — kullanıcıya
/// verilmiş, tutulmayan bir söz ("işlevsiz buton yok" kuralının sunucu tarafındaki ihlali).
///
/// 🔑 <b>Tetikleyici "yayına çıkış"tır, "onay butonu" değil.</b> Bir kayıt iki yoldan yayına
/// çıkar: moderasyon onayı (<c>Approve*Command</c>) ve panelden <b>doğrudan yayınlı</b>
/// oluşturma (<c>AutoApprove</c>). İkincisi unutulsaydı — ki vefatın bugünkü TEK yolu odur
/// (KARAR 2: vatandaş göndermiyor, yönetim yayınlıyor) — vefat bildirimi <b>hiç</b> gitmezdi.
///
/// 🔴 <b>Bir kez:</b> yeniden onay, arşivden dönüş, aynı anda iki yöneticinin onaylaması —
/// hiçbiri şehre ikinci push göndermemeli. Kod ön-denetimi yarışı yakalayamaz; asıl kilit
/// veritabanında: <c>ix_push_campaigns_publication_source_id_unique</c> (12.15'in haber
/// kararının aynısı). Yarışı kaybeden çağrı bildirimi atlar, onayı <b>geri almaz</b>.
///
/// 🔴 <b>Görünmeyen içerik için bildirim yok</b> (12.15'in dersi: bildirime dokunan vatandaş
/// boş sayfaya düşmemeli) — <see cref="IsNotifiable(DeathNotice, DateTime)"/> ve kardeşleri.
///
/// ⚠️ Gönderim <b>onay kaydedildikten SONRA</b> çağrılır ve hata onayı bozmaz: bildirim
/// gitmezse içerik yine yayındadır; ters sıra (önce gönder) bildirimi var olmayan bir kayda
/// götürebilirdi.
/// </remarks>
public sealed class PublicationNotifier : IPublicationNotifier
{
    public const string RelatedTypeDeath = "death";
    public const string RelatedTypeEvent = "event";
    public const string RelatedTypeCampaign = "campaign";

    /// <summary>Türkiye saati (sabit UTC+3 — mobildeki <c>AppDate</c> ile aynı varsayım).</summary>
    private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);
    /// <summary>
    /// 🔴 4 Ara 2026 (canlı doğrulamada bulundu): burada <c>CultureInfo.GetCultureInfo("tr-TR")</c> vardı.
    /// API <c>InvariantGlobalization=true</c> ile koşuyor → statik başlatıcı <c>CultureNotFoundException</c>
    /// fırlatıyor ve sınıf API sürecinde <b>hiç kullanılamıyordu</b>; panel (kültürlü) ve test süreci bunu
    /// göremedi. Metin artık kültür verisine dayanmıyor: ay adları ve ondalık virgül burada. Kilit:
    /// <c>CultureIndependenceTests</c> (API'nin yüklediği katmanlarda adla kültür araması yasak).
    /// </summary>
    private static readonly string[] TurkishMonths =
    {
        "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
        "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
    };

    /// <summary>"4 Aralık" — kültürden bağımsız.</summary>
    public static string DayMonth(DateTime date) =>
        $"{date.Day.ToString(CultureInfo.InvariantCulture)} {TurkishMonths[date.Month - 1]}";

    /// <summary>"12,5" / "20" — Türkçe ondalık virgül, kültürden bağımsız.</summary>
    public static string Number(decimal value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');

    private readonly IUnitOfWork _uow;
    private readonly INotificationDispatcher _dispatcher;
    private readonly ILogger<PublicationNotifier> _logger;

    public PublicationNotifier(IUnitOfWork uow, INotificationDispatcher dispatcher, ILogger<PublicationNotifier> logger)
    {
        _uow = uow;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<int> NotifyDeathAsync(Guid deathNoticeId, CancellationToken ct = default)
    {
        var notice = await _uow.Repository<DeathNotice>().Query()
            .Include(x => x.Mosque)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == deathNoticeId, ct);
        if (notice is null || !IsNotifiable(notice, DateTime.UtcNow)) return 0;

        var (title, body) = DeathText(notice);
        return await SendOnceAsync(PushCampaignSources.Death, notice.Id, notice.ApprovedBy,
            title, body, RelatedTypeDeath, ct);
    }

    public async Task<int> NotifyEventAsync(Guid eventId, CancellationToken ct = default)
    {
        var ev = await _uow.Repository<Event>().Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == eventId, ct);
        if (ev is null || !IsNotifiable(ev, DateTime.UtcNow)) return 0;

        var (title, body) = EventText(ev);
        return await SendOnceAsync(PushCampaignSources.Event, ev.Id, ev.CreatedBy,
            title, body, RelatedTypeEvent, ct);
    }

    public Task<int> NotifyCampaignAsync(Guid campaignId, CancellationToken ct = default) =>
        NotifyCampaignAtAsync(campaignId, DateTime.UtcNow, ct);

    /// <remarks>Zaman parametreli çekirdek: zamanlanmış koşu görünürlüğü <b>kendi</b> "şimdi"siyle
    /// değerlendirir — aday sorgusu ile görünürlük denetimi aynı anı kullanmazsa ikisi ayrışabilir.</remarks>
    private async Task<int> NotifyCampaignAtAsync(Guid campaignId, DateTime utcNow, CancellationToken ct)
    {
        var campaign = await _uow.Repository<Campaign>().Query()
            .Include(x => x.Business)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == campaignId, ct);
        if (campaign is null || !IsNotifiable(campaign, utcNow)) return 0;

        var (title, body) = CampaignText(campaign);
        return await SendOnceAsync(PushCampaignSources.Campaign, campaign.Id, campaign.ApprovedBy,
            title, body, RelatedTypeCampaign, ct);
    }

    // ── İleri tarihli kampanya başlarken ─────────────────────────────────────────────

    /// <summary>
    /// Duyurulmayı bekleyen kampanyanın başlangıcı en fazla bu kadar geride olabilir.
    /// </summary>
    /// <remarks>
    /// 🔴 Pencere iki şeyi aynı anda korur: (1) özelliğin <b>ilk dağıtımında</b> haftalardır yayında
    /// olup hiç duyurulmamış kampanyalar şehre topluca "Yeni kampanya" diye gitmez — yeni değiller;
    /// (2) API günlerce kapalı kaldıysa dönüşte bayat bir dalga gitmez. Pencere <b>sessiz saatlerin
    /// en uzun kesintisinden uzun olmak zorunda</b> (12 saat): yoksa 21:30'da başlayan kampanya sabah
    /// 09:00'a ertelendiğinde pencereden çoktan düşmüş olurdu (test kilitliyor).
    /// </remarks>
    public static readonly TimeSpan StartedCampaignLookback = TimeSpan.FromHours(24);

    /// <summary>Türkiye saatiyle sessiz saatler: 21:00–09:00 (başlangıç dahil, bitiş hariç).</summary>
    public const int QuietHoursStart = 21;
    public const int QuietHoursEnd = 9;

    /// <summary>Tek bir koşuda duyurulacak kampanya tavanı (kalan bir sonraki koşuya kalır).</summary>
    public const int StartedCampaignBatch = 50;

    /// <summary>
    /// 🔴 Kampanya başlangıcı panelde <c>type="date"</c> → <b>UTC gece yarısı = Türkiye saatiyle 03:00</b>
    /// (veritabanında ölçüldü). Başlangıç anında gönderen bir iş şehrin telefonlarını gece 3'te
    /// çaldırırdı; bu yüzden zamanlanmış gönderim sessiz saatlerde bekler. Yöneticinin bilerek
    /// verdiği onay anındaki gönderim bu kurala <b>tabi değildir</b> (o bir insan kararıdır ve
    /// gündüz verilir; ertelemek onayın sonucunu yöneticiye görünmez kılardı).
    /// </summary>
    public static bool IsQuietHour(DateTime utcNow)
    {
        var hour = (utcNow + TurkeyOffset).Hour;
        return hour >= QuietHoursStart || hour < QuietHoursEnd;
    }

    /// <summary>
    /// Onaylanmış, yeni başlamış (<see cref="StartedCampaignLookback"/>), hâlâ geçerli ve henüz
    /// duyurulmamış kampanyaları duyurur. Gönderimin kendisi <see cref="NotifyCampaignAsync"/>'dan
    /// geçer — görünürlük, "bir kez" ön denetimi ve kısmi unique indeks <b>aynen</b> geçerlidir; bu metot
    /// yalnız <b>adayları bulur</b> (ikinci bir gönderici yazılmadı).
    /// </summary>
    public async Task<int> NotifyStartedCampaignsAsync(DateTime utcNow, CancellationToken ct = default)
    {
        if (IsQuietHour(utcNow)) return 0;

        var since = utcNow - StartedCampaignLookback;
        var pushes = _uow.Repository<PushCampaign>().Query();
        var due = await _uow.Repository<Campaign>().Query()
            .AsNoTracking()
            .Where(c => c.Status == CampaignStatuses.Approved
                        && c.DeletedAt == null
                        && c.StartDate <= utcNow
                        && c.StartDate >= since
                        && c.EndDate >= utcNow
                        && !pushes.Any(p => p.Source == PushCampaignSources.Campaign && p.SourceId == c.Id))
            .OrderBy(c => c.StartDate)
            .Select(c => c.Id)
            .Take(StartedCampaignBatch)
            .ToListAsync(ct);

        var announced = 0;
        foreach (var id in due)
        {
            await NotifyCampaignAtAsync(id, utcNow, ct);
            announced++;
        }

        if (announced > 0)
            _logger.LogInformation("Başlayan {Count} kampanya duyuruldu.", announced);
        return announced;
    }

    // ── Görünürlük (saf) ───────────────────────────────────────────────────────────

    /// <summary>
    /// Yayında + cenazesi <b>dünden eski değil</b>. Panelden geriye dönük girilen eski bir
    /// ilan listede görünür ama şehre "yeni vefat" diye duyurulmaz.
    /// </summary>
    public static bool IsNotifiable(DeathNotice notice, DateTime utcNow) =>
        notice.Status == DeathStatuses.Approved &&
        notice.DeletedAt is null &&
        notice.FuneralDate.Date >= TurkeyToday(utcNow).AddDays(-1);

    /// <summary>Yayında + etkinlik günü <b>geçmemiş</b>.</summary>
    public static bool IsNotifiable(Event ev, DateTime utcNow) =>
        ev.Status == EventStatuses.Approved &&
        ev.DeletedAt is null &&
        ev.EventDate.Date >= TurkeyToday(utcNow);

    /// <summary>
    /// Yayında + <b>şu an geçerli</b> (public detay ucunun süzgecinin aynısı:
    /// <c>StartDate &lt;= now &lt;= EndDate</c>).
    /// </summary>
    /// <remarks>
    /// İleri tarihte başlayan bir kampanya onaylandığında bildirim <b>gitmez</b> (boş sayfaya
    /// götürmesin diye bilinçli). 4 Ara 2026'dan beri başladığında gider:
    /// <see cref="NotifyStartedCampaignsAsync"/> (eskiden "bilinen sınır"dı — hiçbir şey gitmiyordu).
    /// </remarks>
    public static bool IsNotifiable(Campaign campaign, DateTime utcNow) =>
        campaign.Status == CampaignStatuses.Approved &&
        campaign.DeletedAt is null &&
        campaign.StartDate <= utcNow &&
        campaign.EndDate >= utcNow;

    // ── Metin (saf) ────────────────────────────────────────────────────────────────

    /// <remarks>Gövde kendi kendine yeterli: bildirimi okuyan, uygulamayı açmadan
    /// <b>ne zaman ve nerede</b> sorusunun cevabını almalı (12.15 kuralı).</remarks>
    public static (string Title, string Body) DeathText(DeathNotice notice)
    {
        var when = DayMonth(notice.FuneralDate) + " " + FormatTime(notice.FuneralTime);
        var where = string.IsNullOrWhiteSpace(notice.Mosque?.Name) ? "" : $", {notice.Mosque!.Name.Trim()}";
        return (Clip($"Vefat: {notice.DeceasedName.Trim()}"),
            $"Cenaze namazı {when}{where}. Allah rahmet eylesin.");
    }

    public static (string Title, string Body) EventText(Event ev)
    {
        var when = DayMonth(ev.EventDate) + " " + FormatTime(ev.EventTime);
        var where = string.IsNullOrWhiteSpace(ev.VenueName) ? "" : $" · {ev.VenueName.Trim()}";
        return (Clip($"Yeni etkinlik: {ev.Title.Trim()}"), $"{when}{where}");
    }

    public static (string Title, string Body) CampaignText(Campaign campaign)
    {
        var business = campaign.Business?.BusinessName?.Trim();
        var discount = campaign.DiscountPercentage is > 0
            ? $"%{Number(campaign.DiscountPercentage.Value)} indirim · "
            : "";
        var until = DayMonth(campaign.EndDate);
        var prefix = string.IsNullOrWhiteSpace(business) ? "" : $"{business} · ";
        return (Clip($"Yeni kampanya: {campaign.Title.Trim()}"),
            $"{prefix}{discount}{until} tarihine kadar geçerli");
    }

    // ── Gönderim ───────────────────────────────────────────────────────────────────

    private async Task<int> SendOnceAsync(
        string source, Guid sourceId, Guid? createdBy,
        string title, string body, string relatedType, CancellationToken ct)
    {
        var alreadySent = await _uow.Repository<PushCampaign>().Query()
            .AnyAsync(c => c.Source == source && c.SourceId == sourceId, ct);
        if (alreadySent) return 0;

        try
        {
            var result = await _dispatcher.DispatchAsync(new PushDispatchRequest(
                Title: title,
                Body: body,
                TargetType: PushTargetTypes.All,
                NeighborhoodIds: null,
                Source: source,
                SourceId: sourceId,
                CreatedBy: createdBy,
                NotificationType: relatedType,
                RelatedType: relatedType,
                RelatedId: sourceId), ct);
            return result.RecipientCount;
        }
        catch (DbUpdateException ex)
        {
            // Yarışı kaybettik: aynı kaydın kampanyası başka bir istekte yazıldı ve kısmi
            // unique indeks bu ikinciyi durdurdu. Doğru sonuç budur — şehre tek push.
            _logger.LogWarning(ex,
                "Yayın bildirimi atlandı ({Source} {SourceId}): kampanya zaten yazılmış (yarış).",
                source, sourceId);
            return 0;
        }
    }

    private static DateTime TurkeyToday(DateTime utcNow) => (utcNow + TurkeyOffset).Date;

    private static string FormatTime(TimeSpan time) => time.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

    /// <summary><c>push_campaigns.title</c> 200 karakter.</summary>
    private static string Clip(string title) => title.Length <= 200 ? title : title[..199] + "…";
}
