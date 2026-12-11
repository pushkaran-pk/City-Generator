using System.Net;
using System.Net.Http.Json;
using CityGenerator.Osm;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityGenerator.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ReturnsStatisticsForAMap()
    {
        var response = await UploadAsync(SampleMap.Xml);

        response.EnsureSuccessStatusCode();
        var statistics = await response.Content.ReadFromJsonAsync<MapStatistics>();
        Assert.Equal(1, statistics?.BuildingCount);
    }

    [Fact]
    public async Task ReturnsBadRequestForAnInvalidMap()
    {
        var response = await UploadAsync("not xml");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<HttpResponseMessage> UploadAsync(string xml)
    {
        using var content = new MultipartFormDataContent
        {
            { new StreamContent(SampleMap.Stream(xml)), "file", "map.osm" }
        };

        return await factory.CreateClient().PostAsync("/api/maps/statistics", content);
    }
}
