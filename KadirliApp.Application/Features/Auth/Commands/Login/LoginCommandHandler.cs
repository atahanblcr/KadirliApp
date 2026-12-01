using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Interfaces;
using MediatR;

namespace KadirliApp.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, OtpRequestResult>
{
    private readonly IOtpService _otpService;
    private readonly PhoneLoginSettings _phone;

    public LoginCommandHandler(IOtpService otpService, PhoneLoginSettings phone)
    {
        _otpService = otpService;
        _phone = phone;
    }

    public async Task<OtpRequestResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Y18 (KARAR 1): bayrak kapalıyken SMS hiç tetiklenmez — fail-closed, açık kodla.
        if (!_phone.Enabled)
            throw new AppException(PhoneLoginSettings.DisabledMessage, PhoneLoginSettings.DisabledCode);

        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new ArgumentException("Telefon numarası zorunludur.");

        return await _otpService.RequestAsync(request.Phone.Trim(), cancellationToken);
    }
}
