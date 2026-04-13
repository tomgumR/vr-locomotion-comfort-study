using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VignetteController : MonoBehaviour
{
   
    public Transform player;

    
    public Volume volume;

    [Header("Tuning Settings")]
    public float maxSpeed = 20f;            // Speed at which vignette reaches full intensity
    public float maxVignette = 0.5f;        // Maximum vignette intensity (0 to 1)
    public float smoothingSpeed = 5f;       // How quickly the vignette adapts
    public float vignetteCurveStrength = 2f; // Controls how sensitive the vignette is (higher = more sensitive)

    private Vignette vignette;
    private Vector3 lastPos;
    private float currentVignetteIntensity = 0f;

    void Start()
    {
        if (volume == null)
        {
            Debug.LogError("Volume reference not assigned in Inspector.");
            enabled = false;
            return;
        }

        if (volume.profile.TryGet(out vignette))
        {
            vignette.intensity.Override(0f);
        }
        else
        {
            Debug.LogError("Vignette override not found in Volume profile.");
            enabled = false;
            return;
        }

        lastPos = player.position;
    }

    void Update()
    {
        float speed = (player.position - lastPos).magnitude / Time.deltaTime;
        lastPos = player.position;

        float normalizedSpeed = Mathf.Clamp01(speed / maxSpeed);
        float curvedSpeed = Mathf.Pow(normalizedSpeed, vignetteCurveStrength); // Makes vignette more sensitive
        float targetIntensity = Mathf.Lerp(0f, maxVignette, curvedSpeed);

        currentVignetteIntensity = Mathf.Lerp(currentVignetteIntensity, targetIntensity, Time.deltaTime * smoothingSpeed);
        vignette.intensity.value = currentVignetteIntensity;

        Debug.Log($"Speed: {speed:F2}, Vignette: {currentVignetteIntensity:F2}");
    }
}
