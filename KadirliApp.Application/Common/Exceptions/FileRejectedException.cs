namespace KadirliApp.Application.Common.Exceptions;

/// <summary>
/// Faz 12.24a — yükleme kapısının (<c>LocalFileStorageService</c>) bir dosyayı <b>reddettiği</b>
/// durum. <see cref="AppException"/>'dan türer: API onu zaten 400 + kodla döndürür; panel ise
/// ayrı bir filtreyle yakalayıp formun sayfasına Türkçe bir mesajla geri döner
/// (15 çağrı yerinin her birine <c>try/catch</c> yazmak, bu fazın kapattığı
/// <i>"koruma çağıranda yaşar"</i> hatasının aynısı olurdu).
/// </summary>
public sealed class FileRejectedException : AppException
{
    public FileRejectedException(string message, string code) : base(message, code) { }
}
