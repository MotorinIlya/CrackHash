using Microsoft.AspNetCore.Mvc;
using SchemaResponse = Ru.Nsu.Ccfit.Schema.Crack.Hash.Response.CrackHashWorkerResponse;

namespace Api.Controllers;

[ApiController]
[Route("api/internal/[controller]")]
public class ManagerController : ControllerBase
{
    [HttpPatch("hash/crack/request")]
    public Task<IActionResult> PatchJob(SchemaResponse response)
    {
        
    }
}