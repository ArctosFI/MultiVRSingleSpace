using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OriginMarker : MonoBehaviour
{
    private void Start()
    {
        DataContainer container = GameObject.Find("Data").GetComponent<DataContainer>();
        Vector3 originPos = new Vector3(0, container.trackerHeight, 0);
        transform.position = originPos;
    }
}
