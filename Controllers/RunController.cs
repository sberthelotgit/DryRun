using DryRun.Data;
using DryRun.Service;
using Microsoft.AspNetCore.Mvc;

namespace DryRun.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RunController : ControllerBase
{
    private IRunService _runService;
    public RunController(IRunService runService) { _runService = runService; }

    [HttpGet]
    public async Task<ActionResult<List<Run>>> getRuns([FromQuery] string? query)
    {
        return Ok(await _runService.GetRuns(query));
    }

    [HttpGet("{id}", Name = "GetRun")]
    public async Task<ActionResult<Run>> getRun(Guid id)
    {
        return Ok(await _runService.GetRun(id));
    }

    [HttpPost]
    public async Task<ActionResult<Run>> createRun(Run run)
    {
        var createdRun = await _runService.CreateRun(run);
        return CreatedAtRoute("GetRun", new { id = createdRun.Id }, createdRun);
    }

    [HttpPut]
    public async Task<ActionResult<Run>> updateRun(Run run)
    {
        var createdRun = await _runService.CreateRun(run);
        return Ok(await _runService.CreateRun(run));
    }
}

