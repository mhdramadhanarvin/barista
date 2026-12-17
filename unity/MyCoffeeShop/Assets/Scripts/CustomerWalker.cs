using System.Collections;
using UnityEngine;

// Kinematic walker for people.glb customer and barista, which has no animation clips (layout spec B3). Walks straight
// segments, swings the hip/shoulder pivots ShopSceneBuilder inserts, dips the body on each stride and plays a
// footstep at every heel strike.
[RequireComponent(typeof(AudioSource))]
public class CustomerWalker : MonoBehaviour
{
    public float speed = 1.1f;      // m/s
    public float stride = 0.65f;    // m per step
    public float legSwing = 24f, armSwing = 16f, bob = 0.025f;
    public float turnSpeed = 360f;  // deg/s
    public Transform body, hipL, hipR, shoulderL, shoulderR;
    public AudioClip[] footsteps;

    AudioSource src;
    float phase;   // radians; heel strikes at PI/2 + k*PI

    void Awake()
    {
        src = GetComponent<AudioSource>();
    }

    public IEnumerator WalkTo(Vector3 target)
    {
        target.y = transform.position.y;
        for (var to = target - transform.position; to.magnitude > 0.01f; to = target - transform.position)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turnSpeed * Time.deltaTime);
            var step = Mathf.Min(speed * Time.deltaTime, to.magnitude);
            transform.position += to.normalized * step;
            var strikes = Mathf.Floor(phase / Mathf.PI + 0.5f);
            phase += step / stride * Mathf.PI;
            if (Mathf.Floor(phase / Mathf.PI + 0.5f) != strikes)
            {
                Footstep();
            }
            Pose(Mathf.Sin(phase));
            yield return null;
        }
        transform.position = target;
        // settle the limbs instead of snapping them straight
        var from = Mathf.Sin(phase);
        for (float t = 0; t < 0.25f; t += Time.deltaTime)
        {
            Pose(Mathf.Lerp(from, 0, t / 0.25f));
            yield return null;
        }
        Pose(0);
        phase = 0;
    }

    public IEnumerator Face(float yaw)
    {
        var goal = Quaternion.Euler(0, yaw, 0);
        while (Quaternion.Angle(transform.rotation, goal) > 0.5f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Time.deltaTime);
            yield return null;
        }
    }

    public IEnumerator Reach(float seconds)
    {
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            float k = Mathf.Sin(t / seconds * Mathf.PI);
            shoulderR.localRotation = Quaternion.Euler(-70 * k, 0, 0);
            shoulderL.localRotation = Quaternion.Euler(-25 * k, 0, 0);
            yield return null;
        }
        Pose(0);
    }

    void Pose(float s)
    {
        hipL.localRotation = Quaternion.Euler(s * legSwing, 0, 0);
        hipR.localRotation = Quaternion.Euler(-s * legSwing, 0, 0);
        shoulderL.localRotation = Quaternion.Euler(-s * armSwing, 0, 0);
        shoulderR.localRotation = Quaternion.Euler(s * armSwing, 0, 0);
        body.localPosition = new Vector3(0, -bob * Mathf.Abs(s), 0);
    }

    void Footstep()
    {
        if (footsteps.Length == 0)
        {
            return;
        }
        src.pitch = Random.Range(0.92f, 1.08f);
        src.PlayOneShot(footsteps[Random.Range(0, footsteps.Length)], Random.Range(0.6f, 0.9f));
    }
}
