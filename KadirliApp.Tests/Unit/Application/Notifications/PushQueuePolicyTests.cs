using System;
using FluentAssertions;
using KadirliApp.Application.Features.Notifications;
using KadirliApp.Domain.Entities;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.Notifications;

/// <summary>
/// 12.24c — push kuyruğunun sırası, tavanı ve tahmini (§7 madde 101, saf ayak).
/// </summary>
public class PushQueuePolicyTests
{
    [Fact]
    public void PowerOutage_IsUrgent_AndNothingElseIs()
    {
        PushQueuePolicy.IsUrgent(PushCampaignSources.PowerOutage).Should().BeTrue(
            "kesinti bildirimi zamana bağlıdır; rutin duyurunun arkasında 40 dk beklerse işe yaramaz");

        foreach (var source in PushCampaignSources.All)
        {
            if (source == PushCampaignSources.PowerOutage) continue;
            PushQueuePolicy.IsUrgent(source).Should().BeFalse(
                $"'{source}' acil değil — her şey acil olursa hiçbir şey acil değildir");
        }

        PushQueuePolicy.IsUrgent(null).Should().BeFalse("kampanyasız (12.2b öncesi) satır sıradan gider");
    }

    /// <summary>
    /// 🔴 Tavanın iki yönü: şehrin tamamı (~20.000) TEK koşuda bitmeli (12.24c öncesi 40 dk) ve
    /// koşu bir sonraki dakikalık tetiklemeden ÖNCE bitmeli (yoksa Hangfire'ın eşzamanlılık
    /// kilidi bekleyen koşuyu zaman aşımında hata sayar).
    /// </summary>
    [Fact]
    public void Default_DrainsTheCityInOneRun_AndFitsInsideTheMinute()
    {
        var p = PushQueuePolicy.Default;

        p.BatchSize.Should().Be(500, "FCM SendEachAsync tek çağrıda en fazla 500 mesaj alır");
        p.PerMinuteCapacity.Should().BeGreaterThanOrEqualTo(20_000);
        p.EstimatedDrainMinutes(20_000).Should().Be(1);
        p.RunTimeBudget.Should().BeLessThan(TimeSpan.FromMinutes(1), "iş Cron.Minutely ile tetikleniyor");
        p.RunTimeBudget.Should().BeGreaterThan(TimeSpan.Zero);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(1000, 1)]
    [InlineData(1001, 2)]
    [InlineData(5000, 5)]
    public void EstimatedDrainMinutes_RoundsUp(int pending, int minutes)
        => new PushQueuePolicy(500, 2, TimeSpan.FromSeconds(30)).EstimatedDrainMinutes(pending).Should().Be(minutes);

    /// <summary>İki yönlü: duran kuyruk "duruyor" der, ilerleyen kuyruk demez.</summary>
    [Fact]
    public void IsStalled_OnlyWhenOldestRowOutlivesEstimatePlusGrace()
    {
        var p = new PushQueuePolicy(500, 2, TimeSpan.FromSeconds(30)); // dakikada 1000
        var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

        // 3000 bekleyen → tahmin 3 dk + 5 dk pay = 8 dk
        p.IsStalled(now.AddMinutes(-7), now, 3000).Should().BeFalse("tahmin + pay içinde");
        p.IsStalled(now.AddMinutes(-9), now, 3000).Should().BeTrue("8 dakikayı aştı — iş ilerlemiyor");

        p.IsStalled(now.AddHours(-5), now, 0).Should().BeFalse("boş kuyruk durmuş sayılmaz");
        p.IsStalled(null, now, 10).Should().BeFalse();
    }
}
