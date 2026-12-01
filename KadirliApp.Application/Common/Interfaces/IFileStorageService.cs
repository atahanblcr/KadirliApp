using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace KadirliApp.Application.Common.Interfaces;

public interface IFileStorageService
{
    /// <summary>
    /// Dosyayı kalıcı depoya yazar. 🔴 Faz 12.24a: <b>gerçekleme kapının tek sahibidir</b> —
    /// tür (içerikten), boyut ve ad burada denetlenir; çağıranın verdiği <paramref name="fileName"/>
    /// ve <paramref name="declaredContentType"/> yalnız <b>beyandır</b> ve dosyanın adını/türünü
    /// belirlemez. Reddedilen dosya <c>FileRejectedException</c> fırlatır.
    /// </summary>
    Task<StoredFile> UploadFileAsync(Stream fileStream, string fileName, string declaredContentType, CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);
}

/// <summary>Depoya yazılmış dosya: adres + <b>tespit edilen</b> tür + gerçek boyut.</summary>
public sealed record StoredFile(string Url, string ContentType, long SizeBytes);
