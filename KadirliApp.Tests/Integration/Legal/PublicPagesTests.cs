using System.Net;
using FluentAssertions;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Legal;

/// <summary>
/// Y8 (Play Gün 4, 3 Ara 2026) — mağazaların istediği iki herkese açık sayfa
/// (<c>/gizlilik</c> · <c>/hesap-silme</c>).
/// </summary>
/// <remarks>
/// Üç sözleşme: (1) <b>anonim</b> — mağaza incelemecisi ve uygulamayı silmiş vatandaş oturumsuz gelir;
/// (2) metnin tek kaynağı <b>yayındaki sürüm</b> — taslak sızmaz, yayın yoksa dürüst 404;
/// (3) yöneticinin yazdığı gövde temizlenmediği için sayfada <b>hiçbir betik çalışamaz</b> (CSP).
/// </remarks>
public class PublicPagesTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private const string SupportEmail = "destek@kadirli-test.example";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PublicPagesTests(CustomWebApplicationFactory factory)
    {
        _factory = factory.WithWebHostBuilder(b => b.UseSetting("PublicPages:SupportEmail", SupportEmail));
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    public Task InitializeAsync() => CleanAsync();
    public Task DisposeAsync() => CleanAsync();

    private async Task WithDbAsync(Func<AppDbContext, Task> action)
    {
        using var scope = _factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Gizlilik belgesinin kabuğu seed'le açılır (12.16 — metin seed edilmez); sürümleri bu test ekler.</summary>
    private async Task<LegalDocument> PrivacyShellAsync(AppDbContext db)
    {
        var doc = await db.Set<LegalDocument>().FirstOrDefaultAsync(d => d.Type == LegalDocumentTypes.PrivacyPolicy);
        if (doc is null)
        {
            doc = new LegalDocument { Type = LegalDocumentTypes.PrivacyPolicy, Title = "Gizlilik Politikası", IsActive = true };
            db.Add(doc);
            await db.SaveChangesAsync();
        }
        return doc;
    }

    private Task CleanAsync() => WithDbAsync(async db =>
    {
        var ids = await db.Set<LegalDocument>()
            .Where(d => d.Type == LegalDocumentTypes.PrivacyPolicy || d.Type == LegalDocumentTypes.Kvkk)
            .Select(d => d.Id).ToListAsync();
        var versionIds = await db.Set<LegalDocumentVersion>().Where(v => ids.Contains(v.DocumentId)).Select(v => v.Id).ToListAsync();
        await db.Set<UserConsent>().Where(c => versionIds.Contains(c.DocumentVersionId)).ExecuteDeleteAsync();
        await db.Set<LegalDocumentVersion>().Where(v => ids.Contains(v.DocumentId)).ExecuteDeleteAsync();
    });

    private async Task AddVersionAsync(string body, bool publish)
    {
        await WithDbAsync(async db =>
        {
            var doc = await PrivacyShellAsync(db);
            var version = new LegalDocumentVersion
            {
                DocumentId = doc.Id,
                VersionNumber = await db.Set<LegalDocumentVersion>().CountAsync(v => v.DocumentId == doc.Id) + 1,
                Body = body,
                EffectiveFrom = DateTime.UtcNow
            };
            if (publish) version.Publish(Guid.NewGuid(), DateTime.UtcNow);
            db.Add(version);
            await db.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task Privacy_IsAnHonest404_UntilATextIsPublished_AndNeverLeaksADraft()
    {
        await AddVersionAsync("<p>TASLAK-GIZLI-METIN</p>", publish: false);

        var response = await _client.GetAsync("/gizlilik");
        var html = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.NotFound, "boş bir 'gizlilik' sayfası incelemede politika var sanılır");
        html.Should().Contain("henüz yayınlanmadı").And.NotContain("TASLAK-GIZLI-METIN");
    }

    [Fact]
    public async Task Privacy_ServesTheLiveVersion_Anonymously_AsHtml_WithNoScriptAllowed()
    {
        await AddVersionAsync("<p>YAYINDAKI-METIN</p><script>alert(1)</script>", publish: true);

        var response = await _client.GetAsync("/gizlilik");
        var html = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK, "oturumsuz erişilebilmeli (mağaza şartı)");
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/html");
        html.Should().Contain("YAYINDAKI-METIN", "metnin tek kaynağı uygulamadaki yayında sürüm");

        var csp = response.Headers.GetValues("Content-Security-Policy").Single();
        csp.Should().Contain("default-src 'none'").And.NotContain("script-src",
            "gövde yöneticinin HTML'i ve temizlenmiyor — tarayıcıda hiçbir betik çalışmamalı");
    }

    [Fact]
    public async Task AccountDeletion_IsAnonymous_NamesTheApp_AndGivesTheConfiguredChannel()
    {
        var response = await _client.GetAsync("/hesap-silme");
        var html = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        html.Should().Contain(SupportEmail, "Play: uygulamayı kurmadan silme talebi açılabilmeli");
        html.Should().Contain("Ayarlar → Hesabı sil", "uygulama içi yol mobildeki etiketle aynı olmalı");
        html.Should().Contain(KadirliApp.Api.PublicPages.PublicPageHtml.AppName);
        response.Headers.GetValues("Content-Security-Policy").Single().Should().NotContain("script-src");
    }
}
