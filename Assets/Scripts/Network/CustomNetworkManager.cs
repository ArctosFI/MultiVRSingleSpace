using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class CustomNetworkManager : NetworkManager
{
    [Header("Custom Settings")]
    [SerializeField] GameObject OfflineRig;
    [SerializeField] GameObject startPosGO;
    [SerializeField] bool useCustomStartPos;

    public override Transform GetStartPosition()
    {
        Transform startPos = useCustomStartPos ?  startPosGO.transform : null;
        Destroy(OfflineRig);
        return startPos;
    }
}
