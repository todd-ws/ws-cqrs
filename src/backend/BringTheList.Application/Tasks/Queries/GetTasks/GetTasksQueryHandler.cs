using AutoMapper;
using BringTheList.Application.Common.Interfaces;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Queries.GetTasks;

public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, Result<PagedList<TodoTaskDto>>>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public GetTasksQueryHandler(ITodoTaskRepository taskRepository, ICurrentUserService currentUser, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<Result<PagedList<TodoTaskDto>>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var ownerId = Guid.Parse(_currentUser.UserId!);
        var tasks = await _taskRepository.GetPagedAsync(
            ownerId, request.PageNumber, request.PageSize,
            request.ProjectId, request.SearchTerm, cancellationToken);

        var dtos = _mapper.Map<List<TodoTaskDto>>(tasks.Items);
        return Result.Success(new PagedList<TodoTaskDto>(dtos, tasks.TotalCount, tasks.PageNumber, tasks.PageSize));
    }
}
