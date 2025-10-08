using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    // Map boundaries
    private float mapMinX = -64f;
    private float mapMaxX = 64f;
    private float mapMinZ = -64f;
    private float mapMaxZ = 64f;

    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    void LateUpdate() // LateUpdate is better for camera follow
    {
        Vector3 desiredPosition = player.transform.position + offset;

        // Clamp X and Z within the map bounds
        float clampedX = Mathf.Clamp(desiredPosition.x, mapMinX + offset.x, mapMaxX + offset.x);
        float clampedZ = Mathf.Clamp(desiredPosition.z, mapMinZ + offset.z, mapMaxZ + offset.z);

        // Y stays as is (offset.y)
        float clampedY = desiredPosition.y;

        transform.position = new Vector3(clampedX, clampedY, clampedZ);
    }
}
