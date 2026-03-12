using DryRun.Data;

namespace DryRun.Service;

public interface IRunService
{

    public Task<List<Run>> GetRuns(string? query);
    public Task<Run> GetRun(Guid id);
    public Task<Run> CreateRun(Run run);
    public Task<Run> UndateRun(Guid id, Run run);
    public Task DeleteRun(Guid id);

}