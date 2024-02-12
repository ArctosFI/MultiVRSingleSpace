using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class AnimationHandler : NetworkBehaviour
{
    [SerializeField] QuestionBoard canvasManager;

    public void OnAnimationFinnish()
    {
        Debug.Log("Animation Finished");
        if (canvasManager == null || !isServer) { return; }
        canvasManager.FinnishAnimation();
    }
}
