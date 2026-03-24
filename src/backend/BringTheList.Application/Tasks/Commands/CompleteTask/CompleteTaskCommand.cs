using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.CompleteTask;

public sealed record CompleteTaskCommand(Guid Id) : IRequest<Result>;
