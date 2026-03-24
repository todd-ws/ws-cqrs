using BringTheList.Domain.Enums;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.Entities;

public class RecurrenceRule : Entity
{
    private RecurrenceRule() { }

    public RecurrenceType Type { get; private set; }
    public int Interval { get; private set; } = 1;
    public int? DaysOfWeek { get; private set; } // Bit flags: Sun=1, Mon=2, Tue=4, etc.
    public int? DayOfMonth { get; private set; }
    public int? MonthOfYear { get; private set; }
    public DateTime? EndDate { get; private set; }
    public int? MaxOccurrences { get; private set; }
    public string? CustomRRule { get; private set; } // Full iCalendar RRULE

    public static RecurrenceRule Create(RecurrenceType type, int interval = 1, int? daysOfWeek = null, int? dayOfMonth = null, int? monthOfYear = null, DateTime? endDate = null, int? maxOccurrences = null, string? customRRule = null)
    {
        return new RecurrenceRule
        {
            Type = type, Interval = interval, DaysOfWeek = daysOfWeek,
            DayOfMonth = dayOfMonth, MonthOfYear = monthOfYear,
            EndDate = endDate, MaxOccurrences = maxOccurrences, CustomRRule = customRRule
        };
    }
}
