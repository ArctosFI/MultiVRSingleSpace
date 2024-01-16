using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class CustomNetworkManager : NetworkManager
{
    [SerializeField] GameObject OfflineRig;

    public override Transform GetStartPosition()
    {
        Transform startPos = OfflineRig.transform;
        startPos.position = OfflineRig.GetComponent<SyncPosition>().positionSync;
        Destroy(OfflineRig);
        return startPos;
    }
}
