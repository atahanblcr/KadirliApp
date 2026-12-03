namespace KadirliApp.Application.Features.Auth;

/// <summary>
/// E-posta + kod ile giriş bayrağı (3 Ara 2026) — <c>Auth:Email:Enabled</c>.
/// </summary>
/// <remarks>
/// 🔑 Varsayılan <b>kapalı</b> (telefon bayrağının aynası): e-postanın gerçekten ulaşması
/// alan adına (SPF/DKIM) ve gerçek bir SMTP'ye bağlı; o gün gelene kadar üretimde açılmaz.
/// Kapalıyken iki uç da <b>fail-closed</b> (<see cref="DisabledCode"/>) — kayıt dahil.
/// Değer DI kaydında değil <b>çözülme anında</b> okunur (12.7 dersi: testten ezilebilsin).
/// </remarks>
public sealed class EmailLoginSettings
{
    public const string ConfigKey = "Auth:Email:Enabled";

    public bool Enabled { get; init; }

    public const string DisabledCode = "EMAIL_LOGIN_DISABLED";

    public const string DisabledMessage =
        "E-posta ile giriş şu anda kapalıdır. Lütfen \"Google ile giriş\" seçeneğini kullanın.";
}
