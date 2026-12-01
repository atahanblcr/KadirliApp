using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Security;

/// <summary>
/// Faz 12.24a/B5 — API origin'inin başlıkları ve <c>/uploads</c>'ın <b>ikinci hattı</b>.
/// </summary>
/// <remarks>
/// 🔑 Kullanıcı yüklemelerini servis eden origin <b>API'dir</b>, panel değil; 20 Ağu'da canlı
/// ölçüldüğünde hiçbir güvenlik başlığı taşımıyordu ve klasöre düşmüş bir <c>.html</c> dosyasını
/// <c>text/html</c> + 200 ile veriyordu (depolanmış XSS). Kapı artık böyle bir dosyayı yazmıyor;
/// bu testler kapının <b>arkasındaki</b> hattı ölçer — klasöre başka bir yoldan düşen dosya için.
/// </remarks>
public class ApiSecurityHeadersTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ApiSecurityHeadersTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    private string UploadRoot => _factory.Services.GetRequiredService<IConfiguration>()["FileStorage:UploadDirectory"]!;

    [Theory]
    [InlineData("/v1/announcements")]   // başarılı JSON
    [InlineData("/v1/olmayan-bir-uc")]  // 404
    public async Task EveryResponse_CarriesTheBaselineHeaders(string path)
    {
        var response = await _client.GetAsync(path);

        response.Headers.GetValues("X-Content-Type-Options").Should().ContainSingle().Which.Should().Be("nosniff");
        response.Headers.GetValues("X-Frame-Options").Should().ContainSingle().Which.Should().Be("DENY");
        response.Headers.GetValues("Referrer-Policy").Should().ContainSingle().Which.Should().Be("no-referrer");
    }

    [Fact]
    public async Task ANonImageThatLandedInUploads_IsNotServed()
    {
        var name = $"kalinti-{Guid.NewGuid():N}.html";
        await File.WriteAllTextAsync(Path.Combine(UploadRoot, name), "<script>alert(1)</script>");
        try
        {
            var response = await _client.GetAsync($"/uploads/{name}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound,
                "görsel olmayan uzantı servis edilmemeli — eskiden text/html + 200 dönüyordu");
        }
        finally
        {
            File.Delete(Path.Combine(UploadRoot, name));
        }
    }

    /// <summary>İkinci yön: görsel hâlâ servis ediliyor (yoksa "hiçbir şeyi servis etme" de yeşil kalırdı).</summary>
    [Fact]
    public async Task AnImage_IsStillServed_WithNosniffAndASandboxedCsp()
    {
        var name = $"gorsel-{Guid.NewGuid():N}.png";
        await File.WriteAllBytesAsync(Path.Combine(UploadRoot, name), new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        try
        {
            var response = await _client.GetAsync($"/uploads/{name}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Headers.ContentType!.MediaType.Should().Be("image/png");
            response.Headers.GetValues("X-Content-Type-Options").Should().Contain("nosniff");
            string.Join(";", response.Headers.GetValues("Content-Security-Policy")).Should().Contain("sandbox");
        }
        finally
        {
            File.Delete(Path.Combine(UploadRoot, name));
        }
    }
}
