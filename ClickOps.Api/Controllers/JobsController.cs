using ClickOps.Api.Compute;
using Microsoft.AspNetCore.Mvc;

namespace ClickOps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly ComputeJobStore _jobStore;

    public JobsController(ComputeJobStore jobStore)
    {
        _jobStore = jobStore;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var jobs = _jobStore.GetAll();

        return Ok(jobs);
    }
}