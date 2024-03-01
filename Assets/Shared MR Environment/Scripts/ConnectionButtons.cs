using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Mirror;
using UnityEngine.SceneManagement;

public class ConnectionButtons : MonoBehaviour
{
    [SerializeField] NetworkManager networkManager;
    [SerializeField] SyncTransform syncTransform;
    [SerializeField] DataContainer dataContainer;
    [SerializeField] Transform tracker;

    string ipAddress = "";
    [SerializeField] TMP_Text ipText;

    [SerializeField] string setupScene;

    public void Host()
    {
        dataContainer.trackerHeight = tracker.position.y;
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

    public void Setup()
    {
        dataContainer.trackerHeight = tracker.position.y;
        syncTransform.SyncPosAndRot();
        SceneManager.LoadScene(setupScene);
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
