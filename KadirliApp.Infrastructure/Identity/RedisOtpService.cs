using KadirliApp.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace KadirliApp.Infrastructure.Identity;

/// <summary>
/// auth.service.ts'teki OTP akışının karşılığı (Masterclass 12.2): kod Redis'te "otp:{phone}"
/// anahtarında TTL ile saklanır; saatlik istek limiti "otp_count:{phone}", hatalı deneme sayacı
/// "otp_attempts:{phone}", MaxAttempts aşımında 5 dakikalık blok "otp_block:{phone}".
/// Faz 9.2: OTP artık yanıtta dönmez — DevMode değilse ISmsService ile gönderilir
/// (aktif sağlayıcı config "Sms:Provider" ile seçilir; bugün Dev → log).
/// </summary>
public sealed class RedisOtpService : IOtpService
{
    private readonly RedisOneTimeCodeStore _codes;
    private readonly ISmsService _sms;

    public RedisOtpService(IConnectionMultiplexer redis, ISmsService sms, IConfiguration cfg)
    {
        // 3 Ara 2026: kural çekirdeği RedisOneTimeCodeStore'a taşındı (e-posta koduyla ortak);
        // anahtarlar birebir aynı ("otp:{phone}", "otp_count:…", "otp_attempts:…", "otp_block:…").
        _codes = new RedisOneTimeCodeStore(redis, cfg, "otp");
        _sms = sms;
    }

    public async Task<OtpRequestResult> RequestAsync(string phone, CancellationToken cancellationToken = default)
    {
        var otp = await _codes.IssueAsync(phone);

        if (!_codes.DevMode)
            await _sms.SendAsync(phone, $"KadirliApp doğrulama kodunuz: {otp}", cancellationToken);

        return new OtpRequestResult(_codes.TtlSeconds, RedisOneTimeCodeStore.RetryAfterSeconds, _codes.DevMode ? otp : null);
    }

    public Task<bool> ValidateAsync(string phone, string otp) => _codes.ValidateAsync(phone, otp);
}
