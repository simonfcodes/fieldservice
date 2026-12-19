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
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(estimatedDuration, TimeSpan.Zero);

        if (siteId == default) 
            throw new ArgumentException("SiteId cannot be empty", nameof(siteId));
        if (estimatedDuration > requestedWindow.Duration ) 
            throw new ArgumentException("Estimated duration cannot exceed requested window duration", nameof(estimatedDuration));
        Id = Guid.CreateVersion7();
        SiteId = siteId;
        Title = title.Trim();
        RequestedWindow = requestedWindow;
        EstimatedDuration = estimatedDuration;
    }

}
