using System;
using FieldService.Domain.Scheduling;


namespace FieldService.Domain.Tests;

public class TimeWindowTests
{
    private static readonly DateTimeOffset Nine = 
        new(2027, 1, 5, 9, 0, 0, TimeSpan.Zero);
    
    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenEndIsBeforeStart()
    {
        var start = Nine;
        var end = Nine.AddHours(-1);
        Assert.Throws<ArgumentException>(() => new TimeWindow(start, end));
    }

    [Fact]
    public void Back_to_back_windows_do_not_overlap()
    {
        var morning = new TimeWindow(Nine, Nine.AddHours(2));
        var late_morning = new TimeWindow(Nine.AddHours(2), Nine.AddHours(4));
        Assert.False(morning.Overlaps(late_morning));
        Assert.False(late_morning.Overlaps(morning));
    }

    [Fact]
    public void Overlapping_windows_overlap()
    {
        var morning = new TimeWindow(Nine, Nine.AddHours(2));
        var mid_morning = new TimeWindow(Nine.AddHours(1), Nine.AddHours(3));
        Assert.True(morning.Overlaps(mid_morning));
        Assert.True(mid_morning.Overlaps(morning));
    }

}
