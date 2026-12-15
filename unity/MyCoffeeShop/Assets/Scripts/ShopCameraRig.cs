using UnityEngine;

// Fixed diorama camera (layout spec §8). Keeps the authored vertical FOV unless the screen is so narrow
// (4:3 tablets) that the horizontal FOV would drop under minHorizontalFov; then it widens vertically.
[RequireComponent(typeof(Camera))]
[ExecuteAlways]
public class ShopCameraRig : MonoBehaviour
{
    public float verticalFov = 44f;
    public float minHorizontalFov = 54f;

    public float FovFor(float aspect)
    {
        return Mathf.Max(verticalFov, Camera.HorizontalToVerticalFieldOfView(minHorizontalFov, aspect));
    }

    void LateUpdate()
    {
        var cam = GetComponent<Camera>();
        cam.fieldOfView = FovFor(cam.aspect);
    }
}
