using AutoMapper;
using BringTheList.Application.Common.Exceptions;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Result<TodoTaskDto>>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetTaskByIdQueryHandler(ITodoTaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<Result<TodoTaskDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TodoTask), request.Id);

        return Result.Success(_mapper.Map<TodoTaskDto>(task));
    }
}
