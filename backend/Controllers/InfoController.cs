using LiftService.Api.Models;
using LiftService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LiftService.Api.Controllers;

[ApiController]
[Route("info")]
public sealed class InfoController(IAppInfoService appInfo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AppInfo>(StatusCodes.Status200OK)]
    public ActionResult<AppInfo> Get()
    {
        return Ok(appInfo.GetInfo());
    }
}
