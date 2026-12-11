using CityGenerator.Osm;

namespace CityGenerator.Tests;

public class OsmParserTests
{
    private readonly OsmParser _parser = new();

    [Fact]
    public async Task ParsesNodesAndWays()
    {
        var map = await _parser.ParseAsync(SampleMap.Stream());

        Assert.Equal(3, map.Nodes.Count);
        Assert.Equal(WayKind.Road, map.Ways[0].Kind);
        Assert.Equal(WayKind.Building, map.Ways[1].Kind);
        Assert.True(map.Ways[1].IsClosed);
    }

    [Fact]
    public async Task CalculatesStatistics()
    {
        var statistics = (await _parser.ParseAsync(SampleMap.Stream())).GetStatistics();

        Assert.Equal(1, statistics.RoadCount);
        Assert.Equal(1, statistics.BuildingCount);
        Assert.Equal(16, statistics.TallestBuildingMetres);
        Assert.InRange(statistics.RoadLengthKilometres, 1.10, 1.12);
    }

    [Theory]
    [InlineData("height", "16", 16)]
    [InlineData("height", "16 m", 16)]
    [InlineData("height", "10 ft", 3.048)]
    [InlineData("building:levels", "4", 12)]
    [InlineData("height", "unknown", 12)]
    public void ReadsHeightInMetres(string key, string value, double expected)
    {
        var way = new OsmWay(1, [], new Dictionary<string, string> { [key] = value });

        Assert.Equal(expected, way.HeightMetres, precision: 3);
    }

    [Theory]
    [InlineData("not xml")]
    [InlineData("<map/>")]
    [InlineData("<osm/>")]
    [InlineData("<osm><bounds minlat=\"x\" minlon=\"0\" maxlat=\"1\" maxlon=\"1\"/></osm>")]
    public async Task RejectsInvalidDocuments(string xml)
    {
        await Assert.ThrowsAsync<OsmFormatException>(() => _parser.ParseAsync(SampleMap.Stream(xml)));
    }
}
