using System.Net;
using System.Text;
using FluentAssertions;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Panel;

/// <summary>
/// 🔴 Faz 12.24a — panelin <b>gerçek</b> formundan dosya yükleme kapısı (davranış ayağı).
/// </summary>
/// <remarks>
/// <para>
/// 12.24'e kadar panel, API'nin <c>FilesController</c>'ındaki korumayı <b>tekrarlamıyordu</b>:
/// istemcinin dosya adı ham geçiyor, tür denetlenmiyor, boyut tavanı yoktu. Kapı artık diske
/// yazmanın tek sahibinde; bu test panelin o kapıdan <b>gerçekten</b> geçtiğini uçtan uca ölçer.
/// </para>
/// <para>
/// ⚠️ <b>İki yönlü:</b> kötü dosya reddedilir <i>ve</i> iyi görsel kabul edilir. Ayrıca reddin
/// <b>sessiz olmadığı</b> da iddia edilir: yönetici formun sayfasına Türkçe bir sebeple döner
/// (eskiden traversal adı 500'e, HTML dosyası ise <b>başarı</b> mesajına düşüyordu).
/// </para>
/// </remarks>
[Collection(PanelCollection.Name)]
public class PanelUploadSecurityTests : IAsyncLifetime
{
    private readonly WebPanelApplicationFactory _factory;
    private readonly string _marker = "UploadSec-" + Guid.NewGuid().ToString("N")[..8];

    private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13 };

    public PanelUploadSecurityTests(WebPanelApplicationFactory factory) => _factory = factory;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await _factory.WithScopeAsync(async sp =>
        {
            var db = sp.GetRequiredService<AppDbContext>();
            await db.Places.IgnoreQueryFilters().Where(p => p.Name.Contains(_marker)).ExecuteDeleteAsync();
        });
    }

    private string UploadRoot => Path.GetFullPath(_factory.Services.GetRequiredService<IConfiguration>()["FileStorage:UploadDirectory"]!);

    private async Task<HttpResponseMessage> PostPlaceAsync(HttpClient client, string name, byte[] content, string fileName, string contentType)
    {
        var token = await client.GetAntiforgeryTokenAsync("/PlacesAdmin/Create");
        Guid categoryId = default;
        await _factory.WithScopeAsync(async sp =>
            categoryId = await sp.GetRequiredService<AppDbContext>().PlaceCategories.Select(c => c.Id).FirstAsync());

        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

        using var form = new MultipartFormDataContent
        {
            { new StringContent(token), "__RequestVerificationToken" },
            { new StringContent(name), "Name" },
            { new StringContent(categoryId.ToString()), "CategoryId" },
            { file, "CoverImage", fileName }
        };
        return await client.PostAsync("/PlacesAdmin/Create", form);
    }

    [Fact]
    public async Task ATraversalNamedNonImage_IsRejected_NothingIsWritten_AndTheReasonIsShown()
    {
        var client = await _factory.SuperAdminAsync();
        var fileMarker = "kanit" + Guid.NewGuid().ToString("N")[..6];
        var before = Directory.GetFiles(UploadRoot).Length;

        var response = await PostPlaceAsync(client, _marker + " kötü",
            Encoding.UTF8.GetBytes("<html><script>alert(1)</script></html>"),
            $"../../{fileMarker}.html", "text/html");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect, "ret formun sayfasına döner — 500 değil");
        response.Headers.Location!.ToString().Should().Contain("/PlacesAdmin/Create");

        Directory.GetFiles(Path.GetDirectoryName(UploadRoot)!, $"*{fileMarker}*", SearchOption.AllDirectories)
            .Should().BeEmpty("yükleme kökünün dışına (ya da içine) tek bayt yazılmamalı");
        Directory.GetFiles(UploadRoot).Length.Should().Be(before);

        (await QueryPlaceCount(_marker + " kötü")).Should().Be(0, "reddedilen yüklemeyle kayıt da oluşmamalı");

        var page = await (await client.GetAsync(response.Headers.Location)).ReadDecodedBodyAsync();
        page.Should().Contain("Yalnızca JPEG, PNG, WebP veya GIF", "ret sessiz olmamalı — sebep ekranda yazmalı");
    }

    [Fact]
    public async Task ARealImage_IsAccepted_InsideTheRoot_WithItsDetectedExtension()
    {
        var client = await _factory.SuperAdminAsync();

        var response = await PostPlaceAsync(client, _marker + " iyi", Png, "../kapak.html", "text/html");

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("/PlacesAdmin", "başarılı kayıt listeye döner");
        response.Headers.Location!.ToString().Should().NotContain("Create");

        string? storagePath = null;
        string? mime = null;
        await _factory.WithScopeAsync(async sp =>
        {
            var db = sp.GetRequiredService<AppDbContext>();
            var place = await db.Places.FirstAsync(p => p.Name == _marker + " iyi");
            place.CoverImageId.Should().NotBeNull("iyi görsel kayda bağlanmalı");
            var f = await db.Files.FirstAsync(x => x.Id == place.CoverImageId);
            storagePath = f.StoragePath;
            mime = f.MimeType;
        });

        storagePath.Should().StartWith("/uploads/").And.EndWith(".png").And.NotContain("..");
        mime.Should().Be("image/png", "kaydedilen tür istemcinin beyanı (text/html) değil, tespit edilendir");
        File.Exists(Path.Combine(UploadRoot, Path.GetFileName(storagePath!))).Should().BeTrue();
    }

    private async Task<int> QueryPlaceCount(string name)
    {
        var count = 0;
        await _factory.WithScopeAsync(async sp =>
            count = await sp.GetRequiredService<AppDbContext>().Places.IgnoreQueryFilters().CountAsync(p => p.Name == name));
        return count;
    }
}
