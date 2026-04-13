using UnityEngine;

public class ClosedVigSceneInitializer : MonoBehaviour
{
    public GameObject vignetteVolume;

    void Start()
    {
        if (ClosedSceneWithVig.enableVignette && vignetteVolume != null)
        {
            vignetteVolume.SetActive(true);
            ClosedSceneWithVig.enableVignette = false; // reset for next scene load
        }
    }
}
