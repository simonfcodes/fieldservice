using FieldService.Domain.Jobs;

namespace FieldService.Api.Jobs;

public class GetJobHandler(IJobRepository jobs)
{
    public async Task<Job?> HandleAsync(Guid jobId, CancellationToken cancellationToken)
    {
        return await jobs.GetByIdAsync(jobId, cancellationToken);        
    }
}
