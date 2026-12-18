using UnityEngine;

// Billboard: turns this transform like the main camera every frame (patience ring + order label, tap hint), so it
// reads flat on screen whichever way its parent faces.
public class FaceCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}
