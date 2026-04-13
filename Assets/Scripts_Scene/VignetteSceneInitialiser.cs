using UnityEngine;

public class VignetteSceneInitializer : MonoBehaviour
{
    public GameObject vignetteVolume;

    void Start()
    {
        if (OpenSceneWithVignette.enableVignette && vignetteVolume != null)
        {
            vignetteVolume.SetActive(true);
            OpenSceneWithVignette.enableVignette = false; // reset for future loads
        }
    }
}
