using BringTheList.SharedKernel;

namespace BringTheList.Domain.ValueObjects;

public class DueDate : ValueObject
{
    private DueDate() { }

    public DateTime Date { get; private set; }
    public bool HasTime { get; private set; }

    public static DueDate Create(DateTime date, bool hasTime = false)
    {
        return new DueDate { Date = date, HasTime = hasTime };
    }

    public bool IsOverdue => Date < DateTime.UtcNow;
    public bool IsToday => Date.Date == DateTime.UtcNow.Date;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Date;
        yield return HasTime;
    }
}
