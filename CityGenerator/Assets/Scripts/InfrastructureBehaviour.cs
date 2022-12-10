using System.Collections;
using System.Collections.Generic;
using UnityEngine;

abstract class InfrastructureBehaviour : MonoBehaviour
{
    protected MapReader map;

    private void Awake()
    {
        map = GetComponent<MapReader>();
    }

    protected Vector3 GetCenter(OsmWay way)
    {
        Vector3 total = Vector3.zero;

        foreach (var id in way.NodeIds)
        {
            total += map.nodes[id];
        }

        return total / way.NodeIds.Count;
    }
}
