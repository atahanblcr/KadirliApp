using System.Reflection;
using System.Text;
using FluentAssertions;
using KadirliApp.Application.Common.Exceptions;
using KadirliApp.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace KadirliApp.Tests.Unit.Infrastructure;

/// <summary>
/// 🔴 Faz 12.24a — <b>diske yazmanın her gerçeklemesi</b> yükleme kapısını taşır.
/// </summary>
/// <remarks>
/// <para>
/// 🔑 <b>Kapsam TÜRETİLİR, elle tutulmaz:</b> denenen gerçeklemeler <c>IFileStorageService</c>'i
/// uygulayan bütün somut tiplerdir (yansıma). Yarın bir S3 gerçeklemesi yazılırsa bu testler onu
/// <b>kendiliğinden</b> kapsar ve kapıyı taşımıyorsa kırmızıya döner. 12.24'ün bulgusu tam olarak
/// kapsamı elle tutulan bir korumaydı (kural <c>FilesController</c>'da, yani tek çağıranda).
/// </para>
/// <para>
/// ⚠️ <b>İki yönlü:</b> kötü dosyanın reddi <i>ve</i> iyi görselin kabulü. Yalnız ret iddia
/// edilseydi <i>"hiçbir şeyi kabul etme"</i> gerçeklemesi de yeşil kalırdı.
/// </para>
/// </remarks>
public class FileStorageGateTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "kadirliapp-gate-" + Guid.NewGuid().ToString("N"));
    private readonly string _outside;

    private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13 };

    public FileStorageGateTests()
    {
        Directory.CreateDirectory(_root);
        _outside = Path.GetDirectoryName(_root)!;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    public static IEnumerable<object[]> Implementations() =>
        typeof(KadirliApp.Infrastructure.DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IFileStorageService).IsAssignableFrom(t))
            .Select(t => new object[] { t.Name });

    [Fact]
    public void TheScanFindsAtLeastTheLocalImplementation()
        => Implementations().Select(x => (string)x[0]).Should().Contain("LocalFileStorageService",
            "tarama boş dönerse aşağıdaki teoriler vakum olur ve hiçbir şey kanıtlamaz");

    private IFileStorageService Create(string typeName)
    {
        var type = typeof(KadirliApp.Infrastructure.DependencyInjection).Assembly.GetTypes().Single(t => t.Name == typeName);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["FileStorage:UploadDirectory"] = _root
        }).Build();
        return (IFileStorageService)Activator.CreateInstance(type, config)!;
    }

    private string[] FilesOutsideTheRoot(string marker) =>
        Directory.GetFiles(_outside, $"*{marker}*", SearchOption.TopDirectoryOnly);

    [Theory]
    [MemberData(nameof(Implementations))]
    public async Task ATraversalName_NeverLeavesTheUploadRoot(string impl)
    {
        var marker = "kanit" + Guid.NewGuid().ToString("N")[..6];
        var storage = Create(impl);

        var stored = await storage.UploadFileAsync(new MemoryStream(Png), $"../{marker}.png", "image/png");

        FilesOutsideTheRoot(marker).Should().BeEmpty("yükleme kökünün dışına tek bayt yazılmamalı");
        Directory.GetFiles(_root).Should().ContainSingle();
        Path.GetDirectoryName(Path.GetFullPath(Directory.GetFiles(_root).Single())).Should().Be(Path.GetFullPath(_root));
        stored.Url.Should().StartWith("/uploads/").And.EndWith(".png").And.NotContain("..");
    }

    [Theory]
    [MemberData(nameof(Implementations))]
    public async Task ANonImage_IsRejected_AndNothingIsWritten(string impl)
    {
        var storage = Create(impl);
        var html = Encoding.UTF8.GetBytes("<html><script>alert(document.cookie)</script></html>");

        var act = () => storage.UploadFileAsync(new MemoryStream(html), "kapak.png", "image/png");

        (await act.Should().ThrowAsync<FileRejectedException>()).Which.Code.Should().Be("UNSUPPORTED_FILE_TYPE");
        Directory.GetFiles(_root).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Implementations))]
    public async Task AnOversizedFile_IsRejected_AndNothingIsWritten(string impl)
    {
        var storage = Create(impl);
        var big = new byte[KadirliApp.Application.Common.Files.UploadPolicy.MaxSizeBytes + 1];
        Png.CopyTo(big, 0);

        var act = () => storage.UploadFileAsync(new MemoryStream(big), "buyuk.png", "image/png");

        (await act.Should().ThrowAsync<FileRejectedException>()).Which.Code.Should().Be("FILE_TOO_LARGE");
        Directory.GetFiles(_root).Should().BeEmpty();
    }

    /// <summary>İkinci yön: meşru görsel kabul edilir ve türü BEYANDAN değil içerikten yazılır.</summary>
    [Theory]
    [MemberData(nameof(Implementations))]
    public async Task ARealImage_IsAccepted_WithTheDetectedTypeNotTheDeclaredOne(string impl)
    {
        var storage = Create(impl);

        var stored = await storage.UploadFileAsync(new MemoryStream(Png), "kapak.html", "text/html");

        stored.ContentType.Should().Be("image/png", "tür istemcinin beyanından değil içerikten gelir");
        stored.Url.Should().EndWith(".png", "uzantı da içerikten yazılır — .html beyanı diske taşınmaz");
        stored.SizeBytes.Should().Be(Png.Length);
        File.ReadAllBytes(Directory.GetFiles(_root).Single()).Should().Equal(Png);
    }
}
