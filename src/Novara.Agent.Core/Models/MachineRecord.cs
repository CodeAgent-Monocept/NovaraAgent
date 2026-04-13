using Novara.Agent.Contracts.Enums;

namespace Novara.Agent.Core.Models;

public class MachineRecord
{
    public required string MachineId { get; set; }
    public required string Hostname { get; set; }
    public MachineStatus Status { get; set; }
    public required string Os { get; set; }
    public required string AgentVersion { get; set; }
    public DateTime LastHeartbeat { get; set; }
    public List<string> CurrentJobs { get; set; } = [];
    public List<string> Capabilities { get; set; } = [];
}
