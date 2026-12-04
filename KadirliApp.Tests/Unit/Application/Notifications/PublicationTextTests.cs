using System.Globalization;
using FluentAssertions;
using KadirliApp.Application.Features.Notifications.Services;
using KadirliApp.Domain.Entities;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.Notifications;

/// <summary>
/// 4 Ara 2026 — yayın bildirimi metni kültürden bağımsız üretilir (API <c>InvariantGlobalization</c> ile koşar;
/// <c>tr-TR</c> araması orada sınıfın statik başlatıcısını patlatıyordu — canlı doğrulamada bulundu). Bu testler
/// elle yazılan biçimin <b>eskisiyle birebir aynı</b> olduğunu, test sürecinin (kültürlü) <c>tr-TR</c>'siyle
/// karşılaştırarak kilitler — ay listesinde bir yazım hatası da burada kırmızıya düşer.
/// </summary>
public class PublicationTextTests
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    [Fact]
    public void DayMonth_MatchesTurkishCulture_ForEveryMonth()
    {
        for (var month = 1; month <= 12; month++)
        {
            var date = new DateTime(2026, month, 4);
            PublicationNotifier.DayMonth(date).Should().Be(date.ToString("d MMMM", Tr), "ay {0}", month);
        }
    }

    [Theory]
    [InlineData(20)]
    [InlineData(12.5)]
    [InlineData(33.333)]
    [InlineData(0.5)]
    public void Number_MatchesTurkishCulture(double value)
    {
        var d = (decimal)value;
        PublicationNotifier.Number(d).Should().Be(d.ToString("0.##", Tr));
    }

    [Fact]
    public void CampaignText_IsTurkish()
    {
        var campaign = new Campaign
        {
            Title = "Ekmek indirimi",
            Description = "x",
            DiscountPercentage = 12.5m,
            EndDate = new DateTime(2026, 12, 4, 0, 0, 0, DateTimeKind.Utc),
            Business = new Business { BusinessName = "Fırın" }
        };

        var (title, body) = PublicationNotifier.CampaignText(campaign);

        title.Should().Be("Yeni kampanya: Ekmek indirimi");
        body.Should().Be("Fırın · %12,5 indirim · 4 Aralık tarihine kadar geçerli");
    }
}
