using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class TaskComment : Entity, IAuditableEntity
{
    private TaskComment() { }

    public string Content { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public Guid TodoTaskId { get; private set; }
    public UserProfile User { get; private set; } = null!;
    public TodoTask TodoTask { get; private set; } = null!;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public static TaskComment Create(string content, Guid userId, Guid todoTaskId)
    {
        return new TaskComment { Content = content, UserId = userId, TodoTaskId = todoTaskId };
    }

    public void Update(string content) => Content = content;
}
