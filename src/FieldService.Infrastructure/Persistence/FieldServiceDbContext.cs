using Microsoft.EntityFrameworkCore;
using FieldService.Domain.Jobs;

namespace FieldService.Infrastructure.Persistence;

public class FieldServiceDbContext : DbContext
{
    public FieldServiceDbContext(DbContextOptions<FieldServiceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FieldServiceDbContext).Assembly);
    }
    

}
