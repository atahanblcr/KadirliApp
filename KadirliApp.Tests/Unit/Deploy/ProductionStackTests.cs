using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace KadirliApp.Tests.Unit.Deploy;

/// <summary>
/// Play Gün 3 (3 Ara 2026) — üretim yığınının (<c>docker-compose.prod.yml</c>) kararları.
/// </summary>
/// <remarks>
/// 12.21'den beri yığını hiçbir test okumuyordu ve 1 Ara master analizinin dört bulgusu
/// (Y3 · Y4 · Y14 · Y15) tam olarak buradaydı — dördü de <b>sessiz</b> sınıftan: yığın açılır,
/// uçlar 200 döner, yalnız push gitmez / herkes tek IP görünür / e-posta loga yazılır.
/// Kaynak taraması bilinçli: compose bir <b>metin</b> sözleşmesidir, çalışan bir uygulama değil.
/// </remarks>
public class ProductionStackTests
{
    private static readonly string Root = FindRoot();
    private static readonly string Compose = File.ReadAllText(Path.Combine(Root, "docker-compose.prod.yml"));
    private static readonly string Template = File.ReadAllText(Path.Combine(Root, ".env.prod.example"));

    private static string FindRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "KadirliApp.sln"))) dir = Directory.GetParent(dir)!.FullName;
        return dir;
    }

    /// <summary>İki boşlukla girintili bir servis bloğu (bir sonraki servise kadar).</summary>
    private static string Service(string name)
    {
        var match = Regex.Match(Compose, $@"(?ms)^  {name}:\n(.*?)(?=^  [a-z_]+:\n|^[a-z]|\z)");
        match.Success.Should().BeTrue($"compose'da '{name}' servisi olmalı");
        return match.Groups[1].Value;
    }

    /// <summary>YAML yorumlarını atar — bir notta geçen ad "kullanılıyor" sayılmasın.</summary>
    private static string WithoutComments(string text) =>
        string.Join('\n', text.Split('\n').Select(l => Regex.Replace(l, @"(^|\s)#.*$", "")));

    [Fact]
    public void Y4_TrustedProxyNetwork_DefaultsToTheStacksOwnFixedSubnet()
    {
        var subnetDefault = Regex.Match(Compose, @"subnet: \$\{STACK_SUBNET:-([^}]+)\}");
        subnetDefault.Success.Should().BeTrue("ağ alt ağı sabit olmalı — Docker'ın rastgele seçtiği alt ağ vekille eşleşmez");

        var trusted = Regex.Matches(Compose,
            @"ForwardedHeaders__KnownNetworks__0: \$\{TRUSTED_PROXY_NETWORK:-\$\{STACK_SUBNET:-([^}]+)\}\}");
        trusted.Should().HaveCount(2, "api VE panel aynı kurala bağlı");
        trusted.Select(m => m.Groups[1].Value).Should().AllBe(subnetDefault.Groups[1].Value,
            "güvenilen ağ ile yığının alt ağı ayrışırsa bütün kullanıcılar vekilin tek IP'si görünür");

        WithoutComments(Template).Should().NotContain("TRUSTED_PROXY_NETWORK=10.0.0.0/8",
            "eski şablon değeri Docker'ın hiçbir varsayılan ağıyla eşleşmiyordu");
    }

    [Fact]
    public void Y3_PushIsWiredToTheApi_AndOnlyToTheApi()
    {
        var api = Service("api");
        api.Should().Contain("Fcm__Provider: ${FCM_PROVIDER");
        api.Should().Contain("Fcm__ServiceAccountKeyPath: /run/secrets/fcm/service-account.json");
        api.Should().MatchRegex(@":/run/secrets/fcm:ro",
            "anahtar imaja girmez; salt-okunur ve DİZİN olarak bağlanır");

        Service("web").Should().NotContain("Fcm__",
            "push'u yalnız işler gönderir ve işlerin tek sahibi api (BackgroundJobOwnershipTests)");
    }

    [Fact]
    public void Y14_EmailSettingsComeFromOneAnchor_MergedIntoBothServices()
    {
        var anchor = Regex.Match(Compose, @"(?ms)^x-email: &email-env\n(.*?)(?=^\S)").Groups[1].Value;
        foreach (var key in new[] { "Email__Provider", "Email__Smtp__Host", "Email__Smtp__Username",
                                    "Email__Smtp__Password", "Email__Smtp__FromAddress", "Security__AlertEmailEnabled" })
            anchor.Should().Contain(key + ":", $"{key} konteynere ulaşmazsa SmtpEmailService ilk gönderimde patlar");

        Service("api").Should().Contain("<<: *email-env");
        Service("web").Should().Contain("<<: *email-env",
            "panelin 'uyarı kanalını şimdi dene' butonu panel sürecinde koşar — başka kanalı sınamasın");

        // Çapa dışında elle yazılmış bir e-posta satırı = iki doğru kaynak.
        WithoutComments(Service("api") + Service("web")).Should().NotContain("Email__",
            "e-posta ayarları YALNIZ çapadan gelir");
    }

    [Fact]
    public void AdminSurfaces_AreBoundToLoopback_OnlyTheTlsProxyIsPublic()
    {
        Service("web").Should().Contain("\"127.0.0.1:${WEB_PORT:-8081}:8080\"", "panel internete açılmaz");
        Service("api").Should().Contain("\"127.0.0.1:${API_PORT:-8080}:8080\"", "API'ye dışarıdan yalnız TLS ile");
        Service("seq").Should().Contain("\"127.0.0.1:");
        Service("caddy").Should().Contain("\"443:443\"");
        File.ReadAllText(Path.Combine(Root, "deploy", "Caddyfile")).Should().Contain("reverse_proxy api:8080")
            .And.NotContain("web:8080", "panel vekilden yayınlanmaz");
    }

    [Fact]
    public void Panel_KeepsItsDataProtectionKeysOnAVolume()
    {
        Service("web").Should().Contain("- dpkeys:/app/dpkeys");
        Regex.IsMatch(Compose, @"(?m)^  dpkeys:").Should().BeTrue("adlandırılmış volume tanımlı olmalı");
    }

    /// <summary>
    /// 🔑 <b>İki yönlü şablon kilidi</b> — Y14'ün sınıfı: şablon bir değişken önerir, compose onu
    /// konteynere hiç geçirmez (ya da tersi: compose zorunlu bir değişken ister, şablon söylemez).
    /// İki hâlin de belirtisi açılışta değil, ilk kullanımda çıkar.
    /// </summary>
    [Fact]
    public void Template_And_Compose_AgreeOnEveryVariable()
    {
        var composeVars = Regex.Matches(WithoutComments(Compose), @"\$\{([A-Z0-9_]+)(:-[^}]*)?\}")
            .Select(m => (Name: m.Groups[1].Value, HasDefault: m.Groups[2].Success))
            .ToList();
        var referenced = composeVars.Select(v => v.Name).ToHashSet();
        var required = composeVars.Where(v => !v.HasDefault).Select(v => v.Name).ToHashSet();

        var templateLines = Template.Split('\n').Select(l => l.Trim()).ToList();
        var templateSet = templateLines.Where(l => Regex.IsMatch(l, @"^[A-Z0-9_]+="))
            .Select(l => l[..l.IndexOf('=')]).ToHashSet();
        var templateMentioned = templateLines.Where(l => Regex.IsMatch(l, @"^#\s*[A-Z0-9_]+="))
            .Select(l => Regex.Match(l, @"^#\s*([A-Z0-9_]+)=").Groups[1].Value).ToHashSet();

        templateSet.Except(referenced).Should().BeEmpty(
            "şablonda doldurulan ama compose'un konteynere hiç geçirmediği değişken = Y14 (sessizce yok sayılır)");
        required.Except(templateSet).Except(templateMentioned).Should().BeEmpty(
            "compose'un varsayılansız istediği her değişken şablonda söylenmeli");
    }
}
