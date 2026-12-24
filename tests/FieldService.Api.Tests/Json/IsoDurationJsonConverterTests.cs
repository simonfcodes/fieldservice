using FieldService.Api.Json;
using System.Text.Json;

namespace FieldService.Api.Tests.Json;


public class IsoDurationJsonConverterTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new IsoDurationJsonConverter() }
    };

    [Fact]
    public void Read_ParsesIsoDuration()
    {
        var result = JsonSerializer.Deserialize<TimeSpan>("\"PT2H\"", Options);
        Assert.Equal(TimeSpan.FromHours(2), result);
    }

    [Theory]
    [InlineData("\"banana\"")]
    [InlineData("1")]
    [InlineData("null")]
    [InlineData("\"P99999999D\"")]
    public void Read_ThrowsJsonException_ForInvalidInput(string input)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<TimeSpan>(input, Options));
    }

    [Fact]
    public void Write_FormatsTimeSpanAsIsoDuration()
    {
        var result = JsonSerializer.Serialize(TimeSpan.FromHours(2), Options);
        Assert.Equal("\"PT2H\"", result);
    }
    [Theory]
    [InlineData(90)]      // 1h30m
    [InlineData(15)]      // 15m
    [InlineData(1500)]    // 25h: more than a day
    public void RoundTrip_PreservesDuration(int minutes)
    {
        var original = TimeSpan.FromMinutes(minutes);

        var json = JsonSerializer.Serialize(original, Options);
        var result = JsonSerializer.Deserialize<TimeSpan>(json, Options);

        Assert.Equal(original, result);
    }
}
