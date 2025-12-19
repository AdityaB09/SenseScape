using Microsoft.AspNetCore.Mvc;
using SenseScape.Api.Services;

namespace SenseScape.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriftController : ControllerBase
{
    private readonly DriftAnalyzer _drift;

    public DriftController(DriftAnalyzer drift)
    {
        _drift = drift;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var points = _drift.ComputeDrift();
        return Ok(points);
    }
}
