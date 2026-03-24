using BringTheList.Domain.Entities;
using BringTheList.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class TagRepository : ITagRepository
{
    private readonly ApplicationDbContext _context;

    public TagRepository(ApplicationDbContext context) => _context = context;

    public async Task<Tag?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Tags.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<List<Tag>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default)
        => await _context.Tags.Where(t => t.OwnerId == ownerId).OrderBy(t => t.Name).ToListAsync(cancellationToken);

    public async Task<Tag?> GetByNameAsync(string name, Guid ownerId, CancellationToken cancellationToken = default)
        => await _context.Tags.FirstOrDefaultAsync(t => t.Name == name && t.OwnerId == ownerId, cancellationToken);

    public void Add(Tag tag) => _context.Tags.Add(tag);
    public void Update(Tag tag) => _context.Tags.Update(tag);
    public void Remove(Tag tag) => _context.Tags.Remove(tag);
}
