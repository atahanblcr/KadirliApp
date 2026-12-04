extern alias WebPanel;

using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;
using PanelValidationMessages = WebPanel::KadirliApp.Web.Common.PanelValidationMessages;

namespace KadirliApp.Tests.Integration.Panel;

/// <summary>
/// 12.24e — panel doğrulama mesajları Türkçe (Değişmez Kural #6). Tek sahip:
/// <see cref="PanelValidationMessages"/>. Canlı bulgu: gövdesiz duyuru formunda
/// <c>"The Body field is required."</c>.
/// </summary>
[Collection(PanelCollection.Name)]
public class PanelValidationMessagesTests
{
    private static readonly string[] EnglishMarkers =
    {
        "field is required", "is not valid", "is invalid", "must be a number", "A value for the", "The value"
    };

    private readonly WebPanelApplicationFactory _factory;

    public PanelValidationMessagesTests(WebPanelApplicationFactory factory) => _factory = factory;

    /// <summary>
    /// Davranış ayağı — canlı panelde yeniden üretilen iki sınıf aynı gönderimde: örtük <c>[Required]</c>
    /// (null-olmayan <c>string Description</c> → "The Description field is required.") ve bağlama hatası
    /// (<c>Price = "abc"</c> → "The value 'abc' is not valid for Price."). İlan formu seçildi çünkü iki
    /// alanın da <c>asp-validation-for</c>'u var — mesaj gerçekten <b>ekranda</b> görünüyor.
    /// İngilizce işaretleri tüm gövdede aranır: istemci tarafı <c>data-val-*</c> öznitelikleri dahil
    /// (ilk koşu <c>data-val-required="The Priority field is required."</c>'ı orada yakaladı).
    /// </summary>
    [Fact]
    public async Task AnInvalidPanelForm_ShowsTurkishMessages()
    {
        var client = await _factory.SuperAdminAsync();

        var response = await client.PostFormAsync("/AdsAdmin/Create", new Dictionary<string, string>
        {
            ["Title"] = "Doğrulama denemesi",
            ["Price"] = "abc"
        });
        var body = await response.ReadDecodedBodyAsync();

        body.Should().Contain(PanelValidationMessages.Required, "gövdesiz form örtük [Required]'a takılır");
        body.Should().Contain(PanelValidationMessages.Invalid, "'abc' bir sayıya bağlanamaz");
        foreach (var marker in EnglishMarkers)
            body.Should().NotContain(marker, "panelde İngilizce doğrulama mesajı gösterilmez (12.24e)");
    }

    /// <summary>
    /// Yapısal ayak — model bağlama mesaj sağlayıcısının <b>her</b> erişimcisi yansımayla taranır.
    /// Kapsam çatıdan türer: ASP.NET yarın yeni bir erişimci eklerse ve biz onu Türkçeleştirmezsek
    /// burada kırmızıya düşer (elle tutulan bir liste olsaydı sessizce İngilizce kalırdı).
    /// </summary>
    [Fact]
    public void EveryModelBindingMessage_IsTurkish()
    {
        var provider = _factory.Services.GetRequiredService<IOptions<MvcOptions>>().Value.ModelBindingMessageProvider;
        var accessors = provider.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => typeof(Delegate).IsAssignableFrom(p.PropertyType))
            .ToList();

        accessors.Should().HaveCountGreaterThanOrEqualTo(11, "sağlayıcı 11 erişimci taşıyor; sayı çökerse tarama kördür");

        var turkish = new[] { PanelValidationMessages.Required, PanelValidationMessages.Invalid, PanelValidationMessages.MustBeNumber };
        var offenders = accessors
            .Select(p =>
            {
                var d = (Delegate)p.GetValue(provider)!;
                var args = d.Method.GetParameters().Select(_ => (object?)"X").ToArray();
                return (p.Name, Message: (string)d.DynamicInvoke(args)!);
            })
            .Where(x => !turkish.Contains(x.Message))
            .Select(x => $"{x.Name} → \"{x.Message}\"")
            .ToList();

        offenders.Should().BeEmpty("panelin model bağlama mesajları Türkçe olmalı: {0}", string.Join(" | ", offenders));
    }

    /// <summary>
    /// İki yönlü: mesajsız öznitelik Türkçe varsayılanı alır, mesajı <b>yazılmış</b> olana dokunulmaz
    /// (yoksa <c>"Başlık zorunludur."</c> gibi alanı adlandıran özel mesajlar genel bir cümleye ezilirdi).
    /// </summary>
    [Fact]
    public void ExplicitMessages_AreLeftAlone_AndBareOnesGetTurkish()
    {
        PanelValidationMessages.DefaultMessageFor(new RequiredAttribute { ErrorMessage = "Başlık zorunludur." }).Should().BeNull();
        PanelValidationMessages.DefaultMessageFor(new RequiredAttribute()).Should().Be(PanelValidationMessages.Required);

        var length = new StringLengthAttribute(200) { MinimumLength = 3 };
        length.ErrorMessage = PanelValidationMessages.DefaultMessageFor(length);
        length.FormatErrorMessage("Title").Should().Be("3-200 karakter olmalıdır.");
    }

    /// <summary>
    /// Sıra kuralın parçası: Türkçeleştiren sağlayıcı örtük <c>[Required]</c>'ı ekleyen
    /// DataAnnotations sağlayıcısından <b>sonra</b> kayıtlı olmalı — önce koşsaydı örtük öznitelik
    /// henüz yoktu ve davranış testi kırmızıya düşerdi (yapısal olarak burada söylenir).
    /// </summary>
    [Fact]
    public void TheTranslatingProvider_RunsAfterDataAnnotations()
    {
        var providers = _factory.Services.GetRequiredService<IOptions<MvcOptions>>().Value.ModelMetadataDetailsProviders
            .Select(p => p.GetType().Name).ToList();

        var dataAnnotations = providers.FindIndex(n => n == "DataAnnotationsMetadataProvider");
        var ours = providers.FindIndex(n => n == "DataAnnotationMessages");

        dataAnnotations.Should().BeGreaterThanOrEqualTo(0);
        ours.Should().BeGreaterThan(dataAnnotations);
    }
}
