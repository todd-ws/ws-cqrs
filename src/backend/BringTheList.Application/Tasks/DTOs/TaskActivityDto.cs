namespace BringTheList.Application.Tasks.DTOs;

public class TaskActivityDto
{
    public Guid Id { get; set; }
    public int Type { get; set; }
    public string Description { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTime OccurredAt { get; set; }
}
