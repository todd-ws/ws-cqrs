using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record TaskAssignedEvent(Guid TaskId, Guid AssignedToUserId, Guid AssignedByUserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
