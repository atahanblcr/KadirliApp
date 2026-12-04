using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Application.Features.Campaigns.Commands;
using KadirliApp.Application.Features.Notifications.Services;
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

    // ── İleri tarihli kampanya BAŞLADIĞINDA (4 Ara 2026 — madde 97'nin bilinen sınırı kapandı) ──

    /// <summary>Türkiye saatiyle öğlen olan, bugünden <paramref name="days"/> gün sonraki an (UTC 09:00).</summary>
    private static DateTime TurkeyNoonIn(int days) =>
        DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(days).AddHours(9), DateTimeKind.Utc);

    private async Task<int> RunStartedCampaignsAsync(DateTime utcNow)
    {
        var result = 0;
        await _factory.WithScopeAsync(async sp =>
            result = await sp.GetRequiredService<IPublicationNotifier>().NotifyStartedCampaignsAsync(utcNow));
        return result;
    }

    /// <summary>
    /// 🔴 Bulgunun kendisi: ileri tarihli kampanya onaylandığında bildirim gitmiyordu (doğru — görünmüyor)
    /// ama başladığında da <b>hiçbir şey</b> gitmiyordu. Kampanya ekseni açık olan kullanıcı o kampanyayı
    /// hiç duymazdı. İki yönlü: başlamadan önceki koşu göndermez, başladıktan sonraki gönderir.
    /// </summary>
    [Fact]
    public async Task AFutureCampaign_IsAnnouncedWhenItStarts()
    {
        var noon = TurkeyNoonIn(3);
        var id = await CreateCampaignAsync(noon.AddHours(-1), noon.AddDays(10), autoApprove: true);
        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().BeEmpty("onay anında henüz başlamamıştı");

        await RunStartedCampaignsAsync(noon.AddHours(-2));
        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().BeEmpty("başlamadan duyurulmaz");

        await RunStartedCampaignsAsync(noon);

        var recipients = await RecipientsAsync(PushCampaignSources.Campaign, id);
        recipients.Should().Contain(_subscriber);
        recipients.Should().NotContain(_optedOut, "Kampanya anahtarını kapatan almaz — tercih ekseni aynı tek sahipten geçer");
    }

    /// <summary>"Bir kez": iş beş dakikada bir koşar; ikinci koşu ikinci push üretmemeli.</summary>
    [Fact]
    public async Task TheStartJob_RunningTwice_AnnouncesOnce()
    {
        var noon = TurkeyNoonIn(4);
        var id = await CreateCampaignAsync(noon.AddHours(-1), noon.AddDays(10), autoApprove: true);

        await RunStartedCampaignsAsync(noon);
        await RunStartedCampaignsAsync(noon.AddMinutes(5));

        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().HaveCount(1);
    }

    /// <summary>
    /// 🔴 Panelin tarih alanı başlangıcı UTC gece yarısına yazar = <b>Türkiye saatiyle 03:00</b>
    /// (veritabanında ölçüldü). Başlangıç anında gönderen iş şehri gece 3'te uyandırırdı. İki yönlü:
    /// 03:05'te göndermez, 09:05'te gönderir.
    /// </summary>
    [Fact]
    public async Task AMidnightStart_WaitsForTheMorning()
    {
        var midnightUtc = DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(5), DateTimeKind.Utc);
        var id = await CreateCampaignAsync(midnightUtc, midnightUtc.AddDays(10), autoApprove: true);

        await RunStartedCampaignsAsync(midnightUtc.AddMinutes(5));      // TR 03:05
        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().BeEmpty("gece 3'te bildirim gönderilmez");

        await RunStartedCampaignsAsync(midnightUtc.AddHours(6).AddMinutes(5)); // TR 09:05
        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().HaveCount(1, "sabah gider");
    }

    /// <summary>
    /// Pencere: başlangıcı 24 saatten eski bir kampanya "yeni" diye duyurulmaz. Özelliğin ilk dağıtımında
    /// haftalardır yayında olan ve hiç bildirimi gitmemiş kampanyalar şehre topluca gitmesin diye.
    /// (Karşı yön — pencere içindekinin gittiği — yukarıdaki testlerde.)
    /// </summary>
    [Fact]
    public async Task ALongRunningCampaign_IsNotAnnouncedLate()
    {
        var noon = TurkeyNoonIn(6);
        var id = await CreateCampaignAsync(noon.AddDays(-2), noon.AddDays(10), autoApprove: true);

        await RunStartedCampaignsAsync(noon);

        (await CampaignsForAsync(PushCampaignSources.Campaign, id)).Should().BeEmpty();
    }

    /// <summary>
    /// Aç kalma: koşu başına en fazla <see cref="PublicationNotifier.StartedCampaignBatch"/> aday alınır.
    /// "Zaten duyuruldu" süzgeci aday sorgusunda değil yalnız gönderimde olsaydı, pencere içindeki
    /// duyurulmuş kampanyalar partiyi her koşuda doldurur ve <b>yeni</b> bir kampanya hiç sıraya giremezdi
    /// — "bir kez" kuralı yine tutardı, yani hiçbir test kırmızıya dönmezdi (bozma turu bunu ölçtü:
    /// süzgeç silinince bu test eklenmeden önce süit yeşil kaldı).
    /// </summary>
    [Fact]
    public async Task AlreadyAnnouncedCampaigns_DoNotStarveANewOne()
    {
        var noon = TurkeyNoonIn(8);
        var first = await CreateCampaignAsync(noon.AddHours(-3), noon.AddDays(10), autoApprove: true);
        await InDbAsync(async db =>
        {
            var businessId = await db.Campaigns.Where(c => c.Id == first).Select(c => c.BusinessId).SingleAsync();
            for (var i = 0; i < PublicationNotifier.StartedCampaignBatch; i++)
            {
                var c = new Campaign
                {
                    Id = Guid.NewGuid(), // kimlik DB'de üretilir; PushCampaign.SourceId için kaydetmeden önce gerekli
                    BusinessId = businessId,
                    Title = $"{Marker} eski {i}",
                    Description = "açıklama",
                    StartDate = noon.AddHours(-3).AddMinutes(i),
                    EndDate = noon.AddDays(10)
                };
                c.Approve(_subscriber, noon.AddHours(-3));
                db.Campaigns.Add(c);
                db.PushCampaigns.Add(new PushCampaign
                {
                    Title = $"{Marker}-duyuruldu",
                    Body = "gövde",
                    TargetType = PushTargetTypes.All,
                    Source = PushCampaignSources.Campaign,
                    SourceId = c.Id
                });
            }
            return await db.SaveChangesAsync();
        });
        var fresh = await CreateCampaignAsync(noon.AddHours(-1), noon.AddDays(10), autoApprove: true);

        await RunStartedCampaignsAsync(noon);

        (await CampaignsForAsync(PushCampaignSources.Campaign, fresh)).Should().HaveCount(1,
            "duyurulmuş kampanyalar partiyi doldurup yenisini aç bırakmamalı");
    }

    /// <summary>Onay bekleyen ya da süresi bitmiş kampanya duyurulmaz — görünürlük kuralı aynı tek sahipte.</summary>
    [Fact]
    public async Task APendingOrEndedCampaign_IsNotAnnounced()
    {
        var noon = TurkeyNoonIn(7);
        var pending = await CreateCampaignAsync(noon.AddHours(-1), noon.AddDays(10), autoApprove: false);
        var ended = await CreateCampaignAsync(noon.AddHours(-3), noon.AddHours(-1), autoApprove: true);

        await RunStartedCampaignsAsync(noon);

        (await CampaignsForAsync(PushCampaignSources.Campaign, pending)).Should().BeEmpty("onaylanmamış kampanya yayında değil");
        (await CampaignsForAsync(PushCampaignSources.Campaign, ended)).Should().BeEmpty("bitmiş kampanyanın sayfası açılmaz");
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
