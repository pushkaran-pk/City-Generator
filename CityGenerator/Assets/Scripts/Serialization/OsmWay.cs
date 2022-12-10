using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

class OsmWay : BaseOsm
{
    public ulong Id { get; private set; }
    public bool Visible { get; private set; }
    public List<ulong> NodeIds { get; private set; }
    public bool IsBoundary { get; private set; }
    public float Height { get; private set; }
    public bool IsBuilding { get; private set; }
    public bool IsRoad { get; private set; }
    public int Lanes { get; private set; }

    public OsmWay(XmlNode node)
    {
        NodeIds = new List<ulong>();
        Height = 12f;
        Lanes = 1;

        Id = GetAttribute<ulong>("id", node.Attributes);
        Visible = GetAttribute<bool>("visible", node.Attributes);

        XmlNodeList nds = node.SelectNodes("nd");
        foreach(XmlNode n in nds)
        {
            ulong refNo = GetAttribute<ulong>("ref", n.Attributes);
            NodeIds.Add(refNo);
        }

        if(NodeIds.Count > 1)
        {
            IsBoundary = NodeIds[0] == NodeIds[NodeIds.Count - 1];
        }

        XmlNodeList tags = node.SelectNodes("tag");

        foreach(XmlNode t in tags)
        {
            string key = GetAttribute<string>("k", t.Attributes);
            if(key == "building:levels")
            {
                Height = 3f * GetAttribute<float>("v", t.Attributes);
            }

            else if(key == "height")
            {
                Height = 0.3048f * GetAttribute<float>("v", t.Attributes);
            }

            else if(key == "building")
            {
                IsBuilding = true;//GetAttribute<string>("v",t.Attributes) == "yes";
            }

            else if(key == "highway")
            {
                IsRoad = true;
            }

            else if (key == "lanes")
            {
                Lanes = GetAttribute<int>("v", t.Attributes);
            }
        }
    }
}
