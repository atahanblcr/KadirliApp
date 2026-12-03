using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using KadirliApp.Application.Features.Campaigns.Commands;
using KadirliApp.Application.Features.Deaths.Commands;
using KadirliApp.Application.Features.Deaths.Dtos;
using KadirliApp.Application.Features.Events.Commands;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using KadirliApp.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Panel;

/// <summary>
/// Bildirim tercihleri turu (3 Ara 2026) — <b>vefat · etkinlik · kampanya yayına çıktığında
/// bildirim gider, kendi tercih ekseninde ve kayıt başına BİR KEZ.</b> (§7 madde 97)
/// </summary>
/// <remarks>
/// 🔴 Bu dosyanın kapattığı delik: Ayarlar'daki "Vefat ilanları / Etkinlikler / Kampanyalar"
/// anahtarları 11.5'ten beri vardı ama arkalarında <b>hiçbir gönderim yoktu</b>. Testler
/// komutları <b>MediatR üzerinden</b> çalıştırır — yani panelin gerçekten kullandığı yol;
/// servisi doğrudan çağırmak, "bir handler bağlamayı unuttu" hatasını yeşil bırakırdı.
/// </remarks>
[Collection(PanelCollection.Name)]
public class PublicationNotificationTests : IAsyncLifetime
{
    private readonly WebPanelApplicationFactory _factory;

    private const string Marker = "CLAUDE-PUBNOTIFY";

    private Guid _subscriber;   // üç eksen açık
    private Guid _optedOut;     // üç eksen kapalı

    public PublicationNotificationTests(WebPanelApplicationFactory factory) => _factory = factory;

    public async Task InitializeAsync()
    {
        await CleanAsync();
        await _factory.WithScopeAsync(async sp =>
        {
            var db = sp.GetRequiredService<AppDbContext>();
            _subscriber = await EnsureUserAsync(db, "+905550000971", on: true);
            _optedOut = await EnsureUserAsync(db, "+905550000972", on: false);
        });
    }

    public Task DisposeAsync() => CleanAsync();

    // ── Vefat ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ApprovingADeathNotice_NotifiesDeathSubscribersOnly()
    {
        var id = await SendAsync(new CreateDeathNoticeCommand(DeathDto(DateTime.UtcNow.AddDays(1)), _subscriber));
        (await CampaignsForAsync(PushCampaignSources.Death, id)).Should().BeEmpty("bekleyen ilan için bildirim gitmez");

        await SendAsync(new ApproveDeathNoticeCommand(id, _subscriber));

        var recipients = await RecipientsAsync(PushCampaignSources.Death, id);
        recipients.Should().Contain(_subscriber);
        recipients.Should().NotContain(_optedOut, "Vefat anahtarını kapatan almaz");
    }

    /// <summary>
    /// 🔴 Vefatın bugünkü TEK yolu panelden doğrudan yayınlı oluşturma (KARAR 2). Tetikleyici
    /// yalnız onay butonuna bağlansaydı vefat bildirimi <b>hiç</b> gitmezdi.
    /// </summary>
    [Fact]
    public async Task CreatingADeathNoticeAsPublished_AlsoNotifies()
    {
        var id = await SendAsync(new CreateDeathNoticeCommand(
            DeathDto(DateTime.UtcNow.AddDays(1)), _subscriber, AutoApprove: true));

        (await RecipientsAsync(PushCampaignSources.Death, id)).Should().Contain(_subscriber);
    }

    [Fact]
    public async Task ApprovingTwice_SendsOnlyOnce()
    {
        var id = await SendAsync(new CreateDeathNoticeCommand(
            DeathDto(DateTime.UtcNow.AddDays(1)), _subscriber, AutoApprove: true));

        await SendAsync(new ApproveDeathNoticeCommand(id, _subscriber));

        (await CampaignsForAsync(PushCampaignSources.Death, id)).Should().HaveCount(1);
    }

    [Fact]
    public async Task AnOldDeathNotice_IsPublishedButNotAnnounced()
    {
        var id = await SendAsync(new CreateDeathNoticeCommand(
            DeathDto(DateTime.UtcNow.AddDays(-10)), _subscriber, AutoApprove: true));

        (await CampaignsForAsync(PushCampaignSources.Death, id)).Should().BeEmpty();
    }

    // ── Etkinlik ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ApprovingAnUpcomingEvent_NotifiesEventSubscribersOnly()
    {
        var id = await CreateEventAsync(DateTime.UtcNow.AddDays(5), autoApprove: false);
        (await CampaignsForAsync(PushCampaignSources.Event, id)).Should().BeEmpty();

        await SendAsync(new ApproveEventCommand(id, _subscriber));

        var recipients = await RecipientsAsync(PushCampaignSources.Event, id);
        recipients.Should().Contain(_subscriber);
        recipients.Should().NotContain(_optedOut);
    }

    [Fact]
    public async Task APastEvent_IsNotAnnounced()
    {
        var id = await CreateEventAsync(DateTime.UtcNow.AddDays(-3), autoApprove: true);

        (await CampaignsForAsync(PushCampaignSources.Event, id)).Should().BeEmpty(
            "bildirime dokunan vatandaş geçmiş bir etkinliğe düşmemeli");
    }

    // ── Kampanya ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ApprovingAnActiveCampaign_NotifiesCampaignSubscribersOnly()
    {
        var id = await CreateCampaignAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(10), autoApprove: false);

        await SendAsync(new ApproveCampaignCommand(id, _subscriber));

        var recipients = await RecipientsAsync(PushCampaignSources.Campaign, id);
        recipients.Should().Contain(_subscriber);
        recipients.Should().NotContain(_optedOut);
    }

    /// <summary>
    /// Public detay ucu kampanyayı <c>StartDate &lt;= now</c> olmadan göstermiyor → bildirim
    /// gitseydi vatandaş "bulunamadı"ya düşerdi.
    /// </summary>
    [Fact]
    public async Task ACampaignThatHasNotStarted_IsNotAnnounced()
    {
        var id = await CreateCampaignAsync(DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(10), autoApprove: true);

        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().BeEmpty();
    }

    // ── Bildirim listesi: "hedefi yaşayan" süzgeci (11.15c) yeni türleri de kapsar ──

    /// <summary>
    /// 🔴 Bildirim, hedefi artık görünmüyorsa listeden düşer — yoksa dokunan vatandaş
    /// "bulunamadı"ya iner. 11.15c süzgeci yalnız duyuruyu kapsıyordu; yorumu "vefat/etkinlik/
    /// kampanya eklendiği gün dalı yazılmalı" diyordu ve bu tur o gündü. İki yönlü: yayındayken
    /// listede, süresi bitince yok.
    /// </summary>
    [Fact]
    public async Task ACampaignNotification_LeavesTheInbox_WhenTheCampaignEnds()
    {
        var id = await CreateCampaignAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(10), autoApprove: true);

        (await InboxRelatedIdsAsync()).Should().Contain(id, "yayındaki kampanyanın bildirimi görünür");

        await InDbAsync(db => db.Campaigns.Where(c => c.Id == id)
            .ExecuteUpdateAsync(u => u.SetProperty(c => c.EndDate, DateTime.UtcNow.AddMinutes(-1))));

        (await InboxRelatedIdsAsync()).Should().NotContain(id, "süresi biten kampanyanın bildirimi ölü bağlantıdır");
    }

    [Fact]
    public async Task ADeathNotification_LeavesTheInbox_WhenTheNoticeIsDeleted()
    {
        var id = await SendAsync(new CreateDeathNoticeCommand(
            DeathDto(DateTime.UtcNow.AddDays(1)), _subscriber, AutoApprove: true));
        (await InboxRelatedIdsAsync()).Should().Contain(id);

        await InDbAsync(db => db.DeathNotices.Where(d => d.Id == id)
            .ExecuteUpdateAsync(u => u.SetProperty(d => d.DeletedAt, DateTime.UtcNow)));

        (await InboxRelatedIdsAsync()).Should().NotContain(id);
    }

    private async Task<List<Guid>> InboxRelatedIdsAsync()
    {
        var list = await SendAsync(new KadirliApp.Application.Features.Notifications.Queries.GetMyNotifications
            .GetMyNotificationsQuery(_subscriber, Limit: 100));
        return list.Items.Where(n => n.RelatedId != null).Select(n => n.RelatedId!.Value).ToList();
    }

    // ── Veritabanı kilidi ───────────────────────────────────────────────────────

    /// <summary>
    /// 🔴 Kod ön-denetimi yarışı yakalayamaz (iki yönetici aynı anda onaylar) — asıl kilit
    /// kısmi unique indeks. İki yönlü: aynı kaynak+kayıt için ikinci satır <b>reddedilir</b>
    /// AMA duyuru gibi kapsam dışı bir kaynakta ikinci satır <b>meşrudur</b> (§7 madde 37).
    /// </summary>
    [Fact]
    public async Task TheDatabaseRefusesASecondPublicationCampaign_ButNotASecondAnnouncementOne()
    {
        var sourceId = Guid.NewGuid();

        await InsertCampaignAsync(PushCampaignSources.Event, sourceId);
        var duplicate = () => InsertCampaignAsync(PushCampaignSources.Event, sourceId);
        await duplicate.Should().ThrowAsync<DbUpdateException>();

        await InsertCampaignAsync(PushCampaignSources.Announcement, sourceId);
        await InsertCampaignAsync(PushCampaignSources.Announcement, sourceId); // fırlatmaz
    }

    /// <summary>
    /// İndeksin filtresi elle yazılmış bir SQL listesi; koddaki küme
    /// (<see cref="PushCampaignSources.Publication"/>) büyürse indeks onu <b>sessizce</b>
    /// kapsamazdı. Kapsam canlı şemadan (<c>pg_indexes</c>) okunur.
    /// </summary>
    [Fact]
    public async Task TheIndexFilter_CoversExactlyThePublicationSources()
    {
        var definition = await InDbAsync(async db =>
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText =
                "SELECT indexdef FROM pg_indexes WHERE indexname = 'ix_push_campaigns_publication_source_id_unique'";
            await db.Database.OpenConnectionAsync();
            return (string?)await command.ExecuteScalarAsync();
        });

        definition.Should().NotBeNull();
        foreach (var source in PushCampaignSources.Publication)
            definition.Should().Contain($"'{source}'");
        foreach (var other in PushCampaignSources.All.Except(PushCampaignSources.Publication))
            definition.Should().NotContain($"'{other}'");
    }

    // ── Yardımcılar ─────────────────────────────────────────────────────────────

    private static CreateDeathNoticeDto DeathDto(DateTime funeral) => new(
        DeceasedName: $"{Marker} Ahmet Yılmaz",
        PhotoFileId: null,
        FuneralDate: funeral.Date,
        FuneralTime: new TimeSpan(13, 30, 0),
        CemeteryId: null, MosqueId: null, NeighborhoodId: null,
        CondolenceAddress: null, CondolenceLatitude: null, CondolenceLongitude: null);

    private async Task<Guid> CreateEventAsync(DateTime date, bool autoApprove)
    {
        var categoryId = await InDbAsync(async db =>
        {
            var category = await db.EventCategories.FirstOrDefaultAsync();
            if (category is null)
            {
                category = new EventCategory { Name = $"{Marker} kategori", Slug = "claude-pubnotify" };
                db.EventCategories.Add(category);
                await db.SaveChangesAsync();
            }
            return category.Id;
        });
        // Etkinlik bir ilçeye bağlı olmak zorunda (12.4).
        var districtId = await InDbAsync(db => db.Districts.Select(d => d.Id).FirstAsync());

        return await SendAsync(new CreateEventCommand
        {
            Title = $"{Marker} Konser",
            Description = "açıklama",
            CategoryId = categoryId,
            EventDate = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc),
            EventTime = new TimeSpan(20, 0, 0),
            VenueName = "Kültür Merkezi",
            DistrictId = districtId,
            CreatedBy = _subscriber,
            AutoApprove = autoApprove
        });
    }

    private async Task<Guid> CreateCampaignAsync(DateTime start, DateTime end, bool autoApprove)
    {
        var businessId = await InDbAsync(async db =>
        {
            var business = await db.Businesses.FirstOrDefaultAsync(b => b.BusinessName.StartsWith(Marker));
            if (business is null)
            {
                var category = new BusinessCategory { Name = $"{Marker} işletme", Slug = "claude-pubnotify-biz" };
                business = new Business { BusinessName = $"{Marker} Fırın", Category = category };
                db.Businesses.Add(business);
                await db.SaveChangesAsync();
            }
            return business.Id;
        });

        return await SendAsync(new CreateCampaignCommand
        {
            BusinessId = businessId,
            Title = $"{Marker} Ekmek indirimi",
            Description = "açıklama",
            DiscountPercentage = 20,
            StartDate = DateTime.SpecifyKind(start, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(end, DateTimeKind.Utc),
            AutoApprove = autoApprove,
            ApprovedBy = _subscriber
        });
    }

    private async Task<TResult> SendAsync<TResult>(IRequest<TResult> request)
    {
        TResult result = default!;
        await _factory.WithScopeAsync(async sp => result = await sp.GetRequiredService<IMediator>().Send(request));
        return result;
    }

    private Task<List<PushCampaign>> CampaignsForAsync(string source, Guid sourceId) =>
        InDbAsync(db => db.PushCampaigns.AsNoTracking()
            .Where(c => c.Source == source && c.SourceId == sourceId).ToListAsync());

    private async Task<List<Guid>> RecipientsAsync(string source, Guid sourceId)
    {
        var campaigns = await CampaignsForAsync(source, sourceId);
        campaigns.Should().ContainSingle($"{source} yayına çıkınca tek kampanya açılmalı");
        var campaignId = campaigns[0].Id;
        return await InDbAsync(db => db.Notifications.AsNoTracking()
            .Where(n => n.CampaignId == campaignId).Select(n => n.UserId).ToListAsync());
    }

    private Task InsertCampaignAsync(string source, Guid sourceId) => _factory.WithScopeAsync(async sp =>
    {
        var db = sp.GetRequiredService<AppDbContext>();
        db.PushCampaigns.Add(new PushCampaign
        {
            Title = $"{Marker}-raw",
            Body = "gövde",
            TargetType = PushTargetTypes.All,
            Source = source,
            SourceId = sourceId
        });
        await db.SaveChangesAsync();
    });

    private static async Task<Guid> EnsureUserAsync(AppDbContext db, string phone, bool on)
    {
        var user = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Phone == phone);
        if (user is null)
        {
            user = new User { Phone = phone, Role = UserRole.User };
            db.Users.Add(user);
        }

        user.IsActive = true;
        user.IsBanned = false;
        user.DeletedAt = null;
        user.NotificationPreferences = new NotificationPreferences
        {
            Announcements = true,
            News = true,
            Deaths = on,
            Events = on,
            Campaigns = on
        };
        await db.SaveChangesAsync();
        return user.Id;
    }

    private async Task<T> InDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        T result = default!;
        await _factory.WithScopeAsync(async sp => result = await action(sp.GetRequiredService<AppDbContext>()));
        return result;
    }

    private Task CleanAsync() => _factory.WithScopeAsync(async sp =>
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var campaignIds = await db.PushCampaigns
            .Where(c => c.Title.Contains(Marker))
            .Select(c => c.Id).ToListAsync();
        await db.Notifications.Where(n => n.CampaignId != null && campaignIds.Contains(n.CampaignId.Value)).ExecuteDeleteAsync();
        await db.PushCampaigns.Where(c => campaignIds.Contains(c.Id)).ExecuteDeleteAsync();
        await db.DeathNotices.IgnoreQueryFilters().Where(x => x.DeceasedName.StartsWith(Marker)).ExecuteDeleteAsync();
        await db.Events.IgnoreQueryFilters().Where(x => x.Title.StartsWith(Marker)).ExecuteDeleteAsync();
        await db.Campaigns.IgnoreQueryFilters().Where(x => x.Title.StartsWith(Marker)).ExecuteDeleteAsync();
    });
}
