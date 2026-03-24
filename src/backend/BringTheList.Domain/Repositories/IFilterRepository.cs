using BringTheList.Domain.Entities;

namespace BringTheList.Domain.Repositories;

public interface IFilterRepository
{
    Task<Filter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Filter>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(Filter filter);
    void Update(Filter filter);
    void Remove(Filter filter);
}
