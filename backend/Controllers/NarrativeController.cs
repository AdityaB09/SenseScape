using Microsoft.AspNetCore.Mvc;
using SenseScape.Api.Services;

namespace SenseScape.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NarrativeController : ControllerBase
{
    private readonly NarrativeClusterer _clusterer;
    private readonly ExplanationService _explainer;

    public NarrativeController(NarrativeClusterer clusterer, ExplanationService explainer)
    {
        _clusterer = clusterer;
        _explainer = explainer;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var clusters = _clusterer.ComputeClusters();
        await _explainer.EnrichClustersAsync(clusters);
        return Ok(clusters);
    }
}
