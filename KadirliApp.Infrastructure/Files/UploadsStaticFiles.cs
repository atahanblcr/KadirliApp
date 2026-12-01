using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace KadirliApp.Infrastructure.Files;

/// <summary>
/// Faz 12.24a — <c>/uploads</c> statik servisinin <b>tek</b> tanımı (API ve panel ikisi de kullanır).
/// </summary>
/// <remarks>
/// <para>
/// 🔑 <b>İkinci hat:</b> yükleme kapısı (<c>LocalFileStorageService</c>) görsel olmayan dosyayı
/// artık diske yazmıyor. Bu sınıf onun <i>arkasındaki</i> savunmadır — kapı bir gün gevşese ya da
/// klasöre başka bir yoldan bir dosya düşse (12.24 öncesi kalıntılar, elle kopyalama) bile:
/// </para>
/// <list type="bullet">
///   <item>yalnız <b>görsel uzantıları</b> servis edilir — <c>.html</c>/<c>.svg</c>/<c>.txt</c> <b>404</b>
///         (eskiden <c>text/html</c> + 200 → depolanmış XSS),</item>
///   <item><c>X-Content-Type-Options: nosniff</c> — tarayıcı içeriği koklayıp türü değiştiremez,</item>
///   <item><c>Content-Security-Policy: default-src 'none'; sandbox</c> — dosya doğrudan açılsa bile
///         betik çalıştıramaz. <c>&lt;img&gt;</c> ve mobil <c>Image.network</c> bundan etkilenmez.</item>
/// </list>
/// <para>
/// ⚠️ İki projede iki ayrı <c>UseStaticFiles</c> tanımı vardı; ikinci hat ikisinden biri unutulunca
/// <b>sessizce</b> yarım kalırdı — bu fazın kendi hatası. O yüzden tanım tek.
/// </para>
/// </remarks>
public static class UploadsStaticFiles
{
    public static StaticFileOptions Options(string uploadsDirectory)
    {
        var types = new FileExtensionContentTypeProvider();
        types.Mappings.Clear();
        types.Mappings[".jpg"] = "image/jpeg";
        types.Mappings[".jpeg"] = "image/jpeg";
        types.Mappings[".png"] = "image/png";
        types.Mappings[".webp"] = "image/webp";
        types.Mappings[".gif"] = "image/gif";

        return new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadsDirectory),
            RequestPath = "/uploads",
            ContentTypeProvider = types,
            ServeUnknownFileTypes = false,
            OnPrepareResponse = ctx =>
            {
                var headers = ctx.Context.Response.Headers;
                headers["X-Content-Type-Options"] = "nosniff";
                headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
            }
        };
    }
}
