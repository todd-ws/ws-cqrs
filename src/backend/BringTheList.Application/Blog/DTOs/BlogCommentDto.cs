namespace BringTheList.Application.Blog.DTOs;

public class BlogCommentDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = null!;
    public Guid AuthorId { get; set; }
    public string? AuthorDisplayName { get; set; }
    public Guid? ParentCommentId { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BlogCommentDto> Replies { get; set; } = [];
}
