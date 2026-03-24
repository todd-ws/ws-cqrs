using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class TaskActivity : Entity
{
    private TaskActivity() { }

    public ActivityType Type { get; private set; }
    public string Description { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public Guid TodoTaskId { get; private set; }
    public DateTime OccurredAt { get; private set; }
    public UserProfile User { get; private set; } = null!;
    public TodoTask TodoTask { get; private set; } = null!;

    public static TaskActivity Create(ActivityType type, string description, Guid userId, Guid todoTaskId)
    {
        return new TaskActivity
        {
            Type = type, Description = description, UserId = userId,
            TodoTaskId = todoTaskId, OccurredAt = DateTime.UtcNow
        };
    }
}
