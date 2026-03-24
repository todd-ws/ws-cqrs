using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class BlogCategory : Entity
{
    private BlogCategory() { }

    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }

    public static BlogCategory Create(string name, string slug, string? description = null)
    {
        return new BlogCategory { Name = name, Slug = slug, Description = description };
    }

    public void Update(string name, string slug, string? description) { Name = name; Slug = slug; Description = description; }
}
