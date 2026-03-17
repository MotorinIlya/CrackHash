using Microsoft.AspNetCore.Mvc;
using Manager.Model.Dto;
using Manager.Model.Interfaces.Managers;

namespace Manager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HashController(IHashManager manager, ILogger<HashController> logger) : ControllerBase
{
    [HttpPost("crack")]
    public async Task<ActionResult<JobIdDto>> CrackHashCode([FromBody] HashDto dto)
    {
        logger.LogInformation("Received crack hash request for hash: {Hash}, max length: {MaxLength}", 
            dto.Hash, dto.MaxLength);
        
        var result = await manager.CreateAndStartTaskAsync(dto);
        
        logger.LogInformation("Created job with ID: {JobId}", result.RequestId);
        
        return result;
    }

    [HttpGet("status")]
    public async Task<ActionResult<StatusDto>> GetStatus([FromQuery] string jobId)
    {
        logger.LogDebug("Getting status for job: {JobId}", jobId);
        
        var result = await manager.GetStatus(jobId);
        if (result is null)
        {
            return  NotFound();
        }
        return result;
    }
}
