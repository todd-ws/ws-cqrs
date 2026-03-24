namespace BringTheList.Application.Projects.DTOs;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Color { get; set; }
    public string? Icon { get; set; }
    public bool IsShared { get; set; }
    public bool IsFavorite { get; set; }
    public int SortOrder { get; set; }
    public List<SectionDto> Sections { get; set; } = [];
}
