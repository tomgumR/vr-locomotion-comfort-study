using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClosedSceneWithBlur : MonoBehaviour
{
    public string sceneName = "Closed_Blur"; // Same scene
    public static bool enableBlur = false;

    public void LoadClosedSceneWithBlur()
    {
        enableBlur = true;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadClosedSceneWithoutBlur()
    {
        enableBlur = false;
        SceneManager.LoadScene(sceneName);
    }
}
