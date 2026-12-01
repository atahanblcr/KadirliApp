using MediatR;
using Microsoft.Extensions.Configuration;

namespace KadirliApp.Application.Features.AppVersion;

/// <summary>
/// Play 🚀 0 / Y10 (1 Ara 2026) — <b>zorunlu güncelleme kapısının sunucu ayağı</b>.
/// </summary>
/// <remarks>
/// <para>
/// 🔴 <b>Neden v1'de olmak zorunda:</b> kapı yalnız onu taşıyan sürümlerde çalışır. v1 kapısız
/// yayınlanırsa v1 kurulu telefonlara bir güvenlik/KVKK düzeltmesi için <b>hiçbir zaman</b>
/// "güncelle" denemez — sonradan eklenemeyen tek özellik budur.
/// </para>
/// <para>
/// 🔑 Değer <b>yapılandırmadan</b> gelir (<c>AppVersion:Android:MinSupportedBuild</c>), veritabanından
/// değil: kapıyı kaldırmak bir dağıtım kararıdır ve panelde yanlışlıkla şehrin tamamını kilitleyen bir
/// alan olmamalı. Varsayılan <c>0</c> = <b>kimse engellenmez</b>.
/// </para>
/// <para>
/// ⚠️ Kontrat additive: alan eklemek serbest; <c>minSupportedBuild</c>'in <b>anlamı</b> değişmez
/// (istemcinin build numarası bundan küçükse engellenir).
/// </para>
/// </remarks>
public sealed record AppVersionPolicyDto(PlatformVersionPolicyDto Android, PlatformVersionPolicyDto Ios);

public sealed record PlatformVersionPolicyDto(int MinSupportedBuild, string? StoreUrl);

public sealed record GetAppVersionPolicyQuery : IRequest<AppVersionPolicyDto>;

public sealed class GetAppVersionPolicyQueryHandler : IRequestHandler<GetAppVersionPolicyQuery, AppVersionPolicyDto>
{
    private readonly IConfiguration _configuration;

    public GetAppVersionPolicyQueryHandler(IConfiguration configuration) => _configuration = configuration;

    public Task<AppVersionPolicyDto> Handle(GetAppVersionPolicyQuery request, CancellationToken cancellationToken)
        => Task.FromResult(new AppVersionPolicyDto(Read("Android"), Read("Ios")));

    // Değer her istekte okunur (çözülme anında değil): ortam değişkeniyle değiştirilip yeniden
    // başlatıldığında hemen geçerli olur ve testler fabrikada ezebilir (12.16 LegalSettings dersi).
    private PlatformVersionPolicyDto Read(string platform)
    {
        var min = int.TryParse(_configuration[$"AppVersion:{platform}:MinSupportedBuild"], out var parsed) ? parsed : 0;
        var store = _configuration[$"AppVersion:{platform}:StoreUrl"];
        return new PlatformVersionPolicyDto(Math.Max(0, min), string.IsNullOrWhiteSpace(store) ? null : store);
    }
}
