using Microsoft.AspNetCore.DataProtection;

namespace KadirliApp.Web.Common;

/// <summary>
/// 🟠 Faz 12.24d / Play Gün 3 (3 Ara 2026) — panelin şifreleme anahtarları <b>kalıcı</b>.
/// </summary>
/// <remarks>
/// <para>
/// Panel oturum çerezi ve antiforgery jetonu ASP.NET Core Data Protection anahtarlarıyla
/// şifrelenir. Hiç yapılandırılmadığında anahtarlar konteynerin <b>kendi</b> dosya sistemine
/// yazılır; <c>release.yml</c> her commit'i ayrı etiketlediği için <b>her dağıtım yeni bir
/// konteyner</b> → yeni anahtar halkası → bütün panel oturumları düşer ve açık formlar
/// antiforgery hatası verir. Replika 2 olduğu gün belirti <b>rastgeleye</b> döner
/// (<i>"form bazen gönderilmiyor"</i>) ve sebebi hiçbir logda yazmaz.
/// </para>
/// <para>
/// 🔴 Production'da <c>DataProtection:KeysPath</c> boşsa panel <b>açılmaz</b> (fail-closed,
/// <see cref="PanelAssetGuard"/> deseni): boş yolun belirtisi bir hata değil, dağıtımdan sonra
/// yöneticinin <i>"beni yine attı"</i> demesidir.
/// </para>
/// <para>
/// <see cref="ApplicationName"/> sabit: varsayılan uygulama adı içerik kökünden türer, yani
/// imajın yol düzeni değiştiği gün aynı anahtar halkası <b>başka bir uygulamanınki</b>
/// sayılır — anahtarlar yerinde durur ama çerezler yine çözülemez.
/// </para>
/// ⚠️ Anahtarlar Linux'ta diskte <b>şifresiz</b> durur (Data Protection bunu açılışta uyarı
/// olarak loglar). Kabul edildi: dizin yalnız sunucudaki bir volume'dür; o volume'ü okuyabilen
/// biri zaten veritabanını da okuyabilir.
/// </remarks>
public static class PanelDataProtection
{
    public const string ApplicationName = "KadirliApp.Panel";
    public const string KeysPathKey = "DataProtection:KeysPath";

    public static void Configure(IServiceCollection services, IConfiguration cfg, IHostEnvironment env)
    {
        var keysPath = cfg[KeysPathKey];
        Validate(env, keysPath);

        var builder = services.AddDataProtection().SetApplicationName(ApplicationName);
        if (!string.IsNullOrWhiteSpace(keysPath))
            builder.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
    }

    /// <summary>Saf kapı — iki yönü de birim testte ölçülür.</summary>
    public static void Validate(IHostEnvironment env, string? keysPath)
    {
        if (env.IsProduction() && string.IsNullOrWhiteSpace(keysPath))
        {
            throw new InvalidOperationException(
                "Panel Production'da DataProtection:KeysPath olmadan açılmaz. Anahtarlar konteynerin " +
                "içinde kalırsa HER DAĞITIMDA bütün panel oturumları düşer ve açık formlar antiforgery " +
                "hatası verir. Yapılacak: kalıcı bir volume bağlayıp yolunu verin " +
                "(imaj varsayılanı DataProtection__KeysPath=/app/dpkeys; docker-compose.prod.yml 'dpkeys').");
        }
    }
}
