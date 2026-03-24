namespace BringTheList.Application.Tasks.DTOs;

public class TaskCommentDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = null!;
    public Guid UserId { get; set; }
    public string? UserDisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
}
