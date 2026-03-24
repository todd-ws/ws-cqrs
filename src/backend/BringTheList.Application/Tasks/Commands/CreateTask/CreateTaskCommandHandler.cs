using AutoMapper;
using BringTheList.Application.Common.Interfaces;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Domain.Entities;
using BringTheList.Domain.Enums;
using BringTheList.Domain.Repositories;
using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<TodoTaskDto>>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public CreateTaskCommandHandler(
        ITodoTaskRepository taskRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IMapper mapper)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<Result<TodoTaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var ownerId = Guid.Parse(_currentUser.UserId!);

        var task = TodoTask.Create(
            request.Title,
            ownerId,
            (Priority)request.Priority,
            request.Description);

        if (request.DueDate.HasValue)
            task.SetDueDate(DueDate.Create(request.DueDate.Value, request.DueDateHasTime));

        if (request.ProjectId.HasValue)
            task.MoveToProject(request.ProjectId, request.SectionId);

        _taskRepository.Add(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<TodoTaskDto>(task);
        return Result.Success(dto);
    }
}
