using MathNet.Numerics.LinearAlgebra;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SyncTransform : MonoBehaviour
{
    [SerializeField] Transform playerCam;
    [SerializeField] Transform playerRig;
    [SerializeField] GameObject startPosGO;

    [SerializeField] Transform[] tracker;
    [SerializeField] float[] measuredTrackerGap;
    [SerializeField] float tolerance;
    [SerializeField] bool checkTriangle;

    private void Update()
    {
        SyncPosAndRot();
    }

    [ContextMenu("Sync")]
    public void SyncPosAndRot()
    {
        Vector2[] trackerPos2D = new Vector2[3];
        Vector2[] customTrackerPos = new Vector2[3];
        float[] trackerLenght = new float[3];
        float[] calculatedTrackerGap = new float[3];
        Vector2 playerPos2D = new Vector2(playerCam.position.x, playerCam.position.z);

        //Flattening the tracking triangle
        for (int i = 0; i < 3; i++)
        {
            Vector2 Position = new Vector2(tracker[i].position.x, tracker[i].position.z);
            trackerPos2D[i] = Position;
            trackerLenght[i] = Vector2.Distance(playerPos2D, Position);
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
            if ((calculatedTrackerGap[i] < measuredTrackerGap[i] - tolerance || calculatedTrackerGap[i] > measuredTrackerGap[i] + tolerance) && checkTriangle) { return; }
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

        startPosGO.transform.position = new Vector3(result[0, 0], playerRig.transform.position.y, result[1, 0]);

        //Calculating players rotation when using rotations from custom coordinates
        float playerRotAsDegY = trackerPos2D[1].x - trackerPos2D[0].x < 0
                                ? 180 - (Mathf.Rad2Deg * Mathf.Asin((trackerPos2D[1].y - trackerPos2D[0].y) / calculatedTrackerGap[0]))
                                : (Mathf.Rad2Deg * Mathf.Asin((trackerPos2D[1].y - trackerPos2D[0].y) / calculatedTrackerGap[0]));
        Vector3 playerRotAsDeg = new Vector3(0, playerRotAsDegY, 0);
        startPosGO.transform.rotation = Quaternion.Euler(playerRotAsDeg);
        Debug.Log(playerRotAsDeg);
    }
}
