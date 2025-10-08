using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    // Map boundaries (half extents)
    private float mapHalfWidth = 64f;
    private float mapHalfHeight = 64f;

    private Camera cam;

    void Start()
    {
        offset = transform.position - player.transform.position;
        cam = GetComponent<Camera>();

        if (!cam.orthographic)
        {
            Debug.LogWarning("This script is designed for an orthographic camera!");
        }
    }

    void LateUpdate()
    {
        // Desired position (player + offset)
        Vector3 desiredPosition = player.transform.position + offset;

        // Calculate camera half sizes in world units
        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * cam.aspect;

        // Clamp camera position so edges don't go outside the map

        // Clamp X
        float minX = -mapHalfWidth + horzExtent;
        float maxX = mapHalfWidth - horzExtent;
        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);

        // Clamp Z (assuming Z is forward axis)
        float minZ = -mapHalfHeight + vertExtent;
        float maxZ = mapHalfHeight - vertExtent;
        float clampedZ = Mathf.Clamp(desiredPosition.z, minZ, maxZ);

        // Keep Y as is (offset.y)
        float clampedY = desiredPosition.y;

        transform.position = new Vector3(clampedX, clampedY, clampedZ);
    }
}
