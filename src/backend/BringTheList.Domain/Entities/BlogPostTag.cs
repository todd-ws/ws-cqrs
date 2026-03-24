namespace BringTheList.Domain.Entities;

public class BlogPostTag
{
    private BlogPostTag() { }

    public Guid BlogPostId { get; private set; }
    public BlogPost BlogPost { get; private set; } = null!;
    public Guid BlogTagId { get; private set; }
    public BlogTag BlogTag { get; private set; } = null!;

    public static BlogPostTag Create(Guid blogPostId, Guid blogTagId)
    {
        return new BlogPostTag { BlogPostId = blogPostId, BlogTagId = blogTagId };
    }
}
