namespace Novara.Agent.Contracts.DTOs;

public class MachineHeartbeatDto
{
    public required string MachineId { get; set; }
    public required string Hostname { get; set; }
    public required string AgentVersion { get; set; }
    public required string Os { get; set; }
    public DateTime Timestamp { get; set; }
    public List<string> Capabilities { get; set; } = [];
    public List<string> CurrentJobs { get; set; } = [];
}
