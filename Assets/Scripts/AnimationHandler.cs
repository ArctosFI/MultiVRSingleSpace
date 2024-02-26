using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class AnimationHandler : NetworkBehaviour
{
    [SerializeField] QuestionBoard canvasManager;
    DataContainer setupValues;

    private void Start()
    {
        if (isServer)
        {
            setupValues = GameObject.Find("Data").GetComponent<DataContainer>();
            transform.position = setupValues.animationPose.position;
            transform.rotation = setupValues.animationPose.rotation;
        }
    }

    public void OnAnimationFinnish()
    {
        Debug.Log("Animation Finished");
        if (canvasManager == null || !isServer) { return; }
        canvasManager.NextQuestion();
    }
}
