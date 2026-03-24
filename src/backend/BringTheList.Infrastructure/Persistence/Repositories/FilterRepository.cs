using BringTheList.Domain.Entities;
using BringTheList.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class FilterRepository : IFilterRepository
{
    private readonly ApplicationDbContext _context;

    public FilterRepository(ApplicationDbContext context) => _context = context;

    public async Task<Filter?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Filters.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public async Task<List<Filter>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Filters.Where(f => f.UserId == userId).OrderBy(f => f.Name).ToListAsync(cancellationToken);

    public void Add(Filter filter) => _context.Filters.Add(filter);
    public void Update(Filter filter) => _context.Filters.Update(filter);
    public void Remove(Filter filter) => _context.Filters.Remove(filter);
}
