using BringTheList.Application.Common.Interfaces;

namespace BringTheList.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
