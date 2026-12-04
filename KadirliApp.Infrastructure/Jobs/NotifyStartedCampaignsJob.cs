using Hangfire;
using KadirliApp.Application.Common.Interfaces;

namespace KadirliApp.Infrastructure.Jobs;

/// <summary>
/// 4 Ara 2026 — ileri tarihli onaylanmış kampanya <b>başladığında</b> bildirim (§7 madde 97'nin bilinen
/// sınırı kapandı). İş yalnız zamanlayıcıdır: adayları bulmak, sessiz saatler, pencere ve "bir kez"
/// kuralının hepsi <c>PublicationNotifier.NotifyStartedCampaignsAsync</c>'te (tek sahip — ikinci bir
/// gönderici yazılmadı). Yalnız API sürecinde koşar (§7 madde 91).
/// </summary>
public class NotifyStartedCampaignsJob
{
    private readonly IPublicationNotifier _notifier;

    public NotifyStartedCampaignsJob(IPublicationNotifier notifier) => _notifier = notifier;

    // Üst üste binme yok: ikinci koşu aynı adayları görüp bildirimi ikinci kez denerdi (kısmi unique
    // indeks yine durdururdu, ama gürültülü bir uyarı ile).
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 900 }, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    [DisableConcurrentExecution(timeoutInSeconds: 240)]
    public Task RunAsync() => _notifier.NotifyStartedCampaignsAsync(DateTime.UtcNow);
}
