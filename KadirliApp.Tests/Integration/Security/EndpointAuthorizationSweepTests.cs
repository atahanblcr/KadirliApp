using FluentAssertions;
using KadirliApp.Api.Controllers.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Security;

/// <summary>
/// Faz 11.14 — **Yapısal** yetki denetimi. <see cref="PublicEndpointAuthorizationTests"/> elle
/// yazılmış bir uç listesini deniyor; o liste yeni uç eklendiğinde güncellenmezse boşluk
/// görünmez kalıyor. Buradaki testler ASP.NET'in <see cref="EndpointDataSource"/>'undan
/// **gerçekte kayıtlı tüm uçları** okuyup kuralı topluca uyguluyor → yeni bir controller
/// eklendiğinde test kendiliğinden onu da kapsıyor, kimsenin listeyi güncellemesi gerekmiyor.
///
/// 📌 Kural: <c>/v1/admin/*</c> altındaki HİÇBİR uç anonim erişilebilir olamaz; public
/// yazma uçlarının anonim olanları ise bilinçli ve sayılıdır.
/// </summary>
public class EndpointAuthorizationSweepTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public EndpointAuthorizationSweepTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        // Sunucunun ayağa kalkması (ve uç tablosunun kurulması) için bir istemci oluşturulmalı.
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    private sealed record EndpointInfo(string Route, string Methods, bool AllowsAnonymous, bool HasAuthorize);

    private IReadOnlyList<EndpointInfo> AllEndpoints()
    {
        var source = _factory.Services.GetRequiredService<EndpointDataSource>();
        return source.Endpoints
            .OfType<RouteEndpoint>()
            .Select(e => new EndpointInfo(
                e.RoutePattern.RawText ?? string.Empty,
                string.Join(",", e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? new List<string>()),
                e.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                e.Metadata.GetOrderedMetadata<IAuthorizeData>().Count > 0))
            .ToList();
    }

    [Fact]
    public void EndpointTable_IsDiscoverable_AndNotEmpty()
    {
        // Bu testin kendisi diğerlerinin sessizce "0 uç denetledim" demesini engeller.
        AllEndpoints().Should().HaveCountGreaterThan(50, "uygulama 60+ uç barındırıyor");
    }

    /// <summary>
    /// Yeni bir admin controller'ı <see cref="AdminApiControllerBase"/>'den türemeyi unutur
    /// ya da üstüne <c>[AllowAnonymous]</c> düşerse panel uçları internete açılır.
    /// </summary>
    [Fact]
    public void EveryAdminEndpoint_RequiresAuthorization()
    {
        var adminEndpoints = AllEndpoints()
            .Where(e => e.Route.StartsWith("v1/admin/", StringComparison.OrdinalIgnoreCase))
            .ToList();

        adminEndpoints.Should().NotBeEmpty("panel uçları kayıtlı olmalı");

        var unprotected = adminEndpoints.Where(e => e.AllowsAnonymous || !e.HasAuthorize).ToList();
        unprotected.Should().BeEmpty(
            "her v1/admin/* ucu yetki istemeli; korumasız bulunanlar: {0}",
            string.Join(" | ", unprotected.Select(e => $"{e.Methods} /{e.Route}")));
    }

    /// <summary>
    /// Anonim **yazma** uçları bilinçli bir listedir (10.7 kararı: şikayet bildirimi ve ilan
    /// sayaçları hesap istemez, yoksa kimse bildirmez). Listeye izinsiz yeni bir uç eklenirse
    /// bu test onu yakalar — "yanlışlıkla anonim bıraktım" senaryosu.
    /// </summary>
    [Fact]
    public void AnonymousWriteEndpoints_AreExactlyTheDeliberateOnes()
    {
        var writeMethods = new[] { "POST", "PUT", "PATCH", "DELETE" };

        var anonymousWrites = AllEndpoints()
            .Where(e => e.Route.StartsWith("v1/", StringComparison.OrdinalIgnoreCase))
            .Where(e => writeMethods.Any(m => e.Methods.Contains(m, StringComparison.OrdinalIgnoreCase)))
            .Where(e => e.AllowsAnonymous || !e.HasAuthorize)
            .Select(e => $"{e.Methods} /{e.Route}")
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        var expected = new[]
        {
            "POST /v1/announcements/{id:guid}/click",   // görüntülenme/tıklama sayacı
            "POST /v1/announcements/{id:guid}/view",
            "POST /v1/ads/{id:guid}/track-phone",       // ilan iletişim sayaçları
            "POST /v1/ads/{id:guid}/track-whatsapp",
            // 3 Ara 2026: e-posta + kod ile giriş — login/verify-otp'nin e-posta karşılığı; anonim
            // olması akışın tanımı. Korumalar: bayrak (`Auth:Email:Enabled`, kapalıyken fail-closed),
            // hız sınırı (`auth` / `auth-signup`), adres başına saatlik tavan + 3 hatalı denemede
            // 5 dk blok (telefonla ORTAK çekirdek: RedisOneTimeCodeStore).
            "POST /v1/auth/email/request",
            "POST /v1/auth/email/verify",
            "POST /v1/auth/login",                      // oturum açma akışı
            "POST /v1/auth/refresh",
            "POST /v1/auth/register",
            // Faz 12.7: sosyal giriş. Anonim olması akışın tanımı gereği ZORUNLU — oturum
            // açmak için oturum istenemez (login/verify-otp ile aynı gerekçe).
            // ⚠️ Anonim olması "korumasız" demek DEĞİL: uç `auth` hız sınırına tabi ve
            // gövdedeki jetonun imzası/`iss`/**`aud`**/süresi sunucuda doğrulanıyor
            // (§7 madde 68). Bağlama/çözme uçları (`/v1/users/me/identities`) ise
            // [Authorize] — bağlamanın tek meşru yolu oturum sahibinin kendisidir (madde 69).
            "POST /v1/auth/social",
            "POST /v1/auth/verify-otp",
            "POST /v1/complaints",                      // 10.7: hesapsız şikayet bildirimi
            // Faz 12.1: mobil hata/çökme bildirimi. Anonim olması BİLİNÇLİ — çökme çoğu
            // zaman oturum açılmadan önce olur (açılış ekranı, giriş akışı) ve [Authorize]
            // konsaydı raporlanamayan hatalar tam da en kritik olanlar olurdu.
            // Bedeli spam yüzeyi; karşılığı public-write hız sınırı + gövde tavanları +
            // parmak izi tekilleştirmesi (aynı yalan bin kez gönderilse tabloda tek satır).
            "POST /v1/client-errors"
        }.OrderBy(x => x, StringComparer.Ordinal).ToList();

        anonymousWrites.Should().BeEquivalentTo(expected,
            "anonim yazma uçları sayılı ve bilinçlidir; bu liste değiştiyse karar açıkça verilmiş olmalı");
    }

    /// <summary>
    /// <c>/v1/users/me*</c> uçları oturum sahibinin kendi verisine bakar; anonime açılırsa
    /// kimlik doğrulamasız profil/ilan/favori okuması demek olur.
    /// </summary>
    [Fact]
    public void MeScopedEndpoints_AllRequireAuthorization()
    {
        var meEndpoints = AllEndpoints()
            .Where(e => e.Route.StartsWith("v1/users/me", StringComparison.OrdinalIgnoreCase))
            .ToList();

        meEndpoints.Should().NotBeEmpty();
        meEndpoints.Should().OnlyContain(e => e.HasAuthorize && !e.AllowsAnonymous);
    }

    /// <summary>
    /// Panel controller'larının tamamı ortak tabandan türemeli — taban <c>[Authorize(Policy =
    /// "AdminPanel")]</c> taşıyor. Türemeyen bir sınıf yetki niteliğini elle yazmayı unutabilir.
    /// </summary>
    [Fact]
    public void EveryAdminController_DerivesFromAdminApiControllerBase()
    {
        var controllers = typeof(AdminApiControllerBase).Assembly.GetTypes()
            .Where(t => t.Namespace == "KadirliApp.Api.Controllers.Admin")
            .Where(t => t.IsClass && !t.IsAbstract && t.IsPublic)
            .Where(t => t.Name.EndsWith("Controller", StringComparison.Ordinal))
            .ToList();

        controllers.Should().NotBeEmpty("panel controller'ları bulunmalı — yoksa test hiçbir şey denetlemiyor demektir");

        var offenders = controllers
            .Where(t => !typeof(AdminApiControllerBase).IsAssignableFrom(t))
            .Select(t => t.Name)
            .ToList();

        offenders.Should().BeEmpty(
            "Admin klasöründeki her controller AdminApiControllerBase'den türemeli; türemeyenler: {0}",
            string.Join(", ", offenders));
    }

    /// <summary>
    /// 12.24e — panelin 12.20a kilidinin (<c>TheScaffoldingPages_AreGone</c>) <b>API karşılığı</b>.
    /// API kökü <c>dotnet new</c> iskelesinden kalma <c>"Hello KadirliApp .NET 8 API!"</c> döndürüyordu:
    /// kimliksiz 200 + İngilizce + çatı sürümünü ilan eden bir metin. 12.20 bunu panelde kapatmıştı
    /// ama kilit <b>yalnız Web projesini</b> tarıyordu — aynı ders, ikinci proje.
    /// </summary>
    /// <remarks>
    /// 🔑 Kapsam <b>uç tablosundan türer</b>, elle tutulan bir adres listesinden değil: mobil kontratın
    /// tamamı <c>/v1/*</c> altında yaşar, onun dışındaki her uç bilinçli ve sayılı olmalıdır. Yarın
    /// <c>Program.cs</c>'e yazılan ikinci bir <c>MapGet("/ping", …)</c> da burada kırmızıya düşer.
    /// </remarks>
    [Fact]
    public void EndpointsOutsideV1_AreExactlyTheDeliberateOnes()
    {
        var outside = AllEndpoints()
            .Where(e => !e.Route.StartsWith("v1/", StringComparison.OrdinalIgnoreCase))
            .Select(e => $"{(e.Methods.Length == 0 ? "ANY" : e.Methods)} /{e.Route.TrimStart('/')}")
            .Distinct()
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        var expected = new[]
        {
            "GET /gizlilik",                       // Y8: mağazanın istediği herkese açık gizlilik adresi
            "ANY /health",                         // 9.3: ayrıntılı sağlık (MapHealthChecks metot kısıtı koymaz)
            "ANY /health/live",
            "ANY /health/ready",
            "GET /hesap-silme",                    // Y8: Play'in istediği web üzerinden hesap silme yolu
        }.OrderBy(x => x, StringComparer.Ordinal).ToList();

        outside.Should().BeEquivalentTo(expected,
            "mobil kontrat /v1/* altında yaşar; dışındaki her uç bilinçli olmalı (12.24e: API kökü " +
            "`dotnet new` iskelesinden kalma kimliksiz bir 200 dönüyordu). Bulunanlar: {0}",
            string.Join(" | ", outside));
    }

    /// <summary>
    /// Yapısal iddianın davranış ayağı: kök adres <b>gerçekten</b> bulunamıyor. Yalnız uç tablosuna
    /// bakmak, kökü bir ara katmanın (ör. statik dosya, yönlendirme) cevaplamasını göremezdi.
    /// </summary>
    [Fact]
    public async Task ApiRoot_IsNotServed()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync("/");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound,
            "12.24e: API kökü iskele metniyle kimliksiz 200 dönüyordu");
        (await response.Content.ReadAsStringAsync()).Should().NotContain("Hello");
    }
}
