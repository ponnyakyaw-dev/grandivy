using Microsoft.AspNetCore.Mvc;

namespace grandivyApi.Controllers;

[ApiController]
[Route("health")]
public class HealthCheckController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return StatusCode(StatusCodes.Status200OK);
    }
}