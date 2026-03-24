using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record ProjectSharedEvent(Guid ProjectId, Guid SharedWithUserId, Guid SharedByUserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
