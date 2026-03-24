using AutoMapper;
using BringTheList.Application.Common.Exceptions;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Domain.Enums;
using BringTheList.Domain.Repositories;
using BringTheList.Domain.ValueObjects;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, Result<TodoTaskDto>>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTaskCommandHandler(ITodoTaskRepository taskRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<TodoTaskDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TodoTask), request.Id);

        task.Update(request.Title, request.Description, (Priority)request.Priority);
        task.SetDueDate(request.DueDate.HasValue ? DueDate.Create(request.DueDate.Value, request.DueDateHasTime) : null);
        task.MoveToProject(request.ProjectId, request.SectionId);

        _taskRepository.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<TodoTaskDto>(task));
    }
}
