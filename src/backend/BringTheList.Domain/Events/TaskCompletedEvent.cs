using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record TaskCompletedEvent(Guid TaskId, Guid CompletedByUserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
