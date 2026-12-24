using FieldService.Api.Jobs;
using FieldService.Api.Json;
using System.Text.Json;

namespace FieldService.Api.Tests.Json;


public class JsonConverterTests
{
    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions();
        JsonConfiguration.Apply(options);
        return options;
    }

    [Fact]
    public void Read_ParsesIsoDuration()
    {
        var result = JsonSerializer.Deserialize<TimeSpan>("\"PT2H\"", CreateOptions());
        Assert.Equal(TimeSpan.FromHours(2), result);
    }

    [Theory]
    [InlineData("\"banana\"")]
    [InlineData("1")]
    [InlineData("null")]
    [InlineData("\"P99999999D\"")]
    public void Read_ThrowsJsonException_ForInvalidInput(string input)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<TimeSpan>(input, CreateOptions()));
    }

    [Fact]
    public void Write_FormatsTimeSpanAsIsoDuration()
    {
        var result = JsonSerializer.Serialize(TimeSpan.FromHours(2), CreateOptions());
        Assert.Equal("\"PT2H\"", result);
    }
    [Theory]
    [InlineData(90)]      // 1h30m
    [InlineData(15)]      // 15m
    [InlineData(1500)]    // 25h: more than a day
    public void RoundTrip_PreservesDuration(int minutes)
    {
        var original = TimeSpan.FromMinutes(minutes);

        var json = JsonSerializer.Serialize(original, CreateOptions());
        var result = JsonSerializer.Deserialize<TimeSpan>(json, CreateOptions());

        Assert.Equal(original, result);
    }

    [Fact]
    public void Enums_AreWrittenAsCamelCaseStrings()
    {
        var json = JsonSerializer.Serialize(JobStatusDto.PendingAssignment, CreateOptions());
        Assert.Equal("\"pendingAssignment\"", json);
    } 

    [Fact]
    public void MissingRequiredField_IsRejected()
    {
        const string json = """
            {
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",
                "requestedWindow": { "start": "2027-01-05T09:00:00Z", "end": "2027-01-05T12:00:00Z" },
                "estimatedDuration": "PT2H"
            }
        """;
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CreateJobRequest>(json, CreateOptions()));
    }
    [Fact]
    public void TitleIsNull_IsRejected()
    {
        const string json = """
            {
                "title": null,
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",
                "requestedWindow": { "start": "2027-01-05T09:00:00Z", "end": "2027-01-05T12:00:00Z" },
                "estimatedDuration": "PT2H"
            }
        """;
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CreateJobRequest>(json, CreateOptions()));
    }
}
