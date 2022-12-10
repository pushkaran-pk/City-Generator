using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Xml;

class MapReader : MonoBehaviour
{
    public Dictionary<ulong, OsmNode> nodes;
    public List<OsmWay> ways;
    public OsmBounds bounds;
    public List<string> resourceFiles;
    public string ResourceFile;
    public Text mapName;

    public bool IsReady { get; private set; }

    void Start()
    {
        nodes = new Dictionary<ulong, OsmNode>();
        ways = new List<OsmWay>();
        int r = UnityEngine.Random.Range(0, resourceFiles.Count);
        mapName.text = "MAP NAME: " + resourceFiles[r];
        var textAsset = Resources.Load<TextAsset>(resourceFiles[r]);
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(textAsset.text);

        SetBounds(doc.SelectSingleNode("/osm/bounds"));
        GetNodes(doc.SelectNodes("/osm/node"));
        GetWays(doc.SelectNodes("/osm/way"));

        IsReady = true;
    }

    private void Update()
    {
        foreach(OsmWay way in ways)
        {
            if (way.Visible)
            {
                Color c = Color.blue;
                if (!way.IsBoundary)
                {
                    c = Color.red;
                }

                for(int i = 1; i < way.NodeIds.Count; i++)
                {
                    OsmNode p1 = nodes[way.NodeIds[i - 1]];
                    OsmNode p2 = nodes[way.NodeIds[i]];

                    Vector3 v1 = p1 - bounds.Centre;
                    Vector3 v2 = p2 - bounds.Centre;

                    Debug.DrawLine(v1, v2, c);
                }
            }
        }
    }
    private void GetWays(XmlNodeList xmlNodeList)
    {
        foreach(XmlNode node in xmlNodeList)
        {
            OsmWay way = new OsmWay(node);
            ways.Add(way);
        }
        Debug.Log(ways.Count);
    }

    private void GetNodes(XmlNodeList xmlNodeList)
    {
        foreach(XmlNode n in xmlNodeList)
        {
            OsmNode node = new OsmNode(n);
            nodes[node.Id] = node;
        }
    }

    private void SetBounds(XmlNode xmlNode)
    {
        bounds = new OsmBounds(xmlNode);
    }
}
