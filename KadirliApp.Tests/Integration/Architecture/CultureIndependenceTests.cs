using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace KadirliApp.Tests.Integration.Architecture;

/// <summary>
/// 4 Ara 2026 — API süreci <c>InvariantGlobalization=true</c> ile koşar: orada adla kültür araması
/// (<c>CultureInfo.GetCultureInfo("tr-TR")</c>) <c>CultureNotFoundException</c> fırlatır.
/// </summary>
/// <remarks>
/// <para>
/// 🐛 Canlı doğrulamada bulundu: <c>PublicationNotifier</c>'ın statik alanı <c>tr-TR</c> arıyordu → sınıf API
/// sürecinde hiç başlatılamıyordu ve yeni "kampanya başlarken" işi her koşuda çöktü (3 Ara'dan beri API'deki
/// her <c>PublicationNotifier</c> yolu da). <b>Hiçbir test görmedi</b>: panel ve test süreci kültürlü çalışır,
/// sınıfı API sürecinde çalıştıran tek şey zamanlanmış işti.
/// </para>
/// <para>
/// Kapsam <b>dizinden türer</b>: API'nin yüklediği dört katmanın (Domain · Application · Infrastructure · Api)
/// her <c>.cs</c> dosyası. Panel (<c>KadirliApp.Web</c>) kültürlü çalışır ve <c>tr-TR</c> kullanır — kapsam dışı.
/// ⚠️ Bu bir kaynak taramasıdır: kültür adı bir değişkenden gelirse göremez (bilinen sınır).
/// </para>
/// </remarks>
public class CultureIndependenceTests
{
    internal static readonly Regex NamedCultureLookup = new(
        @"(GetCultureInfo|CreateSpecificCulture|new\s+CultureInfo)\s*\(\s*""(?!"")[^""]+""",
        RegexOptions.Compiled);

    private static string Root()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "KadirliApp.sln"))) dir = Directory.GetParent(dir)!.FullName;
        return dir;
    }

    [Fact]
    public void TheApi_RunsInInvariantGlobalizationMode()
    {
        // Kuralın varlık sebebi. Bu ayar kalkarsa kural gevşetilebilir — ama bilerek, bu test kırmızıya dönerek.
        File.ReadAllText(Path.Combine(Root(), "KadirliApp.Api", "KadirliApp.Api.csproj"))
            .Should().Contain("<InvariantGlobalization>true</InvariantGlobalization>");
    }

    [Fact]
    public void CodeLoadedByTheApi_NeverLooksUpACultureByName()
    {
        var root = Root();
        var offenders = new[] { "KadirliApp.Domain", "KadirliApp.Application", "KadirliApp.Infrastructure", "KadirliApp.Api" }
            .SelectMany(p => Directory.EnumerateFiles(Path.Combine(root, p), "*.cs", SearchOption.AllDirectories))
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .SelectMany(f => File.ReadAllLines(f)
                .Select((line, i) => (f, i, line))
                .Where(x => !x.line.TrimStart().StartsWith("//") && !x.line.TrimStart().StartsWith("///"))
                .Where(x => NamedCultureLookup.IsMatch(x.line))
                .Select(x => $"{Path.GetRelativePath(root, x.f)}:{x.i + 1}"))
            .ToList();

        offenders.Should().BeEmpty(
            "API InvariantGlobalization ile koşar; adla kültür araması orada CultureNotFoundException fırlatır " +
            "(4 Ara 2026: PublicationNotifier API'de hiç başlatılamıyordu). Bulunanlar: {0}", string.Join(", ", offenders));
    }

    [Theory]
    [InlineData("CultureInfo.GetCultureInfo(\"tr-TR\")", true)]
    [InlineData("new CultureInfo(\"tr\")", true)]
    [InlineData("CultureInfo.CreateSpecificCulture( \"en-US\" )", true)]
    [InlineData("CultureInfo.InvariantCulture", false)]
    [InlineData("CultureInfo.GetCultureInfo(\"\")", false)]
    public void TheScan_SeesWhatItMustSee(string line, bool expected) =>
        NamedCultureLookup.IsMatch(line).Should().Be(expected);
}
