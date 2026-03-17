using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Worker.Api.Controllers;

[ApiController]
[Route("internal/api/worker")]
public class HealthController(ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet("healthcheck")]
    public Task<IActionResult> HealthCheck()
    {
        logger.LogDebug("Health check");
        return Task.FromResult<IActionResult>(Ok());
    }
}