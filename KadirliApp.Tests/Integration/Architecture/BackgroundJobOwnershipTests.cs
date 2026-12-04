extern alias WebPanel;

using FluentAssertions;
using KadirliApp.Tests.Integration.Panel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace KadirliApp.Tests.Integration.Architecture;

/// <summary>
/// 🔴 Play Gün 3 (3 Ara 2026) — <b>arka plan işlerinin tek sahibi API'dir.</b>
/// </summary>
/// <remarks>
/// Öncesinde hem API hem panel bir Hangfire <b>sunucusu</b> kuruyordu ve her iş rastgele
/// birinde koşuyordu. Panel konteynerine <c>Email__*</c> geçirilmediği için o süreçte
/// <c>Email:Provider=Dev</c> idi → <c>SecurityAlertJob</c> panelde koştuğunda uyarıyı loga
/// yazıp kaydı <c>AlertedAt</c> ile işaretliyordu: şüpheli giriş uyarısı <b>kalıcı olarak</b>
/// kayboluyordu. Yayın kapısı (<c>ProductionReadinessGuard</c>) yalnız API'de koştuğu için
/// işleri koşturan iki süreçten birini hiçbir şey denetlemiyordu.
/// <para>
/// Kilit <b>iki yönlü</b>: yalnız "panelde sunucu yok" deseydi, sunucuyu <i>hiçbir yerde</i>
/// kurmayan bir değişiklik de yeşil kalırdı — ve o hâlin belirtisi de sessizdir (duyurular
/// yayınlanmaz, push gitmez, ilanların süresi dolmaz; hata yok).
/// </para>
/// Kapsam <b>çalışan uygulamanın servislerinden</b> okunur (kaynak taraması değil): parametre
/// ya da kayıt yeri değişse de soru aynı kalır — <i>"bu süreç iş koşturuyor mu?"</i>
/// </remarks>
public static class BackgroundJobOwnership
{
    public static bool RunsHangfireServer(IServiceProvider services) =>
        services.GetServices<IHostedService>()
            .Any(s => s.GetType().FullName!.StartsWith("Hangfire.", StringComparison.Ordinal));
}

[Collection(PanelCollection.Name)]
public class PanelBackgroundJobOwnershipTests
{
    private readonly WebPanelApplicationFactory _factory;

    public PanelBackgroundJobOwnershipTests(WebPanelApplicationFactory factory) => _factory = factory;

    [Fact]
    public void Panel_DoesNotRunAHangfireServer_ItOnlyEnqueues()
    {
        BackgroundJobOwnership.RunsHangfireServer(_factory.Services).Should().BeFalse(
            "panel işleri yalnız kuyruğa atar; koşturan süreç yayın kapısının denetlediği API olmalı " +
            "— aksi hâlde panelde Email:Provider=Dev iken şüpheli giriş uyarısı sessizce kaybolur");
    }

    /// <summary>
    /// 🐛 Canlı yığında bulundu: sunucu kalkınca depoyu başlatan da kalktı ve panelin
    /// <c>/health/ready</c>'si kalıcı 503 oldu. ⚠️ Bu iddia bir <b>varlık</b> kilidi ve bilinçli:
    /// davranışı (<c>JobStorage.Current</c>) test süreci içinde ölçmek <b>imkânsız</b> — statik ve
    /// aynı süreçteki API fabrikası onu zaten kurmuş oluyor (bu yüzden hata yeşil kalmıştı).
    /// Davranış ayağı canlı yığında ölçüldü (Progress.md → Play Gün 3).
    /// </summary>
    [Fact]
    public void Panel_InitializesTheJobStorage_AtStartup()
    {
        _factory.Services.GetServices<IHostedService>()
            .Should().Contain(s => s.GetType().Name == "HangfireClientInitializer",
                "sunucusuz süreçte depoyu başlatan başka hiçbir şey yok — sağlık denetimi statik okur");
    }
}

public class ApiBackgroundJobOwnershipTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ApiBackgroundJobOwnershipTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public void Api_RunsTheHangfireServer()
    {
        BackgroundJobOwnership.RunsHangfireServer(_factory.Services).Should().BeTrue(
            "işleri koşturan TEK süreç API — burada da kurulmazsa hiçbir iş koşmaz ve bunun belirtisi " +
            "de sessizdir (zamanlanmış duyuru yayınlanmaz, push gitmez)");
    }

    /// <summary>
    /// 4 Ara 2026 — kampanya başlangıç bildirimi API'nin deposunda <b>zamanlanmış</b> olmalı. İş sınıfı
    /// yazılıp kaydı unutulsaydı bütün testler (servisi doğrudan çağırdıkları için) yeşil kalır ve
    /// bildirim canlıda <b>hiç</b> gitmezdi. Depo DI'dan okunur (<c>JobStorage.Current</c> statiktir ve
    /// aynı süreçteki panel fabrikası onu ezebilir).
    /// </summary>
    [Fact]
    public void Api_SchedulesTheStartedCampaignJob()
    {
        using var connection = _factory.Services.GetRequiredService<Hangfire.JobStorage>().GetConnection();
        var jobs = Hangfire.Storage.StorageConnectionExtensions.GetRecurringJobs(connection);

        jobs.Should().Contain(j => j.Id == "notify-started-campaigns"
                                   && j.Job != null
                                   && j.Job.Type == typeof(KadirliApp.Infrastructure.Jobs.NotifyStartedCampaignsJob));
    }
}
