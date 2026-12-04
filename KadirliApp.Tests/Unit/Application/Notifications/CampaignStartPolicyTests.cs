using FluentAssertions;
using KadirliApp.Application.Features.Notifications.Services;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.Notifications;

/// <summary>
/// 4 Ara 2026 — ileri tarihli kampanya başlarken giden bildirimin saf kuralları
/// (<see cref="PublicationNotifier.IsQuietHour"/> · <see cref="PublicationNotifier.StartedCampaignLookback"/>).
/// </summary>
public class CampaignStartPolicyTests
{
    private static DateTime TurkeyTime(int hour, int minute = 0) =>
        // TR = UTC+3 → UTC saat = TR - 3
        new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc).AddHours(hour - 3).AddMinutes(minute);

    [Theory]
    [InlineData(21, 0)]
    [InlineData(23, 59)]
    [InlineData(0, 0)]
    [InlineData(3, 0)]   // panelin tarih alanının ürettiği başlangıç anı (UTC gece yarısı)
    [InlineData(8, 59)]
    public void QuietHours_HoldTheSend(int hour, int minute) =>
        PublicationNotifier.IsQuietHour(TurkeyTime(hour, minute)).Should().BeTrue();

    /// <summary>İki yönlü: "her zaman sessiz" diyen bir gerçekleme de yukarıdaki testi geçerdi.</summary>
    [Theory]
    [InlineData(9, 0)]
    [InlineData(12, 0)]
    [InlineData(20, 59)]
    public void DaytimeHours_Send(int hour, int minute) =>
        PublicationNotifier.IsQuietHour(TurkeyTime(hour, minute)).Should().BeFalse();

    /// <summary>
    /// 🔴 Pencere, sessiz saatlerin en uzun kesintisinden UZUN olmak zorunda: 21:00'de başlayan kampanya
    /// 09:00'a ertelenir (12 saat). Pencere daha kısa olsaydı o kampanya sabah geldiğinde pencereden
    /// düşmüş olurdu ve <b>hiç</b> duyurulmazdı — hata yok, log yok.
    /// </summary>
    [Fact]
    public void TheLookback_OutlastsTheLongestQuietStretch()
    {
        var quietStretch = TimeSpan.FromHours(24 - PublicationNotifier.QuietHoursStart + PublicationNotifier.QuietHoursEnd);

        PublicationNotifier.StartedCampaignLookback.Should().BeGreaterThan(quietStretch);
    }
}
