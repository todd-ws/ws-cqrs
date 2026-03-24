using BringTheList.Domain.Entities;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly ApplicationDbContext _context;

    public UserProfileRepository(ApplicationDbContext context) => _context = context;

    public async Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.UserProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<UserProfile?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default)
        => await _context.UserProfiles.FirstOrDefaultAsync(u => u.EntraObjectId == entraObjectId, cancellationToken);

    public async Task<PagedList<UserProfile>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        var query = _context.UserProfiles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(u => u.DisplayName.Contains(searchTerm) || u.Email.Contains(searchTerm));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(u => u.DisplayName).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedList<UserProfile>(items, totalCount, pageNumber, pageSize);
    }

    public void Add(UserProfile profile) => _context.UserProfiles.Add(profile);
    public void Update(UserProfile profile) => _context.UserProfiles.Update(profile);
}
