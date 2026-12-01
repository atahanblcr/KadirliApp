using System;

namespace KadirliApp.Application.Features.Users.DTOs;

public class UpdateUserDto
{
    /// <summary>Y18: boş bırakılabilir (sosyal hesap). ⚠️ Nullable olmak ZORUNDA — MVC null olamayan
    /// başvuru tipini örtük <c>[Required]</c> sayar ve telefonsuz hesap panelden hiç kaydedilemezdi.</summary>
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Username { get; set; }
    public int? Age { get; set; }
    public int Role { get; set; }
    public Guid? PrimaryNeighborhoodId { get; set; }
    public string? LocationType { get; set; }
    public bool IsActive { get; set; } = true;
}
