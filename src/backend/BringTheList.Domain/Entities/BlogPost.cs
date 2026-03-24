using BringTheList.Domain.Enums;
using BringTheList.Domain.Events;
using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class BlogPost : AggregateRoot, IAuditableEntity, ISoftDeletable
{
    private readonly List<BlogPostTag> _tags = [];
    private readonly List<BlogComment> _comments = [];

    private BlogPost() { }

    public string Title { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public string? Excerpt { get; private set; }
    public string? FeaturedImageUrl { get; private set; }
    public Guid AuthorId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public BlogPostStatus Status { get; private set; }
    public DateTime? ScheduledPublishDate { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public SeoMetadata Seo { get; private set; } = SeoMetadata.Empty;
    public int ViewCount { get; private set; }

    public UserProfile Author { get; private set; } = null!;
    public BlogCategory? Category { get; private set; }
    public IReadOnlyCollection<BlogPostTag> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<BlogComment> Comments => _comments.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public static BlogPost Create(string title, string slug, string content, Guid authorId, string? excerpt = null, Guid? categoryId = null)
    {
        return new BlogPost
        {
            Title = title, Slug = slug, Content = content, AuthorId = authorId,
            Excerpt = excerpt, CategoryId = categoryId, Status = BlogPostStatus.Draft
        };
    }

    public void Update(string title, string slug, string content, string? excerpt, string? featuredImageUrl, Guid? categoryId)
    {
        Title = title; Slug = slug; Content = content; Excerpt = excerpt;
        FeaturedImageUrl = featuredImageUrl; CategoryId = categoryId;
    }

    public void UpdateSeo(SeoMetadata seo) => Seo = seo;

    public void Publish()
    {
        Status = BlogPostStatus.Published;
        PublishedAt = DateTime.UtcNow;
        RaiseDomainEvent(new BlogPostPublishedEvent(Id, AuthorId));
    }

    public void Archive() => Status = BlogPostStatus.Archived;
    public void SubmitForReview() => Status = BlogPostStatus.Review;
    public void SchedulePublish(DateTime date) { ScheduledPublishDate = date; Status = BlogPostStatus.Review; }
    public void IncrementViewCount() => ViewCount++;
}
