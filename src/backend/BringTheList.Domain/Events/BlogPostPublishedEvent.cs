using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record BlogPostPublishedEvent(Guid BlogPostId, Guid AuthorId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
