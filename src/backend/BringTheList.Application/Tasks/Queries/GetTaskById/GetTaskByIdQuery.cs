using BringTheList.Application.Tasks.DTOs;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Queries.GetTaskById;

public sealed record GetTaskByIdQuery(Guid Id) : IRequest<Result<TodoTaskDto>>;
