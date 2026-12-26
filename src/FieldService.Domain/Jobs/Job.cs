using FieldService.Domain.Common;
using FieldService.Domain.Sites;

namespace FieldService.Domain.Jobs;

public class Job
{
    public Guid Id { get; }
    public JobStatus Status { get; private set; } = JobStatus.PendingAssignment;
    public SiteId SiteId { get; }
    public string Title { get; }
    public TimeWindow RequestedWindow { get; }
    public TimeSpan EstimatedDuration { get; }

    private Job()
    {
        Title = null!;
        RequestedWindow = null!;
    }

    public Job(SiteId siteId, string title, TimeWindow requestedWindow, TimeSpan estimatedDuration)
    {
        ArgumentNullException.ThrowIfNull(requestedWindow);
        ArgumentNullException.ThrowIfNull(title);
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainValidationException(nameof(title), "Title cannot be blank");
        if (estimatedDuration <= TimeSpan.Zero) 
            throw new DomainValidationException(nameof(estimatedDuration), "Estimated duration must be positive");        

        if (siteId == default) 
            throw new DomainValidationException(nameof(siteId), "SiteId cannot be empty");
        if (estimatedDuration > requestedWindow.Duration ) 
            throw new DomainValidationException(nameof(estimatedDuration), "Estimated duration cannot exceed requested window duration");
        Id = Guid.CreateVersion7();
        SiteId = siteId;
        Title = title.Trim();
        RequestedWindow = requestedWindow;
        EstimatedDuration = estimatedDuration;
    }

}
