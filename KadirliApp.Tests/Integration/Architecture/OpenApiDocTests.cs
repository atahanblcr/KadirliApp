using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using Xunit;

namespace KadirliApp.Tests.Integration.Architecture;

/// <summary>
/// 4 Ara 2026 — <c>docs/openapi.json</c> çalışan API'nin ürettiği şemayla <b>birebir</b> aynı olmalı.
/// </summary>
/// <remarks>
/// <para>
/// 🐛 <b>Neden var:</b> <c>API_CONTRACT.md</c> openapi.json'ı <i>"kesin şema — çeliştiğinde openapi.json
/// kazanır"</i> diye tanıtıyor, ama onu hiçbir şey denetlemiyordu: 3 Ara'da eklenen
/// <c>/v1/auth/email/request</c> + <c>/verify</c> ve iki şeması bir gün boyunca dosyada <b>yoktu</b> ve
/// bunu yalnız elle yapılan bir karşılaştırma buldu. Faz 0 denetiminde de "üç alt-faz geride" teşhisi
/// konmuştu. Yani "yenilemeyi unutma" bir disiplin kuralıydı ve iki kez unutuldu.
/// </para>
/// <para>
/// 🔑 Karşılaştırma metin değil <b>yapı</b> üzerinde (girinti/sıra farkı kırmızı yapmaz) ve kaynak
/// Swashbuckle'ın kendi üreteci (<see cref="ISwaggerProvider"/>) — uçları yansımayla ayrıca saymak,
/// üretecin gördüğünden farklı bir küme sayıp yanlış yeşil verebilirdi.
/// </para>
/// <para>
/// Kırmızıysa: API'yi Development'ta başlatıp
/// <c>curl -s http://localhost:5005/swagger/v1/swagger.json</c> çıktısını 4 boşluk girintiyle
/// <c>docs/openapi.json</c>'a yazın ve <c>API_CONTRACT.md</c>'nin de değişikliği anlattığını doğrulayın.
/// </para>
/// </remarks>
public class OpenApiDocTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public OpenApiDocTests(CustomWebApplicationFactory factory) => _factory = factory;

    private static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "KadirliApp.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Depo kökü bulunamadı.");
    }

    private JsonNode Generated()
    {
        using var scope = _factory.Services.CreateScope();
        var doc = scope.ServiceProvider.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");

        using var text = new StringWriter();
        doc.SerializeAsV3(new OpenApiJsonWriter(text));
        return JsonNode.Parse(text.ToString())!;
    }

    [Fact]
    public void CommittedOpenApi_MatchesTheRunningApi()
    {
        var committed = JsonNode.Parse(File.ReadAllText(Path.Combine(RepositoryRoot(), "docs", "openapi.json")))!;
        var generated = Generated();

        if (JsonNode.DeepEquals(committed, generated)) return;

        // Ne değiştiğini SÖYLE — "eşit değil" tek başına yeniden üretmeye zorlar ama farkı gizler.
        static string[] Keys(JsonNode n, string section) =>
            (n[section] as JsonObject)?.Select(kv => kv.Key).ToArray() ?? Array.Empty<string>();
        static string[] Changed(JsonNode a, JsonNode b, string section) =>
            Keys(a, section).Intersect(Keys(b, section))
                .Where(k => !JsonNode.DeepEquals(a[section]![k], b[section]![k])).ToArray();

        var cSchemas = committed["components"]!; var gSchemas = generated["components"]!;

        var report = string.Join("\n", new[]
        {
            "eksik uç: " + string.Join(", ", Keys(generated, "paths").Except(Keys(committed, "paths"))),
            "fazla uç: " + string.Join(", ", Keys(committed, "paths").Except(Keys(generated, "paths"))),
            "değişen uç: " + string.Join(", ", Changed(committed, generated, "paths")),
            "eksik şema: " + string.Join(", ", Keys(gSchemas, "schemas").Except(Keys(cSchemas, "schemas"))),
            "fazla şema: " + string.Join(", ", Keys(cSchemas, "schemas").Except(Keys(gSchemas, "schemas"))),
            "değişen şema: " + string.Join(", ", Changed(cSchemas, gSchemas, "schemas")),
            // 4 Ara 2026: API kökü (`GET /`) silinince yalnız üst düzey `tags` listesi ayrıştı ve rapor
            // altı BOŞ satır verdi — kilit doğru kırmızıydı ama farkı söylemiyordu.
            "değişen üst düzey alan: " + string.Join(", ",
                (committed as JsonObject)!.Select(kv => kv.Key).Union((generated as JsonObject)!.Select(kv => kv.Key))
                    .Where(k => k is not "paths" and not "components" && !JsonNode.DeepEquals(committed[k], generated[k]))),
        });

        false.Should().BeTrue($"docs/openapi.json çalışan API'yle ayrışmış — yenileyin (bkz. sınıf yorumu):\n{report}");
    }
}
