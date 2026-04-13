using UnityEngine;

public class ClosedBlurSceneInitializer : MonoBehaviour
{
    public GameObject BlurVolume;

    void Start()
    {
        if (ClosedSceneWithBlur.enableBlur && BlurVolume != null)
        {
            BlurVolume.SetActive(true);
            ClosedSceneWithBlur.enableBlur = false;
        }
    }
}
