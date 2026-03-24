using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record TaskCreatedEvent(Guid TaskId, Guid OwnerId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
