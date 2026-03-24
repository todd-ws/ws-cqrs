using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record ReminderDueEvent(Guid ReminderId, Guid TaskId, Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
