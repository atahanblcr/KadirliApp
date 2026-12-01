using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace KadirliApp.Api.Middleware;

/// <summary>
/// Faz 12.24d / B5 — API'nin <b>her</b> yanıtına temel güvenlik başlıkları.
/// </summary>
/// <remarks>
/// 🔑 Asimetri ters yöndeydi: panel 12.9'da nonce'lu CSP aldı ama <b>kullanıcı yüklemelerini
/// servis eden origin API'dir</b> ve hiçbir başlık taşımıyordu (20 Ağu'da canlı ölçüldü).
/// <list type="bullet">
///   <item><c>nosniff</c> — tarayıcı JSON'u ya da bir görseli koklayıp HTML'e çeviremez.</item>
///   <item><c>X-Frame-Options: DENY</c> — API hiçbir sayfaya gömülmez (tıklama korsanlığı).</item>
///   <item><c>Referrer-Policy: no-referrer</c> — jeton taşıyan bir adres başka origine sızmaz.</item>
/// </list>
/// ⚠️ Genel bir CSP <b>bilinçli olarak yok</b>: Swagger (yalnız Development) satır içi betik
/// kullanıyor; <c>/uploads</c> kendi katı CSP'sini <c>UploadsStaticFiles</c>'ta alıyor.
/// </remarks>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "no-referrer";
        return _next(context);
    }
}
