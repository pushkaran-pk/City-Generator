using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace CityGenerator.Osm;

public sealed class OsmParser : IOsmParser
{
    public async Task<OsmMap> ParseAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        XDocument document;
        try
        {
            document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken);
        }
        catch (XmlException exception)
        {
            throw new OsmFormatException("The file is not valid XML.", exception);
        }

        var root = document.Root;
        if (root?.Name.LocalName != "osm")
        {
            throw new OsmFormatException("The root element must be <osm>.");
        }

        var bounds = root.Element("bounds")
            ?? throw new OsmFormatException("The <bounds> element is missing.");

        var nodes = root.Elements("node")
            .Select(ParseNode)
            .GroupBy(node => node.Id)
            .ToDictionary(group => group.Key, group => group.Last());

        var ways = root.Elements("way").Select(ParseWay).ToList();

        return new OsmMap(
            new MapBounds(
                Read<double>(bounds, "minlat"),
                Read<double>(bounds, "minlon"),
                Read<double>(bounds, "maxlat"),
                Read<double>(bounds, "maxlon")),
            nodes,
            ways);
    }

    private static OsmNode ParseNode(XElement element) => new(
        Read<long>(element, "id"),
        Read<double>(element, "lat"),
        Read<double>(element, "lon"),
        ParseTags(element));

    private static OsmWay ParseWay(XElement element) => new(
        Read<long>(element, "id"),
        element.Elements("nd").Select(nd => Read<long>(nd, "ref")).ToList(),
        ParseTags(element));

    private static Dictionary<string, string> ParseTags(XElement element)
    {
        var tags = new Dictionary<string, string>();
        foreach (var tag in element.Elements("tag"))
        {
            tags[Read<string>(tag, "k")] = Read<string>(tag, "v");
        }

        return tags;
    }

    private static T Read<T>(XElement element, string name) where T : IParsable<T>
    {
        var text = element.Attribute(name)?.Value;

        return text is not null && T.TryParse(text, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new OsmFormatException($"<{element.Name.LocalName}> has a missing or invalid '{name}' attribute.");
    }
}
