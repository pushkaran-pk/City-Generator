namespace CityGenerator.Osm;

public interface IOsmParser
{
    Task<OsmMap> ParseAsync(Stream stream, CancellationToken cancellationToken = default);
}
