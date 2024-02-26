using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SetupCanvas : MonoBehaviour
{
    [SerializeField] string menuScene;
    [SerializeField] Transform canvasTracker;
    [SerializeField] Transform animationTracker;

    DataContainer setupValues;

    private void Start()
    {
        setupValues = GameObject.Find("Data").GetComponent<DataContainer>();
    }

    public void Save()
    {
        setupValues.canvasPosition = canvasTracker.position;
        setupValues.animationPose = new Pose(animationTracker.position, animationTracker.rotation);
        Exit();
    }

    public void Exit()
    {
        Destroy(GameObject.Find("Network Manager"));
        Destroy(GameObject.Find("SpawnPoint"));
        Destroy(GameObject.Find("Passthrough"));
        SceneManager.LoadScene(menuScene);
    }
}
