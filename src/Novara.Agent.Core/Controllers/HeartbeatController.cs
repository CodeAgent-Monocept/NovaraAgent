using Microsoft.AspNetCore.Mvc;
using Novara.Agent.Contracts.DTOs;
using Novara.Agent.Core.Services;

namespace Novara.Agent.Core.Controllers;

[ApiController]
[Route("api/v1/heartbeat")]
public class HeartbeatController : ControllerBase
{
    private readonly FleetService _fleetService;

    public HeartbeatController(FleetService fleetService)
    {
        _fleetService = fleetService;
    }

    [HttpPost]
    public IActionResult PostHeartbeat([FromBody] MachineHeartbeatDto heartbeat)
    {
        heartbeat.Timestamp = DateTime.UtcNow;
        _fleetService.RegisterHeartbeat(heartbeat);
        return Ok();
    }
}
