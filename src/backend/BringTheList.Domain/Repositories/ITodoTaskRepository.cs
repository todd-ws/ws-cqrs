using BringTheList.Domain.Entities;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Repositories;

public interface ITodoTaskRepository
{
    Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedList<TodoTask>> GetPagedAsync(Guid ownerId, int pageNumber, int pageSize, Guid? projectId = null, string? searchTerm = null, CancellationToken cancellationToken = default);
    Task<List<TodoTask>> GetMyDayAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<TodoTask>> GetImportantAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<TodoTask>> GetPlannedAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<TodoTask>> GetAssignedToAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(TodoTask task);
    void Update(TodoTask task);
    void Remove(TodoTask task);
}
