using DryRun.Context;
using DryRun.Data;
using Microsoft.EntityFrameworkCore;

namespace DryRun.Service;

public class RunService : IRunService
{
    private DryRunDbContext _dbContext;
    public RunService(DryRunDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Run> CreateRun(Run run)
    {
        await _dbContext.runs.AddAsync(run);
        await _dbContext.SaveChangesAsync();
        return run;
    }

    public Task DeleteRun(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<Run> GetRun(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Run>> GetRuns(string? query)
    {
        var runs = _dbContext.runs.AsQueryable();
        if (query is not null)
        {
            runs = runs.Where(r => r.Title.ToLower().Contains(query!.ToLower()) || r.Description.ToLower().Contains(query.ToLower()));
        }
        return runs.ToListAsync();
    }

    public Task<Run> UndateRun(Guid id, Run run)
    {
        throw new NotImplementedException();
    }
}
