using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BringTheList.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
public class AdminController : ControllerBase
{
    private readonly ISender _sender;

    public AdminController(ISender sender) => _sender = sender;

    [HttpGet("dashboard")]
    public IActionResult GetDashboard() => Ok(new { Message = "Admin dashboard - coming in Phase 7" });
}
