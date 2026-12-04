using FluentAssertions;
using Xunit;

namespace KadirliApp.Tests.Unit.Deploy;

/// <summary>
/// 12.24e — depo kökünde <b>betik yaşamaz</b>. Kökte üç ölü betik duruyordu (<c>gen_cqrs_phase4.py</c> 817 ·
/// <c>generate_domain.py</c> 382 satır — erken fazların iskele üreteçleri · <c>test_panel.sh</c> — artık var
/// olmayan <c>admin/admin</c> hesabıyla <c>:5002</c>'ye giden bir duman testi), üçü de <b>0 başvurulu</b>
/// (ölçüldü). 12.20b *"diskteki her varlığa başvuran var mı?"* kilidini yazmıştı ama kapsamı
/// <c>wwwroot</c>'tu — depo kökü dışarıda kaldı (12.24'ün dersi: kapsam hatanın sınıfı kadar geniş olmalı).
/// </summary>
/// <remarks>
/// Çalışan betiklerin yeri bellidir: <c>deploy/</c> (yedek · geri yükleme) · <c>perf/</c> (k6) ·
/// <c>mobile/tool/</c>. Kapsam <b>dizinden türer</b>: kökteki her dosya taranır, elle tutulan bir ad
/// listesi yok. ⚠️ <c>.gitignore</c>'daki yerel dosyalar (<c>.env</c>) betik uzantısı taşımadığı için kapsam dışıdır.
/// </remarks>
public class RepositoryRootTests
{
    private static readonly string[] ScriptExtensions = { ".py", ".sh", ".ps1", ".bat", ".cmd", ".js", ".rb" };

    private static string FindRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "KadirliApp.sln"))) dir = Directory.GetParent(dir)!.FullName;
        return dir;
    }

    internal static IReadOnlyList<string> ScriptsIn(string directory) =>
        Directory.GetFiles(directory)
            .Where(f => ScriptExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
            .Select(Path.GetFileName)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList()!;

    [Fact]
    public void RepositoryRoot_HoldsNoScripts()
    {
        ScriptsIn(FindRoot()).Should().BeEmpty(
            "depo kökünde betik yaşamaz — çalışan betiğin yeri deploy/ · perf/ · mobile/tool/; " +
            "kökte kalanlar 12.24e'de ölü çıktı (0 başvuru)");
    }

    /// <summary>
    /// Kilidin kendisinin kör olmadığının kanıtı: tarayıcı bir betiği gerçekten <b>görüyor</b>.
    /// Yoksa uzantı listesi boşalsa ya da yanlış dizin taransa yukarıdaki test sessizce yeşil kalırdı.
    /// </summary>
    [Fact]
    public void TheScan_SeesAPlantedScript()
    {
        var dir = Directory.CreateTempSubdirectory("root-scan-").FullName;
        try
        {
            File.WriteAllText(Path.Combine(dir, "gen_something.py"), "print(1)");
            File.WriteAllText(Path.Combine(dir, "README.md"), "# değil");

            ScriptsIn(dir).Should().Equal("gen_something.py");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
