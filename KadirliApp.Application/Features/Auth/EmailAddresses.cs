using System.Net.Mail;

namespace KadirliApp.Application.Features.Auth;

/// <summary>
/// E-posta adresinin <b>tek biçimlendirme sahibi</b> (saf) — 3 Ara 2026.
/// </summary>
/// <remarks>
/// 🔴 Kod isteği, kod doğrulama ve kimlik satırı <b>aynı</b> biçimi kullanmak zorunda:
/// "Ali@Gmail.com" ile kod isteyip "ali@gmail.com" ile doğrulayan kullanıcı başka bir
/// Redis anahtarına bakar ve <i>"kod hatalı"</i> alır; daha kötüsü, büyük/küçük harf
/// farkıyla aynı kişinin <b>iki ayrı hesabı</b> açılır. Kural: kırp + küçük harf.
/// ⚠️ Gmail'in nokta/artı takma adları bilerek <b>birleştirilmez</b> — sağlayıcıya özgü
/// kural tahmindir ve yanlış tahmin iki kişiyi tek hesaba bağlar.
/// </remarks>
public static class EmailAddresses
{
    public const int MaxLength = 254;

    /// <returns>Biçimlenmiş adres; geçersizse <c>null</c>.</returns>
    public static string? Normalize(string? raw)
    {
        var value = raw?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength) return null;
        if (value.Any(char.IsWhiteSpace)) return null;

        var at = value.IndexOf('@');
        if (at <= 0 || at != value.LastIndexOf('@')) return null;
        var domain = value[(at + 1)..];
        if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.')) return null;

        try
        {
            // MailAddress "Görünen Ad <a@b.c>" biçimini de kabul eder → adres birebir dönmeli.
            return new MailAddress(value).Address == value ? value : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
