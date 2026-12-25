namespace FieldService.Domain.Common;

public sealed record TimeWindow
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }

    public TimeWindow(DateTimeOffset start, DateTimeOffset end)
    {        
        if (end <= start) throw new DomainValidationException(nameof(end), "End time must be after start time.");       
        Start = start.ToUniversalTime();
        End = end.ToUniversalTime();
    }

    public TimeSpan Duration => End - Start;

    public bool Overlaps(TimeWindow other) => Start < other.End && End > other.Start;
}
