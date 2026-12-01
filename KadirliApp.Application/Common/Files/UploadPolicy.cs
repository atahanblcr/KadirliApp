using System;
using System.Text;

namespace KadirliApp.Application.Common.Files;

/// <summary>
/// Faz 12.24a — <b>diske yazılacak bir dosyanın kurallarının TEK sahibi</b> (saf; G/Ç yok).
/// </summary>
/// <remarks>
/// <para>
/// 🔴 <b>Neden burada, çağıranda değil:</b> 12.24'e kadar bu kurallar (ad temizliği + magic-byte)
/// yalnız <c>FilesController</c>'da, yani <b>bir</b> çağıranda yaşıyordu. Panel <b>ikinci</b>
/// çağırandı ve korumayı tekrarlamıyordu (8 controller · 15 çağrı yeri) → en düşük panel rolü
/// yükleme dizininin dışına yazabiliyor ve görsel olmayan bir dosyayı API origin'inden
/// servis ettirebiliyordu. Kural artık diske yazmanın tek sahibinde
/// (<c>LocalFileStorageService</c>) uygulanıyor; yarın üçüncü bir çağıran yazılsa da
/// <b>kendiliğinden</b> korunur.
/// </para>
/// <para>
/// ⚠️ İzin verilen tek tür <b>görseldir</b>: projede görsel dışında bir dosya yükleyen
/// hiçbir akış yok (ölçüldü — her <c>accept</c> özniteliği <c>image/*</c>). Bir gün PDF gerekirse
/// bu küme <b>bilinçli</b> genişletilir; tür listesi başka hiçbir yerde tutulmaz.
/// </para>
/// </remarks>
public static class UploadPolicy
{
    /// <summary>Tek boyut tavanı (API'nin 10.1'den beri uyguladığı değer; panelde hiç yoktu).</summary>
    public const long MaxSizeBytes = 10 * 1024 * 1024;

    /// <summary>Dosya adının istemciden gelen kısmının tavanı (URL'de görünür; uzun ad bir şey katmaz).</summary>
    public const int MaxBaseNameLength = 60;

    /// <summary>İzin verilen görsel türleri — <b>içeriğin ilk baytlarından</b> tespit edilir.</summary>
    /// <remarks>
    /// <c>Content-Type</c> başlığına ve uzantıya <b>güvenilmez</b>: ikisi de istemcinin beyanıdır.
    /// GIF, haber aynası (12.12) kaynaktan GIF indirebildiği için kümede.
    /// </remarks>
    public static (string Mime, string Extension)? DetectImage(ReadOnlySpan<byte> header)
    {
        // JPEG: FF D8 FF
        if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            return ("image/jpeg", ".jpg");

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (header.Length >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
            && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
            return ("image/png", ".png");

        // WebP: "RIFF" .... "WEBP"
        if (header.Length >= 12 && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
            && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P')
            return ("image/webp", ".webp");

        // GIF: "GIF87a" / "GIF89a"
        if (header.Length >= 6 && header[0] == (byte)'G' && header[1] == (byte)'I' && header[2] == (byte)'F'
            && header[3] == (byte)'8' && (header[4] == (byte)'7' || header[4] == (byte)'9') && header[5] == (byte)'a')
            return ("image/gif", ".gif");

        return null;
    }

    /// <summary>
    /// İstemcinin verdiği addan <b>yalnız güvenli bir taban ad</b> üretir: dizin bileşeni,
    /// uzantı ve <c>[a-z0-9-_]</c> dışındaki her karakter atılır; sonuç boşsa <c>image</c>.
    /// </summary>
    /// <remarks>
    /// 🔑 Uzantı <b>buradan gelmez</b> — tespit edilen türden yazılır (<see cref="DetectImage"/>).
    /// Hem <c>/</c> hem <c>\</c> ayırıcı sayılır: <c>Path.GetFileName</c> Linux'ta <c>\</c>'yi
    /// ayırıcı saymaz, yani yalnız ona güvenen bir temizlik platforma göre farklı davranırdı.
    /// </remarks>
    public static string SafeBaseName(string? clientFileName)
    {
        var name = clientFileName ?? string.Empty;

        var lastSeparator = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
        if (lastSeparator >= 0) name = name[(lastSeparator + 1)..];

        var dot = name.LastIndexOf('.');
        if (dot >= 0) name = name[..dot];

        var sb = new StringBuilder(Math.Min(name.Length, MaxBaseNameLength));
        foreach (var ch in name.ToLowerInvariant())
        {
            if (sb.Length >= MaxBaseNameLength) break;
            if (ch is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_') sb.Append(ch);
        }

        return sb.Length == 0 ? "image" : sb.ToString();
    }
}
