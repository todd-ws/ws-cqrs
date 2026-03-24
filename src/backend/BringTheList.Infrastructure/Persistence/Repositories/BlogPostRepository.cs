using BringTheList.Domain.Entities;
using BringTheList.Domain.Enums;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace BringTheList.Infrastructure.Persistence.Repositories;

public class BlogPostRepository : IBlogPostRepository
{
    private readonly ApplicationDbContext _context;

    public BlogPostRepository(ApplicationDbContext context) => _context = context;

    public async Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.BlogPosts.Include(b => b.Author).Include(b => b.Category)
            .Include(b => b.Tags).ThenInclude(t => t.BlogTag)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<BlogPost?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => await _context.BlogPosts.Include(b => b.Author).Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Slug == slug, cancellationToken);

    public async Task<PagedList<BlogPost>> GetPagedAsync(int pageNumber, int pageSize, BlogPostStatus? status = null, Guid? categoryId = null, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        var query = _context.BlogPosts.Include(b => b.Author).Include(b => b.Category).AsQueryable();
        if (status.HasValue) query = query.Where(b => b.Status == status.Value);
        if (categoryId.HasValue) query = query.Where(b => b.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(b => b.Title.Contains(searchTerm) || b.Content.Contains(searchTerm));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(b => b.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedList<BlogPost>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<List<BlogPost>> GetScheduledForPublishAsync(DateTime beforeDate, CancellationToken cancellationToken = default)
        => await _context.BlogPosts.Where(b => b.Status == BlogPostStatus.Review && b.ScheduledPublishDate != null && b.ScheduledPublishDate <= beforeDate).ToListAsync(cancellationToken);

    public void Add(BlogPost post) => _context.BlogPosts.Add(post);
    public void Update(BlogPost post) => _context.BlogPosts.Update(post);
    public void Remove(BlogPost post) => _context.BlogPosts.Remove(post);
}
