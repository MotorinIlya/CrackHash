using Microsoft.AspNetCore.Mvc;
using Model.Dto;
using Model.Interfaces;
using Model.Interfaces.Managers;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HashController(IHashManager manager) : ControllerBase
{
    [HttpPost("crack")]
    public async Task<ActionResult<JobIdDto>> CrackHashCode(HashDto dto)
    {
        return await manager.CreateAndStartTaskAsync(dto);
    }

    [HttpGet("status")]
    public async Task<ActionResult<StatusDto>> GetStatus([FromQuery] string jobId)
    {
        return await manager.GetStatus(jobId);
    }
}