using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Files;
using KadirliApp.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace KadirliApp.Infrastructure.Files;

/// <summary>
/// Diske yazmanın <b>tek sahibi</b> — ve Faz 12.24a'dan beri yükleme kapısının da.
/// </summary>
/// <remarks>
/// 🔴 Kapı burada, çünkü her yol buradan geçer: API (<c>FilesController</c>), panelin 15 çağrı
/// yeri (<c>UploadHelper</c>) ve haber aynası (<c>NewsImageMirror</c>). 12.24'e kadar ad temizliği
/// ve tür denetimi yalnız API'deydi; panel ikinci çağırandı ve korunmuyordu.
/// <list type="number">
///   <item><b>Tür içerikten</b> tespit edilir (<see cref="UploadPolicy.DetectImage"/>); görsel değilse ret.</item>
///   <item><b>Boyut</b> okunarak sayılır — beyan edilen uzunluğa güvenilmez.</item>
///   <item><b>Ad</b> beyaz listeden geçer, uzantı tespit edilen türden yazılır.</item>
///   <item><b>Hedef yol</b> yazmadan önce yükleme kökünün <b>altında</b> olduğu doğrulanır. Bugün (1–3)
///         bunu zaten imkânsız kılıyor; bu satır onların bir gün gevşetilmesine karşı ikinci hattır —
///         12.11'in dersi: <i>tesadüfen çalışan koruma, koruma değildir</i>.</item>
/// </list>
/// </remarks>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _uploadDirectory;
    private readonly string _baseUrl;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _uploadDirectory = Path.GetFullPath(
            configuration["FileStorage:UploadDirectory"] ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"));
        _baseUrl = configuration["FileStorage:BaseUrl"] ?? "";
    }

    public async Task<StoredFile> UploadFileAsync(Stream fileStream, string fileName, string declaredContentType, CancellationToken cancellationToken = default)
    {
        // Tavanın bir bayt ötesine kadar oku: tavanı aşan dosya diske hiç değmeden reddedilir.
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await fileStream.ReadAsync(chunk, cancellationToken)) > 0)
        {
            buffer.Write(chunk, 0, read);
            if (buffer.Length > UploadPolicy.MaxSizeBytes)
                throw new FileRejectedException("Dosya boyutu 10 MB'ı aşamaz.", "FILE_TOO_LARGE");
        }

        if (buffer.Length == 0)
            throw new FileRejectedException("Dosya boş.", "FILE_REQUIRED");

        var (mime, extension) = UploadPolicy.DetectImage(
                new ReadOnlySpan<byte>(buffer.GetBuffer(), 0, (int)Math.Min(buffer.Length, 16)))
            ?? throw new FileRejectedException(
                "Yalnızca JPEG, PNG, WebP veya GIF görselleri yüklenebilir.", "UNSUPPORTED_FILE_TYPE");

        var uniqueFileName = $"{Guid.NewGuid()}_{UploadPolicy.SafeBaseName(fileName)}{extension}";
        var filePath = ResolveInsideUploadRoot(uniqueFileName);

        Directory.CreateDirectory(_uploadDirectory);
        buffer.Position = 0;
        await using (var output = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write))
        {
            await buffer.CopyToAsync(output, cancellationToken);
        }

        var relativePath = $"/uploads/{uniqueFileName}";
        var url = string.IsNullOrEmpty(_baseUrl) ? relativePath : $"{_baseUrl.TrimEnd('/')}{relativePath}";
        return new StoredFile(url, mime, buffer.Length);
    }

    public Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(fileUrl)) return Task.CompletedTask;

        // Faz 10.8 bug fix: göreli URL'de (`/uploads/...`) Uri.LocalPath fırlatıyordu — upload
        // tarafındaki 7 Tem düzeltmesinin aynısı (Path.GetFileName path traversal'ı da keser).
        var fileName = Path.GetFileName(fileUrl);
        if (string.IsNullOrEmpty(fileName)) return Task.CompletedTask;

        var filePath = ResolveInsideUploadRoot(fileName);
        if (File.Exists(filePath)) File.Delete(filePath);

        return Task.CompletedTask;
    }

    /// <summary>Adı kökün altına çözer; çözülen yol kökün dışına çıkarsa <b>yazmadan</b> reddeder.</summary>
    private string ResolveInsideUploadRoot(string fileName)
    {
        var root = _uploadDirectory.EndsWith(Path.DirectorySeparatorChar)
            ? _uploadDirectory
            : _uploadDirectory + Path.DirectorySeparatorChar;

        var full = Path.GetFullPath(Path.Combine(root, fileName));
        if (!full.StartsWith(root, StringComparison.Ordinal) || Path.GetDirectoryName(full) + Path.DirectorySeparatorChar != root)
            throw new FileRejectedException("Geçersiz dosya adı.", "INVALID_FILE_NAME");

        return full;
    }
}
