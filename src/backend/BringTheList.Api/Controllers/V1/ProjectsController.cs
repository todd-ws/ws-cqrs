using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BringTheList.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ISender _sender;

    public ProjectsController(ISender sender) => _sender = sender;

    // Placeholder - full CRUD will be implemented in Phase 4
    [HttpGet]
    public IActionResult GetAll() => Ok(Array.Empty<object>());
}
