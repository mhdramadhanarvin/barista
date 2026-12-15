using UnityEngine;

// Shop door: swings `leaf` (hinge pivot, Y axis) open while any active child of `watch` (the spawner's
// customers) is within `radius` of this transform on XZ, and shut otherwise. Open/close clips at the
// start of opening and when the leaf lands shut.
[RequireComponent(typeof(AudioSource))]
public class ShopDoor : MonoBehaviour
{
    public Transform leaf, watch;
    public float openAngle = 90f;   // deg about Y; sign = swing side (+ = inward here)
    public float radius = 1.2f;     // m; at 1.1 m/s walk and 240 deg/s the leaf is open ~0.4 m before arrival
    public float swingSpeed = 240f; // deg/s
    public AudioClip[] openClips, closeClips;

    AudioSource src;
    float angle;
    bool opened;

    void Awake()
    {
        src = GetComponent<AudioSource>();
    }

    void Update()
    {
        bool near = false;
        foreach (Transform c in watch)
        {
            var d = c.position - transform.position;
            d.y = 0;
            if (c.gameObject.activeSelf && d.sqrMagnitude < radius * radius)
            {
                near = true;
                break;
            }
        }
        if (near && !opened)
        {
            opened = true;
            Play(openClips);
        }
        angle = Mathf.MoveTowards(angle, near ? openAngle : 0, swingSpeed * Time.deltaTime);
        if (!near && opened && angle == 0)
        {
            opened = false;
            Play(closeClips);
        }
        leaf.localRotation = Quaternion.Euler(0, angle, 0);
    }

    void Play(AudioClip[] clips)
    {
        if (clips.Length == 0)
        {
            return;
        }
        src.pitch = Random.Range(0.95f, 1.05f);
        src.PlayOneShot(clips[Random.Range(0, clips.Length)]);
    }
}
