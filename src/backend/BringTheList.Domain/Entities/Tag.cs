using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class Tag : Entity
{
    private Tag() { }

    public string Name { get; private set; } = null!;
    public TagColor Color { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public UserProfile Owner { get; private set; } = null!;

    public static Tag Create(string name, Guid ownerId, string? hexColor = null)
    {
        return new Tag
        {
            Name = name,
            OwnerId = ownerId,
            Color = hexColor is not null ? TagColor.Create(hexColor) : TagColor.Default
        };
    }

    public void Update(string name, string hexColor) { Name = name; Color = TagColor.Create(hexColor); }
}
