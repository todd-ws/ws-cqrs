namespace BringTheList.Application.Tasks.DTOs;

public class SubtaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
}
