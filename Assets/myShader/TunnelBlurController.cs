using UnityEngine;
using UnityEngine.XR;

public class TunnelBlurController : MonoBehaviour
{
    public Material blurMaterial;
    public Transform xrRig; // XR Origin or Camera
    public float maxSpeed = 3.0f;          // When moving at this speed, blur is max
    public float minOuterRadius = 0.3f;    // Tightest tunnel
    public float maxOuterRadius = 1.0f;    // Full clear

    private Vector3 lastPosition;

    void Start()
    {
        if (xrRig == null)
            xrRig = Camera.main.transform;

        lastPosition = xrRig.position;
    }

    void Update()
    {
        Vector3 currentPosition = xrRig.position;
        float speed = (currentPosition - lastPosition).magnitude / Time.deltaTime;

        // Normalize speed (0 to 1)
        float t = Mathf.Clamp01(speed / maxSpeed);

        // Inverse Lerp for blur radius
        float outerRadius = Mathf.Lerp(maxOuterRadius, minOuterRadius, t);
        float blurStrength = Mathf.Lerp(0.0f, 2.0f, t);

        blurMaterial.SetFloat("_OuterRadius", outerRadius);
        blurMaterial.SetFloat("_BlurStrength", blurStrength);

        lastPosition = currentPosition;
    }
}
