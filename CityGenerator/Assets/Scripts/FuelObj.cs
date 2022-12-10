using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuelObj : MonoBehaviour
{
    public float fuelVal;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerManager>().fuelValue += fuelVal;
            Destroy(gameObject);
        }
    }
}
