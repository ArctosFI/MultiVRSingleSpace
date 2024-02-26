using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem.XR;

public class Player : NetworkBehaviour
{
    [SerializeField] GameObject leftHand;
    [SerializeField] GameObject rightHand;
    [SerializeField] GameObject head;

    QuestionBoard qm;

    private void Start()
    {
        if (isLocalPlayer)
        {   
            qm = GameObject.FindWithTag("QuestionManager").GetComponent<QuestionBoard>();
            qm.localPlayer = GetComponentInChildren<Camera>().gameObject.transform;
            Transform spawnpoint = GameObject.Find("SpawnPoint").transform;
            transform.position = spawnpoint.position;
            transform.rotation = spawnpoint.rotation;
            return;
        }

        DisableControls();
    }

    private void DisableControls()
    {
        GetComponent<XROrigin>().enabled = false;

        MonoBehaviour[] leftHandComponents = leftHand.GetComponents<MonoBehaviour>();
        MonoBehaviour[] rightHandComponents = rightHand.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour mb in leftHandComponents)
        {
            if (mb is NetworkIdentity || mb is NetworkBehaviour) { continue; }
            mb.enabled = false;
        }

        foreach (MonoBehaviour mb in rightHandComponents)
        {
            if (mb is NetworkIdentity || mb is NetworkBehaviour) { continue; }
            mb.enabled = false;
        }

        head.GetComponent<Camera>().enabled = false;
        head.GetComponent<AudioListener>().enabled = false;
        head.GetComponent<TrackedPoseDriver>().enabled = false;
    }
}
