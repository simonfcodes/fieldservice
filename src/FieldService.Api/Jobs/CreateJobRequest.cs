namespace FieldService.Api.Jobs;

public sealed record CreateJobRequest(
    Guid SiteId,
    string Title,
    TimeWindowDto RequestedWindow,
    TimeSpan EstimatedDuration
);