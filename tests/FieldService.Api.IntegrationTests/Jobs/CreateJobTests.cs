using System;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace FieldService.Api.IntegrationTests.Jobs;

public class CreateJobTests(FieldServiceApiFactory factory) : IClassFixture<FieldServiceApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateJob_ThenGetIt_ReturnsTheSameJob()
    {
        const string body = """
            {
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",
                "title": "Test Job",
                "requestedWindow": {
                    "start": "2024-06-01T09:00:00Z",
                    "end": "2024-06-01T11:00:00Z"
                },
                "estimatedDuration": "PT2H"
            }
        """;

        var created = await _client.PostAsync("/v1/jobs", new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);

        
        var createdJob = await _client.GetAsync(created.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, createdJob.StatusCode);
        
        var json = await createdJob.Content.ReadFromJsonAsync<JsonElement>();
        
        var id = json.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.EndsWith(id.ToString(), created.Headers.Location!.ToString());
        Assert.Equal("Test Job", json.GetProperty("title").GetString());
        Assert.Equal("pendingAssignment", json.GetProperty("status").GetString());

        var requestedWindow = json.GetProperty("requestedWindow");
        var storedStart = requestedWindow.GetProperty("start").GetDateTimeOffset();
        var storedEnd = requestedWindow.GetProperty("end").GetDateTimeOffset();
        Assert.Equal(DateTimeOffset.Parse("2024-06-01T09:00:00Z"), storedStart);
        Assert.Equal(DateTimeOffset.Parse("2024-06-01T11:00:00Z"), storedEnd);
        Assert.Equal("PT2H", json.GetProperty("estimatedDuration").GetString());
    }

    // TODO: Write blank title error case returns 400
    [Fact]
    public async Task CreateJob_BlankTitle_ReturnsBadRequest()
    {
        const string body = """
            {
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",
                "title": "    ",
                "requestedWindow": {
                    "start": "2024-06-01T09:00:00Z",
                    "end": "2024-06-01T11:00:00Z"
                },
                "estimatedDuration": "PT2H"
            }
        """;

        var response = await _client.PostAsync("/v1/jobs", new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();        

        Assert.True(json.TryGetProperty("errors", out var errors));        
        Assert.True(errors.TryGetProperty("title", out var titleErrors));

    }
    // TODO: Write window ending before it starts returns 400 with errors showing requestedWindow.end
    [Fact]
    public async Task CreateJob_WindowEndsBeforeStart_ReturnsBadRequest()
    {
        const string body = """
            {
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",
                "title": "Test Job",
                "requestedWindow": {
                    "start": "2024-06-01T11:00:00Z",
                    "end": "2024-06-01T09:00:00Z"
                },
                "estimatedDuration": "PT2H"
            }
        """;

        var response = await _client.PostAsync("/v1/jobs", new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();        

        Assert.True(json.TryGetProperty("errors", out var errors));        
        Assert.True(errors.TryGetProperty("requestedWindow.end", out var endErrors));
    }
    // TODO: title missing returns 400
    [Fact]
    public async Task CreateJob_TitleMissing_ReturnsBadRequest()
    {
        const string body = """
            {
                "siteId": "0193f3a2-5c1e-7b4a-9d2f-1a2b3c4d5e6f",                
                "requestedWindow": {
                    "start": "2024-06-01T09:00:00Z",
                    "end": "2024-06-01T11:00:00Z"
                },
                "estimatedDuration": "PT2H"
            }
        """;

        var response = await _client.PostAsync("/v1/jobs", new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        var detail = json.GetProperty("detail");
        Assert.Contains("title", detail.GetString());
    }
}
