using FieldService.Domain.Jobs;

namespace FieldService.Infrastructure.Persistence.Repositories;

public class JobRepository(FieldServiceDbContext context) : IJobRepository
{    
    private readonly FieldServiceDbContext _context = context;

    public void Add(Job job) => _context.Jobs.Add(job);

    public async Task<Job?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => 
        await _context.Jobs.FindAsync([id], cancellationToken);
}
