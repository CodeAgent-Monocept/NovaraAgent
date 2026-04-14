namespace Novara.Agent.Contracts.DTOs;

/// <summary>
/// Fleet-wide diagnostics view returned by GET /api/v1/diagnostics/fleet.
/// </summary>
public class FleetDiagnosticsResponse
{
    public DateTime GeneratedAt { get; set; }
    public required string LatestAgentVersion { get; set; }
    public int TotalMachines { get; set; }
    public int OnlineCount { get; set; }
    public int OfflineCount { get; set; }
    public int DegradedCount { get; set; }
    public int MaintenanceCount { get; set; }
    public int OutdatedAgentCount { get; set; }
    public List<MachineDiagnosticEntry> Machines { get; set; } = [];
}

/// <summary>
/// Per-machine diagnostics entry. Machines running an older agent version
/// are flagged with <see cref="IsOutdatedAgent"/> = true and a human-readable
/// <see cref="VersionMismatchDetails"/> string.
/// </summary>
public class MachineDiagnosticEntry
{
    public required string MachineId { get; set; }
    public required string Hostname { get; set; }
    public required string Status { get; set; }
    public required string Os { get; set; }
    public required string AgentVersion { get; set; }
    public DateTime LastHeartbeat { get; set; }
    public List<string> CurrentJobs { get; set; } = [];
    public List<string> Capabilities { get; set; } = [];
    public bool IsOutdatedAgent { get; set; }
    public string? VersionMismatchDetails { get; set; }
}
