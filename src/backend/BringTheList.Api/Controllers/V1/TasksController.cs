using BringTheList.Application.Tasks.Commands.CompleteTask;
using BringTheList.Application.Tasks.Commands.CreateTask;
using BringTheList.Application.Tasks.Commands.DeleteTask;
using BringTheList.Application.Tasks.Commands.UpdateTask;
using BringTheList.Application.Tasks.DTOs;
using BringTheList.Application.Tasks.Queries.GetTaskById;
using BringTheList.Application.Tasks.Queries.GetTasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BringTheList.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ISender _sender;

    public TasksController(ISender sender) => _sender = sender;

    [HttpPost]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateTaskCommand command, CancellationToken ct)
    {
        var result = await _sender.Send(command, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetTaskByIdQuery(id), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] Guid? projectId = null, [FromQuery] string? search = null, CancellationToken ct = default)
    {
        var result = await _sender.Send(new GetTasksQuery(pageNumber, pageSize, projectId, search), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest("Route ID and body ID mismatch");
        var result = await _sender.Send(command, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new DeleteTaskCommand(id), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new CompleteTaskCommand(id), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
