using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class Filter : Entity
{
    private Filter() { }

    public string Name { get; private set; } = null!;
    public string Criteria { get; private set; } = null!; // JSON
    public Guid UserId { get; private set; }
    public UserProfile User { get; private set; } = null!;

    public static Filter Create(string name, string criteria, Guid userId)
    {
        return new Filter { Name = name, Criteria = criteria, UserId = userId };
    }

    public void Update(string name, string criteria) { Name = name; Criteria = criteria; }
}
