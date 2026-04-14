using Microsoft.AspNetCore.Mvc;
using Novara.Agent.Contracts.DTOs;
using Novara.Agent.Core.Services;

namespace Novara.Agent.Core.Controllers;

[ApiController]
[Route("api/v1/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    private readonly IFleetService _fleetService;

    public DiagnosticsController(IFleetService fleetService)
    {
        _fleetService = fleetService;
    }

    /// <summary>
    /// Returns a fleet-wide diagnostics view: all machines with their status,
    /// OS, agent version, last heartbeat, current jobs, capabilities, and any
    /// version mismatches. Machines running older agent versions are highlighted.
    /// </summary>
    [HttpGet("fleet")]
    [ProducesResponseType(typeof(FleetDiagnosticsResponse), StatusCodes.Status200OK)]
    public IActionResult GetFleetDiagnostics()
    {
        var machines = _fleetService.GetAllMachines();
        var latestVersion = _fleetService.GetLatestAgentVersion();

        var entries = machines.Select(m =>
        {
            var isOutdated = !string.Equals(m.AgentVersion, latestVersion, StringComparison.OrdinalIgnoreCase);
            return new MachineDiagnosticEntry
            {
                MachineId = m.MachineId,
                Hostname = m.Hostname,
                Status = m.Status.ToString(),
                Os = m.Os,
                AgentVersion = m.AgentVersion,
                LastHeartbeat = m.LastHeartbeat,
                CurrentJobs = m.CurrentJobs,
                Capabilities = m.Capabilities,
                IsOutdatedAgent = isOutdated,
                VersionMismatchDetails = isOutdated
                    ? $"Running {m.AgentVersion}, latest is {latestVersion}"
                    : null
            };
        }).ToList();

        var response = new FleetDiagnosticsResponse
        {
            GeneratedAt = DateTime.UtcNow,
            LatestAgentVersion = latestVersion,
            TotalMachines = entries.Count,
            OnlineCount = entries.Count(e => e.Status == "Online"),
            OfflineCount = entries.Count(e => e.Status == "Offline"),
            DegradedCount = entries.Count(e => e.Status == "Degraded"),
            MaintenanceCount = entries.Count(e => e.Status == "Maintenance"),
            OutdatedAgentCount = entries.Count(e => e.IsOutdatedAgent),
            Machines = entries
        };

        return Ok(response);
    }
}
