using System.Net;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace KadirliApp.Tests.Integration.AppVersion;

/// <summary>
/// Play 🚀 0 / Y10 — <c>GET /v1/app/version</c> <b>anonimdir</b> ve kontrat şekli sabittir.
/// </summary>
/// <remarks>
/// 🔴 Anonimlik sözleşmenin kendisi: kapı, oturum açılamayacak kadar eski bir sürümde de çalışmalı.
/// Uç bir gün <c>[Authorize]</c> alırsa istemci 401'i "erişilemedi" sayıp <b>fail-open</b> davranır —
/// yani kapı hata vermeden, sessizce <b>hiç çalışmaz</b>.
/// </remarks>
public class AppVersionEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AppVersionEndpointTests(CustomWebApplicationFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task IsAnonymous_AndReturnsBothPlatformsInTheEnvelope()
    {
        var response = await _client.GetAsync("/v1/app/version");

        response.StatusCode.Should().Be(HttpStatusCode.OK, "oturumsuz istek de cevap almalı");
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = doc.RootElement.GetProperty("data");

        foreach (var platform in new[] { "android", "ios" })
        {
            var p = data.GetProperty(platform);
            p.GetProperty("minSupportedBuild").ValueKind.Should().Be(JsonValueKind.Number,
                $"istemci {platform}.minSupportedBuild'i sayı olarak okur");
            p.TryGetProperty("storeUrl", out _).Should().BeTrue();
        }
    }
}
