using Microsoft.EntityFrameworkCore;
using FieldService.Domain.Jobs;
using FieldService.Domain.Common;

namespace FieldService.Infrastructure.Persistence;

public class FieldServiceDbContext : DbContext, IUnitOfWork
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
