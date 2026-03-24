using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class Subtask : Entity
{
    private Subtask() { }

    public string Title { get; private set; } = null!;
    public bool IsCompleted { get; private set; }
    public int SortOrder { get; private set; }
    public Guid TodoTaskId { get; private set; }
    public TodoTask TodoTask { get; private set; } = null!;

    public static Subtask Create(string title, Guid todoTaskId, int sortOrder = 0)
    {
        return new Subtask { Title = title, TodoTaskId = todoTaskId, SortOrder = sortOrder };
    }

    public void Update(string title) => Title = title;
    public void ToggleComplete() => IsCompleted = !IsCompleted;
    public void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
}
