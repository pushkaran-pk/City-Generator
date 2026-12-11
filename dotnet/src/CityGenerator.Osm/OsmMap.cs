namespace CityGenerator.Osm;

public sealed record MapBounds(double MinLatitude, double MinLongitude, double MaxLatitude, double MaxLongitude);

public sealed record OsmMap(
    MapBounds Bounds,
    IReadOnlyDictionary<long, OsmNode> Nodes,
    IReadOnlyList<OsmWay> Ways)
{
    /// <summary>Returns the nodes of a way, skipping any that are missing from the extract.</summary>
    public IEnumerable<OsmNode> NodesOf(OsmWay way)
    {
        foreach (var id in way.NodeIds)
        {
            if (Nodes.TryGetValue(id, out var node))
            {
                yield return node;
            }
        }
    }
}
