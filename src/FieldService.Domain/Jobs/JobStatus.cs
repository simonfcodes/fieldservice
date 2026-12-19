namespace FieldService.Domain.Jobs;

public enum JobStatus
{
    PendingAssignment,
    Scheduled,
    InProgress,
    Paused,
    Completed,
    Cancelled
}
