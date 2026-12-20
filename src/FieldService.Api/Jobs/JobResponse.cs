namespace FieldService.Api.Jobs;

public sealed record JobResponse(
    Guid Id,
    JobStatusDto Status,
    Guid SiteId,
    string Title,
    TimeWindowDto RequestedWindow,
    TimeSpan EstimatedDuration
);