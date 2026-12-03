using FluentAssertions;
using KadirliApp.Application.Features.Auth;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.Auth;

/// <summary>3 Ara 2026 — e-posta adresinin tek biçimlendirme sahibi (§7 madde 98).</summary>
public class EmailAddressesTests
{
    [Theory]
    [InlineData("Ali@Gmail.com", "ali@gmail.com")]
    [InlineData("  ayse.yilmaz@ornek.com.tr ", "ayse.yilmaz@ornek.com.tr")]
    [InlineData("a+etiket@ornek.com", "a+etiket@ornek.com")]
    public void Valid_addresses_are_trimmed_and_lowercased(string raw, string expected) =>
        EmailAddresses.Normalize(raw).Should().Be(expected);

    /// <summary>
    /// ⚠️ Gmail nokta/artı takma adları bilerek BİRLEŞTİRİLMEZ — sağlayıcıya özgü kural tahmindir;
    /// yanlış tahmin iki kişiyi tek hesaba bağlar.
    /// </summary>
    [Fact]
    public void Provider_specific_aliases_are_not_merged() =>
        EmailAddresses.Normalize("a.b@gmail.com").Should().NotBe(EmailAddresses.Normalize("ab@gmail.com"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("adres")]
    [InlineData("a@b")]
    [InlineData("@ornek.com")]
    [InlineData("iki@@ornek.com")]
    [InlineData("bosluk var@ornek.com")]
    [InlineData("Ali <ali@ornek.com>")]
    [InlineData("a@.ornek.com")]
    [InlineData("a@ornek.com.")]
    public void Invalid_addresses_are_rejected(string? raw) =>
        EmailAddresses.Normalize(raw).Should().BeNull();

    [Fact]
    public void Overlong_addresses_are_rejected() =>
        EmailAddresses.Normalize(new string('a', 250) + "@x.com").Should().BeNull();
}
