using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class UserProfile : Entity, IAuditableEntity
{
    private UserProfile() { }

    public string EntraObjectId { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string? AvatarUrl { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsDisabled { get; private set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public static UserProfile Create(string entraObjectId, string email, string displayName, UserRole role = UserRole.User)
    {
        return new UserProfile { EntraObjectId = entraObjectId, Email = email, DisplayName = displayName, Role = role };
    }

    public void UpdateProfile(string displayName, string? avatarUrl) { DisplayName = displayName; AvatarUrl = avatarUrl; }
    public void SetRole(UserRole role) => Role = role;
    public void Disable() => IsDisabled = true;
    public void Enable() => IsDisabled = false;
}
