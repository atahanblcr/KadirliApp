using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Application.Features.Notifications;
using KadirliApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KadirliApp.Application.Features.PushCampaigns.Queries;

/// <summary>
/// 12.24c — push kuyruğunun anlık durumu: kaç bildirim bekliyor, kaçı acil, en eskisi ne
/// zamandan beri bekliyor ve kuyruk ne zaman boşalır.
/// </summary>
/// <remarks>
/// <para>
/// 🔴 <b>Neden var:</b> 12.24c öncesinde 20.000 alıcılı bir duyurunun 40 dakika süreceğini
/// <b>kimse göremiyordu</b> — pano kampanya başına "Kuyrukta" diyordu, "40 dakika" değil.
/// </para>
/// <para>
/// 🔑 "Bekleyen" tanımı <b>gönderim işinin sorgusuyla birebir aynı</b>
/// (<c>!FcmSent &amp;&amp; User.FcmToken != null</c>): jetonu olmayan kullanıcının satırı
/// kuyrukta değildir — bildirimi uygulama içinde görür, push'u ancak jeton kaydedince alır.
/// Onu da sayan bir pano kuyruğu <b>hiç boşalmıyor</b> gösterirdi.
/// </para>
/// <para>
/// ⚠️ Bu bir <c>COUNT</c>'tur ve bilinçli: yalnız <b>bekleyen</b> satırları sayar (gönderilmiş
/// milyonları değil) ve yalnız bu ekran açılınca koşar. 1 M gönderilmiş + 20 k bekleyen satırda
/// işin aynı süzgeçli sorgusu 17,5 ms ölçüldü (12.24c).
/// </para>
/// </remarks>
public record GetPushQueueStatusQuery : IRequest<PushQueueStatusDto>;

/// <param name="Pending">Gönderilebilir (jetonlu) bekleyen satır.</param>
/// <param name="UrgentPending">Bunların sıranın önüne geçen kısmı (<see cref="PushQueuePolicy.UrgentSources"/>).</param>
/// <param name="OldestPendingAt">En eski bekleyen satırın yazılma anı (UTC) — ölçülmüş gerçek.</param>
/// <param name="EstimatedDrainMinutes">Tavana göre <b>en iyi durum</b> tahmini.</param>
/// <param name="PerMinuteCapacity">Gönderim işinin dakikalık tavanı.</param>
/// <param name="IsStalled">En eski satır tahminden çok daha uzun süredir bekliyor → iş ilerlemiyor.</param>
public record PushQueueStatusDto(
    int Pending,
    int UrgentPending,
    DateTime? OldestPendingAt,
    int EstimatedDrainMinutes,
    int PerMinuteCapacity,
    bool IsStalled);

public class GetPushQueueStatusQueryHandler : IRequestHandler<GetPushQueueStatusQuery, PushQueueStatusDto>
{
    private readonly IUnitOfWork _uow;
    private readonly PushQueuePolicy _policy;

    public GetPushQueueStatusQueryHandler(IUnitOfWork uow, PushQueuePolicy policy)
        => (_uow, _policy) = (uow, policy);

    public async Task<PushQueueStatusDto> Handle(GetPushQueueStatusQuery request, CancellationToken ct)
    {
        var urgentSources = PushQueuePolicy.UrgentSources.ToList();

        var stats = await _uow.Repository<Notification>().Query()
            .Where(n => !n.FcmSent && n.User.FcmToken != null)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Pending = g.Count(),
                Urgent = g.Count(n => n.Campaign != null && urgentSources.Contains(n.Campaign.Source)),
                Oldest = g.Min(n => (DateTime?)n.CreatedAt)
            })
            .FirstOrDefaultAsync(ct);

        var pending = stats?.Pending ?? 0;
        var oldest = stats?.Oldest;

        return new PushQueueStatusDto(
            pending,
            stats?.Urgent ?? 0,
            oldest,
            _policy.EstimatedDrainMinutes(pending),
            _policy.PerMinuteCapacity,
            _policy.IsStalled(oldest, DateTime.UtcNow, pending));
    }
}
