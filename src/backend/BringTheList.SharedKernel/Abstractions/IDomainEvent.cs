using MediatR;

namespace BringTheList.SharedKernel.Abstractions;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
