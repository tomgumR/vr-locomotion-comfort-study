using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLandingScene : MonoBehaviour
{
    public string sceneName = "LandingScene"; // Make sure the name matches exactly in Build Settings

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
