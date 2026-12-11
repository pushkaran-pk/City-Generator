using System.Text;

namespace CityGenerator.Tests;

internal static class SampleMap
{
    public const string Xml = """
        <osm version="0.6">
          <bounds minlat="0" minlon="0" maxlat="1" maxlon="1"/>
          <node id="1" lat="0" lon="0"/>
          <node id="2" lat="0" lon="0.01"/>
          <node id="3" lat="0.01" lon="0.01"/>
          <way id="10"><nd ref="1"/><nd ref="2"/><tag k="highway" v="residential"/></way>
          <way id="11">
            <nd ref="1"/><nd ref="2"/><nd ref="3"/><nd ref="1"/>
            <tag k="building" v="yes"/><tag k="height" v="16"/>
          </way>
        </osm>
        """;

    public static MemoryStream Stream(string xml = Xml) => new(Encoding.UTF8.GetBytes(xml));
}
