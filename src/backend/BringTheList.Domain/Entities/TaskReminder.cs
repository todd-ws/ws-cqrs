using BringTheList.Domain.Enums;
using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class TaskReminder : Entity
{
    private TaskReminder() { }

    public ReminderType Type { get; private set; }
    public DateTime TriggerAt { get; private set; }
    public GeoLocation? Location { get; private set; }
    public bool IsSent { get; private set; }
    public Guid TodoTaskId { get; private set; }
    public TodoTask TodoTask { get; private set; } = null!;

    public static TaskReminder Create(ReminderType type, DateTime triggerAt, Guid todoTaskId, GeoLocation? location = null)
    {
        return new TaskReminder { Type = type, TriggerAt = triggerAt, TodoTaskId = todoTaskId, Location = location };
    }

    public void MarkAsSent() => IsSent = true;
}
