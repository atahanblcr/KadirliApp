using System.Text.RegularExpressions;
using FluentAssertions;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Panel;

/// <summary>
/// 12.24c — teslim panosunda kuyruk derinliği (§7 madde 101, pano ayağı).
/// </summary>
/// <remarks>
/// 🔴 12.24c öncesinde 20.000 alıcılı bir duyurunun 40 dakika süreceğini kimse göremiyordu:
/// pano kampanya başına "Kuyrukta" diyordu. Bu testler kartın <b>gerçek kuyruğu</b> saydığını
/// ölçer — paylaşılan veritabanında başka sınıfların satırları olabileceği için mutlak sayı
/// değil, <b>bizim eklediğimiz satırların farkı</b> iddia edilir.
/// </remarks>
[Collection(PanelCollection.Name)]
public class PanelPushQueueTests : IAsyncLifetime
{
    private const string Marker = "CLAUDE-QUEUE";
    private const string Phone = "+905550000951";
    private const string NoTokenPhone = "+905550000952";

    private readonly WebPanelApplicationFactory _factory;

    public PanelPushQueueTests(WebPanelApplicationFactory factory) => _factory = factory;

    public Task InitializeAsync() => CleanAsync();

    public Task DisposeAsync() => CleanAsync();

    private Task CleanAsync() => _factory.WithScopeAsync(async sp =>
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Notifications.Where(n => n.Title.StartsWith(Marker)).ExecuteDeleteAsync();
        await db.PushCampaigns.Where(c => c.Title.StartsWith(Marker)).ExecuteDeleteAsync();
        await db.Users.IgnoreQueryFilters().Where(u => u.Phone == Phone || u.Phone == NoTokenPhone).ExecuteDeleteAsync();
    });

    private sealed record Card(int Pending, int Urgent, bool Stalled);

    private async Task<Card> ReadCardAsync()
    {
        var admin = await _factory.SuperAdminAsync();
        var html = await admin.GetStringAsync("/PushCampaignsAdmin/Index");

        var m = Regex.Match(html,
            "id=\"push-queue\" data-pending=\"(\\d+)\" data-urgent=\"(\\d+)\" data-stalled=\"(true|false)\"");
        m.Success.Should().BeTrue("panoda kuyruk kartı çizilmeli");
        return new Card(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), m.Groups[3].Value == "true");
    }

    private Task EnqueueAsync(string source, int withToken, int withoutToken, DateTime createdAt) =>
        _factory.WithScopeAsync(async sp =>
        {
            var db = sp.GetRequiredService<AppDbContext>();

            var user = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Phone == Phone)
                       ?? db.Users.Add(new User { Phone = Phone, Role = UserRole.User, FcmToken = "queue-panel-token" }).Entity;
            var noToken = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Phone == NoTokenPhone)
                          ?? db.Users.Add(new User { Phone = NoTokenPhone, Role = UserRole.User, FcmToken = null }).Entity;

            var campaign = new PushCampaign
            {
                Title = $"{Marker} {source}", Body = "gövde", TargetType = PushTargetTypes.All,
                Source = source, RecipientCount = withToken + withoutToken
            };
            db.PushCampaigns.Add(campaign);

            var rows = Enumerable.Range(0, withToken).Select(_ => user)
                .Concat(Enumerable.Range(0, withoutToken).Select(_ => noToken))
                .Select(u => new Notification { User = u, Title = $"{Marker} {source}", Body = "gövde", Campaign = campaign })
                .ToList();
            db.Notifications.AddRange(rows);
            await db.SaveChangesAsync();

            var ids = rows.Select(r => r.Id).ToList();
            await db.Notifications.Where(n => ids.Contains(n.Id))
                .ExecuteUpdateAsync(u => u.SetProperty(n => n.CreatedAt, createdAt));
        });

    /// <summary>
    /// Kart bekleyen satırları sayar, acil olanları ayrıca söyler ve jetonu olmayan kullanıcının
    /// satırını <b>saymaz</b> (o satır kuyrukta değil — saysaydı kuyruk hiç boşalmıyor görünürdü).
    /// </summary>
    [Fact]
    public async Task Card_CountsSendableRows_AndUrgentOnesSeparately()
    {
        var before = await ReadCardAsync();

        await EnqueueAsync(PushCampaignSources.Announcement, withToken: 3, withoutToken: 2, DateTime.UtcNow);
        await EnqueueAsync(PushCampaignSources.PowerOutage, withToken: 2, withoutToken: 1, DateTime.UtcNow);

        var after = await ReadCardAsync();
        (after.Pending - before.Pending).Should().Be(5, "jetonlu 3 + 2; jetonsuz 3 satır kuyrukta değil");
        (after.Urgent - before.Urgent).Should().Be(2, "yalnız kesinti satırları acil");
    }

    /// <summary>İki yönlü: eski bekleyen satır "ilerlemiyor" uyarısını yakar.</summary>
    [Fact]
    public async Task Card_SaysStalled_WhenOldestRowWaitsTooLong()
    {
        await EnqueueAsync(PushCampaignSources.Announcement, withToken: 1, withoutToken: 0, DateTime.UtcNow.AddHours(-3));

        var card = await ReadCardAsync();
        card.Stalled.Should().BeTrue("3 saattir bekleyen satır, tahmini süreyi (dakikalar) çok aşmış");

        var admin = await _factory.SuperAdminAsync();
        (await admin.GetStringAsync("/PushCampaignsAdmin/Index")).Should().Contain("Kuyruk ilerlemiyor");
    }
}
