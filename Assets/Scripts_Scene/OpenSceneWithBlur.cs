using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneWithBlur : MonoBehaviour
{
    public string sceneName = "OpenSceneWithBlur"; // Same scene
    //public static bool enableBlur = false;

    public void LoadOpenSceneWithBlur()
    {
        //enableBlur = true;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadOpenSceneWithoutEffect()
    {
        //enableBlur = false;
        SceneManager.LoadScene(sceneName);
    }
}