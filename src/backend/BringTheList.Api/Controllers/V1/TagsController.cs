using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BringTheList.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ISender _sender;

    public TagsController(ISender sender) => _sender = sender;

    [HttpGet]
    public IActionResult GetAll() => Ok(Array.Empty<object>());
}
