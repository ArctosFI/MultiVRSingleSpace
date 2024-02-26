using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[UnityEngine.CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SetupScriptableObject", order = 1)]
public class SetupValues : ScriptableObject
{
    public Vector3 canvasPosition;
    public Pose animationPose;
}
