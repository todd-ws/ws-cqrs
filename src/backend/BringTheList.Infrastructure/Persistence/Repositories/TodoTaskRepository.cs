using BringTheList.Domain.Entities;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class TodoTaskRepository : ITodoTaskRepository
{
    private readonly ApplicationDbContext _context;

    public TodoTaskRepository(ApplicationDbContext context) => _context = context;

    public async Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks.OrderBy(s => s.SortOrder))
            .Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Include(t => t.Reminders)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<PagedList<TodoTask>> GetPagedAsync(Guid ownerId, int pageNumber, int pageSize, Guid? projectId = null, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Tasks
            .Include(t => t.Subtasks)
            .Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Where(t => t.OwnerId == ownerId)
            .AsQueryable();

        if (projectId.HasValue)
            query = query.Where(t => t.ProjectId == projectId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(t => t.Title.Contains(searchTerm) || (t.Description != null && t.Description.Contains(searchTerm)));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(t => t.SortOrder).ThenByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<TodoTask>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<List<TodoTask>> GetMyDayAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks).Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Where(t => t.OwnerId == ownerId && t.IsMyDay && t.Status == Domain.Enums.TodoTaskStatus.Active)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetImportantAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks).Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Where(t => t.OwnerId == ownerId && t.IsImportant && t.Status == Domain.Enums.TodoTaskStatus.Active)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetPlannedAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks).Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Where(t => t.OwnerId == ownerId && t.DueDate != null && t.Status == Domain.Enums.TodoTaskStatus.Active)
            .OrderBy(t => t.DueDate!.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetAssignedToAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks).Include(t => t.Tags).ThenInclude(tt => tt.Tag)
            .Where(t => t.AssignedToUserId == userId && t.Status == Domain.Enums.TodoTaskStatus.Active)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public void Add(TodoTask task) => _context.Tasks.Add(task);
    public void Update(TodoTask task) => _context.Tasks.Update(task);
    public void Remove(TodoTask task) => _context.Tasks.Remove(task);
}
