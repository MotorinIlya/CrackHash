using Microsoft.AspNetCore.Mvc;
using Model.Dto;
using Model.Interfaces.Managers;
using SchemaResponse = Ru.Nsu.Ccfit.Schema.Crack.Hash.Response.CrackHashWorkerResponse;

namespace Api.Controllers;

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
        var status = await jobManager.PatchJob(response.RequestId, response.Answers, response.PartNumber);
        return status ? Ok() : BadRequest();
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterWorker([FromBody] WorkerDto dto)
    {
        logger.LogInformation($"registering worker service with url:{dto.Url}");
        var status = await workerManager.RegisterWorker(dto);
        return status ? Ok() : BadRequest();;
    }
}