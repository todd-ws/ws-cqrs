using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class Section : Entity
{
    private readonly List<TodoTask> _tasks = [];
    private Section() { }

    public string Name { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; } = null!;
    public IReadOnlyCollection<TodoTask> Tasks => _tasks.AsReadOnly();

    public static Section Create(string name, Guid projectId, int sortOrder = 0)
    {
        return new Section { Name = name, ProjectId = projectId, SortOrder = sortOrder };
    }

    public void Update(string name) => Name = name;
    public void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
}
