using System;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Models;
using KadirliApp.Application.Features.Deaths.Commands;
using KadirliApp.Application.Features.Deaths.Dtos;
using KadirliApp.Application.Features.Deaths.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KadirliApp.Api.Controllers;

// Faz 10.1: PUT/DELETE kaldırıldı — düzenleme/silme/onay admin-işi (v1/admin/deaths, AdminPanel korumalı).
// 🔴 Play 🚀 0 / Y21 (KARAR 2, 1 Ara 2026): vatandaşın POST'u KALDIRILDI — vefat ilanını yalnız yönetim
// yayınlar (panel + v1/admin/deaths, AutoApprove). 11.11'den beri vatandaş gönderebiliyordu; ürünün istenen
// davranışı değildi. Uç geri eklenirse PublicEndpointAuthorizationTests kırmızıya döner.
[Route("v1/deaths")]
public class DeathsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public DeathsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<DeathNoticeResponseDto>>> FindAll([FromQuery] QueryDeathNoticeDto dto)
    {
        // Faz 10.7: public liste yalnız approved döner; istemcinin ?status= parametresi etkisizdir.
        var query = new GetDeathNoticesQuery(dto, OnlyPublished: true);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    // Faz 10.4: mobil vefat formu/detayı için lookup uçları (masterclass §13.2: GET cemeteries / GET mosques)
    [HttpGet("cemeteries")]
    public async Task<IActionResult> GetCemeteries()
        => Ok(await _mediator.Send(new Application.Features.Lookups.GetCemeteriesQuery()));

    [HttpGet("mosques")]
    public async Task<IActionResult> GetMosques()
        => Ok(await _mediator.Send(new Application.Features.Lookups.GetMosquesQuery()));

    [HttpGet("{id}")]
    public async Task<ActionResult<DeathNoticeResponseDto>> FindById(Guid id)
    {
        // Faz 10.7: approved olmayan ilanı yalnız ekleyen görür (JWT varsa), diğerlerine 404.
        var result = await _mediator.Send(new GetDeathNoticeByIdQuery(id, OnlyPublished: true, RequesterId: CurrentUserId));
        if (result == null) return NotFound();
        return Ok(result);
    }
}
