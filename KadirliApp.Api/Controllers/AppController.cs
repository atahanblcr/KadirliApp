using KadirliApp.Application.Features.AppVersion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KadirliApp.Api.Controllers;

/// <summary>
/// Play 🚀 0 / Y10 — uygulamanın kendisiyle ilgili meta uçlar (<c>/v1/app/*</c>).
/// </summary>
/// <remarks>
/// 🔴 <b>ANONİM OLMAK ZORUNDA:</b> güncelleme kapısı oturum açılmadan, hatta oturum açılamayacak
/// kadar eski bir sürümde de çalışmalı. Yalnız okur → public-write hız sınırı gerekmez.
/// </remarks>
[AllowAnonymous]
[Route("v1/app")]
public class AppController : ApiControllerBase
{
    /// <summary>Platform başına desteklenen en eski build numarası ve mağaza adresi.</summary>
    [HttpGet("version")]
    public async Task<IActionResult> Version() => Success(await Sender.Send(new GetAppVersionPolicyQuery()));
}
