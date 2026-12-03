using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Application.Features.Auth.Commands.SocialLogin;
using KadirliApp.Domain.Enums;
using MediatR;

namespace KadirliApp.Application.Features.Auth.Commands.EmailLogin;

/// <summary>
/// E-posta + kod ile giriş, adım 1 (3 Ara 2026): adrese tek kullanımlık kod gönder.
/// <c>POST /v1/auth/email/request</c>.
/// </summary>
/// <remarks>
/// 🔑 Yanıt adresin <b>kayıtlı olup olmadığını söylemez</b> — kayıtlı ve kayıtsız adres aynı
/// cevabı alır (hesap avcılığına kapalı). Hangi dala gidileceğine kod doğrulandıktan sonra
/// karar verilir.
/// </remarks>
public sealed record RequestEmailCodeCommand(string Email) : IRequest<OtpRequestResult>;

/// <summary>
/// Adım 2: kodu doğrula → bağlı hesap varsa oturum, yoksa <b>kayıt jetonu</b>
/// (<c>socialToken</c> — kayıt <c>register</c>'dan, Google ile AYNI yoldan tamamlanır).
/// <c>POST /v1/auth/email/verify</c>.
/// </summary>
public sealed record VerifyEmailCodeCommand(string Email, string Code) : IRequest<SocialLoginResult>;

public sealed class RequestEmailCodeCommandHandler : IRequestHandler<RequestEmailCodeCommand, OtpRequestResult>
{
    private readonly IEmailOtpService _otp;
    private readonly EmailLoginSettings _settings;

    public RequestEmailCodeCommandHandler(IEmailOtpService otp, EmailLoginSettings settings)
    {
        _otp = otp;
        _settings = settings;
    }

    public async Task<OtpRequestResult> Handle(RequestEmailCodeCommand request, CancellationToken cancellationToken)
    {
        if (!_settings.Enabled)
            throw new AppException(EmailLoginSettings.DisabledMessage, EmailLoginSettings.DisabledCode);

        var email = EmailAddresses.Normalize(request.Email)
            ?? throw new AppException("Geçerli bir e-posta adresi girin.", "VALIDATION_ERROR");

        return await _otp.RequestAsync(email, cancellationToken);
    }
}

public sealed class VerifyEmailCodeCommandHandler : IRequestHandler<VerifyEmailCodeCommand, SocialLoginResult>
{
    private readonly IEmailOtpService _otp;
    private readonly EmailLoginSettings _settings;
    private readonly IdentitySignIn _signIn;
    private readonly ILoginAttemptRecorder _loginAttempts;

    public VerifyEmailCodeCommandHandler(
        IEmailOtpService otp, EmailLoginSettings settings, IdentitySignIn signIn, ILoginAttemptRecorder loginAttempts)
    {
        _otp = otp;
        _settings = settings;
        _signIn = signIn;
        _loginAttempts = loginAttempts;
    }

    public async Task<SocialLoginResult> Handle(VerifyEmailCodeCommand request, CancellationToken cancellationToken)
    {
        if (!_settings.Enabled)
            throw new AppException(EmailLoginSettings.DisabledMessage, EmailLoginSettings.DisabledCode);

        var email = EmailAddresses.Normalize(request.Email)
            ?? throw new AppException("Geçerli bir e-posta adresi girin.", "VALIDATION_ERROR");

        var code = request.Code?.Trim() ?? string.Empty;
        bool valid;
        try
        {
            valid = code.Length == 6 && code.All(char.IsAsciiDigit) && await _otp.ValidateAsync(email, code);
        }
        catch (RateLimitedException)
        {
            await RecordFailureAsync(email, LoginFailureReasons.OtpBlocked, cancellationToken);
            throw;
        }

        if (!valid)
        {
            await RecordFailureAsync(email, LoginFailureReasons.BadOtp, cancellationToken);
            throw new UnauthorizedException("Kod hatalı ya da süresi dolmuş.");
        }

        // 🔑 Kod doğrulandı = adresin sahibi kanıtlandı. Kimlik satırının anahtarı adresin
        // kendisi; sonrası Google girişiyle AYNI tek yol (IdentitySignIn).
        // 🔴 Var olan bir Google hesabına e-posta eşleşmesiyle OTOMATİK bağlama YOK (12.7 kuralı):
        // aynı adresin Google kimliği ayrı bir kimliktir.
        var identity = new SocialIdentityPayload(
            Provider: EmailIdentity.Provider,
            ProviderUserId: email,
            Email: email,
            EmailVerified: true,
            DisplayName: null);

        return await _signIn.SignInAsync(identity, LoginChannels.Email, cancellationToken);
    }

    private Task RecordFailureAsync(string email, string reason, CancellationToken ct) =>
        _loginAttempts.RecordAsync(new LoginAttemptRecord(
            Channel: LoginChannels.Email,
            RawIdentifier: $"{EmailIdentity.Provider}:{email}",
            UserId: null,
            Succeeded: false,
            FailureReason: reason,
            IsPanelUser: false), ct);
}
