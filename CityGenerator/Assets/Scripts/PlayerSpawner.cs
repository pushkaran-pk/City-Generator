using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class PlayerSpawner : MonoBehaviour
{
    public GameObject player;
    public float playerRadius;
    public RoadMaker rm;
    public BuildingMaker bm;
    public Vector3 playerPosition;

    IEnumerator Start()
    {
        while(!(rm.RoadsReady && bm.BuildingsReady))
        {
            yield return null;
        }

        GameObject go = Instantiate(player, SelectSpawnPoint(Vector3.zero), Quaternion.identity);
    }

    public Vector3 SelectSpawnPoint(Vector3 center)
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, playerRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("road"))
            {
                return hitCollider.transform.position + new Vector3(0f, 0.5f, 0f);
            }
        }

        playerRadius *= 2;
        return SelectSpawnPoint(center);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, playerRadius);
    }
}
