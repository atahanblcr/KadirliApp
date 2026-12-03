using System.Security.Cryptography;
using System.Text;
using KadirliApp.Application.Common.Exceptions;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace KadirliApp.Infrastructure.Identity;

/// <summary>
/// Tek kullanımlık kodun <b>tek çekirdeği</b> — telefon OTP'si (<see cref="RedisOtpService"/>)
/// ve e-posta kodu (<see cref="RedisEmailOtpService"/>) bunu kullanır (3 Ara 2026'da
/// <c>RedisOtpService</c>'ten çıkarıldı).
/// </summary>
/// <remarks>
/// 🔴 Neden ortak: deneme sınırı, 5 dk blok, saatlik istek tavanı ve zamanlama-güvenli
/// karşılaştırma birer <b>güvenlik kuralı</b>. İki kanal iki kopya tutsaydı birine yapılan
/// düzeltme öbüründe sessizce eksik kalırdı (12.24a'nın "koruma bir çağıranda yaşıyordu"
/// dersi). Kanallar yalnız anahtar <b>önekiyle</b> ayrışır (<c>otp:</c> · <c>email_otp:</c>):
/// aynı dize iki kanalda farklı bir kimliktir.
/// Ayarlar ortak (<c>Otp:*</c>); <c>Otp:DevMode</c> sabit kod "123456" üretir ve
/// <b>gönderim yapılmaz</b> — Production'da açık kalırsa guard açılışı durdurur.
/// </remarks>
public sealed class RedisOneTimeCodeStore
{
    private static readonly TimeSpan BlockDuration = TimeSpan.FromMinutes(5);
    public const int RetryAfterSeconds = 60;

    private readonly IConnectionMultiplexer _redis;
    private readonly string _prefix;

    public RedisOneTimeCodeStore(IConnectionMultiplexer redis, IConfiguration cfg, string prefix)
    {
        _redis = redis;
        _prefix = prefix;
        DevMode = cfg.GetValue("Otp:DevMode", false);
        TtlSeconds = cfg.GetValue("Otp:TtlSeconds", 300);
        MaxAttempts = cfg.GetValue("Otp:MaxAttempts", 3);
        RateLimitPerHour = cfg.GetValue("Otp:RateLimitPerHour", 10);
    }

    public bool DevMode { get; }
    public int TtlSeconds { get; }
    public int MaxAttempts { get; }
    public int RateLimitPerHour { get; }

    /// <summary>Kod üretir ve saklar; göndermek çağıranın işi (SMS / e-posta).</summary>
    public async Task<string> IssueAsync(string subject)
    {
        var db = _redis.GetDatabase();
        if (await db.KeyExistsAsync($"{_prefix}_block:{subject}"))
            throw new RateLimitedException("Çok fazla hatalı deneme. Lütfen 5 dakika sonra tekrar deneyin.");

        var countKey = $"{_prefix}_count:{subject}";
        var count = await db.StringIncrementAsync(countKey);
        if (count == 1)
            await db.KeyExpireAsync(countKey, TimeSpan.FromHours(1));
        if (count > RateLimitPerHour)
            throw new RateLimitedException("Çok fazla kod isteği. Lütfen daha sonra tekrar deneyin.");

        // Masterclass 12.2: Otp:DevMode=true iken sabit kod — gerçek gönderim olmadan test için.
        var code = DevMode ? "123456" : RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        await db.StringSetAsync($"{_prefix}:{subject}", code, TimeSpan.FromSeconds(TtlSeconds));
        return code;
    }

    public async Task<bool> ValidateAsync(string subject, string code)
    {
        var db = _redis.GetDatabase();
        if (await db.KeyExistsAsync($"{_prefix}_block:{subject}"))
            throw new RateLimitedException("Çok fazla hatalı deneme. Lütfen 5 dakika sonra tekrar deneyin.");

        var key = $"{_prefix}:{subject}";
        var attemptsKey = $"{_prefix}_attempts:{subject}";

        var stored = await db.StringGetAsync(key);
        if (stored.IsNullOrEmpty)
            return false;

        // Kod başına MaxAttempts hatalı deneme hakkı; aşımda özne 5 dk bloklanır (brute-force koruması).
        var attempts = await db.StringIncrementAsync(attemptsKey);
        if (attempts == 1)
            await db.KeyExpireAsync(attemptsKey, TimeSpan.FromSeconds(TtlSeconds));

        if (attempts > MaxAttempts)
        {
            await db.StringSetAsync($"{_prefix}_block:{subject}", "1", BlockDuration);
            await db.KeyDeleteAsync(new RedisKey[] { key, attemptsKey });
            throw new RateLimitedException("Çok fazla hatalı deneme. Lütfen 5 dakika sonra tekrar deneyin.");
        }

        // Timing-safe karşılaştırma (crypto.timingSafeEqual karşılığı)
        var valid = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(stored.ToString()), Encoding.UTF8.GetBytes(code));
        if (!valid)
            return false;

        await db.KeyDeleteAsync(new RedisKey[] { key, attemptsKey });
        return true;
    }
}
