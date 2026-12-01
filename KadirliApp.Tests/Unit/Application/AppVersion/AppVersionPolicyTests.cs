using FluentAssertions;
using KadirliApp.Application.Features.AppVersion;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.AppVersion;

/// <summary>Play 🚀 0 / Y10 — zorunlu güncelleme politikasının sunucu ayağı (saf).</summary>
public class AppVersionPolicyTests
{
    private static Task<AppVersionPolicyDto> Run(Dictionary<string, string?> values) =>
        new GetAppVersionPolicyQueryHandler(new ConfigurationBuilder().AddInMemoryCollection(values).Build())
            .Handle(new GetAppVersionPolicyQuery(), CancellationToken.None);

    [Fact]
    public async Task NothingConfigured_BlocksNobody()
    {
        var policy = await Run(new());

        policy.Android.MinSupportedBuild.Should().Be(0, "yapılandırma yoksa kapı KAPALI olmalı — yoksa herkes kilitlenir");
        policy.Ios.MinSupportedBuild.Should().Be(0);
        policy.Android.StoreUrl.Should().BeNull();
    }

    [Fact]
    public async Task ConfiguredValues_AreReturnedPerPlatform()
    {
        var policy = await Run(new()
        {
            ["AppVersion:Android:MinSupportedBuild"] = "7",
            ["AppVersion:Android:StoreUrl"] = "https://play.google.com/store/apps/details?id=app.kadirli",
            ["AppVersion:Ios:MinSupportedBuild"] = "3",
        });

        policy.Android.MinSupportedBuild.Should().Be(7);
        policy.Android.StoreUrl.Should().Contain("app.kadirli");
        policy.Ios.MinSupportedBuild.Should().Be(3, "platformlar birbirinden bağımsız");
        policy.Ios.StoreUrl.Should().BeNull("boş adres null döner — istemci butonu çizmez");
    }

    [Theory]
    [InlineData("-5")]
    [InlineData("abc")]
    public async Task AnInvalidValue_NeverBlocks(string raw)
        => (await Run(new() { ["AppVersion:Android:MinSupportedBuild"] = raw })).Android.MinSupportedBuild.Should().Be(0);
}
