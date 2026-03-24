using BringTheList.Application.Common.Exceptions;
using BringTheList.Domain.Repositories;
using BringTheList.SharedKernel;
using MediatR;

namespace BringTheList.Application.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result>
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(ITodoTaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TodoTask), request.Id);

        _taskRepository.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
