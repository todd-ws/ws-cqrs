namespace BringTheList.Application.Projects.DTOs;

public class SectionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int SortOrder { get; set; }
}
