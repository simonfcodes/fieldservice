namespace FieldService.Api.Jobs;

public enum JobStatusDto
{
    PendingAssignment,
    Scheduled,
    InProgress,
    Paused,
    Completed,
    Cancelled
}