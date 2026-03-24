using BringTheList.Application.Tasks.DTOs;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    DateTime? DueDate,
    bool DueDateHasTime,
    int Priority,
    Guid? ProjectId,
    Guid? SectionId
) : IRequest<Result<TodoTaskDto>>;
