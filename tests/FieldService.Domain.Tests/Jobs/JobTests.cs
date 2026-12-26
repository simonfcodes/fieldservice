using FieldService.Domain.Common;
using FieldService.Domain.Sites;
using FieldService.Domain.Jobs;

namespace FieldService.Domain.Tests.Jobs;

public class JobTests
{
    private static readonly DateTimeOffset Nine = 
        new(2027, 1, 5, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_NewJob_HasCorrectValuesWithValidInputs()
    {

        var siteId = SiteId.New();
        var title = "Title";
        var requestedWindow = new TimeWindow(Nine, Nine.AddHours(1));
        var estimatedDuration = TimeSpan.FromHours(1);
        var job = new Job(siteId, title, requestedWindow, estimatedDuration);
        Assert.Equal(JobStatus.PendingAssignment, job.Status);
        Assert.NotEqual(Guid.Empty, job.Id);
        Assert.Equal(siteId, job.SiteId);
        Assert.Equal(title, job.Title);
        Assert.Equal(requestedWindow, job.RequestedWindow);
        Assert.Equal(estimatedDuration, job.EstimatedDuration);
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void Constructor_NewJob_ThrowsExceptionWithBlankTitle(string title)
    {
        var ex = Assert.Throws<DomainValidationException>(() => CreateJob(title: title));
        Assert.Equal("title", ex.Field);
    }

    [Theory]
    [MemberData(nameof(EstimatedDurationCases))]
    public void Constructor_NewJob_ThrowsExceptionWithNonPositiveEstimatedDuration(TimeSpan estimatedDuration)
    {        
        var ex = Assert.Throws<DomainValidationException>(() => CreateJob(estimatedDuration: estimatedDuration));
        Assert.Equal("estimatedDuration", ex.Field);
    }

    public static TheoryData<TimeSpan> EstimatedDurationCases => new()
    {
        { TimeSpan.Zero },
        { TimeSpan.FromHours(-1) }
    };

    [Fact]
    public void Constructor_NewJob_ThrowsExceptionWhenDurationExceedsRequestedWindow()
    {
        var ex = Assert.Throws<DomainValidationException>(() => CreateJob(estimatedDuration: TimeSpan.FromHours(3)));
        Assert.Equal("estimatedDuration", ex.Field);
    }

    [Fact]
    public void Constructor_NewJob_ThrowsExceptionWithNullRequestedWindow()
    {        
        var ex = Assert.Throws<ArgumentNullException>(() => new Job(SiteId.New(), "Boiler Service", null!, TimeSpan.FromHours(1)));
        Assert.Equal("requestedWindow", ex.ParamName);
    }

    [Fact]
    public void Constructor_NewJob_AcceptsDurationEqualToRequestedWindowDuration()
    {
        var requestedWindow = new TimeWindow(Nine, Nine.AddHours(2));
        var job = CreateJob(requestedWindow: requestedWindow, estimatedDuration: TimeSpan.FromHours(2));
        Assert.Equal(requestedWindow, job.RequestedWindow);
        Assert.Equal(TimeSpan.FromHours(2), job.EstimatedDuration);
    }

    [Fact]
    public void Constructor_NewJob_ThrowsExceptionWithEmptySiteId()
    {
        var ex = Assert.Throws<DomainValidationException>(() => CreateJob(siteId: new SiteId()));
        Assert.Equal("siteId", ex.Field);
    }

    [Theory]
    [InlineData("  Boiler Service  ")]
    [InlineData("Boiler Service   ")]
    [InlineData("   Boiler Service")]
    public void Constructor_NewJob_TrimsTitleWhitespace(string title)
    {
        var job = CreateJob(title: title);
        Assert.Equal("Boiler Service", job.Title);
    }

    private static Job CreateJob(
        SiteId? siteId = null,
        string title = "Boiler Service",
        TimeWindow? requestedWindow = null,
        TimeSpan? estimatedDuration = null
    ) => new Job(
        siteId ?? SiteId.New(),
        title,
        requestedWindow ?? new TimeWindow(Nine, Nine.AddHours(2)),
        estimatedDuration ?? TimeSpan.FromHours(1)
    );
}
