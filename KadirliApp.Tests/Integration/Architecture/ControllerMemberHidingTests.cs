extern alias WebPanel;

using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace KadirliApp.Tests.Integration.Architecture;

/// <summary>
/// 12.24e — hiçbir controller, taban sınıfından (<see cref="ControllerBase"/> / <see cref="Controller"/>)
/// devraldığı bir yardımcıyı <b>aynı adla gizleyemez</b>.
/// </summary>
/// <remarks>
/// <para>
/// Bulgu: panelin <c>HomeController.StatusCode(int)</c> aksiyonu <c>ControllerBase.StatusCode(int)</c>'u
/// gizliyordu (<c>CS0114</c>, 13 derleme uyarısının arasında kayboluyordu). O sınıfa yazılacak bir
/// <c>return StatusCode(404);</c> derlenir, hata vermez ve durum sonucu yerine <b>markalı bir View + 200
/// olmayan ama beklenmedik bir gövde</b> döndürürdü — derleyici uyarısını kimse okumuyorsa tuzak sessizdir.
/// </para>
/// <para>
/// Kapsam <b>yansımayla türer</b>: API + panel derlemelerindeki her controller'ın kendi bildirdiği her
/// public örnek metodu, tabanlardaki public metot adlarıyla karşılaştırılır. Yarın yazılacak bir
/// <c>Ok()</c>, <c>File(...)</c> ya da <c>View(...)</c> aksiyonu da kendiliğinden yakalanır.
/// </para>
/// </remarks>
public class ControllerMemberHidingTests
{
    private static IEnumerable<Type> Controllers() =>
        new[] { typeof(KadirliApp.Api.Controllers.Admin.AdminApiControllerBase).Assembly, typeof(WebPanel::Program).Assembly }
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(t));

    internal static IReadOnlyList<string> HidingMembers(IEnumerable<Type> controllers) =>
        controllers
            .SelectMany(t =>
            {
                var inherited = new HashSet<string>(StringComparer.Ordinal);
                for (var b = t.BaseType; b is not null && b != typeof(object); b = b.BaseType)
                {
                    // Yalnız çatının tabanları: projenin kendi taban sınıflarındaki yardımcılar
                    // (ör. AdminApiControllerBase) bu kuralın konusu değil.
                    if (b.Assembly != typeof(ControllerBase).Assembly && b.Assembly != typeof(Controller).Assembly) continue;
                    foreach (var m in b.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                        inherited.Add(m.Name);
                }

                return t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(m => !m.IsSpecialName && !m.IsVirtual && inherited.Contains(m.Name))
                    .Select(m => $"{t.Name}.{m.Name}");
            })
            .Distinct()
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

    [Fact]
    public void TheScan_SeesControllers()
    {
        Controllers().Should().HaveCountGreaterThan(40, "API + panel birlikte 60+ controller barındırıyor");
    }

    [Fact]
    public void NoController_HidesAnInheritedFrameworkMember()
    {
        HidingMembers(Controllers()).Should().BeEmpty(
            "taban controller'ın bir yardımcısını aynı adla gizleyen aksiyon, o sınıfta yazılan " +
            "`return StatusCode(404)` gibi bir çağrıyı sessizce kendisine yönlendirir (12.24e, CS0114). " +
            "Metodu yeniden adlandırın, adres gerekiyorsa [ActionName(\"...\")] kullanın.");
    }

    /// <summary>Kilidin kör olmadığının kanıtı: bilerek gizleyen bir controller'ı görüyor.</summary>
    [Fact]
    public void TheScan_SeesAPlantedHidingAction()
    {
        HidingMembers(new[] { typeof(HidingFixtureController) })
            .Should().Equal("HidingFixtureController.StatusCode");
    }

#pragma warning disable CS0114, CS0108
    private sealed class HidingFixtureController : Controller
    {
        public IActionResult StatusCode(int code) => Ok(code);
        public IActionResult Index() => Ok();
    }
#pragma warning restore CS0114, CS0108
}
