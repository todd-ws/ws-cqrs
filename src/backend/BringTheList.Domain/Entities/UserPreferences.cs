using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class UserPreferences : Entity
{
    private UserPreferences() { }

    public Guid UserId { get; private set; }
    public string Theme { get; private set; } = "system";
    public Guid? DefaultProjectId { get; private set; }
    public string NotificationSettings { get; private set; } = "{}"; // JSON
    public UserProfile User { get; private set; } = null!;

    public static UserPreferences Create(Guid userId)
    {
        return new UserPreferences { UserId = userId };
    }

    public void Update(string theme, Guid? defaultProjectId, string notificationSettings)
    {
        Theme = theme;
        DefaultProjectId = defaultProjectId;
        NotificationSettings = notificationSettings;
    }
}
