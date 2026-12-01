using FluentAssertions;
using KadirliApp.Application.Common.Files;
using Xunit;

namespace KadirliApp.Tests.Unit.Application.Files;

/// <summary>
/// Faz 12.24a — yükleme kapısının <b>saf</b> ayağı: ad temizleyici ve içerikten tür tespiti.
/// </summary>
public class UploadPolicyTests
{
    [Theory]
    [InlineData("../../wwwroot/js/panel.js", "panel")]
    [InlineData("..\\..\\wwwroot\\js\\panel.js", "panel")]
    [InlineData("/etc/passwd", "passwd")]
    [InlineData("kapak.png", "kapak")]
    [InlineData("Kapak Fotoğrafı.JPG", "kapakfotoraf")]
    [InlineData("..", "image")]
    [InlineData("", "image")]
    [InlineData(null, "image")]
    [InlineData("çğıöşü.png", "image")]
    [InlineData("a.b.c.html", "abc")]
    public void SafeBaseName_KeepsOnlyAWhitelistedBaseName(string? input, string expected)
    {
        var result = UploadPolicy.SafeBaseName(input);

        result.Should().Be(expected);
        result.Should().MatchRegex("^[a-z0-9_-]+$", "taban ad yalnız beyaz listeden oluşmalı — ayırıcı, nokta, boşluk yok");
    }

    [Fact]
    public void SafeBaseName_IsCapped()
        => UploadPolicy.SafeBaseName(new string('a', 500) + ".png").Length.Should().Be(UploadPolicy.MaxBaseNameLength);

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, "image/jpeg", ".jpg")]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, "image/png", ".png")]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 0, 0, 0, 0, 0x57, 0x45, 0x42, 0x50 }, "image/webp", ".webp")]
    [InlineData(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 }, "image/gif", ".gif")]
    public void DetectImage_RecognisesTheAllowedFormatsFromContent(byte[] header, string mime, string ext)
        => UploadPolicy.DetectImage(header).Should().Be((mime, ext));

    [Theory]
    [InlineData("<html><script>alert(1)</script></html>")]
    [InlineData("<svg xmlns=\"http://www.w3.org/2000/svg\" onload=\"alert(1)\"/>")]
    [InlineData("RIFF....WAVE")]
    [InlineData("")]
    public void DetectImage_RejectsEverythingElse(string content)
        => UploadPolicy.DetectImage(System.Text.Encoding.UTF8.GetBytes(content)).Should().BeNull();
}
