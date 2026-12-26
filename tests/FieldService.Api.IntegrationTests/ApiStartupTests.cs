using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FieldService.Api.IntegrationTests;

public class ApiStartupTests(FieldServiceApiFactory factory) : IClassFixture<FieldServiceApiFactory>
{
    [Fact]
    public async Task GetJob_ForUnknownId_Returns404Problem()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync($"/v1/jobs/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
