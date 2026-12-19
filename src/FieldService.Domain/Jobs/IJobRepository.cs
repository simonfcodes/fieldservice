namespace FieldService.Domain.Jobs;

public interface IJobRepository
{
    void Add(Job job);
    Task<Job?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
