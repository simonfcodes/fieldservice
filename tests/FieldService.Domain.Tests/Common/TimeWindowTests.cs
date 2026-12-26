using FieldService.Domain.Common;

namespace FieldService.Domain.Tests.Common;

public class TimeWindowTests
{
    private static readonly DateTimeOffset Nine = 
        new(2027, 1, 5, 9, 0, 0, TimeSpan.Zero);
    
    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenEndIsBeforeStart()
    {
        var start = Nine;
        var end = Nine.AddHours(-1);
        var ex = Assert.Throws<DomainValidationException>(() => new TimeWindow(start, end));
        Assert.Equal("end", ex.Field);
    }    

    [Theory]
    [MemberData(nameof(OverlapCases))]
    public void OverlapTheory(TimeWindow first, TimeWindow second, bool expected)
    {
        Assert.Equal(expected, first.Overlaps(second));
        Assert.Equal(expected, second.Overlaps(first));
    }

    public static TheoryData<TimeWindow, TimeWindow, bool> OverlapCases => new()
    {
        { new TimeWindow(Nine, Nine.AddHours(2)), new TimeWindow(Nine.AddHours(1), Nine.AddHours(3)), true },
        { new TimeWindow(Nine, Nine.AddHours(2)), new TimeWindow(Nine.AddHours(2), Nine.AddHours(4)), false }
    };

    [Fact]
    public void Constructor_NormalisesTimesToUtc()
    {
        var nineAmPlusOne = new DateTimeOffset(2027, 1, 5, 9, 0, 0, TimeSpan.FromHours(1));
        var window = new TimeWindow(nineAmPlusOne, nineAmPlusOne.AddHours(2));
        Assert.Equal(TimeSpan.Zero, window.Start.Offset);
        Assert.Equal(TimeSpan.Zero, window.End.Offset);
        Assert.Equal(new DateTimeOffset(2027, 1, 5, 8, 0, 0, TimeSpan.Zero), window.Start);
    }
}
