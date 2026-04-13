using Novara.Agent.Core.Models;

namespace Novara.Agent.Core.Services;

public interface IFleetService
{
    IReadOnlyList<MachineRecord> GetAllMachines();
    string GetLatestAgentVersion();
}
