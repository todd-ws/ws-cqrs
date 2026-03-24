using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class BlogTag : Entity
{
    private BlogTag() { }

    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;

    public static BlogTag Create(string name, string slug)
    {
        return new BlogTag { Name = name, Slug = slug };
    }
}
