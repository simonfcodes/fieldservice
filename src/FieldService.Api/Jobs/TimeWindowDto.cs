namespace FieldService.Api.Jobs;

public sealed record TimeWindowDto(DateTimeOffset Start, DateTimeOffset End);
