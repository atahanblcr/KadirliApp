using KadirliApp.Api.PublicPages;
using KadirliApp.Application.Features.Legal.Queries;
using KadirliApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KadirliApp.Api.Controllers;

/// <summary>
/// Y8 (Play Gün 4, 3 Ara 2026) — mağazaların istediği iki <b>herkese açık</b> sayfa:
/// <c>/gizlilik</c> (gizlilik politikası URL'si — uygulamaya da gömülü, <c>Env.privacyPolicyUrl</c>) ve
/// <c>/hesap-silme</c> (Play: uygulamayı yeniden kurmadan silme talebi).
/// </summary>
/// <remarks>
/// <para>
/// 🔑 <b>KARAR — panelde DEĞİL, API'de.</b> 12.20a paneli fail-closed yaptı ve panel internete hiç
/// açılmıyor (Gün 3); anonim bir panel sayfası o yüzeyi yeniden açardı. API zaten anonim ve zaten
/// dışarıda; metnin kaynağı da zaten burada (<c>/v1/legal/*</c>). Caddy kök alan adında
/// <b>yalnız bu iki yolu</b> API'ye geçirir (<c>deploy/Caddyfile</c>).
/// </para>
/// <para>
/// ⚠️ JSON zarfı DEĞİL, HTML döner — bu yüzden <c>ApiControllerBase</c>'den türemez ve Swagger'da yok.
/// </para>
/// </remarks>
[AllowAnonymous]
[ApiExplorerSettings(IgnoreApi = true)]
public class PublicPagesController : ControllerBase
{
    /// <summary>Hangi belgeler, hangi sırayla. Tanınmayan bir türe düşülmez (§7 madde 71 deseni).</summary>
    private static readonly string[] PrivacyTypes = { LegalDocumentTypes.PrivacyPolicy, LegalDocumentTypes.Kvkk };

    private readonly ISender _sender;
    private readonly IConfiguration _cfg;

    public PublicPagesController(ISender sender, IConfiguration cfg)
    {
        _sender = sender;
        _cfg = cfg;
    }

    [HttpGet("/gizlilik")]
    public async Task<IActionResult> Privacy()
    {
        var live = await _sender.Send(new GetLegalDocumentsQuery());
        var documents = PrivacyTypes
            .SelectMany(t => live.Where(d => d.Type == t))
            .ToList();

        // Metin yayında değilse BOŞ bir sayfa değil dürüst bir 404: boş bir "gizlilik" sayfası
        // incelemede "politika var" sanılır, vatandaşa hiçbir şey söylemez.
        return documents.Count == 0
            ? Html(PublicPageHtml.PrivacyNotPublished(), StatusCodes.Status404NotFound)
            : Html(PublicPageHtml.Privacy(documents));
    }

    [HttpGet("/hesap-silme")]
    public IActionResult AccountDeletion()
    {
        // Production'da boş olamaz (ProductionReadinessGuard 11. engelleyici).
        var email = _cfg["PublicPages:SupportEmail"];
        return Html(PublicPageHtml.AccountDeletion(string.IsNullOrWhiteSpace(email) ? "(yapılandırılmadı)" : email));
    }

    private ContentResult Html(string html, int status = StatusCodes.Status200OK)
    {
        Response.Headers["Content-Security-Policy"] = PublicPageHtml.ContentSecurityPolicy;
        Response.Headers["Cache-Control"] = "public, max-age=300";
        return new ContentResult { Content = html, ContentType = "text/html; charset=utf-8", StatusCode = status };
    }
}
