using BringTheList.Domain.Entities;

namespace BringTheList.Domain.Services;

public interface IRecurrenceCalculator
{
    DateTime? CalculateNextOccurrence(RecurrenceRule rule, DateTime fromDate);
}
