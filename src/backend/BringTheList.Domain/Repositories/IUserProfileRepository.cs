using BringTheList.Domain.Entities;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Repositories;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserProfile?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default);
    Task<PagedList<UserProfile>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default);
    void Add(UserProfile profile);
    void Update(UserProfile profile);
}
