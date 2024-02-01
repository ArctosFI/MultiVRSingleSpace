using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Mirror;

public class ConnectionButtons : MonoBehaviour
{
    [SerializeField] NetworkManager networkManager;
    [SerializeField] SyncTransform syncTransform;

    string ipAddress = "";
    [SerializeField] TMP_Text ipText;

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
        syncTransform.SyncPosAndRot();
        if (networkManager != null)
        {
            networkManager.networkAddress = ipAddress;
            networkManager.StartClient();
        }
    }

    public void AddChar(string chr)
    {
        ipAddress += chr;
    }

    public void RemoveChar()
    {
        ipAddress = ipAddress.Remove(ipAddress.Length - 1);
    }

    private void FixedUpdate()
    {
        ipText.text = ipAddress;
    }
}
