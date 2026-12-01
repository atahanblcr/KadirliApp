using System;
using System.IO;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Files;
using KadirliApp.Application.Features.Files.Commands.DeleteMyFile;
using KadirliApp.Application.Features.Files.Commands.UploadFile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KadirliApp.Api.Controllers;

// Faz 10.1: Anonim 100 MB upload kapatıldı — [Authorize] + 10 MB limit + magic-byte doğrulaması
// (Content-Type başlığına ve uzantıya GÜVENİLMEZ, dosyanın ilk baytlarına bakılır).
// 12.24a: bu denetim artık depolamanın tek kapısında (UploadPolicy + LocalFileStorageService).
[Authorize]
public class FilesController : ApiControllerBase
{
    private const long MaxSizeBytes = UploadPolicy.MaxSizeBytes; // 10 MB — tek tanım 12.24a

    [HttpPost("upload")]
    [RequestSizeLimit(MaxSizeBytes)]
    [EnableRateLimiting("public-write")] // Faz 10.7: maliyetli uç — disk doldurma koruması
    public async Task<IActionResult> Upload(
        IFormFile file,
        [FromForm] string? moduleType,
        [FromForm] Guid? moduleId)
    {
        if (file == null || file.Length == 0)
            throw new AppException("Dosya gönderilmedi.", "FILE_REQUIRED");

        if (file.Length > MaxSizeBytes)
            throw new AppException("Dosya boyutu 10 MB'ı aşamaz.", "FILE_TOO_LARGE");

        // 🔴 Faz 12.24a: tür (magic-byte), ad temizliği ve boyut tavanı artık burada DEĞİL,
        // diske yazmanın tek sahibinde (LocalFileStorageService) — panel de aynı kapıdan geçsin
        // diye. Buradaki tek iş isteği komuta çevirmek; ad ve tür yalnız beyan olarak iletilir.
        using var stream = file.OpenReadStream();
        var command = new UploadFileCommand(
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            moduleType,
            moduleId,
            CurrentUserId);

        var result = await Sender.Send(command);

        return Success(result);
    }

    /// <summary>
    /// Faz 10.8: kullanıcı kendi yüklediği (henüz hiçbir kayda bağlanmamış) dosyayı siler.
    /// Sahiplik değilse 403; bir kayıtta kullanılıyorsa 409 CONFLICT.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => Success(await Sender.Send(new DeleteMyFileCommand(id, CurrentUserId!.Value)));
}
