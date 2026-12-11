namespace CityGenerator.Osm;

public sealed record MapStatistics(
    int NodeCount,
    int RoadCount,
    int BuildingCount,
    double RoadLengthKilometres,
    double AverageBuildingHeightMetres,
    double TallestBuildingMetres);

public static class MapStatisticsExtensions
{
    public static MapStatistics GetStatistics(this OsmMap map)
    {
        var roads = map.Ways.Where(way => way.Kind == WayKind.Road).ToList();
        var heights = map.Ways
            .Where(way => way.Kind == WayKind.Building)
            .Select(way => way.HeightMetres)
            .ToList();

        var roadMetres = roads.Sum(road =>
        {
            var points = map.NodesOf(road).ToList();
            return points.Zip(points.Skip(1), GeoMath.DistanceMetres).Sum();
        });

        return new MapStatistics(
            map.Nodes.Count,
            roads.Count,
            heights.Count,
            Math.Round(roadMetres / 1000, 3),
            heights.Count == 0 ? 0 : Math.Round(heights.Average(), 2),
            heights.Count == 0 ? 0 : heights.Max());
    }
}
