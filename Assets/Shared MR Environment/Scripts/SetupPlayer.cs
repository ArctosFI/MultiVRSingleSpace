using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetupPlayer : MonoBehaviour
{
    private void Start()
    {
        Transform spawnpoint = GameObject.Find("SpawnPoint").transform;
        transform.position = spawnpoint.position;
        transform.rotation = spawnpoint.rotation;
    }
}
