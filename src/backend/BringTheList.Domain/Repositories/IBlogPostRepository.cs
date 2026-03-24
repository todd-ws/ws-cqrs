using BringTheList.Domain.Entities;
using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Repositories;

public interface IBlogPostRepository
{
    Task<BlogPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BlogPost?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<PagedList<BlogPost>> GetPagedAsync(int pageNumber, int pageSize, BlogPostStatus? status = null, Guid? categoryId = null, string? searchTerm = null, CancellationToken cancellationToken = default);
    Task<List<BlogPost>> GetScheduledForPublishAsync(DateTime beforeDate, CancellationToken cancellationToken = default);
    void Add(BlogPost post);
    void Update(BlogPost post);
    void Remove(BlogPost post);
}
