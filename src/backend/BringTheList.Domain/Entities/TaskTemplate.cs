using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class TaskTemplate : Entity
{
    private TaskTemplate() { }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public Priority DefaultPriority { get; private set; }
    public Guid OwnerId { get; private set; }
    public UserProfile Owner { get; private set; } = null!;

    public static TaskTemplate Create(string name, Guid ownerId, string? description = null, Priority defaultPriority = Priority.None)
    {
        return new TaskTemplate { Name = name, OwnerId = ownerId, Description = description, DefaultPriority = defaultPriority };
    }
}
