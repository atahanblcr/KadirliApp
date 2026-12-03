extern alias WebPanel;

using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using Guard = WebPanel::KadirliApp.Web.Common.PanelDataProtection;

namespace KadirliApp.Tests.Unit.Web;

/// <summary>
/// 🟠 12.24d / Play Gün 3 — panelin Data Protection anahtarları kalıcı ve Production'da
/// yol boşsa panel AÇILMAZ. İki yönlü: kapı Production'da boş yolu reddeder <b>ve</b>
/// geliştirmede/dolu yolda açılır — yoksa "her zaman reddet" diyen bir kapı da yeşil kalırdı.
/// </summary>
public class PanelDataProtectionTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "dpkeys-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    private static IHostEnvironment Env(string name)
    {
        var env = new Mock<IHostEnvironment>();
        env.SetupGet(e => e.EnvironmentName).Returns(name);
        return env.Object;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Production_WithoutKeysPath_RefusesToStart(string? path)
    {
        var act = () => Guard.Validate(Env(Environments.Production), path);
        act.Should().Throw<InvalidOperationException>().WithMessage("*DataProtection:KeysPath*");
    }

    [Fact]
    public void Production_WithKeysPath_Starts() =>
        FluentActions.Invoking(() => Guard.Validate(Env(Environments.Production), "/app/dpkeys"))
            .Should().NotThrow();

    [Fact]
    public void Development_WithoutKeysPath_Starts() =>
        FluentActions.Invoking(() => Guard.Validate(Env(Environments.Development), null))
            .Should().NotThrow("geliştirici paneli ayar vermeden açabilmeli");

    [Fact]
    public void Configure_PersistsKeysToTheGivenDirectory_AndPinsTheApplicationName()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [Guard.KeysPathKey] = _dir })
            .Build();

        Guard.Configure(services, cfg, Env(Environments.Production));
        using var provider = services.BuildServiceProvider();

        var repository = provider.GetRequiredService<IOptions<KeyManagementOptions>>().Value.XmlRepository;
        repository.Should().BeOfType<FileSystemXmlRepository>()
            .Which.Directory.FullName.Should().Be(new DirectoryInfo(_dir).FullName);

        // Anahtar gerçekten diske yazılıyor mu — ölç, varsayma.
        provider.GetRequiredService<IDataProtectionProvider>().CreateProtector("t").Protect("x");
        Directory.GetFiles(_dir, "key-*.xml").Should().NotBeEmpty();

        provider.GetRequiredService<IOptions<DataProtectionOptions>>().Value.ApplicationDiscriminator
            .Should().Be(Guard.ApplicationName,
                "varsayılan ad içerik kökünden türer; imajın yol düzeni değişince anahtarlar yerinde durur ama çerezler çözülemez");
    }

    [Fact]
    public void Dockerfile_CreatesTheKeysDirectory_AndPointsTheSettingAtIt()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "KadirliApp.sln"))) root = Directory.GetParent(root)!.FullName;
        var dockerfile = File.ReadAllText(Path.Combine(root, "KadirliApp.Web", "Dockerfile"));
        var compose = File.ReadAllText(Path.Combine(root, "docker-compose.prod.yml"));

        dockerfile.Should().Contain("mkdir -p /app/dpkeys && chown app:app /app/dpkeys",
            "süreç root değil — dizin yazılamazsa anahtar her açılışta yeniden üretilir");
        dockerfile.Should().Contain("DataProtection__KeysPath=/app/dpkeys");
        compose.Should().Contain("dpkeys:/app/dpkeys",
            "volume bağlanmazsa anahtar konteynerle ölür — kapı geçer ama koruma yoktur");
    }
}
