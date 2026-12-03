using System.Net;
using System.Text;
using KadirliApp.Application.Features.Legal.Dtos;

namespace KadirliApp.Api.PublicPages;

/// <summary>
/// Y8 (Play Gün 4, 3 Ara 2026) — mağazaların istediği iki herkese açık sayfanın HTML'i (saf).
/// </summary>
/// <remarks>
/// <para>
/// 🔑 Hukuki metnin <b>tek kaynağı</b> 12.16'nın yayındaki sürümüdür: bu sayfa metni kopyalamaz,
/// uygulamanın içinde okunan sürümün AYNISINI basar. Ayrı bir statik site yazılsaydı iki metin
/// doğar ve biri sessizce eskirdi — Play'deki adres bir şey, uygulamadaki onay başka bir şey derdi.
/// </para>
/// <para>
/// ⚠️ Gövde <b>yöneticinin yazdığı HTML'dir</b> ve sunucuda temizlenmez (mobil onu betik
/// çalıştırmayan <c>flutter_html</c> ile çizer). Tarayıcıda aynı garanti
/// <see cref="ContentSecurityPolicy"/> ile kurulur: sayfada <b>hiçbir betik</b> çalışamaz.
/// </para>
/// </remarks>
public static class PublicPageHtml
{
    /// <summary>
    /// 🔴 Betik YOK (<c>script-src</c> hiç verilmez → <c>default-src 'none'</c>'a düşer). Stil
    /// yalnız sayfanın kendi satır içi bloğu; görsel yalnız https.
    /// </summary>
    public const string ContentSecurityPolicy =
        "default-src 'none'; style-src 'unsafe-inline'; img-src https: data:; " +
        "base-uri 'none'; form-action 'none'; frame-ancestors 'none'";

    // ⚠️ Mağazadaki ad ile AYNI olmalı (Play: sayfa uygulamanın adını anmalı) — `android:label`.
    public const string AppName = "Kadirli";

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");

    private static string Layout(string title, string body) => $$"""
        <!DOCTYPE html>
        <html lang="tr">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <meta name="robots" content="noindex">
        <title>{{E(title)}} — {{AppName}}</title>
        <style>
          body{font-family:-apple-system,Segoe UI,Roboto,sans-serif;max-width:760px;margin:0 auto;padding:24px 16px 64px;line-height:1.6;color:#1f2937}
          h1{font-size:1.6rem;margin-bottom:.25rem} h2{font-size:1.25rem;margin-top:2.5rem}
          .meta{color:#6b7280;font-size:.875rem} .box{background:#f3f4f6;border-radius:8px;padding:12px 16px}
          footer{margin-top:3rem;color:#6b7280;font-size:.8rem;border-top:1px solid #e5e7eb;padding-top:1rem}
        </style>
        </head>
        <body>
        {{body}}
        <footer>{{AppName}} · Bu uygulama resmî bir belediye ya da kamu kurumu uygulaması değildir.</footer>
        </body>
        </html>
        """;

    /// <summary><c>/gizlilik</c> — yayında olan gizlilik politikası ve KVKK aydınlatma metni.</summary>
    public static string Privacy(IReadOnlyList<LegalDocumentDto> documents)
    {
        var sb = new StringBuilder();
        sb.Append($"<h1>Gizlilik</h1><p class=\"meta\">{AppName} uygulamasının yürürlükteki metinleri.</p>");
        foreach (var d in documents)
        {
            sb.Append($"<h2 id=\"{E(d.Type)}\">{E(d.Title)}</h2>");
            sb.Append($"<p class=\"meta\">Sürüm {d.VersionNumber} · yürürlük {d.EffectiveFrom:dd.MM.yyyy}</p>");
            sb.Append(d.Body);
        }
        return Layout("Gizlilik", sb.ToString());
    }

    /// <summary>Metin henüz yayınlanmamışken: dürüst bir 404 (boş bir "gizlilik" sayfası değil).</summary>
    public static string PrivacyNotPublished() => Layout("Gizlilik",
        "<h1>Gizlilik</h1><p>Gizlilik metni henüz yayınlanmadı. Lütfen daha sonra tekrar deneyin.</p>");

    /// <summary>
    /// <c>/hesap-silme</c> — Play'in şartı: uygulama yeniden kurulmadan silme talebi açılabilmeli,
    /// sayfa uygulamanın adını anmalı, neyin silinip neyin tutulduğunu söylemeli.
    /// </summary>
    /// <remarks>
    /// ⚠️ "Silinenler / kalanlar" listesi <c>DeleteMyAccountCommand</c>'ın davranışından yazıldı;
    /// orası değişirse bu metin de değişmeli (yanlış bir taahhüt, eksik bir taahhütten kötüdür).
    /// </remarks>
    public static string AccountDeletion(string supportEmail)
    {
        var mail = E(supportEmail);
        var body = $"""
            <h1>Hesap silme</h1>
            <p class="meta">{AppName} (Android) — hesabınızı ve kişisel verilerinizi silme</p>

            <h2>Uygulamadan</h2>
            <p>Uygulamada <b>Ayarlar → Hesabı sil</b> adımlarını izleyin. Silme hemen gerçekleşir.</p>

            <h2>Uygulama olmadan</h2>
            <div class="box">
              <p><a href="mailto:{mail}?subject=Hesap%20silme%20talebi">{mail}</a> adresine, uygulamaya giriş
              yaptığınız Google hesabının e-posta adresinden <b>"Hesap silme talebi"</b> konulu bir e-posta gönderin.
              Talebiniz en geç 30 gün içinde yerine getirilir ve size bildirilir.</p>
            </div>

            <h2>Neler silinir</h2>
            <ul>
              <li>Kullanıcı adınız, e-posta adresiniz, yaşınız, profil fotoğrafınız ve mahalle bilginiz</li>
              <li>Bağlı Google hesabı kaydınız ve cihaz bildirim kimliğiniz</li>
              <li>İlanlarınız yayından kaldırılır; favorileriniz silinir</li>
            </ul>

            <h2>Neler saklanır</h2>
            <ul>
              <li>Gönderdiğiniz şikayet/istek kayıtları — <b>kimliğinizden ayrılarak</b> (anonim)</li>
              <li>Verdiğiniz onay kayıtları (KVKK) — kişisel verilerin hangi dayanakla işlendiğinin yasal
                kanıtı olduğu için, <b>anonim</b> hesaba bağlı olarak</li>
              <li>Giriş güvenlik kayıtları — başarılı girişler 90, başarısız denemeler 180 gün sonra kendiliğinden silinir</li>
            </ul>
            """;
        return Layout("Hesap silme", body);
    }
}
