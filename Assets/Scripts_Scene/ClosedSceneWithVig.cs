using UnityEngine;
using UnityEngine.SceneManagement;

public class ClosedSceneWithVig : MonoBehaviour
{
    
    public string sceneName = "Closed_VigNor";

    public static bool enableVignette = false;

    public void LoadClosedSceneWithVignette()
    {
        enableVignette = true;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadClosedSceneWithoutEffect()
    {
        enableVignette = false;
        SceneManager.LoadScene(sceneName);
    }
}
