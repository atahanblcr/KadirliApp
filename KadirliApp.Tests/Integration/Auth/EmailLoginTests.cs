using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Enums;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace KadirliApp.Tests.Integration.Auth;

public class EmailLoginEnabledWebApplicationFactory : CustomWebApplicationFactory
{
    protected override IDictionary<string, string?> ExtraConfiguration => new Dictionary<string, string?>
    {
        ["Auth:Email:Enabled"] = "true",
        // KARAR 1 bileşimi: telefon kapalı — e-posta yolu telefondan BAĞIMSIZ çalışmalı.
        ["Auth:Phone:Enabled"] = "false"
    };
}

public class EmailLoginDisabledWebApplicationFactory : CustomWebApplicationFactory
{
    protected override IDictionary<string, string?> ExtraConfiguration => new Dictionary<string, string?>
    {
        ["Auth:Email:Enabled"] = "false"
    };
}

/// <summary>
/// 3 Ara 2026 — <b>e-posta + kod ile giriş</b> (§7 madde 98). Kod doğrulanınca kimlik
/// Google'la AYNI yoldan (<c>IdentitySignIn</c>) oturuma ya da kayda gider.
/// </summary>
/// <remarks>
/// Testler <c>Otp:DevMode=true</c> ile koşar (kod "123456" ve yanıtta döner — Production'da
/// bu bileşimi guard engeller, <c>ProductionReadinessGuardTests</c>).
/// </remarks>
public class EmailLoginTests : IClassFixture<EmailLoginEnabledWebApplicationFactory>
{
    private readonly EmailLoginEnabledWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public EmailLoginTests(EmailLoginEnabledWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    private static string NewEmail() => $"Kisi.{Guid.NewGuid():N}@Example.com";

    [Fact]
    public async Task NewAddress_CodeThenRegister_CreatesAPhonelessAccountWithAnEmailIdentity()
    {
        var email = NewEmail();

        var request = await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });
        request.StatusCode.Should().Be(HttpStatusCode.OK);

        var socialToken = await VerifyExpectingNewUserAsync(email, "123456");

        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            socialToken,
            username = $"e{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync(),
            age = 30
        });
        register.StatusCode.Should().Be(HttpStatusCode.OK, await register.Content.ReadAsStringAsync());

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var identity = await db.UserIdentities.AsNoTracking()
            .SingleAsync(x => x.Provider == EmailIdentity.Provider && x.ProviderUserId == email.ToLowerInvariant());
        identity.EmailVerified.Should().BeTrue();
        var user = await db.Users.AsNoTracking().SingleAsync(u => u.Id == identity.UserId);
        user.Phone.Should().BeNull("e-posta ile açılan hesabın telefonu yok (KARAR 1)");
    }

    /// <summary>
    /// 🔴 Biçimlendirme tek sahipte: büyük/küçük harf ya da boşluk farkı İKİNCİ bir hesap açmaz.
    /// </summary>
    [Fact]
    public async Task ReturningAddress_InAnotherCase_SignsIntoTheSameAccount()
    {
        var email = NewEmail();
        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });
        var socialToken = await VerifyExpectingNewUserAsync(email, "123456");
        var register = await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            socialToken,
            username = $"e{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync()
        });
        register.EnsureSuccessStatusCode();

        var variant = "  " + email.ToUpperInvariant() + " ";
        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email = variant });
        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email = variant, code = "123456" });

        verify.StatusCode.Should().Be(HttpStatusCode.OK);
        var data = await DataOf(verify);
        data.GetProperty("isNewUser").GetBoolean().Should().BeFalse();
        data.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();

        using var scope = _factory.Services.CreateScope();
        (await scope.ServiceProvider.GetRequiredService<AppDbContext>().UserIdentities
            .CountAsync(x => x.ProviderUserId == email.ToLowerInvariant())).Should().Be(1);
    }

    [Fact]
    public async Task AWrongCode_IsRejected_AndRecordedAsAnEmailChannelFailure()
    {
        var email = NewEmail();
        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });

        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email, code = "000000" });
        verify.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        using var scope = _factory.Services.CreateScope();
        var attempts = await scope.ServiceProvider.GetRequiredService<AppDbContext>().LoginAttempts.AsNoTracking()
            .Where(a => a.Channel == LoginChannels.Email && !a.Succeeded)
            .Select(a => a.FailureReason).ToListAsync();
        attempts.Should().Contain(LoginFailureReasons.BadOtp);
    }

    /// <summary>
    /// 🔴 Kod, istendiği adrese aittir: A için istenen kodla B adına girilemez.
    /// </summary>
    [Fact]
    public async Task ACodeRequestedForOneAddress_DoesNotOpenAnother()
    {
        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email = NewEmail() });

        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email = NewEmail(), code = "123456" });

        verify.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("")]
    [InlineData("adres-degil")]
    [InlineData("a@b")]
    [InlineData("iki@@kisi.com")]
    public async Task AnInvalidAddress_IsAValidationError(string email)
    {
        var response = await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ErrorCodeOf(response)).Should().Be("VALIDATION_ERROR");
    }

    /// <summary>
    /// 🔑 Yasak kontrolü Google'la AYNI tek sahipte (<c>IdentitySignIn</c>) — e-posta yasaklanan
    /// kişiye ikinci bir kapı açmaz.
    /// </summary>
    [Fact]
    public async Task ABannedAccount_CannotSignInByEmail()
    {
        var email = NewEmail();
        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });
        var socialToken = await VerifyExpectingNewUserAsync(email, "123456");
        (await _client.PostAsJsonAsync("/v1/auth/register", new
        {
            socialToken,
            username = $"e{Guid.NewGuid():N}"[..20],
            primaryNeighborhoodId = await NeighborhoodIdAsync()
        })).EnsureSuccessStatusCode();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userId = await db.UserIdentities.Where(x => x.ProviderUserId == email.ToLowerInvariant())
                .Select(x => x.UserId).SingleAsync();
            await db.Users.Where(u => u.Id == userId).ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBanned, true));
        }

        await _client.PostAsJsonAsync("/v1/auth/email/request", new { email });
        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email, code = "123456" });

        verify.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── yardımcılar ──

    private async Task<string> VerifyExpectingNewUserAsync(string email, string code)
    {
        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email, code });
        verify.StatusCode.Should().Be(HttpStatusCode.OK, await verify.Content.ReadAsStringAsync());
        var data = await DataOf(verify);
        data.GetProperty("isNewUser").GetBoolean().Should().BeTrue();
        return data.GetProperty("socialToken").GetString()!;
    }

    private async Task<Guid> NeighborhoodIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>()
            .Neighborhoods.Where(n => n.IsActive).Select(n => n.Id).FirstAsync();
    }

    private static async Task<JsonElement> DataOf(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("data").Clone();
    }

    internal static async Task<string> ErrorCodeOf(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("error").GetProperty("code").GetString()!;
    }
}

/// <summary>Bayrak kapalıyken iki uç da <b>fail-closed</b> (telefon bayrağının aynası).</summary>
public class EmailLoginDisabledTests : IClassFixture<EmailLoginDisabledWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EmailLoginDisabledTests(EmailLoginDisabledWebApplicationFactory factory) =>
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task BothEndpoints_AreClosed_WithAnExplicitCode()
    {
        var request = await _client.PostAsJsonAsync("/v1/auth/email/request", new { email = "a@ornek.com" });
        request.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await EmailLoginTests.ErrorCodeOf(request)).Should().Be("EMAIL_LOGIN_DISABLED");

        var verify = await _client.PostAsJsonAsync("/v1/auth/email/verify", new { email = "a@ornek.com", code = "123456" });
        verify.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await EmailLoginTests.ErrorCodeOf(verify)).Should().Be("EMAIL_LOGIN_DISABLED");
    }
}
