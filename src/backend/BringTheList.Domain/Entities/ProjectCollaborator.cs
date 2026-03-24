using BringTheList.Domain.Enums;

namespace BringTheList.Domain.Entities;

public class ProjectCollaborator
{
    private ProjectCollaborator() { }

    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public CollaboratorRole Role { get; private set; }
    public Project Project { get; private set; } = null!;
    public UserProfile User { get; private set; } = null!;

    public static ProjectCollaborator Create(Guid projectId, Guid userId, CollaboratorRole role)
    {
        return new ProjectCollaborator { ProjectId = projectId, UserId = userId, Role = role };
    }

    public void SetRole(CollaboratorRole role) => Role = role;
}
