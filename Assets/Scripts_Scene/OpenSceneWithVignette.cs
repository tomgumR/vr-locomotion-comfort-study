using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneWithVignette : MonoBehaviour
{
    public string sceneName = "Terrain"; // Same scene
    public static bool enableVignette = false;

    public void LoadOpenSceneWithVignette()
    {
        enableVignette = true;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadOpenSceneWithoutEffect()
    {
        enableVignette = false;
        SceneManager.LoadScene(sceneName);
    }
}
