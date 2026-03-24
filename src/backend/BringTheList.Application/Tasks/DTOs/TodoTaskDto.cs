using BringTheList.Application.Tags.DTOs;

namespace BringTheList.Application.Tasks.DTOs;

public class TodoTaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool DueDateHasTime { get; set; }
    public int Priority { get; set; }
    public int Status { get; set; }
    public int SortOrder { get; set; }
    public int? EstimatedMinutes { get; set; }
    public bool IsImportant { get; set; }
    public bool IsMyDay { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? SectionId { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public Guid OwnerId { get; set; }
    public List<SubtaskDto> Subtasks { get; set; } = [];
    public List<TagDto> Tags { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
