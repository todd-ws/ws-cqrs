using BringTheList.Domain.Events;
using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class Project : AggregateRoot, IAuditableEntity, ISoftDeletable
{
    private readonly List<Section> _sections = [];
    private readonly List<ProjectCollaborator> _collaborators = [];
    private readonly List<TodoTask> _tasks = [];

    private Project() { }

    public string Name { get; private set; } = null!;
    public string? Color { get; private set; }
    public string? Icon { get; private set; }
    public Guid OwnerId { get; private set; }
    public bool IsShared { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsFavorite { get; private set; }

    public UserProfile Owner { get; private set; } = null!;
    public IReadOnlyCollection<Section> Sections => _sections.AsReadOnly();
    public IReadOnlyCollection<ProjectCollaborator> Collaborators => _collaborators.AsReadOnly();
    public IReadOnlyCollection<TodoTask> Tasks => _tasks.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public static Project Create(string name, Guid ownerId, string? color = null, string? icon = null)
    {
        return new Project { Name = name, OwnerId = ownerId, Color = color, Icon = icon };
    }

    public void Update(string name, string? color, string? icon) { Name = name; Color = color; Icon = icon; }
    public void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
    public void ToggleFavorite() => IsFavorite = !IsFavorite;

    public Section AddSection(string name)
    {
        var section = Section.Create(name, Id, _sections.Count);
        _sections.Add(section);
        return section;
    }

    public void Share(Guid userId, Guid sharedByUserId, CollaboratorRole role = CollaboratorRole.Editor)
    {
        if (_collaborators.Any(c => c.UserId == userId)) return;
        _collaborators.Add(ProjectCollaborator.Create(Id, userId, role));
        IsShared = true;
        RaiseDomainEvent(new ProjectSharedEvent(Id, userId, sharedByUserId));
    }
}
