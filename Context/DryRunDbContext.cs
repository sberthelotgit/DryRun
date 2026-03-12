
using DryRun.Data;
using Microsoft.EntityFrameworkCore;

namespace DryRun.Context;

public class DryRunDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Run> runs { get; set; }
}


