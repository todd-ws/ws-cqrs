using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class Notification : Entity
{
    private Notification() { }

    public Guid UserId { get; private set; }
    public string Type { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public bool IsRead { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public UserProfile User { get; private set; } = null!;

    public static Notification Create(Guid userId, string type, string title, string body, Guid? relatedEntityId = null)
    {
        return new Notification
        {
            UserId = userId, Type = type, Title = title, Body = body,
            RelatedEntityId = relatedEntityId, CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkAsRead() => IsRead = true;
}
