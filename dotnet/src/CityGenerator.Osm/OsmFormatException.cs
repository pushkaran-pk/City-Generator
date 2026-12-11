namespace CityGenerator.Osm;

/// <summary>Thrown when a document is not a usable OpenStreetMap extract.</summary>
public sealed class OsmFormatException : Exception
{
    public OsmFormatException(string message) : base(message)
    {
    }

    public OsmFormatException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
