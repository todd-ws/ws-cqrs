using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result>;
