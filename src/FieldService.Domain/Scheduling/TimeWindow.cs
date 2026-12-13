using System;

namespace FieldService.Domain.Scheduling;

public sealed record TimeWindow
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }

    public TimeWindow(DateTimeOffset start, DateTimeOffset end)
    {        
        if (end <= start) throw new ArgumentException("End time must be after start time.", nameof(end));       
        Start = start;
        End = end;
    }

    public TimeSpan Duration => End - Start;

    public bool Overlaps(TimeWindow other) => Start < other.End && End > other.Start;
}
