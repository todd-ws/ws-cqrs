using BringTheList.Application.Common.Exceptions;
using BringTheList.Application.Common.Interfaces;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.CompleteTask;

public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, Result>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public CompleteTaskCommandHandler(ITodoTaskRepository taskRepository, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(CompleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TodoTask), request.Id);

        task.Complete(Guid.Parse(_currentUser.UserId!));
        _taskRepository.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
