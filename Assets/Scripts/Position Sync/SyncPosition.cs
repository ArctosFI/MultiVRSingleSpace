using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SyncPosition : MonoBehaviour
{
    public Vector3 positionSync { get; private set; }

    [SerializeField] Transform[] tracker;
    [SerializeField] float[] measuredTrackerGap;
    [SerializeField] float tolerance;
    [SerializeField] bool checkTrieangle;

    void Sync()
    {
        Vector2[] trackerPos2D = new Vector2[3]; 
        float[] calculatedTrackerGap = new float[3];

        //Flattening the tracking triangle
        for (int i = 0; i < 3; i++)
        {
            trackerPos2D[i] = new Vector2(tracker[i].position.x, tracker[i].position.z);
        }

        //Calculating all sidelenghts for tracking triangle
        for (int i = 0; i < 3; i++)
        {
            float gap = Vector2.Distance(trackerPos2D[i], trackerPos2D[(i + 1) % 3]);
            calculatedTrackerGap[i] = gap;
        }

        //Checking if all the triangle sides are within tolerances
        for (int i = 0;i < 3; i++)
        {
            if ((calculatedTrackerGap[i] < measuredTrackerGap[i] -tolerance || calculatedTrackerGap[i] > measuredTrackerGap[i] + tolerance) && !checkTrieangle) { return; }
        }

        Vector2 playerPos2D = new Vector2(transform.position.x, transform.position.z);
    }
}
