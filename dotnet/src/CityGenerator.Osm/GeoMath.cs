namespace CityGenerator.Osm;

public static class GeoMath
{
    private const double EarthRadiusMetres = 6_371_000;

    /// <summary>Great-circle distance between two nodes, using the haversine formula.</summary>
    public static double DistanceMetres(OsmNode from, OsmNode to)
    {
        var latitudeDelta = ToRadians(to.Latitude - from.Latitude);
        var longitudeDelta = ToRadians(to.Longitude - from.Longitude);

        var a = Math.Pow(Math.Sin(latitudeDelta / 2), 2)
            + Math.Cos(ToRadians(from.Latitude)) * Math.Cos(ToRadians(to.Latitude))
            * Math.Pow(Math.Sin(longitudeDelta / 2), 2);

        return 2 * EarthRadiusMetres * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}
