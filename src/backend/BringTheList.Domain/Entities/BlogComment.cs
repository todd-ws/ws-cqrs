using BringTheList.SharedKernel;
using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Entities;

public class BlogComment : Entity, IAuditableEntity
{
    private readonly List<BlogComment> _replies = [];
    private BlogComment() { }

    public string Content { get; private set; } = null!;
    public Guid AuthorId { get; private set; }
    public Guid BlogPostId { get; private set; }
    public Guid? ParentCommentId { get; private set; }
    public bool IsApproved { get; private set; }

    public UserProfile Author { get; private set; } = null!;
    public BlogPost BlogPost { get; private set; } = null!;
    public BlogComment? ParentComment { get; private set; }
    public IReadOnlyCollection<BlogComment> Replies => _replies.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public static BlogComment Create(string content, Guid authorId, Guid blogPostId, Guid? parentCommentId = null)
    {
        return new BlogComment { Content = content, AuthorId = authorId, BlogPostId = blogPostId, ParentCommentId = parentCommentId };
    }

    public void Approve() => IsApproved = true;
    public void Reject() => IsApproved = false;
}
