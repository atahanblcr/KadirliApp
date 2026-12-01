using System;
using System.Collections.Generic;
using System.Linq;
using KadirliApp.Domain.Entities;
using KadirliApp.Domain.Enums;

namespace KadirliApp.Application.Features.Users.DTOs;

/// <summary>Faz 10.3: GET/PATCH /v1/users/me yanıtı — profil + mahalle adı + bildirim tercihleri.</summary>
public class MyProfileDto
{
    public Guid Id { get; set; }
    /// <summary>
    /// Y18 (KARAR 1): Google/Apple ile açılan hesapta <c>null</c>. Alan kontrattan SİLİNMEDİ (§5); yalnız
    /// değeri boş olabilir — mobil <c>CurrentUser.phone</c> buna göre nullable.
    /// </summary>
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Username { get; set; }
    public int? Age { get; set; }
    public string Role { get; set; } = default!;
    public Guid? PrimaryNeighborhoodId { get; set; }
    public string? PrimaryNeighborhoodName { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public NotificationPreferencesDto NotificationPreferences { get; set; } = new();
    public DateTime? UsernameLastChangedAt { get; set; }
    public DateTime? NeighborhoodLastChangedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Faz 12.7 — bağlı sosyal hesaplar. Boş liste = yalnız telefon + OTP.
    /// </summary>
    /// <remarks>
    /// 🔑 <b>Ayrı bir uç açılmadı, alan buraya eklendi</b> (additive — §5). Mobilin
    /// "Bağlı hesaplar" ekranı (12.8) profili zaten çekiyor; ayrı bir <c>GET</c> ikinci bir
    /// yuvarlak yol ve <b>ikinci bir görünürlük kuralı</b> demek olurdu. Mağazadaki eski
    /// sürümler alanı tanımaz ve yok sayar.
    /// </remarks>
    public List<LinkedIdentityDto> LinkedIdentities { get; set; } = new();

    public static MyProfileDto FromUser(
        User user, string? neighborhoodName, IEnumerable<UserIdentity>? identities = null)
    {
        return new MyProfileDto
        {
            LinkedIdentities = (identities ?? Array.Empty<UserIdentity>())
                .OrderBy(x => x.Provider, StringComparer.Ordinal)
                .Select(LinkedIdentityDto.FromEntity)
                .ToList(),
            Id = user.Id,
            Phone = user.Phone,
            Email = user.Email,
            Username = user.Username,
            Age = user.Age,
            Role = user.Role.ToRoleString(),
            PrimaryNeighborhoodId = user.PrimaryNeighborhoodId,
            PrimaryNeighborhoodName = neighborhoodName,
            ProfilePhotoUrl = user.ProfilePhotoUrl,
            NotificationPreferences = NotificationPreferencesDto.FromEntity(user.NotificationPreferences),
            UsernameLastChangedAt = user.UsernameLastChangedAt,
            NeighborhoodLastChangedAt = user.NeighborhoodLastChangedAt,
            CreatedAt = user.CreatedAt
        };
    }
}

public class NotificationPreferencesDto
{
    public bool Announcements { get; set; } = true;
    public bool Deaths { get; set; } = true;
    public bool Pharmacy { get; set; } = true;
    public bool Events { get; set; } = true;
    public bool Ads { get; set; }
    public bool Campaigns { get; set; }

    /// <summary>Faz 12.15b — haber bildirimleri (additive; varsayılan <c>true</c>).</summary>
    /// <remarks>
    /// ⚠️ Mağazadaki <b>eski sürümler</b> bu alanı tanımaz ve yok sayar — ayar ekranlarında
    /// satır çıkmaz, tercih <c>true</c> kalır ve haber bildirimi almaya devam ederler.
    /// Bu doğru davranış: alan eklenmeden önceki hâl buydu (§5).
    /// </remarks>
    public bool News { get; set; } = true;

    public static NotificationPreferencesDto FromEntity(NotificationPreferences p) => new()
    {
        Announcements = p.Announcements,
        Deaths = p.Deaths,
        Pharmacy = p.Pharmacy,
        Events = p.Events,
        Ads = p.Ads,
        Campaigns = p.Campaigns,
        News = p.News
    };
}
