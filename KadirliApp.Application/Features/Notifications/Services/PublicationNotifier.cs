using System;
using System.Globalization;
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
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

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

    public async Task<int> NotifyCampaignAsync(Guid campaignId, CancellationToken ct = default)
    {
        var campaign = await _uow.Repository<Campaign>().Query()
            .Include(x => x.Business)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == campaignId, ct);
        if (campaign is null || !IsNotifiable(campaign, DateTime.UtcNow)) return 0;

        var (title, body) = CampaignText(campaign);
        return await SendOnceAsync(PushCampaignSources.Campaign, campaign.Id, campaign.ApprovedBy,
            title, body, RelatedTypeCampaign, ct);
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
    /// ⚠️ Bilinen sınır: ileri tarihte başlayan bir kampanya onaylandığında bildirim
    /// <b>gitmez</b> ve başladığında da kendiliğinden gitmez (zamanlanmış iş yok). Bildirim
    /// boş sayfaya götürmesin diye bilinçli — gerekirse kampanya başlarken bir Hangfire işi
    /// aynı tek sahibi çağırır.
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
        var when = notice.FuneralDate.ToString("d MMMM", Tr) + " " + FormatTime(notice.FuneralTime);
        var where = string.IsNullOrWhiteSpace(notice.Mosque?.Name) ? "" : $", {notice.Mosque!.Name.Trim()}";
        return (Clip($"Vefat: {notice.DeceasedName.Trim()}"),
            $"Cenaze namazı {when}{where}. Allah rahmet eylesin.");
    }

    public static (string Title, string Body) EventText(Event ev)
    {
        var when = ev.EventDate.ToString("d MMMM", Tr) + " " + FormatTime(ev.EventTime);
        var where = string.IsNullOrWhiteSpace(ev.VenueName) ? "" : $" · {ev.VenueName.Trim()}";
        return (Clip($"Yeni etkinlik: {ev.Title.Trim()}"), $"{when}{where}");
    }

    public static (string Title, string Body) CampaignText(Campaign campaign)
    {
        var business = campaign.Business?.BusinessName?.Trim();
        var discount = campaign.DiscountPercentage is > 0
            ? $"%{campaign.DiscountPercentage.Value.ToString("0.##", Tr)} indirim · "
            : "";
        var until = campaign.EndDate.ToString("d MMMM", Tr);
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
