using BringTheList.Domain.Entities;

namespace BringTheList.Domain.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Project>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<Project>> GetSharedWithUserAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(Project project);
    void Update(Project project);
    void Remove(Project project);
}
