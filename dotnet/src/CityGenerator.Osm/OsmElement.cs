namespace CityGenerator.Osm;

/// <summary>Data shared by every OpenStreetMap element.</summary>
public abstract record OsmElement(long Id, IReadOnlyDictionary<string, string> Tags);

/// <summary>A single point with a latitude and longitude.</summary>
public sealed record OsmNode(
    long Id,
    double Latitude,
    double Longitude,
    IReadOnlyDictionary<string, string> Tags) : OsmElement(Id, Tags);
