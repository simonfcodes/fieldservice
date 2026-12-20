using FieldService.Domain.Common;
using FieldService.Domain.Jobs;

namespace FieldService.Api.Jobs;

public static class JobMappings
{
    public static JobStatusDto ToDto(this JobStatus status) => status switch
    {
        JobStatus.PendingAssignment => JobStatusDto.PendingAssignment,
        JobStatus.Scheduled => JobStatusDto.Scheduled,
        JobStatus.InProgress => JobStatusDto.InProgress,
        JobStatus.Paused => JobStatusDto.Paused,
        JobStatus.Completed => JobStatusDto.Completed,
        JobStatus.Cancelled => JobStatusDto.Cancelled        
    };

    public static TimeWindowDto ToDto(this TimeWindow window) => new TimeWindowDto(
        window.Start,
        window.End
    );

    public static JobResponse ToResponse(this Job job) => new JobResponse(
        job.Id,
        job.Status.ToDto(),
        job.SiteId.Value,
        job.Title,
        job.RequestedWindow.ToDto(),
        job.EstimatedDuration
    );

    public static TimeWindow ToDomain(this TimeWindowDto window) => new TimeWindow(
        window.Start,
        window.End
    );
}
