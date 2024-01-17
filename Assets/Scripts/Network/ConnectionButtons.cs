using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnectionButtons : MonoBehaviour
{
    [SerializeField] CustomNetworkManager networkManager;
    [SerializeField] SyncTransform syncTransform;

    public void Host()
    {
        syncTransform.SyncPosAndRot();
        if (networkManager != null) 
        { 
            networkManager.StartHost();
        }
    }

    public void Connect()
    {
        if (networkManager != null)
        {
            networkManager.StartHost();
        }
    }
}
