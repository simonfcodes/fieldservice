using FieldService.Domain.Common;
using FieldService.Domain.Jobs;
using FieldService.Domain.Sites;

namespace FieldService.Api.Jobs;

public class CreateJobHandler(IJobRepository jobs, IUnitOfWork unitOfWork)
{
    public async Task<Job> HandleAsync(CreateJobRequest request, CancellationToken cancellationToken)
    {      
        TimeWindow requestedWindow;
        try
        {
            requestedWindow = request.RequestedWindow.ToDomain();
        }  
        catch (DomainValidationException ex)
        {
            throw new DomainValidationException($"requestedWindow.{ex.Field}", ex.Message, ex);
        }

        var job = new Job(
            new SiteId(request.SiteId),
            request.Title,
            requestedWindow,
            request.EstimatedDuration
        );

        jobs.Add(job);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return job;        
    }
}
