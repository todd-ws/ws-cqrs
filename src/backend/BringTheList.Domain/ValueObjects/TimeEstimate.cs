using BringTheList.SharedKernel;

namespace BringTheList.Domain.ValueObjects;

public class TimeEstimate : ValueObject
{
    private TimeEstimate() { }

    public int Minutes { get; private set; }

    public static TimeEstimate Create(int minutes)
    {
        if (minutes < 0) throw new ArgumentException("Minutes cannot be negative", nameof(minutes));
        return new TimeEstimate { Minutes = minutes };
    }

    public TimeSpan ToTimeSpan() => TimeSpan.FromMinutes(Minutes);
    public override string ToString() => Minutes >= 60 ? $"{Minutes / 60}h {Minutes % 60}m" : $"{Minutes}m";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Minutes;
    }
}
