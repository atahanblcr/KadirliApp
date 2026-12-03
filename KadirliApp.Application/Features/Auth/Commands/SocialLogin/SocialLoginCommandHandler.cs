using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KadirliApp.Application.Features.Auth.Commands.SocialLogin;

/// <summary>
/// Faz 12.7 — sosyal giriş akışının tek sahibi.
/// </summary>
/// <remarks>
/// <para>
/// 🔴 <b>E-POSTA EŞLEŞMESİYLE OTOMATİK BAĞLAMA YAPILMAZ (§7 madde 69).</b> Bu, akışın en
/// çekici ve en tehlikeli kısayolu: "Google'dan gelen e-posta bir kullanıcının
/// <c>User.Email</c>'iyle aynıysa o hesaba bağla". Yapılmıyor çünkü <c>User.Email</c>
/// <b>panelden elle girilebiliyor ve hiçbir zaman doğrulanmıyor</b> — yani saldırgan
/// kurbanın e-postasıyla bir Google hesabı açıp (ya da yönetici bir yazım hatası yapıp)
/// <b>doğrudan o hesaba girerdi</b>. Bağlama <b>yalnız</b> hesabın sahibinin oturumundan
/// yapılır (<c>POST /v1/users/me/identities</c>).
/// </para>
/// <para>
/// ⚠️ Eşleştirmenin tek ölçütü <c>(provider, sub)</c>'dır. <c>sub</c> sağlayıcıda sabittir;
/// e-posta değişebilir.
/// </para>
/// </remarks>
public sealed class SocialLoginCommandHandler : IRequestHandler<SocialLoginCommand, SocialLoginResult>
{
    private readonly ISocialTokenVerifier _verifier;
    private readonly IJwtProvider _jwtProvider;
    private readonly IUnitOfWork _uow;
    private readonly ILoginAttemptRecorder _loginAttempts;
    private readonly IdentitySignIn _signIn;

    public SocialLoginCommandHandler(
        ISocialTokenVerifier verifier,
        IJwtProvider jwtProvider,
        IUnitOfWork uow,
        ILoginAttemptRecorder loginAttempts,
        IdentitySignIn signIn)
    {
        _verifier = verifier;
        _jwtProvider = jwtProvider;
        _uow = uow;
        _loginAttempts = loginAttempts;
        _signIn = signIn;
    }

    public async Task<SocialLoginResult> Handle(SocialLoginCommand request, CancellationToken cancellationToken)
    {
        var provider = SocialProviders.Normalize(request.Provider)
            ?? throw new AppException("Desteklenmeyen giriş yöntemi.", "VALIDATION_ERROR");

        // Sağlayıcı yapılandırılmamışsa: açık ve anlamlı hata. Sessizce "geçersiz jeton"
        // demek, yapılandırma hatasını bir güvenlik hatası gibi gösterip saatler kaybettirirdi.
        if (!_verifier.IsEnabled(provider))
            throw new AppException("Bu giriş yöntemi şu anda kullanılamıyor.", "SOCIAL_PROVIDER_DISABLED");

        var identity = await _verifier.VerifyAsync(provider, request.IdToken, cancellationToken);
        if (identity is null)
        {
            // 🔑 Kimlik olarak SAĞLAYICI ADI yazılır — jeton doğrulanamadığı için elimizde
            // `sub` yok. Böylece bütün geçersiz denemeler tek bir kimlik altında toplanır ve
            // R1 eşiği aşıldığında panelde işaretlenir: "sosyal girişte bir şeyler ters"
            // sinyali, hiçbir sinyal olmamasından iyi. ⚠️ Rozetin metni ("aynı hesaba yoğun
            // deneme") bu satırlarda tam doğru değildir; ayrım FailureReason'da duruyor.
            await RecordAsync(provider, null, succeeded: false,
                LoginFailureReasons.BadSocialToken, cancellationToken);

            throw new UnauthorizedException("Sosyal giriş doğrulanamadı. Lütfen tekrar deneyin.");
        }

        // 3 Ara 2026: doğrulanmış kimlikten oturuma giden yol `IdentitySignIn`'e taşındı —
        // e-posta + kod girişi AYNI yolu kullanır (yasak/pasif/silinmiş denetimleri ayrışamaz).
        return await _signIn.SignInAsync(identity, LoginChannels.Social, cancellationToken);
    }

    /// <summary>
    /// ⚠️ <c>IsPanelUser: false</c> — R3 ("hiç görülmemiş IP") mobil şebekede her gün yanar;
    /// <c>VerifyOtpCommandHandler</c>'daki aynı karar.
    /// </summary>
    private Task RecordAsync(
        string rawIdentifier, Guid? userId, bool succeeded, string? failureReason, CancellationToken ct) =>
        _loginAttempts.RecordAsync(new LoginAttemptRecord(
            Channel: LoginChannels.Social,
            RawIdentifier: rawIdentifier,
            UserId: userId,
            Succeeded: succeeded,
            FailureReason: failureReason,
            IsPanelUser: false), ct);
}
