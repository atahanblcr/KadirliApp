using System;
using System.Threading;
using System.Threading.Tasks;

namespace KadirliApp.Application.Common.Interfaces;

/// <summary>
/// Vefat · etkinlik · kampanya <b>yayına çıktığında</b> giden tek seferlik bildirim
/// (bildirim tercihleri turu, 3 Ara 2026). Gerçekleme ve kurallar:
/// <c>Features/Notifications/Services/PublicationNotifier</c>.
/// </summary>
/// <remarks>
/// Çağıran, yayına çıkışı <b>kaydettikten sonra</b> çağırır. Dönen değer alıcı sayısıdır;
/// 0 = gönderilmedi (görünmüyor, zaten gönderilmiş ya da yarış kaybedildi).
/// </remarks>
public interface IPublicationNotifier
{
    Task<int> NotifyDeathAsync(Guid deathNoticeId, CancellationToken ct = default);
    Task<int> NotifyEventAsync(Guid eventId, CancellationToken ct = default);
    Task<int> NotifyCampaignAsync(Guid campaignId, CancellationToken ct = default);

    /// <summary>
    /// 4 Ara 2026 — ileri tarihli onaylanmış kampanyalar <b>başladıklarında</b> duyurulur (yalnız API'deki
    /// <c>NotifyStartedCampaignsJob</c> çağırır, §7 madde 91). Dönen değer duyurulan kampanya sayısıdır.
    /// </summary>
    Task<int> NotifyStartedCampaignsAsync(DateTime utcNow, CancellationToken ct = default);
}
