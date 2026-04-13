using UnityEngine;

public class DynamicBlurController : MonoBehaviour
{
    public Transform player;           
    public GameObject blurVolume;      // The Volume GameObject with blur
    public float speedThreshold = 0.01f; // Minimum movement for walking

    private Vector3 lastPosition;
    private bool isMoving = false;

    void Start()
    {
        if (player == null)
            player = Camera.main.transform;

        lastPosition = player.position;
        blurVolume.SetActive(false);
    }

    void Update()
    {
        float speed = (player.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = player.position;

        bool moving = speed > speedThreshold;

        if (moving != isMoving)
        {
            blurVolume.SetActive(moving);
            isMoving = moving;
        }
    }
}
