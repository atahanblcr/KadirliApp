using System.Threading;
using System.Threading.Tasks;

namespace KadirliApp.Application.Common.Interfaces;

/// <summary>
/// E-posta ile tek kullanımlık kod (3 Ara 2026). Telefon OTP'siyle <b>aynı çekirdeği</b>
/// kullanır (<c>Infrastructure/Identity/RedisOneTimeCodeStore</c>): deneme sınırı, blok,
/// saatlik tavan ve zamanlama-güvenli karşılaştırma iki kanalda ayrışamaz.
/// </summary>
public interface IEmailOtpService
{
    /// <param name="email">Biçimlenmiş adres (<c>EmailAddresses.Normalize</c>).</param>
    Task<OtpRequestResult> RequestAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ValidateAsync(string email, string code);
}
