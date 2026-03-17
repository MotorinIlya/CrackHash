using Microsoft.AspNetCore.Mvc;
using Worker.Model.Interfaces.Managers;
using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Request.CrackHashManagerRequest;

namespace Worker.Api.Controllers;

[ApiController]
[Route("internal/api/worker/hash/crack/task")]
public class JobController(IJobManager manager, ILogger<JobController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> TakeJob([FromBody] Schema schema)
    {
        logger.LogInformation("Received job request: JobId={JobId}, Hash={Hash}, MaxLength={MaxLength}, PartNumber={Part}",
            schema.RequestId, schema.Hash, schema.MaxLength, schema.PartNumber);
        
        var result = await manager.WriteJob(schema);
        
        if (result)
        {
            logger.LogInformation("Job {JobId} written to queue successfully", schema.RequestId);
            return Ok();
        }
        
        logger.LogWarning("Failed to write job {JobId} to queue", schema.RequestId);
        return BadRequest();
    }
}
