using BringTheList.Application.Tasks.DTOs;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Queries.GetTasks;

public sealed record GetTasksQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? ProjectId = null,
    string? SearchTerm = null
) : IRequest<Result<PagedList<TodoTaskDto>>>;
