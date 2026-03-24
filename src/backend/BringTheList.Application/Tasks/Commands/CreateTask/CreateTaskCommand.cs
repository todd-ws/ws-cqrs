using BringTheList.Application.Tasks.DTOs;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    DateTime? DueDate,
    bool DueDateHasTime,
    int Priority,
    Guid? ProjectId,
    Guid? SectionId,
    List<Guid>? TagIds
) : IRequest<Result<TodoTaskDto>>;
