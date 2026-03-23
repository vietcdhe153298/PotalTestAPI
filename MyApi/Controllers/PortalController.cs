using Microsoft.AspNetCore.Mvc;
using MyApi.Application.Contracts;
using MyApi.Application.Interfaces;

namespace MyApi.Controllers;

[ApiController]
[Route("api/portal")]
public class PortalController(IPortalQueryService portalQueryService) : ControllerBase
{
    [HttpGet("home")]
    public async Task<ActionResult<PortalHomeResponse>> GetHome(CancellationToken cancellationToken)
    {
        var response = await portalQueryService.GetHomeAsync(cancellationToken);
        return Ok(response);
    }
}
