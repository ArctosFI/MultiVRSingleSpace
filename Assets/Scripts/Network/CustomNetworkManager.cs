using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using MathNet.Numerics.LinearAlgebra;

public class CustomNetworkManager : NetworkManager
{
    [Header("Custom Settings")]
    [SerializeField] GameObject OfflineRig;
    [SerializeField] Transform playerCam;

    [SerializeField] Transform[] tracker;
    [SerializeField] float[] measuredTrackerGap;
    [SerializeField] float tolerance;
    [SerializeField] bool checkTriangle;

    public override Transform GetStartPosition()
    {
        Transform startPos = SyncPosAndRot();
        Destroy(OfflineRig);
        return startPos;
    }

    Transform SyncPosAndRot()
    {
        Vector2[] trackerPos2D = new Vector2[3];
        Vector2[] customTrackerPos = new Vector2[3];
        float[] trackerLenght = new float[3];
        float[] calculatedTrackerGap = new float[3];
        Vector2 playerPos2D = new Vector2(playerCam.position.x, playerCam.position.z);
        GameObject emptyGO = new GameObject();
        Transform returnTransform = emptyGO.transform;

        //Flattening the tracking triangle
        for (int i = 0; i < 3; i++)
        {
            Vector2 vector = new Vector2(tracker[i].position.x, tracker[i].position.z);
            trackerPos2D[i] = vector;
            trackerLenght[i] = Vector2.Distance(playerPos2D, vector);
        }

        //Calculating all sidelenghts for tracking triangle
        for (int i = 0; i < 3; i++)
        {
            float gap = Vector2.Distance(trackerPos2D[i], trackerPos2D[(i + 1) % 3]); //Calculation order is counterclockwise
            calculatedTrackerGap[i] = gap;
        }

        //Checking if all the triangle sides are within tolerances
        for (int i = 0; i < 3; i++)
        {
            if ((calculatedTrackerGap[i] < measuredTrackerGap[i] - tolerance || calculatedTrackerGap[i] > measuredTrackerGap[i] + tolerance) && !checkTriangle) { return null; }
        }

        //Calculating position of third tracker using custom coordinates
        //where the first tracker is in origin (x = 0, y = 0)
        //and second tracker is along the positive x axis
        float thirdTrackerCustomY = (float)Mathf.Sqrt(-Mathf.Pow(calculatedTrackerGap[2], 4)
                                                       + 2 * Mathf.Pow(calculatedTrackerGap[2], 2) * (Mathf.Pow(calculatedTrackerGap[0], 2)
                                                       + Mathf.Pow(calculatedTrackerGap[1], 2))
                                                       - Mathf.Pow((Mathf.Pow(calculatedTrackerGap[0], 2) - Mathf.Pow(calculatedTrackerGap[1], 2)), 2))
                                            / (2 * calculatedTrackerGap[0]);

        float thirdTrackerCustomX = (float)Mathf.Sqrt(Mathf.Pow(calculatedTrackerGap[2], 2) - Mathf.Pow(thirdTrackerCustomY, 2));

        //setting the trackers positions using custom coordinates
        customTrackerPos[0] = new Vector2(0, 0);
        customTrackerPos[1] = new Vector2(calculatedTrackerGap[0], 0);
        customTrackerPos[2] = new Vector2(thirdTrackerCustomX, thirdTrackerCustomY);

        //Calculating players position using trackers custom coordinates
        float[,] matrix1asA = new float[,] {
                    {2*customTrackerPos[0].x - 2*customTrackerPos[2].x, 2*customTrackerPos[0].y - 2*customTrackerPos[2].y},
                    {2*customTrackerPos[1].x - 2*customTrackerPos[2].x, 2*customTrackerPos[1].y - 2*customTrackerPos[2].y}};

        float[,] matrix2asA = new float[,] {
                    {(float)Mathf.Pow(customTrackerPos[0].x, 2)-(float)Mathf.Pow(customTrackerPos[2].x, 2)+(float)Mathf.Pow(customTrackerPos[0].y, 2)-(float)Mathf.Pow(customTrackerPos[2].y, 2)+(float)Mathf.Pow(trackerLenght[2], 2)-(float)Mathf.Pow(trackerLenght[0], 2)},
                    {(float)Mathf.Pow(customTrackerPos[1].x, 2)-(float)Mathf.Pow(customTrackerPos[2].x, 2)+(float)Mathf.Pow(customTrackerPos[1].y, 2)-(float)Mathf.Pow(customTrackerPos[2].y, 2)+(float)Mathf.Pow(trackerLenght[2], 2)-(float)Mathf.Pow(trackerLenght[1], 2)}};

        Matrix<float> matrix1 = Matrix<float>.Build.DenseOfArray(matrix1asA);
        Matrix<float> matrix2 = Matrix<float>.Build.DenseOfArray(matrix2asA);
        Matrix<float> result = matrix1.Inverse().Multiply(matrix2);

        returnTransform.position = new Vector3(result[0, 0], transform.position.y, result[1, 0]);

        //Calculating players rotation when using rotations from custom coordinates
        float playerRotAsDeg = playerCam.rotation.eulerAngles.y - (Mathf.Rad2Deg * Mathf.Asin((trackerPos2D[1].y - trackerPos2D[0].y) / calculatedTrackerGap[0]));
        returnTransform.rotation = Quaternion.Euler(0, playerRotAsDeg, 0);

        //Remove empty gameobject after the transform has passed forward
        Destroy(emptyGO, 0.1f);

        return returnTransform;
    }
}
