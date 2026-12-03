using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Application.Features.Auth.Commands.SocialLogin;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace KadirliApp.Application.Features.Auth;

/// <summary>
/// <b>Doğrulanmış bir kimlikten oturuma giden yolun tek sahibi</b> (3 Ara 2026'da
/// <c>SocialLoginCommandHandler</c>'dan çıkarıldı).
/// </summary>
/// <remarks>
/// Kimliği <b>kim</b> doğruladı (Google jetonu mu, e-postaya giden kod mu) bu sınıfın
/// umurunda değildir; aldığı şey kanıtlanmış bir <see cref="SocialIdentityPayload"/>'dır.
/// Sonrası tek yoldur: bağlı hesap yoksa <b>kayıt jetonu</b> (kayıt yine <c>register</c>'dan
/// geçer — KVKK rızası, kullanıcı adı, mahalle), varsa silinmiş/yasaklı/pasif denetimi ve
/// oturum. 🔴 İki kopya olsaydı yarın birine eklenen bir denetim (ör. yasak) öbüründe
/// <b>sessizce</b> eksik kalırdı — yasaklanan kişi diğer kapıdan girerdi.
/// </remarks>
public sealed class IdentitySignIn
{
    private readonly IJwtProvider _jwtProvider;
    private readonly IUnitOfWork _uow;
    private readonly ILoginAttemptRecorder _loginAttempts;

    public IdentitySignIn(IJwtProvider jwtProvider, IUnitOfWork uow, ILoginAttemptRecorder loginAttempts)
    {
        _jwtProvider = jwtProvider;
        _uow = uow;
        _loginAttempts = loginAttempts;
    }

    /// <param name="channel"><see cref="LoginChannels"/> — giriş denemesi kaydının kanalı.</param>
    public async Task<SocialLoginResult> SignInAsync(
        SocialIdentityPayload identity, string channel, CancellationToken cancellationToken)
    {
        var identities = _uow.Repository<UserIdentity>();
        var link = await identities.Query(tracking: true)
            .FirstOrDefaultAsync(
                x => x.Provider == identity.Provider && x.ProviderUserId == identity.ProviderUserId,
                cancellationToken);

        if (link is null)
        {
            // Yeni kullanıcı: hesap YOK → kayıt jetonu; kayıt `register`dan geçer (rıza, ad, mahalle).
            // 🔴 Bu dal BAŞARILI bir doğrulamadır (jeton geçerliydi), yalnız hesap yok —
            // "başarısız" saymak yeni kullanıcı akışını sürekli şüpheli gösterirdi
            // (VerifyOtpCommandHandler'daki aynı karar).
            await RecordAsync(channel, IdentifierFor(identity), null, succeeded: true, null, cancellationToken);

            return SocialLoginResult.NewUser(
                _jwtProvider.GenerateSocialTempToken(identity),
                new SocialPrefill(identity.Provider, identity.Email, identity.DisplayName));
        }

        // ⚠️ IgnoreQueryFilters: silinmiş hesabı "yok" saymak, kullanıcıyı kayıt akışına
        // sokup telefon benzersizliğinde 500'e düşürürdü (verify-otp'deki aynı koruma).
        var user = await _uow.Repository<User>().Query(tracking: true).IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == link.UserId, cancellationToken);

        if (user is null || user.DeletedAt != null)
        {
            // Buraya normalde düşülmez: hesap silinirken kimlik satırları da silinir
            // (DeleteMyAccountCommand). Düşülüyorsa veri tutarsızlığı var — kullanıcıyı
            // yeni kayıt akışına sokmak yerine durumu SÖYLERİZ.
            await RecordAsync(channel, IdentifierFor(identity), user?.Id, succeeded: false,
                LoginFailureReasons.Banned, cancellationToken);
            throw new ForbiddenException("Bu hesap silinmiş. Destek ile iletişime geçin.");
        }

        if (user.IsBanned)
        {
            // 🔴 Ban sosyal girişte de geçerli. Ayrı bir kapı olsaydı banlanan kullanıcı
            // "Google ile giriş"e basıp içeri girerdi ve moderasyon kararı sessizce delinirdi.
            await RecordAsync(channel, IdentifierFor(identity), user.Id, succeeded: false,
                LoginFailureReasons.Banned, cancellationToken);
            throw new ForbiddenException("Hesabınız engellenmiştir.");
        }

        if (!user.IsActive)
        {
            await RecordAsync(channel, IdentifierFor(identity), user.Id, succeeded: false,
                LoginFailureReasons.Inactive, cancellationToken);
            throw new ForbiddenException("Hesabınız pasif durumdadır.");
        }

        // Sağlayıcıdaki güncel bilgiyi tazele: e-posta/ad değişmiş olabilir ve panelde
        // bayat bir e-posta göstermek, hiç göstermemekten kötüdür.
        link.Email = identity.Email;
        link.EmailVerified = identity.EmailVerified;
        link.DisplayName = identity.DisplayName;
        link.LastUsedAt = DateTime.UtcNow;
        await _uow.SaveChangesAsync(cancellationToken);

        await RecordAsync(channel, IdentifierFor(identity), user.Id, succeeded: true, null, cancellationToken);

        return SocialLoginResult.ExistingUser(
            _jwtProvider.GenerateTokens(user.Id, user.Role.ToRoleString(), user.Phone));
    }

    /// <summary>
    /// Giriş denemesi kaydındaki ham kimlik. <b>Telefon değil</b> — sosyal girişte telefon
    /// hiç geçmiyor; maskeleyici bunu kullanıcı adı gibi maskeler (<c>goo***</c>).
    /// </summary>
    private static string IdentifierFor(SocialIdentityPayload identity)
        => $"{identity.Provider}:{identity.ProviderUserId}";

    /// <summary>⚠️ <c>IsPanelUser: false</c> — R3 mobil şebekede her gün yanar (VerifyOtp kararı).</summary>
    private Task RecordAsync(
        string channel, string rawIdentifier, Guid? userId, bool succeeded, string? failureReason, CancellationToken ct) =>
        _loginAttempts.RecordAsync(new LoginAttemptRecord(
            Channel: channel,
            RawIdentifier: rawIdentifier,
            UserId: userId,
            Succeeded: succeeded,
            FailureReason: failureReason,
            IsPanelUser: false), ct);
}
