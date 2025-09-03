using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public Transform frog;
    public float yOffset; // Offset from the frog's position
    private float ratio;
    public float zoomBase;
    private void Start()
    {
        ratio = (float)Screen.height / (float)Screen.width;
        Camera.main.orthographicSize = zoomBase * ratio * 0.5f; // Set the camera size based on the screen ratio
    }
    private void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, frog.transform.position.y + yOffset * ratio, transform.position.z);
    }
}
