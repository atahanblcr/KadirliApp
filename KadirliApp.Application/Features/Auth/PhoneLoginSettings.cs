namespace KadirliApp.Application.Features.Auth;

/// <summary>
/// Play 🚀 0 / Y18 — <b>KARAR 1 (1 Ara 2026): SMS'li giriş kapanıyor, vatandaş girişi Google ile.</b>
/// </summary>
/// <remarks>
/// <para>
/// 🔑 OTP kodu <b>silinmedi, bayrakla kapandı</b>: 35 backend test dosyası test kullanıcısını OTP akışıyla
/// giriş yaptırıyor; silmek o altyapıyı yeniden yazmak olurdu. Ayrıca telefon doğrulaması ileride
/// <i>içerik gönderirken bir kerelik</i> geri dönebilir (Progress.md pano D).
/// </para>
/// <para>
/// 🔴 <b>Kapalıyken FAIL-CLOSED:</b> <c>login</c> · <c>verify-otp</c> · telefon jetonuyla <c>register</c>
/// açık bir kodla (<c>PHONE_LOGIN_DISABLED</c>) reddedilir. Kayıttaki kapı şart: yalnız giriş uçları
/// kapansaydı, bayraktan önce alınmış (30 dk geçerli) bir telefon jetonu kayıttan arka kapı olurdu.
/// </para>
/// <para>
/// Varsayılan <c>false</c> (üretim — KARAR 1). Geliştirme (<c>appsettings.Development.json</c>) ve test
/// fabrikaları <c>true</c>: mobil Google girişi (Y19) yazılana kadar yerel uygulama telefonla çalışır.
/// ⚠️ Değer DI kaydında değil <b>çözülme anında</b> okunur (12.7/12.16 dersi — ARCHITECTURE §8).
/// </para>
/// </remarks>
public sealed class PhoneLoginSettings
{
    public const string ConfigKey = "Auth:Phone:Enabled";

    public bool Enabled { get; init; }

    public const string DisabledCode = "PHONE_LOGIN_DISABLED";

    public const string DisabledMessage =
        "Telefonla giriş kapalıdır. Lütfen \"Google ile giriş\" seçeneğini kullanın.";
}
