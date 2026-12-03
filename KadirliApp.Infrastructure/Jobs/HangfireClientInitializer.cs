using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace KadirliApp.Infrastructure.Jobs;

/// <summary>
/// Play Gün 3 (3 Ara 2026) — işleri <b>koşturmayan</b> süreçte (panel) Hangfire deposunu
/// açılışta başlatır.
/// </summary>
/// <remarks>
/// 🐛 <b>Canlı yığında bulundu, testler görmedi.</b> Panelden Hangfire sunucusu kaldırılınca
/// (<c>AddInfrastructure(runsBackgroundJobs: false)</c>) <c>JobStorage.Current</c>'ı kuran şey de
/// gitti: depo yalnız biri <see cref="JobStorage"/>'ı DI'dan ilk kez istediğinde başlatılıyor ve
/// sunucu bunu açılışta yapıyordu. <c>/health/ready</c>'deki Hangfire denetimi ise
/// <b>statik</b> <c>JobStorage.Current</c>'ı okuyor → panel kalıcı olarak <b>503</b>, Docker
/// konteyneri "unhealthy" damgalıyor.
/// <para>
/// Testler bunu yakalayamadı çünkü <c>JobStorage.Current</c> <b>süreç geneli statiktir</b>: aynı
/// test sürecinde koşan API fabrikası onu zaten kurmuş oluyordu — panel testi her zaman
/// <b>ödünç</b> bir başlatmayla yeşildi (12.21'in <c>SetEnvironmentVariable</c> dersinin aynası).
/// </para>
/// </remarks>
internal sealed class HangfireClientInitializer(IServiceProvider services) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        // DI'daki JobStorage fabrikası IGlobalConfiguration'ı çözer → UseStorage → Current kurulur.
        _ = services.GetRequiredService<JobStorage>();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
