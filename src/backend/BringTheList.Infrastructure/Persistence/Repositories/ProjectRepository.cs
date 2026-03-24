using BringTheList.Domain.Entities;
using BringTheList.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context) => _context = context;

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .Include(p => p.Sections.OrderBy(s => s.SortOrder))
            .Include(p => p.Collaborators).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Project>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .Include(p => p.Sections.OrderBy(s => s.SortOrder))
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Project>> GetSharedWithUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .Include(p => p.Sections.OrderBy(s => s.SortOrder))
            .Where(p => p.Collaborators.Any(c => c.UserId == userId))
            .OrderBy(p => p.SortOrder)
            .ToListAsync(cancellationToken);
    }

    public void Add(Project project) => _context.Projects.Add(project);
    public void Update(Project project) => _context.Projects.Update(project);
    public void Remove(Project project) => _context.Projects.Remove(project);
}
