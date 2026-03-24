using BringTheList.Domain.Entities;

namespace BringTheList.Domain.Repositories;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Tag>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<Tag?> GetByNameAsync(string name, Guid ownerId, CancellationToken cancellationToken = default);
    void Add(Tag tag);
    void Update(Tag tag);
    void Remove(Tag tag);
}
