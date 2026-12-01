using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Infrastructure.Persistence;
using KadirliApp.Tests.Unit.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Auth;

/// <summary>
/// Telefon girişi KAPALI, sosyal giriş AÇIK — KARAR 1'in üretim bileşimi.
/// </summary>
public class PhoneDisabledWebApplicationFactory : SocialLoginWebApplicationFactory
{
    protected override IDictionary<string, string?> ExtraConfiguration =>
        new Dictionary<string, string?>(base.ExtraConfiguration) { ["Auth:Phone:Enabled"] = "false" };
}

/// <summary>
/// 🔴 Play 🚀 0 / Y18 — <b>§7 madde 70 BİLEREK TERSİNE DÖNDÜ</b> (KARAR 1, 1 Ara 2026).
/// </summary>
/// <remarks>
/// <para>
/// 12.7'nin değişmezi <i>"sosyal giriş telefonu atlamaz, kayıt iki jeton ister"</i> idi. Kullanıcı kararıyla
/// SMS'li giriş kapandı; yeni değişmez <b>iki yönlüdür</b>:
/// </para>
/// <list type="number">
///   <item><b>Bayrak kapalıyken telefon yolu KAPALI</b> — login · verify-otp · telefon jetonuyla register
///         açık bir kodla (<c>PHONE_LOGIN_DISABLED</c>) reddedilir. Kayıt kapısı şart: bayraktan önce alınmış
///         bir telefon jetonu arka kapı olmasın.</item>
///   <item><b>Sosyal kayıt telefonsuz ÇALIŞIR</b> — kullanıcı <c>phone = NULL</c> ile açılır, kimlik bağlanır,
///         ikinci giriş tek dokunuştur, profil telefonu <c>null</c> döndürür.</item>
/// </list>
/// Yalnız (1) iddia edilseydi "kimseyi kaydetme" gerçeklemesi de yeşil kalırdı; yalnız (2) iddia edilseydi
/// bayrağın hiç çalışmaması fark edilmezdi.
/// </remarks>
public class PhonelessRegistrationTests : IClassFixture<PhoneDisabledWebApplicationFactory>
{
    private readonly PhoneDisabledWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PhonelessRegistrationTests(PhoneDisabledWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    private async Task<Guid> NeighborhoodIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .Neighborhoods.Where(n => n.IsActive).Select(n => n.Id).FirstAsync();
    }

    private static async Task<string> ErrorCodeOf(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("error").GetProperty("code").GetString()!;
    }

    // ─────────────── yön 1: telefon yolu kapalı ───────────────

    [Fact]
    public async Task PhoneLogin_IsClosed_WithAnExplicitCode()
    {
        var login = await _client.PostAsJsonAsync("/v1/auth/login", new { phone = "+905001112233" });
        login.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorCodeOf(login)).Should().Be("PHONE_LOGIN_DISABLED");

        var verify = await _client.PostAsJsonAsync("/v1/auth/verify-otp", new { phone = "+905001112233", otp = "123456" });
        verify.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorCodeOf(verify)).Should().Be("PHONE_LOGIN_DISABLED");
    }

    /// <summary>Bayraktan ÖNCE alınmış geçerli bir telefon jetonu kayıttan arka kapı olamaz.</summary>
    [Fact]
    public async Task AValidPhoneTempToken_CannotRegister_WhileTheFlagIsOff()
    {
        string tempToken;
        using (var scope = _factory.Services.CreateScope())
            tempToken = scope.ServiceProvider.GetRequiredService<IJwtProvider>().GenerateTempToken("+905001112244");

        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            tempToken,
            username = $"k{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync(),
            age = 30
        });

        register.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorCodeOf(register)).Should().Be("PHONE_LOGIN_DISABLED");
    }

    [Fact]
    public async Task RegisterWithNoCarrierAtAll_IsUnauthorized()
    {
        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            username = $"k{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync(),
            age = 30
        });

        register.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ─────────────── yön 2: sosyal kayıt telefonsuz çalışır ───────────────

    [Fact]
    public async Task SocialRegistration_WorksWithoutAPhone_EndToEnd()
    {
        var sub = $"google-sub-{Guid.NewGuid():N}";
        var social = await _client.PostAsJsonAsync("/v1/auth/social",
            new { provider = "google", idToken = SocialTokenTestKit.MintToken(subject: sub) });
        social.StatusCode.Should().Be(HttpStatusCode.OK);
        using var socialDoc = JsonDocument.Parse(await social.Content.ReadAsStringAsync());
        var socialToken = socialDoc.RootElement.GetProperty("data").GetProperty("socialToken").GetString()!;

        var username = $"g{Guid.NewGuid():N}"[..20];
        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            username,
            primaryNeighborhoodId = await NeighborhoodIdAsync(),
            age = 30,
            socialToken
        });
        register.StatusCode.Should().Be(HttpStatusCode.OK, await register.Content.ReadAsStringAsync());
        using var regDoc = JsonDocument.Parse(await register.Content.ReadAsStringAsync());
        var access = regDoc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()!;

        // Jetonda `phone` claim'i HİÇ yok (boş dizgi değil).
        var payload = access.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using (var claims = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload))))
            claims.RootElement.TryGetProperty("phone", out _).Should().BeFalse();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var user = await db.Users.SingleAsync(u => u.Username == username);
            user.Phone.Should().BeNull("hesap Google kimliğine dayanıyor, telefona değil (KARAR 1)");
            (await db.UserIdentities.AnyAsync(i => i.ProviderUserId == sub && i.UserId == user.Id))
                .Should().BeTrue("kimlik kullanıcıyla aynı işlemde bağlanmalı");
        }

        // Profil telefonu null döndürür (alan kontratta kalır — §5).
        var me = new HttpRequestMessage(HttpMethod.Get, "/v1/users/me");
        me.Headers.Authorization = new AuthenticationHeaderValue("Bearer", access);
        var meResponse = await _client.SendAsync(me);
        meResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        using var meDoc = JsonDocument.Parse(await meResponse.Content.ReadAsStringAsync());
        meDoc.RootElement.GetProperty("data").GetProperty("phone").ValueKind.Should().Be(JsonValueKind.Null);

        // İkinci giriş tek dokunuş.
        var second = await _client.PostAsJsonAsync("/v1/auth/social",
            new { provider = "google", idToken = SocialTokenTestKit.MintToken(subject: sub) });
        using var secondDoc = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
        secondDoc.RootElement.GetProperty("data").GetProperty("isNewUser").GetBoolean().Should().BeFalse();
    }

    /// <summary>
    /// 🔴 Y18'in plan dışı bulgusu — telefonsuz hesabın <b>son giriş yolu çözülemez</b>. 12.7'de son bağ
    /// serbestçe çözülüyordu çünkü telefon çıpaydı; artık çözülseydi hesap kalıcı olarak kilitlenirdi.
    /// (İkinci yön — telefonu olan kullanıcı son bağını hâlâ çözebilir — <c>SocialLoginTests</c>'in
    /// link/unlink testinde: o kullanıcı telefonla açılıyor.)
    /// </summary>
    [Fact]
    public async Task APhonelessUser_CannotUnlinkTheirLastLoginMethod()
    {
        var sub = $"google-sub-{Guid.NewGuid():N}";
        var social = await _client.PostAsJsonAsync("/v1/auth/social",
            new { provider = "google", idToken = SocialTokenTestKit.MintToken(subject: sub) });
        using var socialDoc = JsonDocument.Parse(await social.Content.ReadAsStringAsync());
        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            username = $"u{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync(),
            age = 30,
            socialToken = socialDoc.RootElement.GetProperty("data").GetProperty("socialToken").GetString()
        });
        using var regDoc = JsonDocument.Parse(await register.Content.ReadAsStringAsync());
        var access = regDoc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()!;

        var unlink = new HttpRequestMessage(HttpMethod.Delete, "/v1/users/me/identities/google");
        unlink.Headers.Authorization = new AuthenticationHeaderValue("Bearer", access);
        var response = await _client.SendAsync(unlink);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict, "son giriş yolu kaldırılırsa hesap kilitlenirdi");
        using var scope = _factory.Services.CreateScope();
        (await scope.ServiceProvider.GetRequiredService<AppDbContext>().UserIdentities.AnyAsync(i => i.ProviderUserId == sub))
            .Should().BeTrue("bağ yerinde kalmalı");
    }

    /// <summary>
    /// 🐛 İki telefonsuz kullanıcı yan yana var olabilmeli: <c>users.phone</c> benzersiz indeksi NULL'u
    /// çoğul kabul eder ama <c>""</c>'yi kabul etmez — biri boş dizgi yazsaydı ikinci kayıt 500 olurdu.
    /// </summary>
    [Fact]
    public async Task TwoPhonelessUsers_CanCoexist()
    {
        for (var i = 0; i < 2; i++)
        {
            var social = await _client.PostAsJsonAsync("/v1/auth/social",
                new { provider = "google", idToken = SocialTokenTestKit.MintToken(subject: $"google-sub-{Guid.NewGuid():N}") });
            using var doc = JsonDocument.Parse(await social.Content.ReadAsStringAsync());
            var register = await _client.PostAsJsonAsync("/v1/auth/register", new
            {
                username = $"t{Guid.NewGuid():N}"[..20],
                primaryNeighborhoodId = await NeighborhoodIdAsync(),
                age = 30,
                socialToken = doc.RootElement.GetProperty("data").GetProperty("socialToken").GetString()
            });
            register.StatusCode.Should().Be(HttpStatusCode.OK, await register.Content.ReadAsStringAsync());
        }
    }
}
