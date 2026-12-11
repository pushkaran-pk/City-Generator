using System.Globalization;

namespace CityGenerator.Osm;

public enum WayKind
{
    Other,
    Road,
    Building
}

/// <summary>An ordered list of nodes, such as a road or a building outline.</summary>
public sealed record OsmWay(
    long Id,
    IReadOnlyList<long> NodeIds,
    IReadOnlyDictionary<string, string> Tags) : OsmElement(Id, Tags)
{
    private const double DefaultHeightMetres = 12;
    private const double MetresPerLevel = 3;
    private const double MetresPerFoot = 0.3048;

    public WayKind Kind =>
        Tags.ContainsKey("building") ? WayKind.Building :
        Tags.ContainsKey("highway") ? WayKind.Road :
        WayKind.Other;

    public bool IsClosed => NodeIds.Count > 2 && NodeIds[0] == NodeIds[^1];

    public int Lanes =>
        Tags.TryGetValue("lanes", out var value)
        && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var lanes)
        && lanes > 0
            ? lanes
            : 1;

    /// <summary>
    /// Uses the "height" tag first, then "building:levels", then a default.
    /// OpenStreetMap heights are in metres unless a unit says otherwise.
    /// </summary>
    public double HeightMetres
    {
        get
        {
            if (Tags.TryGetValue("height", out var height) && TryParseHeight(height, out var metres))
            {
                return metres;
            }

            if (Tags.TryGetValue("building:levels", out var levels) && TryParseNumber(levels, out var count))
            {
                return count * MetresPerLevel;
            }

            return DefaultHeightMetres;
        }
    }

    private static bool TryParseHeight(string text, out double metres)
    {
        var value = text.Trim();
        var factor = 1.0;

        if (value.EndsWith("ft", StringComparison.OrdinalIgnoreCase))
        {
            (value, factor) = (value[..^2], MetresPerFoot);
        }
        else if (value.EndsWith('\''))
        {
            (value, factor) = (value[..^1], MetresPerFoot);
        }
        else if (value.EndsWith('m'))
        {
            value = value[..^1];
        }

        var parsed = TryParseNumber(value, out var number);
        metres = number * factor;
        return parsed;
    }

    private static bool TryParseNumber(string text, out double number) =>
        double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out number)
        && double.IsFinite(number)
        && number > 0;
}
