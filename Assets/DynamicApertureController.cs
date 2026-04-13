using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DynamicApertureController : MonoBehaviour
{
    public Transform player;             // Assign XR Origin or camera rig
    public Volume volume;               // Assign the Volume with Depth of Field
    public float maxSpeed = 5f;         // Speed at which blur is max
    public float minAperture = 1f;      // More blur (lower = more intense bokeh)
    public float maxAperture = 16f;     // Less blur

    private DepthOfField dof;
    private Vector3 lastPosition;

    void Start()
    {
        if (volume.profile.TryGet(out dof))
        {
            lastPosition = player.position;
        }
        else
        {
            Debug.LogError("Depth of Field not found in Volume Profile.");
        }
    }

    void Update()
    {
        float speed = (player.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = player.position;

        float t = Mathf.Clamp01(speed / maxSpeed);
        float apertureValue = Mathf.Lerp(maxAperture, minAperture, t); // faster = lower aperture = more blur
        dof.aperture.Override(apertureValue);
    }
}
