namespace BringTheList.Domain.Entities;

public class TaskTag
{
    private TaskTag() { }

    public Guid TodoTaskId { get; private set; }
    public TodoTask TodoTask { get; private set; } = null!;
    public Guid TagId { get; private set; }
    public Tag Tag { get; private set; } = null!;

    public static TaskTag Create(Guid todoTaskId, Guid tagId)
    {
        return new TaskTag { TodoTaskId = todoTaskId, TagId = tagId };
    }
}
