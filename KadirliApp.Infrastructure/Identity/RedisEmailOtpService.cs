using System.Net;
using KadirliApp.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace KadirliApp.Infrastructure.Identity;

/// <summary>
/// E-posta ile tek kullanımlık kod (3 Ara 2026) — çekirdek telefonla ortak
/// (<see cref="RedisOneTimeCodeStore"/>, önek <c>email_otp</c>), gönderim
/// <see cref="IEmailService"/> ile.
/// </summary>
/// <remarks>
/// ⚠️ Gönderim sağlayıcısı <c>Email:Provider</c>: <c>Dev</c> iken posta gitmez, yalnız log'a
/// yazılır. Production'da e-posta girişi açıkken <c>Dev</c> ya da <c>Otp:DevMode</c> kalırsa
/// guard açılışı durdurur (<c>ProductionReadinessGuard</c>). Gerçek ulaşım için alan adında
/// SPF/DKIM şart — bu bir yapılandırma işidir, kod değil (Progress.md pano).
/// </remarks>
public sealed class RedisEmailOtpService : IEmailOtpService
{
    private readonly RedisOneTimeCodeStore _codes;
    private readonly IEmailService _email;

    public RedisEmailOtpService(IConnectionMultiplexer redis, IEmailService email, IConfiguration cfg)
    {
        _codes = new RedisOneTimeCodeStore(redis, cfg, "email_otp");
        _email = email;
    }

    public async Task<OtpRequestResult> RequestAsync(string email, CancellationToken cancellationToken = default)
    {
        var code = await _codes.IssueAsync(email);

        if (!_codes.DevMode)
        {
            await _email.SendAsync(email, Subject(code), Body(code, _codes.TtlSeconds), cancellationToken);
        }

        return new OtpRequestResult(_codes.TtlSeconds, RedisOneTimeCodeStore.RetryAfterSeconds, _codes.DevMode ? code : null);
    }

    public Task<bool> ValidateAsync(string email, string code) => _codes.ValidateAsync(email, code);

    /// <summary>Konu satırında kod: bildirimden kopyalanabilsin (yaygın ve beklenen kalıp).</summary>
    public static string Subject(string code) => $"Kadirli giriş kodunuz: {code}";

    public static string Body(string code, int ttlSeconds)
    {
        var minutes = Math.Max(1, ttlSeconds / 60);
        var safe = WebUtility.HtmlEncode(code);
        return $"""
            <p>Merhaba,</p>
            <p>Kadirli uygulamasına giriş kodunuz:</p>
            <p style="font-size:28px;font-weight:bold;letter-spacing:6px">{safe}</p>
            <p>Kod {minutes} dakika geçerlidir. Bu isteği siz yapmadıysanız bu e-postayı yok sayabilirsiniz;
            kodu kimseyle paylaşmayın.</p>
            """;
    }
}
