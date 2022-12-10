using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class BuildingMaker : InfrastructureBehaviour
{
    public Material buildingMat;
    public List<Material> buildingMats;
    public bool BuildingsReady;

    IEnumerator Start()
    {
        while (!map.IsReady)
        {
            yield return null;
        }

        foreach (var way in map.ways.FindAll((w) => { return w.IsBoundary && w.NodeIds.Count > 1; }))
        {
            GameObject go = new GameObject();
            Vector3 localOrigin = GetCenter(way);
            go.transform.position = localOrigin - map.bounds.Centre;

            MeshFilter mf = go.AddComponent<MeshFilter>();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            
            int r = Random.Range(0, buildingMats.Count);
            mr.material = buildingMats[r];
            
            List<Vector3> vectors = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> indices = new List<int>();

            //Vector3 oTop = new Vector3(0, way.Height, 0);
            //vectors.Add(oTop);
            //normals.Add(Vector3.up);
            //uvs.Add(new Vector2(0.5f, 0.5f));

            for (int i = 1; i < way.NodeIds.Count; i++)
            {
                OsmNode p1 = map.nodes[way.NodeIds[i - 1]];
                OsmNode p2 = map.nodes[way.NodeIds[i]];

                Vector3 v1 = p1 - localOrigin;
                Vector3 v2 = p2 - localOrigin;
                Vector3 v3 = v1 + new Vector3(0, way.Height, 0);
                Vector3 v4 = v2 + new Vector3(0, way.Height, 0);

                vectors.Add(v1);
                vectors.Add(v2);
                vectors.Add(v3);
                vectors.Add(v4);

                uvs.Add(new Vector2(0, 0));
                uvs.Add(new Vector2(1, 0));
                uvs.Add(new Vector2(0, 1));
                uvs.Add(new Vector2(1, 1));

                normals.Add(-Vector3.forward);
                normals.Add(-Vector3.forward);
                normals.Add(-Vector3.forward);
                normals.Add(-Vector3.forward);

                int idx1, idx2, idx3, idx4;
                idx4 = vectors.Count - 1;
                idx3 = vectors.Count - 2;
                idx2 = vectors.Count - 3;
                idx1 = vectors.Count - 4;

                indices.Add(idx1);
                indices.Add(idx3);
                indices.Add(idx2);

                indices.Add(idx3);
                indices.Add(idx4);
                indices.Add(idx2);

                indices.Add(idx2);
                indices.Add(idx3);
                indices.Add(idx1);

                indices.Add(idx2);
                indices.Add(idx4);
                indices.Add(idx3);

                //indices.Add(0);
                //indices.Add(idx3);
                //indices.Add(idx4);
            }

            mf.mesh.vertices = vectors.ToArray();
            mf.mesh.normals = normals.ToArray();
            mf.mesh.triangles = indices.ToArray();
            mf.mesh.uv = uvs.ToArray();
            MeshCollider mc = go.AddComponent<MeshCollider>();

            yield return null;
        }

        BuildingsReady = true;
    }
}
