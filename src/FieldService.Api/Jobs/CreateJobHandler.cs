using FieldService.Domain.Common;
using FieldService.Domain.Jobs;
using FieldService.Domain.Sites;

namespace FieldService.Api.Jobs;

public class CreateJobHandler(IJobRepository jobs, IUnitOfWork unitOfWork)
{
    public async Task<Job> HandleAsync(CreateJobRequest request, CancellationToken cancellationToken)
    {        
        var job = new Job(
            new SiteId(request.SiteId),
            request.Title,
            request.RequestedWindow.ToDomain(),
            request.EstimatedDuration
        );

        jobs.Add(job);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return job;
    }
}
