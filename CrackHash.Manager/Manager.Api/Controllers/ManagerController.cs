using Microsoft.AspNetCore.Mvc;
using Manager.Model.Dto;
using Manager.Model.Interfaces.Managers;
using SchemaResponse = Ru.Nsu.Ccfit.Schema.Crack.Hash.Response.CrackHashWorkerResponse;

namespace Manager.Api.Controllers;

[ApiController]
[Route("api/internal/[controller]")]
public class ManagerController(
    ILogger<ManagerController> logger,
    IJobManager jobManager, 
    IWorkerManager workerManager) : ControllerBase
{
    [HttpPatch("hash/crack/request")]
    public async Task<IActionResult> PatchJob([FromBody] SchemaResponse response)
    {
        logger.LogInformation("Received patch request for job: {JobId}, part: {Part}, answers count: {AnswersCount}",
            response.RequestId, response.PartNumber, response.Answers.Count);
        
        var status = await jobManager.PatchJob(response.RequestId, response.Answers, response.PartNumber);
        
        if (status)
        {
            logger.LogInformation("Successfully patched job: {JobId}, part: {Part}", response.RequestId, response.PartNumber);
            return Ok();
        }
        
        logger.LogWarning("Failed to patch job: {JobId}", response.RequestId);
        return BadRequest();
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterWorker([FromBody] WorkerDto dto)
    {
        logger.LogInformation("Registering worker service with URL: {Url}", dto.Url);
        
        var status = await workerManager.RegisterWorker(dto);
        
        if (status)
        {
            logger.LogInformation("Worker registered successfully: {Url}", dto.Url);
            return Ok();
        }
        
        logger.LogWarning("Failed to register worker: {Url}", dto.Url);
        return BadRequest();
    }
}
