using Microsoft.AspNetCore.Mvc;
using Model.Interfaces.Managers;
using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Request.CrackHashManagerRequest;

namespace Api.Controllers;

[ApiController]
[Route("internal/api/worker/hash/crack/task")]
public class JobController(IJobManager manager) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> TakeJob(Schema schema)
    {
        if (await manager.WriteJob(schema))
        {
            return Ok();
        }
        return BadRequest();
    }
}