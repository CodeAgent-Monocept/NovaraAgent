using System.Collections.Concurrent;
using Novara.Agent.Contracts.DTOs;
using Novara.Agent.Contracts.Enums;
using Novara.Agent.Core.Models;

namespace Novara.Agent.Core.Services;

public class FleetService : IFleetService
{
    private readonly ConcurrentDictionary<string, MachineRecord> _machines = new();
    private readonly TimeSpan _offlineThreshold = TimeSpan.FromMinutes(5);
    private readonly TimeSpan _degradedThreshold = TimeSpan.FromMinutes(2);

    public IReadOnlyList<MachineRecord> GetAllMachines()
    {
        var now = DateTime.UtcNow;

        foreach (var machine in _machines.Values)
        {
            var timeSinceHeartbeat = now - machine.LastHeartbeat;
            machine.Status = timeSinceHeartbeat switch
            {
                _ when timeSinceHeartbeat > _offlineThreshold => MachineStatus.Offline,
                _ when timeSinceHeartbeat > _degradedThreshold => MachineStatus.Degraded,
                _ => MachineStatus.Online
            };
        }

        return _machines.Values.ToList().AsReadOnly();
    }

    public string GetLatestAgentVersion()
    {
        var versions = _machines.Values
            .Select(m => m.AgentVersion)
            .Distinct()
            .OrderByDescending(v => v, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return versions.Count > 0 ? versions[0] : "0.0.0";
    }

    public void RegisterHeartbeat(MachineHeartbeatDto heartbeat)
    {
        _machines.AddOrUpdate(
            heartbeat.MachineId,
            _ => new MachineRecord
            {
                MachineId = heartbeat.MachineId,
                Hostname = heartbeat.Hostname,
                Os = heartbeat.Os,
                AgentVersion = heartbeat.AgentVersion,
                LastHeartbeat = heartbeat.Timestamp,
                Capabilities = heartbeat.Capabilities,
                CurrentJobs = heartbeat.CurrentJobs,
                Status = MachineStatus.Online
            },
            (_, existing) =>
            {
                existing.Hostname = heartbeat.Hostname;
                existing.Os = heartbeat.Os;
                existing.AgentVersion = heartbeat.AgentVersion;
                existing.LastHeartbeat = heartbeat.Timestamp;
                existing.Capabilities = heartbeat.Capabilities;
                existing.CurrentJobs = heartbeat.CurrentJobs;
                existing.Status = MachineStatus.Online;
                return existing;
            });
    }
}
