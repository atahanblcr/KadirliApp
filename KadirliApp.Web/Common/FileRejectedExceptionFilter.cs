using KadirliApp.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace KadirliApp.Web.Common;

/// <summary>
/// Faz 12.24a — yükleme kapısının reddi panelde <b>500 sayfası değil, formun kendi sayfasında
/// Türkçe bir mesaj</b> olsun.
/// </summary>
/// <remarks>
/// 🔑 Neden global bir filtre: panelde dosya yükleyen 15 çağrı yeri var ve yalnız bir kısmı
/// <c>AppException</c> yakalıyor. Her birine <c>try/catch</c> yazmak, bu fazın kapattığı
/// <i>"koruma çağıranda yaşar, ikinci çağıran unutur"</i> hatasının UX'teki aynısı olurdu.
/// Yönetici aynı adrese (GET) döner — form alanları kaybolur ama sebep ekranda yazar;
/// meşru bir yönetici bu yola ancak desteklenmeyen bir görsel türüyle (HEIC vb.) düşer.
/// </remarks>
public sealed class FileRejectedExceptionFilter : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempData;

    public FileRejectedExceptionFilter(ITempDataDictionaryFactory tempData) => _tempData = tempData;

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not FileRejectedException rejected) return;

        var http = context.HttpContext;
        _tempData.GetTempData(http)["Error"] = rejected.Message;

        context.Result = new LocalRedirectResult(http.Request.PathBase + http.Request.Path + http.Request.QueryString);
        context.ExceptionHandled = true;
    }
}
