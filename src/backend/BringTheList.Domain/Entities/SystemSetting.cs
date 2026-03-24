using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class SystemSetting : Entity
{
    private SystemSetting() { }

    public string Key { get; private set; } = null!;
    public string Value { get; private set; } = null!; // JSON
    public string? Description { get; private set; }
    public string? LastModifiedBy { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    public static SystemSetting Create(string key, string value, string? description = null)
    {
        return new SystemSetting { Key = key, Value = value, Description = description };
    }

    public void Update(string value, string modifiedBy)
    {
        Value = value;
        LastModifiedBy = modifiedBy;
        LastModifiedAt = DateTime.UtcNow;
    }
}
