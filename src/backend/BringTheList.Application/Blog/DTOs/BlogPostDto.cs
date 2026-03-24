namespace BringTheList.Application.Blog.DTOs;

public class BlogPostDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? Excerpt { get; set; }
    public string? FeaturedImageUrl { get; set; }
    public Guid AuthorId { get; set; }
    public string? AuthorDisplayName { get; set; }
    public Guid? CategoryId { get; set; }
    public int Status { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public string? SeoMetaTitle { get; set; }
    public string? SeoMetaDescription { get; set; }
    public string? SeoKeywords { get; set; }
    public DateTime CreatedAt { get; set; }
}
