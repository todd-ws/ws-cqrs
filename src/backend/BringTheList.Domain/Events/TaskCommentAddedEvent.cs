using BringTheList.SharedKernel.Abstractions;

namespace BringTheList.Domain.Events;

public sealed record TaskCommentAddedEvent(Guid TaskId, Guid CommentId, Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
